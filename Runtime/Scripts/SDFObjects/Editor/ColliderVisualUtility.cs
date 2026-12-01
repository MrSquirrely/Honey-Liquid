using UnityEditor;

using UnityEngine;
using UnityEngine.Rendering;

using honeyliquid.SDFObjects;

namespace honeyliquid.Editor.SDFObjects {
    /// <summary>
    /// Colliders are invisible. This adds a child mesh the same size and shape as what the liquid collides with.
    /// </summary>
    public static class ColliderVisualUtility {
        private const string MenuName = "Create Matching Visual Mesh";
        private const string VisualName = "Collider Visual";

        [MenuItem("CONTEXT/" + nameof(AnalyticSDFCollider) + "/" + MenuName)]
        private static void CreateForAnalytic(MenuCommand command) {
            CreateVisual((AnalyticSDFCollider)command.context);
        }

        [MenuItem("CONTEXT/" + nameof(ShapeSDFCollider) + "/" + MenuName)]
        private static void CreateForShape(MenuCommand command) {
            CreateVisual((ShapeSDFCollider)command.context);
        }

        /// <summary>
        /// Adds a child with a mesh matching the collider's current shape and size.
        /// The mesh is not updated afterwards, so run this again after changing the shape or scaling the collider unevenly.
        /// </summary>
        public static GameObject CreateVisual(AnalyticSDFCollider collider) {
            switch (collider.chosenSDFType) {
                case AnalyticSDFCollider.SDFType.Sphere:
                    return CreatePrimitive(collider.transform, PrimitiveType.Sphere);
                case AnalyticSDFCollider.SDFType.Box:
                    return CreatePrimitive(collider.transform, PrimitiveType.Cube);
                default:
                    return CreateFromProfile(collider.transform, collider.BowlProfile);
            }
        }

        /// <inheritdoc cref="CreateVisual(AnalyticSDFCollider)"/>
        public static GameObject CreateVisual(ShapeSDFCollider collider) {
            return CreateFromProfile(collider.transform, collider.Profile);
        }

        private static GameObject CreatePrimitive(Transform parent, PrimitiveType type) {
            GameObject visual = GameObject.CreatePrimitive(type);
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            return Attach(visual, parent, Vector3.one);
        }

        private static GameObject CreateFromProfile(Transform parent, ColliderProfile profile) {
            GameObject visual = new();
            visual.AddComponent<MeshFilter>().sharedMesh = profile.BuildMesh();
            visual.AddComponent<MeshRenderer>().sharedMaterial = DefaultMaterial();

            // The outline is in world units, so the parent's scale has to be undone
            Vector3 scale = parent.lossyScale;
            return Attach(visual, parent, new Vector3(Inverse(scale.x), Inverse(scale.y), Inverse(scale.z)));
        }

        private static GameObject Attach(GameObject visual, Transform parent, Vector3 localScale) {
            visual.name = VisualName;
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = localScale;
            Undo.RegisterCreatedObjectUndo(visual, MenuName);
            return visual;
        }

        private static Material DefaultMaterial() {
            RenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline;
            return (pipeline != null)
                ? pipeline.defaultMaterial
                : AssetDatabase.GetBuiltinExtraResource<Material>("Default-Diffuse.mat");
        }

        private static float Inverse(float value) {
            return (Mathf.Abs(value) > 1e-6f) ? 1f / value : 1f;
        }
    }
}