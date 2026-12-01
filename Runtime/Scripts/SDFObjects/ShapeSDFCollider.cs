using UnityEngine;
using UnityEngine.Rendering;

namespace honeyliquid.SDFObjects {
    /// <summary>
    /// A collider whose shape is evaluated by a compute shader rather than by the native plugin,
    /// which only knows spheres, boxes and bowls.
    /// </summary>
    /// <remarks>
    /// Sizes follow Unity's own primitives so a Capsule or Cylinder mesh on the same object lines up:
    /// at scale 1 the shape is 1 wide and 2 tall, with its axis along local Y.
    /// </remarks>
    [AddComponentMenu("Honey Liquid/Shape SDF Collider")]
    public class ShapeSDFCollider : SDFCollider {
        public enum ShapeType {
            Capsule,
            Cylinder,
            Tube,
            Torus,
            Bowl
        }

        private static readonly int CoordinatesId = Shader.PropertyToID("Coordinates");
        private static readonly int OutputId = Shader.PropertyToID("Output");
        private static readonly int OutputIdId = Shader.PropertyToID("OutputID");
        private static readonly int ElementsId = Shader.PropertyToID("Elements");
        private static readonly int ColliderIdId = Shader.PropertyToID("ColliderID");
        private static readonly int ShapeTypeId = Shader.PropertyToID("ShapeType");
        private static readonly int ShapePositionId = Shader.PropertyToID("ShapePosition");
        private static readonly int ShapeRotationId = Shader.PropertyToID("ShapeRotation");
        private static readonly int ShapeSizeId = Shader.PropertyToID("ShapeSize");

        private static ComputeShader colliderShader;
        private static int shapeKernel;

        internal static int ClearKernel { get; private set; }

        internal static int CapsulesKernel { get; private set; }

        [Tooltip("Capsule: a rod with round ends. Cylinder: a rod with flat ends. Tube: a hollow cylinder, open at the top. Torus: a ring lying flat. "
            + "Bowl: the lower half of a hollow ball, like the Analytic SDF Collider's Bowl but with a wall as thick as you like")]
        public ShapeType shape = ShapeType.Capsule;

        [Tooltip("Tube and Bowl. Thickness of the wall as a fraction of the outer radius. Liquid leaks through a wall thinner than about one and a half grid cells")]
        [Range(0.02f, 1.0f)]
        public float wallThickness = 0.1f;

        [Tooltip("Tube only. Closes the bottom of the tube so it holds liquid like a cup. Leave off for a pipe")]
        public bool closedBottom = true;

        [Tooltip("Torus only. Radius of the ring's tube as a fraction of the ring's radius")]
        [Range(0.02f, 1.0f)]
        public float ringThickness = 0.25f;

        /// <summary>
        /// Outer radius in world units. For a torus this is the radius of the ring's centre line.
        /// </summary>
        public float Radius {
            get {
                Vector3 scale = transform.lossyScale;
                return 0.5f * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
            }
        }

        /// <summary>
        /// Half of the height along local Y in world units. A capsule is never shorter than a sphere, and a torus ignores this.
        /// </summary>
        public float HalfHeight {
            get {
                float halfHeight = Mathf.Abs(transform.lossyScale.y);
                return (shape == ShapeType.Capsule) ? Mathf.Max(halfHeight, Radius) : halfHeight;
            }
        }

        /// <summary>
        /// Wall thickness of a tube or bowl in world units.
        /// </summary>
        public float WallThickness => wallThickness * Radius;

        /// <summary>
        /// Radius of a torus's tube in world units.
        /// </summary>
        public float RingRadius => ringThickness * Radius;

        internal static ComputeShader ColliderShader {
            get {
                if (colliderShader == null) {
                    colliderShader = Resources.Load<ComputeShader>("Shaders/HoneyLiquidColliders");
                    shapeKernel = colliderShader.FindKernel("Shape");
                    ClearKernel = colliderShader.FindKernel("Clear");
                    CapsulesKernel = colliderShader.FindKernel("Capsules");
                }

                return colliderShader;
            }
        }

        /// <summary>
        /// The shape's outline in world units, as the solver sees it.
        /// </summary>
        public ColliderProfile Profile => shape switch {
            ShapeType.Capsule => ColliderProfile.Capsule(Radius, HalfHeight),
            ShapeType.Cylinder => ColliderProfile.Cylinder(Radius, HalfHeight),
            ShapeType.Tube => ColliderProfile.Tube(Radius, HalfHeight, WallThickness, closedBottom),
            ShapeType.Torus => ColliderProfile.Torus(Radius, RingRadius),
            _ => ColliderProfile.Bowl(Radius, Radius - WallThickness)
        };

        private void OnDrawGizmos() {
            Gizmos.color = ColliderGizmos.Color;
            ColliderGizmos.DrawProfile(Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one), Profile);
        }

        public override void ComputeSDF_Unite(int InstanceID, CommandBuffer SolverCommandBuffer, ComputeBuffer Coordinates,
            ComputeBuffer Output, ComputeBuffer OutputID, int ID, int Elements) {
            ComputeShader shader = ColliderShader;
            Quaternion rotation = transform.rotation;
            float detail = (shape == ShapeType.Torus) ? RingRadius : WallThickness;

            SolverCommandBuffer.SetComputeIntParam(shader, ElementsId, Elements);
            SolverCommandBuffer.SetComputeIntParam(shader, ColliderIdId, ID);
            SolverCommandBuffer.SetComputeIntParam(shader, ShapeTypeId, (int)shape);
            SolverCommandBuffer.SetComputeVectorParam(shader, ShapePositionId, transform.position);
            SolverCommandBuffer.SetComputeVectorParam(shader, ShapeRotationId, new Vector4(rotation.x, rotation.y, rotation.z, rotation.w));
            SolverCommandBuffer.SetComputeVectorParam(shader, ShapeSizeId, new Vector4(Radius, HalfHeight, detail, closedBottom ? 1f : 0f));
            SolverCommandBuffer.SetComputeBufferParam(shader, shapeKernel, CoordinatesId, Coordinates);
            SolverCommandBuffer.SetComputeBufferParam(shader, shapeKernel, OutputId, Output);
            SolverCommandBuffer.SetComputeBufferParam(shader, shapeKernel, OutputIdId, OutputID);
            SolverCommandBuffer.DispatchCompute(shader, shapeKernel, (Elements + 255) / 256, 1, 1);
        }
    }
}