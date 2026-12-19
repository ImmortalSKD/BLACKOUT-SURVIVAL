using UnityEngine;
using Blackout.World;
using Blackout.Core;
using Blackout.SaveLoad;
using UnityEngine.UI;

namespace Blackout.UI
{
    public sealed class MainMenu : FieldUI
    {
        public Transform skyline;
        private GameBootstrap app;
        private SavePayload current;
        private Text status;
        private Vector3 origin;
        private Texture2D gradient;
        private void OnDestroy() { if (gradient) Destroy(gradient); }

        private void Start()
        {
            origin = skyline.position;
            app = ServiceLocator.Instance.Resolve<GameBootstrap>();
            current = app.Saves.Load();
            var shade = Rect(root,"Shadow",-750,-610,1610,1940).gameObject.AddComponent<RawImage>();
            var ramp = new Texture2D(128,1,TextureFormat.RGBA32,false);
            ramp.wrapMode = TextureWrapMode.Clamp;
            for (int i = 0; i < 128; i++) ramp.SetPixel(i,0,new Color(.012f,.031f,.045f,
                Mathf.SmoothStep(.94f,0,Mathf.InverseLerp(52,126,i))));
            ramp.Apply();
            shade.texture = ramp;
            shade.raycastTarget = false;
            gradient = ramp;
            Box(root,76,80,45,5,Gold);
            Label(root,"S U R V I V A L    /    S T R A T E G Y",136,68,440,28,16,Gold,true);
            Label(root,"BLACKOUT",69,95,710,126,110,null,true);
            Label(root,"WHEN THE LIGHTS GO OUT, HUMANITY FIGHTS TO SURVIVE.",78,216,660,32,17,Soft,true);
            int y = 296;
            Key(root,current == null ? "NEW GAME" : "CONTINUE",78,y,300,58,()=>app.Begin(current),true,21);
            y+=66;
            if (current != null) Key(root,"NEW GAME",78,y,300,54,Confirm);
            else Key(root,"CONTINUE",78,y,300,54,()=>{}).interactable = false;
            y+=62;
            Key(root,"LOAD GAME",78,y,300,54,Slots);
            Key(root,"SETTINGS",78,y+62,146,54,Settings);
            Key(root,"CREDITS",232,y+62,146,54,Credits);
            Key(root,"REPLAY INTRO",78,y+124,194,50,app.ReplayOpening);
            Key(root,"EXIT",280,y+124,98,50,Exit);
            status = Label(root,current == null ? app.Saves.Status : $"DAY {current.day+1:00}    /    {(current.industrial ? "CANAL WORKS" : "RELAY WARD")}    /    2051",
                79,632,575,39,17,Soft,true);
            Label(root,"09     /     SOUTH TRANSIT AUTHORITY",842,640,365,32,15,Gold,true,TextAnchor.MiddleRight);
        }
        private void Update()
        {
            skyline.position = origin + new Vector3(Mathf.Sin(Time.time*.11f)*1.8f,0,0);
        }
        private void Slots()
        {
            Sheet("FIELD RECORDS",Close);
            var backup = app.Saves.Load(true);
            Slot(current,100,"LATEST");
            Slot(backup,205,"BACKUP");
            Label(modal,"The previous valid record is kept when the next save is written.",32,345,770,60,20,Soft);
        }
        private void Slot(SavePayload data,int y,string title)
        {
            if (data == null) Label(modal,title+"     /     No valid record",32,y,700,70,22,Soft);
            else Key(modal,$"{title}      /      DAY {data.day+1:00}     {Mathf.FloorToInt(data.time*24):00}:00     /     CHAPTER {data.chapter+1}",
                32,y,775,78,()=>app.Begin(data));
        }
        private void Confirm()
        {
            Sheet("START OVER?",Close);
            Label(modal,"Starting a new run will replace your current progress on the next save.",32,100,736,125,25,Soft);
            Key(modal,"START NEW RUN",32,305,340,66,()=>app.Begin(null),true);
        }
        private void Settings()
        {
            Sheet("SETTINGS",Close);
            Key(modal,AudioListener.volume>0?"SOUND    ON":"SOUND    OFF",32,110,345,64,()=>
            {
                AudioListener.volume = AudioListener.volume>0 ? 0 : 1;
                PlayerPrefs.SetInt("sound",(int)AudioListener.volume);
                Settings();
            });
            Key(modal,Application.targetFrameRate==30 ? "FRAME LIMIT    30" : "FRAME LIMIT    60",391,110,410,64,()=>
            {
                Application.targetFrameRate = Application.targetFrameRate==30 ? 60 : 30;
                PlayerPrefs.SetInt("fps",Application.targetFrameRate);
                Settings();
            });
            CaptionControls(Settings,193);
            Label(modal,"Tap the street to walk or a site to search. Drag with a finger or the middle mouse button to pan. Pinch or scroll to zoom. Open ROUTES to reach any site. Return HOME to unload.",32,274,770,175,22,Soft);
        }
        private void Credits()
        {
            Sheet("BLACKOUT    /    CREDITS",Close);
            Label(modal,"A survival strategy game by ImmortalSKD\n\nRelay Ward    /    Chapter One\nBuilt in Unity 6    /    Original scenery and sound\nPrologue voices synthesized locally with Kokoro",32,96,765,264,25,Soft);
        }
        private void Exit()
        {
            status.text = "Closing BLACKOUT";
            Application.Quit();
        }
    }
}
