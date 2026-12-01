using UnityEngine;

using honeyliquid.Solver;

namespace honeyliquid.Samples {
    /// <summary>
    /// Turns the emitter on the same object off once it has poured for a set time.
    /// </summary>
    [RequireComponent(typeof(HoneyLiquidEmitter))]
    public class EmitterTimer : MonoBehaviour {
        [Tooltip("Seconds of pouring before the emitter is stopped")]
        public float pourTime = 5.0f;

        private HoneyLiquidEmitter emitter;
        private float poured;

        private void Awake() {
            emitter = GetComponent<HoneyLiquidEmitter>();
        }

        private void Update() {
            if (!emitter.IsEmitting) {
                return;
            }

            poured += Time.deltaTime;
            if (poured >= pourTime) {
                emitter.Stop();
            }
        }
    }
}