using UnityEngine;

#if !ENABLE_LEGACY_INPUT_MANAGER && HONEY_LIQUID_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace com.mrsquirrely.honeyliquid.Samples {
    /// <summary>
    /// Keyboard and mouse access for the samples that works with either the legacy Input Manager
    /// or the Input System package, whichever the project has active.
    /// </summary>
    public static class SampleInput {
#if ENABLE_LEGACY_INPUT_MANAGER
        public static Vector3 MousePosition => Input.mousePosition;

        public static bool GetKey(KeyCode key) {
            return Input.GetKey(key);
        }

        public static bool GetKeyDown(KeyCode key) {
            return Input.GetKeyDown(key);
        }

        public static bool GetMouseButton(int button) {
            return Input.GetMouseButton(button);
        }

        public static float GetAxis(string axisName) {
            return Input.GetAxis(axisName);
        }
#elif HONEY_LIQUID_INPUT_SYSTEM
        public static Vector3 MousePosition => Mouse.current is null ? Vector3.zero : (Vector3)Mouse.current.position.ReadValue();

        public static bool GetKey(KeyCode key) {
            return GetKeyControl(key)?.isPressed ?? false;
        }

        public static bool GetKeyDown(KeyCode key) {
            return GetKeyControl(key)?.wasPressedThisFrame ?? false;
        }

        public static bool GetMouseButton(int button) {
            Mouse mouse = Mouse.current;
            if (mouse is null) {
                return false;
            }

            return button switch {
                0 => mouse.leftButton.isPressed,
                1 => mouse.rightButton.isPressed,
                2 => mouse.middleButton.isPressed,
                _ => false
            };
        }

        public static float GetAxis(string axisName) {
            return axisName switch {
                "Horizontal" => GetAxis(KeyCode.A, KeyCode.LeftArrow, KeyCode.D, KeyCode.RightArrow),
                "Vertical" => GetAxis(KeyCode.S, KeyCode.DownArrow, KeyCode.W, KeyCode.UpArrow),
                _ => 0.0f
            };
        }

        private static float GetAxis(KeyCode negative, KeyCode negativeAlt, KeyCode positive, KeyCode positiveAlt) {
            float value = 0.0f;
            if (GetKey(negative) || GetKey(negativeAlt)) {
                value -= 1.0f;
            }

            if (GetKey(positive) || GetKey(positiveAlt)) {
                value += 1.0f;
            }

            return value;
        }

        // Only the keys the samples use
        private static KeyControl GetKeyControl(KeyCode key) {
            Keyboard keyboard = Keyboard.current;
            if (keyboard is null) {
                return null;
            }

            return key switch {
                KeyCode.W => keyboard.wKey,
                KeyCode.A => keyboard.aKey,
                KeyCode.S => keyboard.sKey,
                KeyCode.D => keyboard.dKey,
                KeyCode.E => keyboard.eKey,
                KeyCode.O => keyboard.oKey,
                KeyCode.Space => keyboard.spaceKey,
                KeyCode.Escape => keyboard.escapeKey,
                KeyCode.UpArrow => keyboard.upArrowKey,
                KeyCode.DownArrow => keyboard.downArrowKey,
                KeyCode.LeftArrow => keyboard.leftArrowKey,
                KeyCode.RightArrow => keyboard.rightArrowKey,
                _ => null
            };
        }
#else
        public static Vector3 MousePosition => Vector3.zero;

        public static bool GetKey(KeyCode key) {
            return false;
        }

        public static bool GetKeyDown(KeyCode key) {
            return false;
        }

        public static bool GetMouseButton(int button) {
            return false;
        }

        public static float GetAxis(string axisName) {
            return 0.0f;
        }
#endif
    }
}