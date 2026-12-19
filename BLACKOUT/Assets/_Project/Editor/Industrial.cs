using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
using Blackout.World;
using static Blackout.EditorTools.WardArt;

namespace Blackout.EditorTools
{
    public static class Industrial
    {
        public static void Install()
        {
            const string scenes = "Assets/_Project/Scenes/";
            const string path = scenes+"Industrial.unity";
            if (System.IO.File.Exists(path)) throw new System.InvalidOperationException("Industrial already installed");
            var scene = EditorSceneManager.OpenScene(scenes+"Shelter.unity",OpenSceneMode.Single);
            // Work on a copy only. Keep camera, character, UI and the common flat navigation surface.
            if (!EditorSceneManager.SaveScene(scene,path)) throw new System.Exception("Cannot create scene");
            var original = scene.GetRootGameObjects().Single(x=>x.name == "RelayWard");
            Object.DestroyImmediate(original);
            var a = new WardArt();
            a.BuildWorks();
            var view = Object.FindAnyObjectByType<DistrictView>();
            var active = Group("Canal line");
            var water = Group("Water supply");
            view.canal = active.gameObject;
            view.supply = water.gameObject;
            foreach (int x in new[]{-12,0,12})
            {
                a.Piece(active,"+88FFCF",x,4.75f,5.62f,2.4f,.26f,.35f);
                var lamp = Group("Maintenance light",active);
                lamp.localPosition = new Vector3(x,4,4.8f);
                var light = lamp.gameObject.AddComponent<Light>();
                light.color = new Color(.41f,.92f,.86f);
                light.intensity = 14;
                light.range = 10;
            }
            for(int i=0;i<9;i++) a.Piece(water,"+88FFCF",10,.48f,-6+i*.84f,.28f,.21f,.46f);
            string[] names = {"FOUNDRY SIX","INTAKE","TURBINE","WATER TOWER","LOCKER","FERRY"};
            var pts = new[]{new Vector2(-10,3),new Vector2(-6,-10),new Vector2(0,7),
                new Vector2(10,-5),new Vector2(8,10),new Vector2(0,-3)};
            foreach (var node in Object.FindObjectsByType<ScavengeNode>())
            {
                int index = node.Home ? 5 : node.site;
                node.title = names[index];
                node.gameObject.name = node.title;
                node.transform.position = new Vector3(pts[index].x,.5f,pts[index].y);
                node.table = null;
            }
            if (!EditorSceneManager.SaveScene(scene)) throw new System.Exception("Cannot save works");
            EditorBuildSettings.scenes = EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(path,true)).ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("ASTRA built Industrial Zone.");
        }
    }
}
