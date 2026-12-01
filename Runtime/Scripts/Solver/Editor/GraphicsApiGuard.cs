using System.Collections.Generic;
using System.IO;

using UnityEditor;
using UnityEditor.SceneManagement;

using UnityEngine;
using UnityEngine.Rendering;

using honeyliquid.Solver;

namespace honeyliquid.Editor.Solver {
    /// <summary>
    /// The native plugin is a Direct3D 11 binary. This warns as soon as the project is set up for another
    /// graphics API, instead of leaving it to an error in the console at Play time, and offers to fix it.
    /// </summary>
    [InitializeOnLoad]
    public static class GraphicsApiGuard {
        private const BuildTarget Target = BuildTarget.StandaloneWindows64;
        private const string AskedThisSessionKey = "HoneyLiquid.GraphicsApiGuard.Asked";
        private const string DialogTitle = "Honey Liquid needs Direct3D 11";

        static GraphicsApiGuard() {
            ObjectFactory.componentWasAdded += OnComponentAdded;
            EditorApplication.delayCall += CheckOnLoad;
        }

        /// <summary>
        /// True when Direct3D 11 is the first graphics API for Windows, which is the one the Editor and players start on.
        /// </summary>
        public static bool IsProjectSetUp => PlayerSettings.GetGraphicsAPIs(Target) is { Length: > 0 } apis
            && (apis[0] == GraphicsDeviceType.Direct3D11);

        /// <summary>
        /// True when the running Editor is on Direct3D 11. It stays false after the setting is fixed until the Editor restarts.
        /// </summary>
        public static bool IsEditorRunningOnDirect3D11 => SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D11;

        private static string DontAskKey => $"HoneyLiquid.GraphicsApiGuard.DontAsk.{Application.dataPath}";

        /// <summary>
        /// Puts Direct3D 11 first in the Windows graphics API list, keeping the other entries behind it.
        /// </summary>
        public static void MakeDirect3D11Default() {
            List<GraphicsDeviceType> apis = new() { GraphicsDeviceType.Direct3D11 };
            foreach (GraphicsDeviceType api in PlayerSettings.GetGraphicsAPIs(Target)) {
                if (api != GraphicsDeviceType.Direct3D11) {
                    apis.Add(api);
                }
            }

            PlayerSettings.SetUseDefaultGraphicsAPIs(Target, false);
            PlayerSettings.SetGraphicsAPIs(Target, apis.ToArray());
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// Fixes the setting if needed, then offers the Editor restart that a graphics API change requires.
        /// </summary>
        public static void FixAndOfferRestart() {
            if (!IsProjectSetUp) {
                MakeDirect3D11Default();
            }

            if (IsEditorRunningOnDirect3D11) {
                return;
            }

            bool restart = EditorUtility.DisplayDialog(
                DialogTitle,
                "Direct3D 11 is now the first graphics API for Windows.\n\n"
                + $"The Editor is still running on {SystemInfo.graphicsDeviceType} and has to restart before the liquid will work.",
                "Restart Editor",
                "Later");

            if (restart && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) {
                EditorApplication.OpenProject(Directory.GetCurrentDirectory());
            }
        }

        private static void CheckOnLoad() {
            // Only nag once per Editor session, and only in projects that actually use the liquid
            if (SessionState.GetBool(AskedThisSessionKey, false)) {
                return;
            }

            if (Object.FindObjectsByType<HoneyLiquid>(FindObjectsInactive.Include).Length == 0) {
                return;
            }

            Ask();
        }

        private static void OnComponentAdded(Component component) {
            if (component is HoneyLiquid) {
                Ask();
            }
        }

        private static void Ask() {
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) {
                return;
            }

            if (IsProjectSetUp && IsEditorRunningOnDirect3D11) {
                return;
            }

            if (EditorPrefs.GetBool(DontAskKey, false)) {
                return;
            }

            SessionState.SetBool(AskedThisSessionKey, true);

            string message = IsProjectSetUp
                ? $"This project is set to Direct3D 11, but the Editor is still running on {SystemInfo.graphicsDeviceType}. "
                    + "The liquid will not simulate until the Editor restarts."
                : "Honey Liquid's simulation plugin only runs on Direct3D 11, but this project's first graphics API for Windows is "
                    + $"{FirstApiName()}. The liquid will log an error and do nothing.\n\n"
                    + "Switching puts Direct3D 11 first in Project Settings > Player > Other Settings > Graphics APIs for Windows. "
                    + "It affects the whole project and needs an Editor restart.";

            int choice = EditorUtility.DisplayDialogComplex(
                DialogTitle,
                message,
                IsProjectSetUp ? "Restart Editor" : "Switch to Direct3D 11",
                "Not now",
                "Don't ask again");

            switch (choice) {
                case 0:
                    FixAndOfferRestart();
                    break;
                case 2:
                    EditorPrefs.SetBool(DontAskKey, true);
                    break;
            }
        }

        private static string FirstApiName() {
            GraphicsDeviceType[] apis = PlayerSettings.GetGraphicsAPIs(Target);
            return (apis is { Length: > 0 }) ? apis[0].ToString() : "unknown";
        }
    }
}