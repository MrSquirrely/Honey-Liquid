using System;
using UnityEngine;
using UnityEngine.Rendering;
using System.Runtime.InteropServices;
using honeyliquid.Solver;

namespace honeyliquid.SDFObjects
{
    /// <summary>
    /// An analytical HoneyLiquid SDF collider
    /// </summary>
    [AddComponentMenu("Honey Liquid/Analytic SDF Collider")]
    public class AnalyticSDFCollider : SDFCollider
    {
        /// <summary>
        /// Types of Analytical SDF's
        /// </summary>
        public enum SDFType
        {
            Sphere,
            Box,
            Bowl
        };

        /// <summary>
        /// Currently chosen type of SDF collider
        /// </summary>
        public SDFType chosenSDFType = SDFType.Sphere;

        /// <summary>
        /// Initialize the analytical SDF collider in the given solver instance
        /// </summary>
        /// <param name="InstanceID">Istance ID of the solver instance</param>
        public void Initialize(int InstanceID)
        {
            if (isInitialized.Contains(InstanceID)) return;

            ColliderIndex = AllColliders.IndexOf(this);
            HoneyLiquidBridge.RegisterAnalyticCollider(InstanceID, ColliderIndex);
            isInitialized.Add(InstanceID);
        }

        public void Start()
        {
            colliderParams = new ColliderParams();
            NativeDataPtr = Marshal.AllocHGlobal(Marshal.SizeOf(colliderParams));
        }

        /// <summary>
        /// Thickness of the Bowl's wall as a fraction of its radius. Fixed inside the native plugin.
        /// </summary>
        public const float BowlWallThickness = 0.05f;

        /// <summary>
        /// Outer radius of the Bowl in world units. The native plugin ignores the individual axes and uses the average of the scale,
        /// so a Bowl with scale 1 is twice as wide as a Unity sphere with scale 1.
        /// </summary>
        public float BowlRadius {
            get {
                Vector3 scale = transform.lossyScale;
                return (scale.x + scale.y + scale.z) / 3f;
            }
        }

        /// <summary>
        /// The Bowl's outline in world units, as the solver sees it.
        /// </summary>
        public ColliderProfile BowlProfile => ColliderProfile.Bowl(BowlRadius, BowlRadius * (1f - BowlWallThickness));

        private void OnDrawGizmos() {
            Gizmos.color = ColliderGizmos.Color;

            if (chosenSDFType == SDFType.Bowl) {
                ColliderGizmos.DrawProfile(Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one), BowlProfile);
                return;
            }

            // Sphere and Box are the same size as Unity's own Sphere and Cube primitives
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.lossyScale);
            if (chosenSDFType == SDFType.Sphere) {
                Gizmos.DrawWireSphere(Vector3.zero, 0.5f);
            }
            else {
                Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
            }

            Gizmos.matrix = Matrix4x4.identity;
        }

        private void ComputeSDF_Base(int InstanceID, CommandBuffer SolverCommandBuffer, ComputeBuffer Coordinates, ComputeBuffer Output,
            ComputeBuffer OutputID, int ID, int Elements, CalculationType type)
        {
            Initialize(InstanceID);

            Vector3 position = transform.position;
            Quaternion rotation = transform.rotation;
            Vector3 scale = transform.lossyScale;
            Vector3 newpos = position;

            colliderParams.Position = newpos;
            colliderParams.Rotation = new Vector4(rotation.x, rotation.y, rotation.z, rotation.w);
            colliderParams.Scale = scale;
            colliderParams.Elements = Elements;
            colliderParams.OpType = (int) type;
            colliderParams.CurrentID = ID;
            colliderParams.SDFType = (int)chosenSDFType;
            colliderParams.colliderIndex = ColliderIndex;

            Marshal.StructureToPtr(colliderParams, NativeDataPtr, true);
            SolverCommandBuffer.IssuePluginEventAndData(HoneyLiquidBridge.RunSDFShaderWithDataPtr(), HoneyLiquidBridge.EventAndInstanceID(7, InstanceID), NativeDataPtr);
        }

        /// <summary>
        /// Compute the SDF and unite it with the SDF in Output
        /// </summary>
        /// <param name="InstanceID">Istance ID of the solver instance</param>
        /// <param name="SolverCommandBuffer">Command buffer to add the SDF computation to</param>
        /// <param name="Coordinates">Buffer with input cooditates whre the SDF needs to be sampled</param>
        /// <param name="Output">Output SDF</param>
        /// <param name="OutputID">Output ID of the object at each point</param>
        /// <param name="ID">Istance ID of the SDF collider</param>
        /// <param name="Elements">Number of points to compute the SDF for</param>
        public override void ComputeSDF_Unite(int InstanceID, CommandBuffer SolverCommandBuffer, ComputeBuffer Coordinates,
            ComputeBuffer Output, ComputeBuffer OutputID, int ID, int Elements)
        {
            ComputeSDF_Base(InstanceID, SolverCommandBuffer, Coordinates, Output, OutputID, ID, Elements, CalculationType.Unite);
        }
    }
}