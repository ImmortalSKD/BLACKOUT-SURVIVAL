using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using Unity.Cinemachine;
using Unity.AI.Navigation;
using UnityEngine.Rendering.Universal;
using Blackout.CameraRig;
using Blackout.DayNight;
using Blackout.Player;
using Blackout.UI;
using Blackout.World;

namespace Blackout.EditorTools
{
    /// <summary>
    /// Batch-mode scene builder: creates Boot.unity (empty bootstrap scene) and
    /// Shelter.unity (first playable), wires all serialized references, bakes the
    /// NavMesh, and registers both scenes in Build Settings (Boot first).
    /// Run with: -executeMethod Blackout.EditorTools.SceneBuilder.BuildScenes
    /// Idempotent: rebuilds and re-saves both scenes on every run.
    /// </summary>
    public static class SceneBuilder
    {
        private const string BootScenePath = "Assets/_Project/Scenes/Boot.unity";
        private const string ShelterScenePath = "Assets/_Project/Scenes/Shelter.unity";
        private const string InputActionsPath = "Assets/InputSystem_Actions.inputactions";

        public static void BuildScenes()
        {
            if (Application.isPlaying)
                throw new InvalidOperationException("[SceneBuilder] Cannot build scenes while in Play mode.");

            var inputActions = AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>(InputActionsPath);
            if (inputActions == null)
                throw new InvalidOperationException(
                    $"[SceneBuilder] Input actions asset not found at '{InputActionsPath}'. Aborting — no scenes written.");

            Debug.Log($"[SceneBuilder] Input actions asset loaded: {InputActionsPath}");

            if (File.Exists(ShelterScenePath) || File.Exists(BootScenePath))
                throw new InvalidOperationException("Foundation already exists. Use DistrictBuilder.Install to update it.");
            BuildBootScene();
            BuildShelterScene(inputActions);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootScenePath, true),
                new EditorBuildSettingsScene(ShelterScenePath, true)
            };
            Debug.Log("[SceneBuilder] Build Settings scene list: [0] Boot (enabled), [1] Shelter (enabled)");
            Debug.Log("[SceneBuilder] DONE — both scenes built and saved.");
        }

        private static void BuildBootScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Boot is intentionally empty: Bootstrapper's RuntimeInitializeOnLoadMethod
            // creates GameBootstrap at play start, which additively loads Shelter.
            EditorSceneManager.MarkSceneDirty(scene);
            bool saved = EditorSceneManager.SaveScene(scene, BootScenePath);
            if (!saved)
                throw new InvalidOperationException($"[SceneBuilder] Failed to save {BootScenePath}.");
            Debug.Log($"[SceneBuilder] Saved {BootScenePath} (empty scene by design).");
        }

        private static void BuildShelterScene(UnityEngine.InputSystem.InputActionAsset inputActions)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // (1) Ground — 60x60 units, static.
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(6f, 1f, 6f);
            ground.isStatic = true;

            // (2) Player — capsule + controller + input adapter (NavMeshAgent auto-added
            //     via PlayerController's RequireComponent).
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 1.05f, 0f);
            var playerController = player.AddComponent<PlayerController>();
            var navAgent = player.GetComponent<NavMeshAgent>();
            if (navAgent == null)
                throw new InvalidOperationException("[SceneBuilder] NavMeshAgent was not auto-added to Player.");
            var inputAdapter = player.AddComponent<PlayerInputAdapter>();
            Wire(inputAdapter, "_playerController", playerController);
            Wire(inputAdapter, "_inputActions", inputActions);
            // _cameraRig wired after the rig exists (step 4); _groundLayer left at default (-1).

            // (3) Main Camera — orthographic, solid-colour clear, Cinemachine brain, URP data.
            var cameraGo = new GameObject("Main Camera", typeof(Camera), typeof(CinemachineBrain),
                typeof(UniversalAdditionalCameraData));
            cameraGo.tag = "MainCamera";
            cameraGo.transform.position = new Vector3(0f, 12f, -12f);
            var camera = cameraGo.GetComponent<Camera>();
            camera.orthographic = true;
            // Near-black clear colour to match the blackout theme (builder choice, logged).
            camera.backgroundColor = new Color(0.02f, 0.025f, 0.03f, 1f);
            camera.clearFlags = CameraClearFlags.SolidColor;

            // (4) CameraRig — CinemachineCamera (Follow left null: the rig is the single
            //     transform writer), rig script, input handler. No CinemachineFollow.
            var rigGo = new GameObject("CameraRig");
            rigGo.transform.position = new Vector3(0f, 12f, -12f);
            var cmCamera = rigGo.AddComponent<CinemachineCamera>();
            cmCamera.Follow = null;
            var rig = rigGo.AddComponent<IsometricCameraRig>();
            Wire(rig, "_followTarget", player.transform);
            var cameraInput = rigGo.AddComponent<CameraInputHandler>();
            Wire(cameraInput, "_cameraRig", rig);
            Wire(cameraInput, "_inputActions", inputActions);
            Wire(inputAdapter, "_cameraRig", rig);

            // (5) Sun — directional light driven by DayNightCycle at runtime.
            var sunGo = new GameObject("Sun", typeof(Light));
            var sunLight = sunGo.GetComponent<Light>();
            sunLight.type = LightType.Directional;
            sunLight.intensity = 1.0f;
            sunLight.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var dayNight = sunGo.AddComponent<DayNightCycle>();
            Wire(dayNight, "_sunLight", sunLight);

            // (6) Scavenge nodes — cylinders with colliders; _nodeId left unset so the
            //     static-counter fallback assigns unique ids at play start.
            CreateScavengeNode(scene, "ScavengeNode_A", new Vector3(8f, 0.5f, 8f));
            CreateScavengeNode(scene, "ScavengeNode_B", new Vector3(-10f, 0.5f, 5f));
            CreateScavengeNode(scene, "ScavengeNode_C", new Vector3(5f, 0.5f, -12f));

            // (7) HUD — screen-space overlay canvas + scaler; presenter's TMP/Image fields
            //     are intentionally left unassigned (all null-guarded).
            var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            var hudRoot = new GameObject("HudRoot", typeof(RectTransform));
            hudRoot.transform.SetParent(canvasGo.transform, false);
            var hud = canvasGo.AddComponent<HudPresenter>();
            // HudPresenter now creates its controls in the active safe frame.

            // (8) NavMesh — surface on Ground, baked after all geometry exists.
            var surface = ground.AddComponent<NavMeshSurface>();
            surface.BuildNavMesh();
            if (surface.navMeshData == null)
                throw new InvalidOperationException("[SceneBuilder] NavMesh bake produced no data.");
            // Persist the bake as an asset — BuildNavMesh keeps data in memory only, and a
            // scene-save would otherwise serialize the reference as null. Mirrors the editor
            // bake flow (NavMeshAssetManager.CreateNavMeshAsset) and its path convention.
            string navMeshDir = "Assets/_Project/Scenes/Shelter";
            Directory.CreateDirectory(Application.dataPath + "/_Project/Scenes/Shelter");
            string navMeshAssetPath = navMeshDir + "/NavMesh-Ground.asset";
            AssetDatabase.CreateAsset(surface.navMeshData, navMeshAssetPath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[SceneBuilder] NavMesh baked and saved: {navMeshAssetPath}");

            EditorSceneManager.MarkSceneDirty(scene);
            bool saved = EditorSceneManager.SaveScene(scene, ShelterScenePath);
            if (!saved)
                throw new InvalidOperationException($"[SceneBuilder] Failed to save {ShelterScenePath}.");

            LogSceneSummary(scene);
            Debug.Log($"[SceneBuilder] Saved {ShelterScenePath} ({scene.rootCount} root objects).");
        }

        private static void CreateScavengeNode(UnityEngine.SceneManagement.Scene scene, string name, Vector3 position)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.position = position;
            go.AddComponent<ScavengeNode>();
        }

        private static void Wire(UnityEngine.Object target, string fieldName, UnityEngine.Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(fieldName);
            if (prop == null)
                throw new InvalidOperationException(
                    $"[SceneBuilder] {target.GetType().Name} has no serialized field '{fieldName}'.");
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void LogSceneSummary(UnityEngine.SceneManagement.Scene scene)
        {
            foreach (var go in scene.GetRootGameObjects())
            {
                var components = go.GetComponents<Component>();
                var sb = new StringBuilder();
                for (int i = 0; i < components.Length; i++)
                {
                    if (i > 0) sb.Append(", ");
                    sb.Append(components[i] == null ? "<missing>" : components[i].GetType().Name);
                }
                Debug.Log($"[SceneBuilder]   - {go.name} [{sb}] children={go.transform.childCount}");
            }
        }
    }
}
