using UnityEngine;

using honeyliquid.SDFObjects;

namespace honeyliquid.Solver {
    /// <summary>
    /// Pours a continuous stream of liquid into a running <see cref="HoneyLiquid"/> from a round opening.
    /// The stream leaves along this object's forward (blue) axis.
    /// </summary>
    /// <remarks>
    /// A liquid only makes room for emitted particles when an emitter exists in the scene as the simulation starts,
    /// and that room is whatever its Max Particle Number leaves over after the starting block of liquid. Once it is used up
    /// the stream stops: the solver reorders its particles every step, so there is no oldest one to take back.
    /// </remarks>
    [AddComponentMenu("Honey Liquid/Honey Liquid Emitter")]
    public class HoneyLiquidEmitter : MonoBehaviour {
        [Tooltip("The liquid to pour into. Leave empty to use the first active one")]
        public HoneyLiquid liquid;

        [Tooltip("Start pouring as soon as the simulation starts")]
        public bool emitOnStart = true;

        [Tooltip("Radius of the opening in world units. Anything under about one grid cell comes out as a thin dribble")]
        [Min(0.0f)]
        public float radius = 0.2f;

        [Tooltip("Speed the liquid leaves at, in world units per second. The liquid's Velocity Limit still applies")]
        [Min(0.0f)]
        public float speed = 2.0f;

        [Tooltip("Random variation in the starting velocity, as a fraction of the speed. Higher values give a messier, wider stream")]
        [Range(0.0f, 1.0f)]
        public float spread = 0.05f;

        [Tooltip("How tightly packed the stream is. 1 matches the liquid's Particles Per Cell, which gives a solid stream")]
        [Range(0.1f, 4.0f)]
        public float density = 1.0f;


        private float pending;

        /// <summary>
        /// True while the emitter is pouring.
        /// </summary>
        public bool IsEmitting { get; private set; }

        /// <summary>
        /// Starts pouring, or carries on if it already is.
        /// </summary>
        public void Emit() {
            IsEmitting = true;
        }

        /// <summary>
        /// Stops pouring. Liquid already in the scene stays there.
        /// </summary>
        public void Stop() {
            IsEmitting = false;
            pending = 0.0f;
        }

        private void OnEnable() {
            IsEmitting = emitOnStart;
        }

        private void OnDisable() {
            Stop();
        }

        // Runs after the liquid has stepped, so the particles written here take part in the next step
        private void LateUpdate() {
            if (!IsEmitting || !Application.isPlaying) {
                return;
            }

            HoneyLiquid target = ResolveLiquid();
            if ((target == null) || !target.initialized || !target.runSimulation) {
                return;
            }

            // The stream moves this many cells before the next frame's particles follow it out
            float cells = speed * target.WorldToSolverSpeed * target.LastFrameSimulationTime;
            float opening = Mathf.PI * (radius / target.cellSize) * (radius / target.cellSize);
            pending += opening * cells * target.solverParameters.ParticlesPerCell * density;

            int count = (int)pending;
            if (count <= 0) {
                return;
            }

            pending -= count;
            Vector3 forward = transform.forward;
            target.EmitParticles(transform.position, forward, radius, cells * target.cellSize, forward * speed, spread * speed, count);
        }

        private HoneyLiquid ResolveLiquid() {
            if (liquid != null) {
                return liquid;
            }

            return (HoneyLiquid.AllFluids.Count > 0) ? HoneyLiquid.AllFluids[0] : null;
        }

        private void OnDrawGizmos() {
            Gizmos.color = ColliderGizmos.Color;
            Matrix4x4 matrix = Matrix4x4.TRS(transform.position, transform.rotation * Quaternion.Euler(90f, 0f, 0f), Vector3.one);
            float arrow = Mathf.Max(radius * 3f, 0.25f);
            ColliderGizmos.DrawProfile(matrix, ColliderProfile.Cylinder(radius, 0.0f));
            Gizmos.DrawLine(transform.position, transform.position + (transform.forward * arrow));
        }
    }
}