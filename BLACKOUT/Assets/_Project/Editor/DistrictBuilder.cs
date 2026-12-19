using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using Blackout.World;
using Blackout.UI;
using Blackout.Core;
using Blackout.Inventory;
using Blackout.Audio;
using Blackout.CameraRig;
using static Blackout.EditorTools.WardArt;
using Object = UnityEngine.Object;

namespace Blackout.EditorTools
{
    public static class DistrictBuilder
    {
        private const string Root = "Assets/_Project/";
        private const string Menu = Root+"Scenes/MainMenu.unity", Play = Root+"Scenes/Shelter.unity";
        private static T Asset<T>(string name) where T : ScriptableObject
        {
            string path = Root+"Data/"+name+".asset";
            var old = AssetDatabase.LoadAssetAtPath<T>(path);
            if (old) return old;
            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset,path);
            return asset;
        }
        private static SurvivalTuning Content()
        {
            if (!AssetDatabase.IsValidFolder(Root+"Data/Resources")) AssetDatabase.CreateFolder("Assets/_Project/Data","Resources");
            var tuning = Asset<SurvivalTuning>("Resources/District");
            var ids = new[]{"Fuel","Metal","Food","Medicine","Electronics","Water","Ammo"};
            tuning.items = new ItemDefinition[7];
            for (int i=0;i<7;i++)
            {
                var item = Asset<ItemDefinition>("Items/"+ids[i]);
                var so = new SerializedObject(item);
                so.FindProperty("_id").stringValue = ids[i];
                so.FindProperty("_displayName").stringValue = ids[i];
                so.FindProperty("_maxStack").intValue = 6;
                so.FindProperty("_category").intValue = i==2 || i==5 ? 1 : i==3 ? 2 : 0;
                so.ApplyModifiedPropertiesWithoutUndo();
                tuning.items[i]=item;
            }
            EditorUtility.SetDirty(tuning);
            return tuning;
        }
        private static void Sites(SurvivalTuning tuning,WardArt art)
        {
            string[] names={"DEPOT","MARKET","YARD","CLINIC","RELAY 09","HOME"};
            var pos=new[]{new Vector3(7,.5f,1),new Vector3(-8,.5f,5),new Vector3(5,.5f,-8),
                new Vector3(-1,.5f,12),new Vector3(13,.5f,-3),new Vector3(-1.6f,.5f,-3.4f)};
            int[][] drops={new[]{1,4,0},new[]{2,5,1},new[]{0,1,4},new[]{3,5,6},new[]{4,6,1}};
            for(int i=0;i<6;i++)
            {
                var go = i<3 ? GameObject.Find("ScavengeNode_"+(char)('A'+i)) : new GameObject(names[i]);
                var site = go.GetComponent<ScavengeNode>();
                if (!site) site=go.AddComponent<ScavengeNode>();
                site.title=names[i];
                site.site=i==5 ? -1 : i;
                go.transform.position=pos[i];
                if (go.TryGetComponent<MeshRenderer>(out var renderer)) renderer.enabled=false;
                var col=go.GetComponent<Collider>();
                if (!col) col=go.AddComponent<BoxCollider>();
                col.isTrigger=true;
                var t=go.transform;
                art.Piece(t,"394548",0,.05f,0,1.25f,.88f,.95f);
                art.Piece(t,i==5?"72A598":"E48C33",0,.53f,0,1.3f,.14f,1);
                for(int j=-1;j<=1;j+=2) art.Piece(t,"15232D",j*.42f,.12f,0,.08f,1,1.05f);
                art.Piece(t,i==5?"+88FFCF":"+FFB35B",0,.1f,-.5f,.39f,.15f,.05f);
                if (site.Home) continue;
                var table=Asset<LootTable>("Economy/Cache"+i);
                table.seed=4900+i;
                table.entries=new LootTable.LootEntry[3];
                for (int j=0;j<3;j++)
                    table.entries[j]=new LootTable.LootEntry {item=tuning.items[drops[i][j]],chance=j==2?80:100,
                        min=j==0?4:2,max=j==0?6:3};
                EditorUtility.SetDirty(table);
                site.table=table;
            }
        }

        public static void Install()
        {
            var scene=EditorSceneManager.OpenScene(Play,OpenSceneMode.Single);
            if (GameObject.Find("Player").GetComponent<DistrictView>() || File.Exists(Menu))
                throw new InvalidOperationException("Already installed. Edit the authored district directly.");
            var tuning=Content();
            var art=new WardArt();
            var block=art.BuildBlock();
            PrefabUtility.InstantiatePrefab(block);
            Sites(tuning,art);
            var cam=Camera.main;
            cam.gameObject.AddComponent<AudioListener>();
            cam.gameObject.AddComponent<CitySound>();
            var rig=Object.FindAnyObjectByType<IsometricCameraRig>();
            var props=new SerializedObject(rig);
            props.FindProperty("_isometricRotation").vector3Value=new Vector3(38,45,0);
            props.FindProperty("_orthographicSize").floatValue=12;
            props.ApplyModifiedPropertiesWithoutUndo();
            var hero=GameObject.Find("Player");
            hero.GetComponent<MeshRenderer>().enabled=false;
            hero.GetComponent<Collider>().enabled=false;
            var view=hero.AddComponent<DistrictView>();
            Dress(art,view);
            Equip(art,view);
            foreach(var root in scene.GetRootGameObjects())
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(root)>0) throw new Exception("Missing script on "+root.name);
            if (!EditorSceneManager.SaveScene(scene)) throw new Exception("Cannot save shelter");
            var menu=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            PrefabUtility.InstantiatePrefab(block);
            var lens=new GameObject("Skyline",typeof(Camera),typeof(AudioListener),typeof(CitySound)).GetComponent<Camera>();
            lens.tag="MainCamera";
            lens.fieldOfView=47;
            lens.transform.position=new Vector3(-14,6.2f,-16);
            lens.transform.LookAt(new Vector3(4,8,18));
            lens.clearFlags=CameraClearFlags.SolidColor;
            lens.backgroundColor=new Color(.175f,.25f,.32f);
            var ambient=Group("Last light").gameObject.AddComponent<Light>();
            ambient.transform.rotation=Quaternion.Euler(24,-15,0);
            ambient.color=new Color(.42f,.53f,.68f);
            ambient.intensity=.53f;
            ambient.type=LightType.Directional;
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.19f,.26f,.34f);
            RenderSettings.fog=true;
            RenderSettings.fogColor=lens.backgroundColor;
            RenderSettings.fogMode=FogMode.ExponentialSquared;
            RenderSettings.fogDensity=.014f;
            var chimney=Group("Burning transformer");
            chimney.position=new Vector3(1,1,6);
            var fire=LightAt(chimney,0,1,0,13,13);
            chimney.gameObject.AddComponent<Embers>().flame=fire;
            for(int j=0;j<8;j++) art.Piece(chimney,j%2==0?"+FF5629":"+FFB35B",j*.18f,.3f,0,.17f,.75f+j%3*.36f,.31f);
            var ui=new GameObject("Title",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(MainMenu));
            ui.GetComponent<MainMenu>().skyline=lens.transform;
            if (!EditorSceneManager.SaveScene(menu,Menu)) throw new Exception("Cannot save title");
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Root+"Scenes/Boot.unity",true),
                new EditorBuildSettingsScene(Menu,true),new EditorBuildSettingsScene(Play,true)};
            PlayerSettings.companyName="ImmortalSKD";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"com.immortalskd.blackout");
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"com.immortalskd.blackout");
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
            PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth=1280;
            PlayerSettings.defaultScreenHeight=720;
            AssetDatabase.SaveAssets();
            Debug.Log("ASTRA district installed.");
        }

        private static Light LightAt(Transform parent,float x,float y,float z,float intensity,float range)
        {
            var t=Group("Practical",parent);
            t.localPosition=new Vector3(x,y,z);
            var light=t.gameObject.AddComponent<Light>();
            light.type=LightType.Point;
            light.color=new Color(1,.53f,.21f);
            light.range=range;
            light.intensity=intensity;
            return light;
        }
        private static void Dress(WardArt a,DistrictView view)
        {
            var t=view.transform;
            a.Piece(t,"E46B2B",0,.15f,0,.58f,.73f,.36f);
            a.Piece(t,"26343B",0,.13f,-.25f,.52f,.59f,.22f);
            a.Piece(t,"D7B190",0,.7f,0,.39f,.4f,.36f);
            a.Piece(t,"282626",0,.86f,-.03f,.43f,.22f,.39f);
            a.Piece(t,"E48C33",0,.52f,0,.51f,.13f,.44f);
            for (int i=-1;i<=1;i+=2)
            {
                a.Piece(t,"914C39",i*.36f,.14f,0,.16f,.62f,.26f);
                var leg=Group("Stride",t);
                leg.localPosition=new Vector3(i*.155f,-.2f,0);
                a.Piece(leg,"26343B",0,-.34f,0,.25f,.68f,.27f);
                a.Piece(leg,"15232D",0,-.7f,.05f,.26f,.17f,.45f);
                if (i<0) view.left=leg; else view.right=leg;
            }
            view.torch=LightAt(t,0,1,1,4,5);
            view.torch.color=new Color(.84f,.92f,1);
            view.resident=Group("Ivo");
            view.resident.position=new Vector3(-4,0,-5);
            a.Piece(view.resident,"26343B",0,.48f,0,.51f,.85f,.33f);
            a.Piece(view.resident,"72A598",0,1.18f,0,.65f,.71f,.4f);
            a.Piece(view.resident,"D7B190",0,1.7f,0,.41f,.39f,.42f);
        }

        private static void Equip(WardArt a,DistrictView v)
        {
            v.buildings=new GameObject[7];
            for(int i=0;i<7;i++) v.buildings[i]=Group(((Blackout.Shelter.Room)(1<<i)).ToString()).gameObject;
            var bed=v.buildings[0].transform;
            a.Piece(bed,"72A598",-7.9f,.98f,-2.6f,1.17f,.24f,2.1f);
            a.Piece(bed,"D8D5C7",-7.9f,1.14f,-1.94f,1,.24f,.55f);
            var engine=v.buildings[1].transform;
            a.Piece(engine,"E48C33",-7.9f,1,-5.86f,1.45f,1.2f,1.4f);
            a.Piece(engine,"26343B",-7.9f,1,-6.56f,1,1,.1f);
            v.rotor=Group("Fan",engine);
            v.rotor.position=new Vector3(-7.9f,1,-6.7f);
            a.Piece(v.rotor,"A99E89",0,0,0,.92f,.15f,.12f);
            var radio=v.buildings[2].transform;
            a.Piece(radio,"26343B",-3.4f,2.95f,-1.45f,.16f,5.9f,.14f);
            for(int j=0;j<4;j++) a.Piece(radio,"777971",-3.4f,4.3f+j*.38f,-1.45f,2-j*.4f,.1f,.09f);
            a.Piece(v.buildings[3].transform,"67513D",-4.55f,1,-2.28f,2,.9f,1.2f);
            a.Piece(v.buildings[4].transform,"D8D5C7",-5.65f,.94f,-5.94f,1.35f,.92f,1.5f);
            a.Piece(v.buildings[4].transform,"A22F27",-5.65f,1.42f,-5.94f,1,.04f,.28f);
            a.Piece(v.buildings[4].transform,"A22F27",-5.65f,1.42f,-5.94f,.28f,.04f,1);
            for(int j=0;j<10;j++) a.Piece(v.buildings[5].transform,"67513D",-9,.93f,-1.5f-j*.56f,.29f,1.69f,.51f);
            a.Piece(v.buildings[6].transform,"526341",-3.88f,1.4f,-5.2f,.84f,2.1f,2.8f);
            v.lightsOn=Group("Floodlights").gameObject;
            v.motorOn=Group("Running").gameObject;
            v.radioOn=Group("Broadcast").gameObject;
            a.Piece(v.motorOn.transform,"+88FFCF",-7.9f,1.62f,-5.86f,.66f,.1f,.22f);
            a.Piece(v.radioOn.transform,"+FF5629",-3.4f,5.96f,-1.45f,.33f,.33f,.33f);
            a.Piece(v.lightsOn.transform,"+FFB35B",-5.92f,1.62f,-1.43f,2.37f,1.18f,.1f);
            LightAt(v.lightsOn.transform,-6,3,-4,12,9);
            for(int j=-1;j<=1;j++)
            {
                a.Piece(v.lightsOn.transform,"+FFB35B",1.9f,5.32f,j*8,.81f,.21f,.38f);
                LightAt(v.lightsOn.transform,1.9f,4,j*8,13,10);
            }
        }
    }
}
