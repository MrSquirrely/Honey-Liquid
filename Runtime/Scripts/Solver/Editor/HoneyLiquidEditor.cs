using honeyliquid.Editor.Utilities;
using honeyliquid.Solver;
using honeyliquid.SDFObjects;
using System;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace honeyliquid.Editor.Solver
{
    [CustomEditor(typeof(HoneyLiquid), true)]
    public class HoneyLiquidEditor : UnityEditor.Editor
    {
        [MenuItem("GameObject/Honey Liquid/Honey Liquid", false, 10)]
        private static void CreateHoneyLiquid(MenuCommand menuCommand)
        {
            // Create a custom game object
            var go = new GameObject("HoneyLiquid");
            go.AddComponent<HoneyLiquid>();
            // Ensure it gets reparented if this was a context click (otherwise does nothing)
            GameObjectUtility.SetParentAndAlign(go, menuCommand.context as GameObject);
            // Register the creation in the undo system
            Undo.RegisterCreatedObjectUndo(go, "Create " + go.name);
            Selection.activeObject = go;
        }

        [MenuItem("GameObject/Honey Liquid/Analytic SDF Collider", false, 10)]
        private static void CreateAnalyticSDFCollider(MenuCommand menuCommand)
        {
            // Create a custom game object
            var go = new GameObject("AnalyticSDFCollider");
            go.AddComponent<AnalyticSDFCollider>();
            // Ensure it gets reparented if this was a context click (otherwise does nothing)
            GameObjectUtility.SetParentAndAlign(go, menuCommand.context as GameObject);
            // Register the creation in the undo system
            Undo.RegisterCreatedObjectUndo(go, "Create " + go.name);
            Selection.activeObject = go;
        }

        [MenuItem("GameObject/Honey Liquid/Shape SDF Collider", false, 10)]
        private static void CreateShapeSDFCollider(MenuCommand menuCommand) {
            CreateWithComponent<ShapeSDFCollider>("ShapeSDFCollider", menuCommand);
        }

        [MenuItem("GameObject/Honey Liquid/Capsule Rig Collider", false, 10)]
        private static void CreateCapsuleRigCollider(MenuCommand menuCommand) {
            CreateWithComponent<CapsuleRigCollider>("CapsuleRigCollider", menuCommand);
        }

        [MenuItem("GameObject/Honey Liquid/Honey Liquid Emitter", false, 10)]
        private static void CreateHoneyLiquidEmitter(MenuCommand menuCommand) {
            CreateWithComponent<HoneyLiquidEmitter>("HoneyLiquidEmitter", menuCommand);
        }

        private static void CreateWithComponent<T>(string name, MenuCommand menuCommand) where T : Component {
            GameObject created = new(name);
            created.AddComponent<T>();
            GameObjectUtility.SetParentAndAlign(created, menuCommand.context as GameObject);
            Undo.RegisterCreatedObjectUndo(created, "Create " + created.name);
            Selection.activeObject = created;
        }

        private const int MaxNativeColliders = 5;

        private int CountNativeColliders() {
            int count = 0;
            foreach (SDFCollider collider in HoneyLiquid.sdfColliders) {
                if (collider is AnalyticSDFCollider) {
                    count++;
                }
            }

            return count;
        }

        private enum EditMode
        {
            None,
            Container,
            Emitter
        }

        private static readonly Color containerColor = new Color(1f, 0.8f, 0.4f);
        private static readonly Color emitterColor = new Color(0.4f, 0.4f, 1f);

        private HoneyLiquid HoneyLiquid;

        private SerializedProperty SimulationPreset;
        private SerializedProperty TimeStepMax;
        private SerializedProperty SimTimePerSec;

        private SerializedProperty MaxParticleNumber;
        private SerializedProperty IterationsPerFrame;
        private SerializedProperty GridResolution;
        private SerializedProperty RunSimulation;
        private SerializedProperty ContainerReference;

        private SerializedProperty SolverParameters;
        private SerializedProperty MaterialParameters;

        private SerializedProperty FluidInitialVelocity;
        private SerializedProperty EmitterDensity;
        private SerializedProperty sdfColliders;
        private SerializedProperty allsdfColliders;
        private SerializedProperty reflectionProbe;

        private bool dropdownToggle;
        private EditMode editMode;
        private readonly BoxBoundsHandle boxBoundsHandleContainer = new BoxBoundsHandle();
        private readonly BoxBoundsHandle boxBoundsHandleEmitter = new BoxBoundsHandle();

        private GUIStyle containerText;
        private GUIStyle emitterText;

        protected void OnEnable()
        {
            HoneyLiquid = target as HoneyLiquid;

            SimulationPreset = serializedObject.FindProperty("simulationPreset");
            reflectionProbe = serializedObject.FindProperty("reflectionProbe");
            TimeStepMax = serializedObject.FindProperty("timeStepMax");
            SimTimePerSec = serializedObject.FindProperty("simTimePerSec");

            MaxParticleNumber = serializedObject.FindProperty("maxParticleNumber");
            IterationsPerFrame = serializedObject.FindProperty("iterationsPerFrame");
            GridResolution = serializedObject.FindProperty("gridResolution");

            RunSimulation = serializedObject.FindProperty("runSimulation");
            ContainerReference = serializedObject.FindProperty("containerReference");

            SolverParameters = serializedObject.FindProperty("solverParameters");
            MaterialParameters = serializedObject.FindProperty("materialParameters");

            FluidInitialVelocity = serializedObject.FindProperty("fluidInitialVelocity");
            EmitterDensity = serializedObject.FindProperty("emitterDensity");
            sdfColliders = serializedObject.FindProperty("sdfColliders");
            allsdfColliders = serializedObject.FindProperty("allsdfColliders");

            containerText = new GUIStyle
            {
                alignment = TextAnchor.MiddleLeft, 
                normal = {textColor = containerColor}
            };

            emitterText = new GUIStyle
            {
                alignment = TextAnchor.MiddleLeft, 
                normal = {textColor = emitterColor}
            };
        }

        protected void OnSceneGUI()
        {
            if (HoneyLiquid == null)
            {
                Debug.LogError("HoneyLiquidEditor not attached to HoneyLiquid component.");
                return;
            }

            var localToWorld = Matrix4x4.TRS(HoneyLiquid.transform.position, HoneyLiquid.transform.rotation, Vector3.one);

            HoneyLiquid.containerPos = HoneyLiquid.transform.position;
            HoneyLiquid.transform.rotation = Quaternion.identity;
            HoneyLiquid.transform.localScale = Vector3.one;

            using (new Handles.DrawingScope(containerColor, localToWorld))
            {
                if (editMode == EditMode.Container)
                {
                    HoneyLiquid.useContainerReference = false;

                    Handles.Label(Vector3.zero, "Container Area", containerText);

                    boxBoundsHandleContainer.center = Vector3.zero;
                    boxBoundsHandleContainer.size = HoneyLiquid.containerSize;

                    EditorGUI.BeginChangeCheck();
                    var newPos = Handles.PositionHandle(Vector3.zero, Quaternion.identity);
                    boxBoundsHandleContainer.DrawHandle();
                    if (EditorGUI.EndChangeCheck())
                    {
                        // record the target object before setting new values so changes can be undone/redone
                        Undo.RecordObject(HoneyLiquid, "Change Container");

                        var startPos = HoneyLiquid.containerPos;
                        HoneyLiquid.containerPos = newPos;
                        HoneyLiquid.containerPos += boxBoundsHandleContainer.center - startPos;
                        HoneyLiquid.containerSize = boxBoundsHandleContainer.size;
                        EditorUtility.SetDirty(HoneyLiquid);
                    }
                }
                else
                {
                    Handles.DrawWireCube(Vector3.zero, HoneyLiquid.containerSize);
                }
            }

            using (new Handles.DrawingScope(emitterColor, localToWorld))
            {
                if (editMode == EditMode.Emitter)
                {
                    Handles.Label(HoneyLiquid.emitterPos, "Emitter Area", emitterText);

                    boxBoundsHandleEmitter.center = HoneyLiquid.emitterPos;
                    boxBoundsHandleEmitter.size = HoneyLiquid.emitterSize;

                    EditorGUI.BeginChangeCheck();
                    var newPos = Handles.PositionHandle(HoneyLiquid.emitterPos, Quaternion.identity);
                    boxBoundsHandleEmitter.DrawHandle();
                    
                    if (EditorGUI.EndChangeCheck())
                    {
                        // record the target object before setting new values so changes can be undone/redone
                        Undo.RecordObject(HoneyLiquid, "Change Emitter");

                        var startPos = HoneyLiquid.emitterPos;
                        HoneyLiquid.emitterPos = newPos;
                        HoneyLiquid.emitterPos += boxBoundsHandleEmitter.center - startPos;
                        HoneyLiquid.emitterSize = boxBoundsHandleEmitter.size;
                        EditorUtility.SetDirty(HoneyLiquid);
                    }
                }
                else
                {
                    Handles.DrawWireCube(HoneyLiquid.emitterPos, HoneyLiquid.emitterSize);
                }
            }
        }

        public override void OnInspectorGUI()
        {
            if (HoneyLiquid == null)
            {
                Debug.LogError("HoneyLiquidEditor not attached to HoneyLiquid component.");
                return;
            }

            HoneyLiquid.transform.position = HoneyLiquid.containerPos;
            HoneyLiquid.transform.rotation = Quaternion.identity;
            HoneyLiquid.transform.localScale = Vector3.one;

            serializedObject.Update();

            if (!GraphicsApiGuard.IsProjectSetUp || !GraphicsApiGuard.IsEditorRunningOnDirect3D11) {
                EditorGUILayout.HelpBox(
                    GraphicsApiGuard.IsProjectSetUp
                        ? $"The Editor is running on {SystemInfo.graphicsDeviceType}. Restart it to pick up Direct3D 11, or the liquid will not simulate."
                        : "Honey Liquid only runs on Direct3D 11, which is not this project's first graphics API for Windows. The liquid will not simulate.",
                    MessageType.Error);

                if (GUILayout.Button(GraphicsApiGuard.IsProjectSetUp ? "Restart Editor" : "Switch to Direct3D 11")) {
                    GraphicsApiGuard.FixAndOfferRestart();
                    GUIUtility.ExitGUI();
                }

                GUILayout.Space(10);
            }

            if (UrpRendererSetup.IsFeatureMissing) {
                EditorGUILayout.HelpBox(
                    "A Universal Renderer used by this project has no Liquid URP Render Component, so the liquid will simulate but not be drawn.",
                    MessageType.Warning);

                if (GUILayout.Button("Add Render Feature")) {
                    UrpRendererSetup.AddFeatureToRenderers();
                }

                GUILayout.Space(10);
            }

            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(20);

            if (GUILayout.Button(EditorGUIUtility.IconContent("EditCollider"), GUILayout.MaxWidth(40),
                GUILayout.Height(30)))
            {
                editMode = editMode == EditMode.Container ? EditMode.None : EditMode.Container;
                SceneView.RepaintAll();
            }

            GUILayout.Space(10);
            EditorGUILayout.LabelField("Edit Container Area", containerText, GUILayout.MaxWidth(100),
                GUILayout.Height(30));
            GUILayout.Space(40);

            EditorGUI.BeginChangeCheck();
            HoneyLiquid.useContainerReference = GUILayout.Toggle(HoneyLiquid.useContainerReference,
                "Use Reference Mesh Renderer", GUILayout.Height(30));

            if (EditorGUI.EndChangeCheck() && HoneyLiquid.useContainerReference)
            {
                editMode = EditMode.None;

                SceneView.RepaintAll();
            }

            if (HoneyLiquid.useContainerReference)
            {
                if (HoneyLiquid.ContainerReference != null)
                {
                    HoneyLiquid.containerPos = HoneyLiquid.ContainerReference.bounds.center;
                    HoneyLiquid.containerSize = HoneyLiquid.ContainerReference.bounds.size;

                    SceneView.RepaintAll();
                }
            }

            EditorGUILayout.EndHorizontal();

            if (HoneyLiquid.useContainerReference)
            {
                EditorGUI.BeginChangeCheck();
                EditorGUILayout.PropertyField(ContainerReference);

                if (EditorGUI.EndChangeCheck())
                {
                    SceneView.RepaintAll();
                }
            }
            else
            {
                EditorGUI.BeginChangeCheck();
                HoneyLiquid.containerPos =
                    EditorGUILayout.Vector3Field(new GUIContent("Container Center"), HoneyLiquid.containerPos);
                HoneyLiquid.containerSize =
                    EditorGUILayout.Vector3Field(new GUIContent("Container Size"), HoneyLiquid.containerSize);

                if (EditorGUI.EndChangeCheck())
                {
                    SceneView.RepaintAll();
                }
            }


            GUILayout.Space(25);

            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(20);

            if (GUILayout.Button(EditorGUIUtility.IconContent("EditCollider"), GUILayout.MaxWidth(40),
                GUILayout.Height(30)))
            {
                editMode = editMode == EditMode.Emitter ? EditMode.None : EditMode.Emitter;
                SceneView.RepaintAll();
            }

            GUILayout.Space(10);
            EditorGUILayout.LabelField("Edit Emitter Area", emitterText, GUILayout.Height(30));
            EditorGUILayout.EndHorizontal();

            EditorGUI.BeginChangeCheck();
            HoneyLiquid.emitterPos =
                EditorGUILayout.Vector3Field(new GUIContent("Emitter Center"), HoneyLiquid.emitterPos);
            HoneyLiquid.emitterSize =
                EditorGUILayout.Vector3Field(new GUIContent("Emitter Size"), HoneyLiquid.emitterSize);

            //Get bounding boxes
            Vector3 containerMin = HoneyLiquid.containerPos - HoneyLiquid.containerSize * 0.5f;
            Vector3 containerMax = HoneyLiquid.containerPos + HoneyLiquid.containerSize * 0.5f;

            Vector3 emitterMin = HoneyLiquid.containerPos + HoneyLiquid.emitterPos - HoneyLiquid.emitterSize * 0.5f;
            Vector3 emitterMax = HoneyLiquid.containerPos + HoneyLiquid.emitterPos + HoneyLiquid.emitterSize * 0.5f;

            //Clamp emitter to container boundaries
            emitterMin = Vector3.Min(Vector3.Max(emitterMin, containerMin), containerMax);
            emitterMax = Vector3.Min(Vector3.Max(emitterMax, containerMin), containerMax);

            HoneyLiquid.emitterPos = (emitterMin + emitterMax) * 0.5f - HoneyLiquid.containerPos;
            HoneyLiquid.emitterSize = emitterMax - emitterMin;

            //Negative size not permitted
            HoneyLiquid.emitterSize = new Vector3(
                Math.Abs(HoneyLiquid.emitterSize.x),
                Math.Abs(HoneyLiquid.emitterSize.y),
                Math.Abs(HoneyLiquid.emitterSize.z)
            );

            EditorGUILayout.PropertyField(FluidInitialVelocity);
            EditorGUILayout.PropertyField(EmitterDensity);

            if (EditorGUI.EndChangeCheck())
            {
                SceneView.RepaintAll();
            }

            GUILayout.Space(25);

            EditorGUILayout.PropertyField(sdfColliders, true);

            // The limit belongs to the plugin, so only the shapes it evaluates itself count towards it
            if (!HoneyLiquidBridge.IsPaidVersion() && (CountNativeColliders() > MaxNativeColliders)) {
                Debug.LogWarning($"Too many Analytic SDF Colliders for Honey Liquid. It is limited to {MaxNativeColliders}, so the extra ones were removed. "
                    + "Shape SDF Colliders and Capsule Rig Colliders do not count towards the limit.");

                int kept = 0;
                HoneyLiquid.sdfColliders.RemoveAll(collider => (collider is AnalyticSDFCollider) && (++kept > MaxNativeColliders));
            }

            GUIContent btnTxt = new GUIContent("Add Collider");
            var rtBtn = GUILayoutUtility.GetRect(btnTxt, GUI.skin.button, GUILayout.MaxWidth(400));
            rtBtn.center = new Vector2(EditorGUIUtility.currentViewWidth / 2, rtBtn.center.y);

            if (EditorGUI.DropdownButton(rtBtn, btnTxt, FocusType.Keyboard))
            {
                dropdownToggle = !dropdownToggle;
            }

            if (dropdownToggle && allsdfColliders.isArray)
            {
                EditorGUI.indentLevel++;

                var empty = true;

                for (var i = 0; i < allsdfColliders.arraySize; i++)
                {
                    var serializedProperty = allsdfColliders.GetArrayElementAtIndex(i);
                    var sdfCollider = serializedProperty.objectReferenceValue as SDFCollider;

                    if (sdfCollider != null && HoneyLiquid.sdfColliders.Contains(sdfCollider))
                    {
                        continue;
                    }

                    empty = false;

                    EditorGUILayout.BeginHorizontal();

                    EditorGUI.BeginDisabledGroup(true);
                    EditorGUILayout.PropertyField(serializedProperty, true);
                    EditorGUI.EndDisabledGroup();

                    if (HoneyLiquidBridge.IsPaidVersion() || !(sdfCollider is AnalyticSDFCollider) || (CountNativeColliders() < MaxNativeColliders))
                    {
                        if (GUILayout.Button("Add", GUILayout.ExpandWidth(false)))
                        {
                            HoneyLiquid.sdfColliders.Add(sdfCollider);
                        }
                    }

                    EditorGUILayout.EndHorizontal();
                }

                if (empty)
                {

                    GUIContent labelText = new GUIContent("The list is empty.");
                    var rtLabel = GUILayoutUtility.GetRect(labelText, GUI.skin.label, GUILayout.ExpandWidth(false));
                    rtLabel.center = new Vector2(EditorGUIUtility.currentViewWidth / 2, rtLabel.center.y);

                    EditorGUI.LabelField(rtLabel, labelText);
                }

                EditorGUI.indentLevel--;
            }

            if (!HoneyLiquid.Activated)
            {
                GUILayout.Label("Use default simulation preset: ");
                EditorGUILayout.PropertyField(SimulationPreset);
                if (GUILayout.Button("Apply Simulation Preset"))
                {
                    if (HoneyLiquid.simulationPreset.IsValid())
                        PresetUtility.ApplyPresetExcludingProperties(HoneyLiquid.simulationPreset, HoneyLiquid,
                            nameof(HoneyLiquid.simulationPreset), nameof(HoneyLiquid.containerSize),
                            nameof(HoneyLiquid.containerPos), nameof(HoneyLiquid.emitterSize),
                            nameof(HoneyLiquid.emitterPos), nameof(HoneyLiquid.useContainerReference),
                            HoneyLiquid.ContainerReferenceName, nameof(HoneyLiquid.ContainerReference),
                            nameof(HoneyLiquid.fluidInitialVelocity), nameof(HoneyLiquid.sdfColliders),
                            HoneyLiquid.AllsdfCollidersName, nameof(HoneyLiquid.reflectionProbe),
                            nameof(HoneyLiquid.emitterDensity), nameof(HoneyLiquid.cellSize), nameof(HoneyLiquid.gridResolution),
                            nameof(HoneyLiquid.simTimePerSec), nameof(HoneyLiquid.RunSimulation),
                            nameof(HoneyLiquid.RunSimulation), nameof(HoneyLiquid.MaxNumParticles));
                    else Debug.LogError("Invalid Preset");
                }
            }

            GUILayout.Space(25);

            GUILayout.Label("Simulation statistics: ");
            GUILayout.Space(5);

            if (HoneyLiquid.Activated)
            {
                GUILayout.Label("Current time step: " + HoneyLiquid.timestep);
                GUILayout.Label("Internal time: " + HoneyLiquid.simulationInternalTime);
                GUILayout.Label("Simulation frame: " + HoneyLiquid.simulationInternalFrame);
                GUILayout.Label("Active particles: " + HoneyLiquid.NumParticles);
            }
            else
            {
                var emitterCells = HoneyLiquid.emitterSize / HoneyLiquid.cellSize;
                var num = (int) (HoneyLiquid.emitterDensity * HoneyLiquid.solverParameters.ParticlesPerCell * emitterCells.x *
                                 emitterCells.y * emitterCells.z);
                num = Math.Min(num, HoneyLiquid.maxParticleNumber);
                GUILayout.Label("Emitter particles: " + num);
            }

            var solverRes = Vector3Int.CeilToInt(HoneyLiquid.containerSize / HoneyLiquid.cellSize);
            GUILayout.Label("Solver grid resolution: " + solverRes);

            GUILayout.Space(25);

            EditorGUILayout.PropertyField(TimeStepMax);
            EditorGUILayout.PropertyField(SimTimePerSec);

            EditorGUILayout.PropertyField(MaxParticleNumber);
            EditorGUILayout.PropertyField(IterationsPerFrame);

            if (!HoneyLiquid.Activated) EditorGUILayout.PropertyField(GridResolution);
            HoneyLiquid.cellSize = Math.Max(HoneyLiquid.containerSize.x, Math.Max(HoneyLiquid.containerSize.y, HoneyLiquid.containerSize.z))/HoneyLiquid.gridResolution;
            EditorGUILayout.PropertyField(RunSimulation);

            EditorGUILayout.PropertyField(SolverParameters);
            EditorGUILayout.PropertyField(MaterialParameters);
            EditorGUILayout.PropertyField(reflectionProbe);

            serializedObject.ApplyModifiedProperties();
        }
    }
}