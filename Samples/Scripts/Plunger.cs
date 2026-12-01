using UnityEngine;

namespace honeyliquid.Samples {
    /// <summary>
    /// After a delay, lowers this object by a fixed distance, holds it there, lifts it back out and starts again.
    /// Put it on a collider to push it into a bowl of liquid.
    /// </summary>
    public class Plunger : MonoBehaviour {
        [Tooltip("How far down the object travels, in world units")]
        public float depth = 3.0f;

        [Tooltip("Seconds to wait at the top before going down")]
        public float delay = 6.0f;

        [Tooltip("Seconds the trip down takes, and the trip back up")]
        public float travelTime = 4.0f;

        [Tooltip("Seconds to stay at the bottom")]
        public float holdTime = 5.0f;

        private Vector3 top;
        private float elapsed;

        private void Awake() {
            top = transform.position;
        }

        private void Update() {
            elapsed += Time.deltaTime;
            float cycle = delay + (2.0f * travelTime) + holdTime;
            float time = elapsed % cycle;
            float down = Mathf.Clamp01((time - delay) / travelTime);
            float up = Mathf.Clamp01((time - delay - travelTime - holdTime) / travelTime);
            float progress = Mathf.SmoothStep(0.0f, 1.0f, down) - Mathf.SmoothStep(0.0f, 1.0f, up);
            transform.position = top + (Vector3.down * (depth * progress));
        }
    }
}