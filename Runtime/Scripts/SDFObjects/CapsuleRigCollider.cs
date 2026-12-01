using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Rendering;

namespace honeyliquid.SDFObjects {
    /// <summary>
    /// Approximates a jointed or animated body with capsules stretched between pairs of transforms, usually bones.
    /// The whole rig is evaluated in one pass and takes a single slot in the liquid's collider list.
    /// </summary>
    [AddComponentMenu("Honey Liquid/Capsule Rig Collider")]
    public class CapsuleRigCollider : SDFCollider {
        /// <summary>
        /// The most capsules one rig can hold. Must match MAX_CAPSULES in HoneyLiquidColliders.compute.
        /// </summary>
        public const int MaxCapsules = 32;

        [Serializable]
        public class Capsule {
            public Transform start;
            public Transform end;

            [Tooltip("Radius in world units at the start transform")]
            [Min(0.0f)]
            public float startRadius = 0.1f;

            [Tooltip("Radius in world units at the end transform")]
            [Min(0.0f)]
            public float endRadius = 0.1f;
        }

        private static readonly int CoordinatesId = Shader.PropertyToID("Coordinates");
        private static readonly int OutputId = Shader.PropertyToID("Output");
        private static readonly int OutputIdId = Shader.PropertyToID("OutputID");
        private static readonly int ElementsId = Shader.PropertyToID("Elements");
        private static readonly int ColliderIdId = Shader.PropertyToID("ColliderID");
        private static readonly int CapsuleCountId = Shader.PropertyToID("CapsuleCount");
        private static readonly int CapsuleStartsId = Shader.PropertyToID("CapsuleStarts");
        private static readonly int CapsuleEndsId = Shader.PropertyToID("CapsuleEnds");

        // Bone pairs that cover a humanoid, with radii as a fraction of the upper arm's length
        private static readonly (HumanBodyBones Start, HumanBodyBones End, float StartRadius, float EndRadius)[] HumanoidCapsules = {
            (HumanBodyBones.Hips, HumanBodyBones.Spine, 0.55f, 0.5f),
            (HumanBodyBones.Spine, HumanBodyBones.Neck, 0.5f, 0.45f),
            (HumanBodyBones.Neck, HumanBodyBones.Head, 0.2f, 0.4f),
            (HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, 0.2f, 0.17f),
            (HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, 0.17f, 0.13f),
            (HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, 0.2f, 0.17f),
            (HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, 0.17f, 0.13f),
            (HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, 0.3f, 0.22f),
            (HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, 0.22f, 0.15f),
            (HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, 0.3f, 0.22f),
            (HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, 0.22f, 0.15f)
        };

        [Tooltip("Up to 32 capsules. Entries with a missing transform are skipped")]
        public List<Capsule> capsules = new();

        private readonly Vector4[] starts = new Vector4[MaxCapsules];
        private readonly Vector4[] ends = new Vector4[MaxCapsules];

        /// <summary>
        /// Replaces the capsule list with one that covers the limbs, torso and head of a humanoid Animator found on this object or its children.
        /// </summary>
        /// <returns>False when there is no humanoid Animator to read bones from.</returns>
        [ContextMenu("Fill From Humanoid Animator")]
        public bool FillFromHumanoid() {
            Animator animator = GetComponentInChildren<Animator>();
            if ((animator == null) || !animator.isHuman) {
                Debug.LogWarning("Capsule Rig Collider needs a humanoid Animator on this object or one of its children to fill itself in.", this);
                return false;
            }

            Transform upperArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            Transform lowerArm = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            float unit = ((upperArm != null) && (lowerArm != null)) ? Vector3.Distance(upperArm.position, lowerArm.position) : 0.3f;

            capsules.Clear();
            foreach ((HumanBodyBones startBone, HumanBodyBones endBone, float startRadius, float endRadius) in HumanoidCapsules) {
                Transform start = animator.GetBoneTransform(startBone);
                Transform end = animator.GetBoneTransform(endBone);
                if ((start == null) || (end == null)) {
                    continue;
                }

                capsules.Add(new Capsule {
                    start = start,
                    end = end,
                    startRadius = startRadius * unit,
                    endRadius = endRadius * unit
                });
            }

            return true;
        }

        public override void ComputeSDF_Unite(int InstanceID, CommandBuffer SolverCommandBuffer, ComputeBuffer Coordinates,
            ComputeBuffer Output, ComputeBuffer OutputID, int ID, int Elements) {
            int count = 0;
            foreach (Capsule capsule in capsules) {
                if ((capsule == null) || (capsule.start == null) || (capsule.end == null)) {
                    continue;
                }

                if (count == MaxCapsules) {
                    break;
                }

                Vector3 start = capsule.start.position;
                Vector3 end = capsule.end.position;
                starts[count] = new Vector4(start.x, start.y, start.z, capsule.startRadius);
                ends[count] = new Vector4(end.x, end.y, end.z, capsule.endRadius);
                count++;
            }

            if (count == 0) {
                return;
            }

            ComputeShader shader = ShapeSDFCollider.ColliderShader;
            SolverCommandBuffer.SetComputeIntParam(shader, ElementsId, Elements);
            SolverCommandBuffer.SetComputeIntParam(shader, ColliderIdId, ID);
            SolverCommandBuffer.SetComputeIntParam(shader, CapsuleCountId, count);
            SolverCommandBuffer.SetComputeVectorArrayParam(shader, CapsuleStartsId, starts);
            SolverCommandBuffer.SetComputeVectorArrayParam(shader, CapsuleEndsId, ends);
            SolverCommandBuffer.SetComputeBufferParam(shader, ShapeSDFCollider.CapsulesKernel, CoordinatesId, Coordinates);
            SolverCommandBuffer.SetComputeBufferParam(shader, ShapeSDFCollider.CapsulesKernel, OutputId, Output);
            SolverCommandBuffer.SetComputeBufferParam(shader, ShapeSDFCollider.CapsulesKernel, OutputIdId, OutputID);
            SolverCommandBuffer.DispatchCompute(shader, ShapeSDFCollider.CapsulesKernel, (Elements + 255) / 256, 1, 1);
        }

        private void OnDrawGizmos() {
            Gizmos.color = ColliderGizmos.Color;
            foreach (Capsule capsule in capsules) {
                if ((capsule == null) || (capsule.start == null) || (capsule.end == null)) {
                    continue;
                }

                ColliderGizmos.DrawCapsule(capsule.start.position, capsule.end.position, capsule.startRadius, capsule.endRadius);
            }
        }
    }
}