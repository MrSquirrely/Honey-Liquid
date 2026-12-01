using UnityEditor;

using UnityEngine;

#if UNITY_PIPELINE_URP
using System.Collections.Generic;

using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#endif

namespace honeyliquid.Editor.Solver {
    /// <summary>
    /// Under URP the liquid is drawn by a renderer feature, which has to be added to each Universal Renderer by hand.
    /// This finds the renderers the project uses and adds it for you.
    /// </summary>
    public static class UrpRendererSetup {
        private const string MenuPath = "Tools/Honey Liquid/Add Liquid Render Feature To URP Renderers";

#if UNITY_PIPELINE_URP
        /// <summary>
        /// True when URP is the active pipeline and at least one of its renderers has no liquid render feature.
        /// </summary>
        public static bool IsFeatureMissing {
            get {
                foreach (ScriptableRendererData renderer in ActiveRenderers()) {
                    if (!HasFeature(renderer)) {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// Adds the liquid render feature to every renderer of every URP asset the project's quality levels use.
        /// </summary>
        /// <returns>How many renderers were changed.</returns>
        [MenuItem(MenuPath)]
        public static int AddFeatureToRenderers() {
            int changed = 0;
            foreach (ScriptableRendererData renderer in ActiveRenderers()) {
                if (HasFeature(renderer)) {
                    continue;
                }

                LiquidURPRenderComponent feature = ScriptableObject.CreateInstance<LiquidURPRenderComponent>();
                feature.name = "Liquid URP Render Component";
                Undo.RegisterCreatedObjectUndo(feature, "Add Liquid Render Feature");
                Undo.RecordObject(renderer, "Add Liquid Render Feature");
                AssetDatabase.AddObjectToAsset(feature, renderer);
                renderer.rendererFeatures.Add(feature);

                // The renderer keeps a second list holding each feature's local file id, which its inspector relies on
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out string _, out long localId);
                SerializedObject serialized = new(renderer);
                SerializedProperty map = serialized.FindProperty("m_RendererFeatureMap");
                if (map != null) {
                    map.arraySize++;
                    map.GetArrayElementAtIndex(map.arraySize - 1).longValue = localId;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }

                renderer.SetDirty();
                EditorUtility.SetDirty(renderer);
                changed++;
            }

            if (changed > 0) {
                AssetDatabase.SaveAssets();
            }

            Debug.Log((changed > 0)
                ? $"Honey Liquid: added the liquid render feature to {changed} URP renderer(s)."
                : "Honey Liquid: every URP renderer in use already has the liquid render feature.");
            return changed;
        }

        [MenuItem(MenuPath, true)]
        private static bool CanAddFeatureToRenderers() {
            return GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset;
        }

        private static bool HasFeature(ScriptableRendererData renderer) {
            foreach (ScriptableRendererFeature feature in renderer.rendererFeatures) {
                if (feature is LiquidURPRenderComponent) {
                    return true;
                }
            }

            return false;
        }

        private static List<ScriptableRendererData> ActiveRenderers() {
            List<ScriptableRendererData> renderers = new();
            HashSet<ScriptableRendererData> seen = new();
            List<RenderPipelineAsset> pipelines = new() { GraphicsSettings.defaultRenderPipeline };
            for (int level = 0; level < QualitySettings.count; level++) {
                pipelines.Add(QualitySettings.GetRenderPipelineAssetAt(level));
            }

            foreach (RenderPipelineAsset pipeline in pipelines) {
                if (pipeline is not UniversalRenderPipelineAsset urp) {
                    continue;
                }

                foreach (ScriptableRendererData renderer in urp.rendererDataList) {
                    if ((renderer != null) && seen.Add(renderer)) {
                        renderers.Add(renderer);
                    }
                }
            }

            return renderers;
        }
#else
        /// <summary>
        /// Always false without URP installed.
        /// </summary>
        public static bool IsFeatureMissing => false;

        /// <summary>
        /// Does nothing without URP installed.
        /// </summary>
        public static int AddFeatureToRenderers() {
            return 0;
        }
#endif
    }
}