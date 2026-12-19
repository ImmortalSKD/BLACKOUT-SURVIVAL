using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Blackout.EditorTools
{
    /// <summary>
    /// One-off editor script to create custom URP materials and assign them in Shelter scene.
    /// Run with: -executeMethod Blackout.EditorTools.CreateMaterialsAndAssign.Run
    /// </summary>
    public static class CreateMaterialsAndAssign
    {
        private const string MaterialsDir = "Assets/_Project/Data/Art/Materials";
        private const string ShelterScenePath = "Assets/_Project/Scenes/Shelter.unity";

        [MenuItem("Tools/Blackout/Create Materials & Assign")]
        public static void Run()
        {
            if (Application.isPlaying)
                throw new System.InvalidOperationException("Cannot run while in Play mode.");

            // Ensure directory exists
            if (!AssetDatabase.IsValidFolder(MaterialsDir))
            {
                string parent = "Assets/_Project/Data/Art";
                string newFolder = "Materials";
                AssetDatabase.CreateFolder(parent, newFolder);
                AssetDatabase.SaveAssets();
            }

            // 1. Create materials
            var groundMat = CreateMaterial("Ground", new Color(0.051f, 0.059f, 0.071f), 0.05f, 0f);   // #0D0F12
            var playerMat = CreateMaterial("Player", new Color(0.165f, 0.498f, 0.165f), 0.3f, 0f);     // #2A7F2A
            var scavengeMat = CreateMaterial("ScavengeNode", new Color(0.545f, 0.420f, 0.165f), 0.5f, 0.2f); // #8B6B2A

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // 2. Assign in Shelter scene
            var scene = EditorSceneManager.OpenScene(ShelterScenePath, OpenSceneMode.Single);
            AssignMaterialsInScene(scene, groundMat, playerMat, scavengeMat);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            Debug.Log("[CreateMaterialsAndAssign] Done — materials created and assigned.");
        }

        private static Material CreateMaterial(string name, Color baseColor, float smoothness, float metallic)
        {
            string path = $"{MaterialsDir}/{name}.mat";

            // Check if already exists
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                Debug.Log($"[CreateMaterialsAndAssign] {name}.mat already exists, updating properties.");
                UpdateMaterial(existing, baseColor, smoothness, metallic);
                return existing;
            }

            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if (mat.shader == null)
                throw new System.InvalidOperationException("URP Lit shader not found. Is URP installed?");

            mat.name = name;
            UpdateMaterial(mat, baseColor, smoothness, metallic);

            AssetDatabase.CreateAsset(mat, path);
            Debug.Log($"[CreateMaterialsAndAssign] Created {path}");
            return mat;
        }

        private static void UpdateMaterial(Material mat, Color baseColor, float smoothness, float metallic)
        {
            mat.shader = Shader.Find("Universal Render Pipeline/Lit");
            mat.color = baseColor;
            EditorUtility.SetDirty(mat);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            mat.renderQueue = 2000; // Opaque
        }

        private static void AssignMaterialsInScene(
            UnityEngine.SceneManagement.Scene scene,
            Material groundMat,
            Material playerMat,
            Material scavengeMat)
        {
            foreach (var go in scene.GetRootGameObjects())
            {
                var renderer = go.GetComponent<MeshRenderer>();
                if (renderer == null) continue;

                Material targetMat = null;
                switch (go.name)
                {
                    case "Ground":
                        targetMat = groundMat;
                        break;
                    case "Player":
                        targetMat = playerMat;
                        break;
                    case "ScavengeNode_A":
                    case "ScavengeNode_B":
                    case "ScavengeNode_C":
                        targetMat = scavengeMat;
                        break;
                }

                if (targetMat != null)
                {
                    var so = new SerializedObject(renderer);
                    var matsProp = so.FindProperty("m_Materials");
                    if (matsProp != null && matsProp.arraySize > 0)
                    {
                        matsProp.GetArrayElementAtIndex(0).objectReferenceValue = targetMat;
                        so.ApplyModifiedPropertiesWithoutUndo();
                        Debug.Log($"[CreateMaterialsAndAssign] Assigned {targetMat.name} to {go.name}");
                    }
                }
            }
        }
    }
}
