using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Blackout.World;
using Blackout.UI;
using Blackout.Player;
using Blackout.Resources;
using Blackout.Shelter;
using Blackout.Power;
using Object = UnityEngine.Object;

namespace Blackout.Tests
{
    public sealed class WardJourney
    {
        private static IEnumerator WaitFor(string scene)
        {
            for(int frame=0;frame<600 && SceneManager.GetActiveScene().name!=scene;frame++) yield return null;
            Assert.AreEqual(scene,SceneManager.GetActiveScene().name);
            for(int frame=0;frame<12;frame++) yield return null;
        }
        private static void Capture(string name)
        {
#if UNITY_EDITOR
            if (SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null || !Application.isBatchMode) return;
            var cam=Camera.main;
            var hud=Object.FindAnyObjectByType<Canvas>();
            var buffer=RenderTexture.GetTemporary(1280,720,24);
            var old=RenderTexture.active;
            cam.targetTexture=buffer;
            hud.renderMode=RenderMode.ScreenSpaceCamera;
            hud.worldCamera=cam;
            hud.planeDistance=1;
            Canvas.ForceUpdateCanvases();
            cam.Render();
            RenderTexture.active=buffer;
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,1280,720),0,0);
            image.Apply();
            Directory.CreateDirectory("Builds/Checks");
            File.WriteAllBytes("Builds/Checks/"+name+".png",image.EncodeToPNG());
            Object.Destroy(image);
            hud.renderMode=RenderMode.ScreenSpaceOverlay;
            cam.targetTexture=null;
            RenderTexture.active=old;
            RenderTexture.ReleaseTemporary(buffer);
#endif
        }
        private static void Click(string name)
        {
            var button = GameObject.Find(name)?.GetComponent<Button>();
            Assert.IsNotNull(button,name);
            Assert.IsTrue(button.interactable,name);
            ExecuteEvents.Execute(button.gameObject,new PointerEventData(EventSystem.current),ExecuteEvents.pointerClickHandler);
        }
        [UnityTest]
        public IEnumerator BootToPowerAndResume()
        {
            // Only the isolated editor batch profile is reset. Interactive tests
            // must leave an author's own local profile untouched.
            if (Application.isBatchMode && Application.isEditor)
            {
                PlayerPrefs.DeleteKey(OpeningSettings.SeenKey);
                OpeningSettings.Captions = 1;
                OpeningSettings.Volume = 100;
                yield return SceneManager.LoadSceneAsync("Boot");
                yield return null;
                Assert.IsTrue(PlayerPrefs.HasKey(OpeningSettings.SeenKey));
                Assert.IsNotNull(Object.FindAnyObjectByType<Opening>());
                Click("SKIP");
                yield return WaitFor("MainMenu");
                Assert.IsFalse(GameObject.Find("CONTINUE").GetComponent<Button>().interactable);
                yield return SceneManager.LoadSceneAsync("Boot");
                yield return WaitFor("MainMenu");
                Assert.IsNull(Object.FindAnyObjectByType<Opening>());
                Click("REPLAY INTRO");
                yield return WaitFor("Boot");
                var opening = Object.FindAnyObjectByType<Opening>();
                Assert.IsNotNull(opening);
                double deadline = Time.realtimeSinceStartupAsDouble + 24;
                while (opening.Elapsed < 2 && Time.realtimeSinceStartupAsDouble < deadline) yield return null;
                Assert.IsTrue(opening.Playing);
                if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                    Assert.IsTrue(opening.HasPicture,"Decoder did not produce a frame");
                Assert.IsTrue(System.Array.Exists(Object.FindObjectsByType<Text>(),x=>x.text=="YEAR 2049"));
                Capture("City2049");
                Click("OPTIONS");
                double at = opening.Elapsed;
                Click("SUBTITLES    ON");
                Click("−");
                yield return null;
                Assert.AreEqual(2,OpeningSettings.Captions);
                Assert.AreEqual(90,OpeningSettings.Volume);
                Assert.AreEqual(at,opening.Elapsed,.01);
                Click("RESUME");
                deadline = Time.realtimeSinceStartupAsDouble + 195;
                bool full = System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-fullPrologue") >= 0;
                if (!full) Click("SKIP");
                bool logo = false;
                while (opening && Time.realtimeSinceStartupAsDouble < deadline)
                {
                    if (!logo && opening.Elapsed > 162)
                    {
                        Capture("PrologueLogo");
                        logo = true;
                    }
                    yield return null;
                }
                if (full) Assert.IsTrue(logo);
                Assert.IsFalse(opening);
                OpeningSettings.Captions = 1;
                OpeningSettings.Volume = 100;
            }
            else
            {
                yield return SceneManager.LoadSceneAsync("Boot");
                yield return null;
                if (Object.FindAnyObjectByType<Opening>()) Click("SKIP");
            }
            yield return WaitFor("MainMenu");
            Assert.AreEqual(1,Object.FindObjectsByType<GameBootstrap>().Length);
            var app=Object.FindAnyObjectByType<GameBootstrap>();
            Assert.IsNotNull(Object.FindAnyObjectByType<MainMenu>());
            Capture("Title");
            if (Application.isBatchMode && Application.isEditor) Click("NEW GAME");
            else app.Begin(null);
            yield return WaitFor("Shelter");
            var hud=Object.FindAnyObjectByType<HudPresenter>();
            var sites=Object.FindObjectsByType<ScavengeNode>();
            var player=Object.FindAnyObjectByType<PlayerController>();
            Assert.AreEqual(6,sites.Length);
            var run=app.Run;
            var projected=Camera.main.WorldToViewportPoint(player.transform.position);
            Assert.Greater(projected.z,1);
            Assert.AreEqual(.5f,projected.x,.06f);
            Assert.AreEqual(.5f,projected.y,.06f);
            Capture("District");
            Time.timeScale=4;
            foreach(int index in new[]{0,0,2,-1})
            {
                var site=System.Array.Find(sites,s=>s.site==index);
                int before=site.Remaining;
                if (index==0 && before==2)
                {
                    Click("ROUTES");
                    yield return null;
                    Capture("Routes");
                    Click("DEPOT   2");
                }
                else hud.Visit(site);
                float until = Time.time + 14;
                while (Time.time < until && (site.Home ? run.Pack.UsedSlots>0 : before==site.Remaining)) yield return null;
                if (site.Home) Assert.AreEqual(0,run.Pack.UsedSlots,"Home delivery");
                else Assert.Less(site.Remaining,before,"Route to "+site.title+" at "+player.transform.position);
            }
            Time.timeScale=1;
            Click("SHELTER");
            yield return null;
            Click("VIEW BUNKER");
            yield return null;
            Assert.IsNotNull(Object.FindAnyObjectByType<BunkerView>());
            Capture("Bunker");
            Click("WORKBENCH");
            yield return null;
            Capture("Bench");
            Click("BEDS");
            yield return null;
            Capture("Beds");
            Click("UPGRADES");
            yield return null;
            Click("REST UNTIL DAWN");
            Assert.AreEqual(1,run.State.day);
            Click("SHELTER");
            yield return null;
            Click("Bunks     3 M   0 E");
            yield return null;
            Click("Generator     4 M   2 E");
            yield return null;
            Click("CLOSE");
            run.Advance(350);
            Click("POWER");
            yield return null;
            Click("START GENERATOR");
            yield return null;
            Capture("Board");
            Click("CLOSE");
            Assert.True(run.Grid.Lit(Circuit.Lights));
            yield return null;
            yield return null;
            Assert.True(player.GetComponent<DistrictView>().lightsOn.activeInHierarchy);
            Capture("Power");
            Click("SHELTER");
            Click("VIEW BUNKER");
            yield return null;
            Capture("BunkerLive");
            Click("CLOSE");
            yield return null;
            int fuel=run.Stock.GetAmount(ResourceType.Fuel);
            app.Menu();
            yield return WaitFor("MainMenu");
            Assert.IsNotNull(app.Saves.Load());
            if (Application.isBatchMode && Application.isEditor)
            {
                PlayerPrefs.DeleteKey(OpeningSettings.SeenKey);
                yield return SceneManager.LoadSceneAsync("Boot");
                yield return WaitFor("MainMenu");
                Assert.IsNull(Object.FindAnyObjectByType<Opening>());
            }
            Click("CONTINUE");
            yield return WaitFor("Shelter");
            Assert.AreEqual(fuel,app.Run.Stock.GetAmount(ResourceType.Fuel));
            Assert.AreEqual(1,app.Run.State.day);
            Assert.True(app.Run.State.Has(Room.Generator));
            Assert.AreEqual(1,Object.FindObjectsByType<GameBootstrap>().Length);
            run=app.Run;
            hud=Object.FindAnyObjectByType<HudPresenter>();
            sites=Object.FindObjectsByType<ScavengeNode>();
            Time.timeScale=3;
            yield return Travel(hud,sites,0,run);
            Assert.AreEqual(1,run.State.crew);
            yield return Travel(hud,sites,-1,run);
            Click("SHELTER");
            yield return null;
            Click("Radio     2 M   2 E");
            yield return null;
            Click("CLOSE");
            run.Advance(26);
            Assert.True(run.Grid.Lit(Circuit.Radio));
            Click("LOG");
            yield return null;
            Click("SEND 2 FUEL");
            yield return null;
            Click("CLOSE");
            Assert.AreEqual(2,run.State.crew);
            yield return Travel(hud,sites,4,run);
            Time.timeScale=1;
            Assert.AreEqual(6,run.State.chapter);
            Click("LOG");
            yield return null;
            Click("BROADCAST THE CODE");
            yield return null;
            Assert.AreEqual(7,run.State.chapter);
            Assert.AreEqual(1,run.State.ending);
            Capture("Outcome");
            Assert.True(app.Save());
            Assert.AreEqual(7,app.Saves.Load().chapter);
            Click("CLOSE");
            Click("ROUTES");
            Click("INDUSTRIAL ZONE    /    1 HOUR");
            yield return WaitFor("Industrial");
            Assert.IsTrue(app.Run.State.industrial);
            hud = Object.FindAnyObjectByType<HudPresenter>();
            sites = Object.FindObjectsByType<ScavengeNode>();
            Assert.AreEqual(6,sites.Length);
            Capture("Canal");
            Assert.IsFalse(Pumpworks.Visit(run,2));
            Time.timeScale=4;
            for(int i=0;i<4;i++) yield return Travel(hud,sites,i,run);
            Assert.IsTrue(Pumpworks.Pumping(run.State));
            Assert.IsTrue(app.Save());
            Assert.AreEqual(15,app.Saves.Load().works);
            Capture("Pumping");
            yield return Travel(hud,sites,4,run);
            Assert.AreEqual(31,run.State.works);
            app.Menu();
            yield return WaitFor("MainMenu");
            Click("CONTINUE");
            yield return WaitFor("Industrial");
            Assert.AreEqual(31,app.Run.State.works);
            Assert.IsTrue(Object.FindAnyObjectByType<DistrictView>().supply.activeInHierarchy);
            Click("ROUTES");
            Click("RELAY WARD    /    1 HOUR");
            yield return WaitFor("Shelter");
            Assert.IsFalse(app.Run.State.industrial);
            Assert.IsTrue(Pumpworks.Pumping(app.Run.State));
        }

        private static IEnumerator Travel(HudPresenter hud,ScavengeNode[] sites,int index,Session run)
        {
            var site=System.Array.Find(sites,s=>s.site==index);
            int before=site.Remaining;
            hud.Visit(site);
            float until=Time.time+15;
            while (Time.time<until && (site.Home ? run.Pack.UsedSlots>0 : before==site.Remaining)) yield return null;
            if (site.Home) Assert.AreEqual(0,run.Pack.UsedSlots,"Return to home");
            else Assert.Less(site.Remaining,before,"Visit "+site.title);
        }
        [TearDown] public void RestoreTime() => Time.timeScale=1;
    }
}
