using System;
using Blackout.Core;
using Blackout.World;
using Blackout.Missions;
using Blackout.Player;
using Blackout.Power;
using Blackout.Resources;
using Blackout.Shelter;
using Blackout.Survivors;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace Blackout.UI
{
    public sealed class HudPresenter : FieldUI
    {
        private GameBootstrap app;
        private Session run;
        private PlayerController player;
        private ScavengeNode[] sites;
        private ScavengeNode home;
        private Button[] pins;
        private Vector2[] positions;
        private RectTransform marker;
        private Text clock, goal, health, notice, msg, grid, pack;
        private Text[] stock;
        private Camera view;
        private int revision = -1, lastMinute = -1;
        private float messageUntil;
        private bool Here => !run.State.industrial && Vector3.Distance(player.transform.position,home.transform.position)<3;
        private void Start()
        {
            app = ServiceLocator.Instance.Resolve<GameBootstrap>();
            run = app.Run;
            view = Camera.main;
            player = FindAnyObjectByType<PlayerController>();
            sites = FindObjectsByType<ScavengeNode>();
            Array.Sort(sites,(a,b)=>a.site.CompareTo(b.site));
            home = sites[0];
            pins = new Button[sites.Length];
            positions = new Vector2[sites.Length];
            marker = Rect(root,"Mara",0,0,0,0);
            for(int k=0;k<2;k++)
            {
                var arm=Box(marker, k==0?-9:-1,0,11,5,Mint);
                arm.pivot=new Vector2(.5f,.5f);
                arm.localRotation=Quaternion.Euler(0,0,k==0?-32:32);
            }
            for (int i=0;i<sites.Length;i++)
            {
                var site = sites[i];
                pins[i] = Key(root,site.title,0,0,154,44,()=>Visit(site),site.Home,16);
                Box(pins[i].transform,69,44,16,4,site.Home ? Mint : Gold);
            }
            Box(root,22,16,1236,70,Ink,true);
            Box(root,22,16,5,70,Gold);
            clock = Label(root,"",41,21,177,60,21,Gold,true);
            stock = new Text[7];
            for (int i=0;i<stock.Length;i++)
            {
                int x = 226 + 111*i;
                Label(root,run.Config.items[i].DisplayName.ToUpperInvariant(),x,21,108,24,14,Soft,true);
                stock[i] = Label(root,"",x,42,106,38,24,null,true);
            }
            health = Label(root,"",1008,22,120,56,18,Mint,true);
            Key(root,"MENU",1138,26,103,50,Pause);
            Box(root,22,95,560,48,Ink);
            goal = Label(root,"",37,97,538,44,18,null,true);
            Box(root,1016,95,242,48,Ink);
            grid = Label(root,"",1030,96,215,45,17,Gold,true,TextAnchor.MiddleCenter);
            notice = Label(root,"",185,575,910,54,20,Color.white,true,TextAnchor.MiddleCenter);
            notice.gameObject.AddComponent<Outline>().effectDistance = new Vector2(2,-2);
            Key(root,"ROUTES",22,644,158,58,Routes,true);
            Key(root,"SHELTER",188,644,162,58,Build);
            Key(root,"POWER",358,644,146,58,Power);
            Key(root,"CREW",512,644,140,58,CrewPage);
            Key(root,"LOG",660,644,132,58,Journal);
            pack = Key(root,"PACK",800,644,180,58,Bag).GetComponentInChildren<Text>();
            Key(root,run.State.industrial ? "FERRY" : "HOME",988,644,144,58,()=>Visit(home),true);
            var speed = Key(root,"1x",1140,644,118,58,()=>{});
            speed.onClick.AddListener(()=> {
                app.Rate = app.Rate == 1 ? 6 : app.Rate == 6 ? 18 : 1;
                speed.GetComponentInChildren<Text>().text = $"{app.Rate}x";
            });
            run.Notice += Show;
            Show(run.Message);
        }
        private void Show(string text)
        {
            messageUntil = Time.time + 7;
            notice.text = text;
            if (msg) msg.text = text;
        }
        private void OnDestroy() { if (run != null) run.Notice -= Show; }
        private void Update()
        {
            if (app.Busy) return;
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (modal) Dismiss(); else Pause();
            }
            int minute = (int)(run.State.time*1440);
            if (minute != lastMinute)
            {
                clock.text = $"DAY {run.State.day+1:00}   {minute/60:00}:{minute%60:00}";
                lastMinute = minute;
            }
            notice.enabled = !modal && Time.time < messageUntil;
            if (revision == run.Revision) return;
            revision = run.Revision;
            goal.text = run.State.industrial ? Pumpworks.Goal(run.State) :
                run.State.chapter==7 && !Pumpworks.Pumping(run.State) ? "Routes now leads to the Industrial Zone." : RelayStory.Goal(run.State.chapter);
            grid.text = run.State.industrial ?
                (Pumpworks.Pumping(run.State) ? "CANAL  /  WATER LIVE" : Pumpworks.Powered(run.State) ? "CANAL  /  LIVE" : "CANAL  /  OFF") :
                (run.State.running ? "LIVE" : "OFF") + $"    /    CELL  {run.State.battery} of 6";
            health.text = $"HP  {run.State.health}\nTired  {run.State.fatigue}";
            for (int i=0;i<7;i++) stock[i].text = run.Stock.GetAmount((ResourceType)i).ToString();
            pack.text = $"PACK   {run.Pack.UsedSlots}/{run.Pack.GetCapacity()}";
            for (int i=0;i<sites.Length;i++) pins[i].GetComponentInChildren<Text>().text=sites[i].InteractionPrompt;
        }
        private void LateUpdate()
        {
            if (!view || app.Busy) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root,
                view.WorldToScreenPoint(player.transform.position+Vector3.up*1.55f),null,out var focus);
            marker.localPosition=focus;
            for (int i=0;i<sites.Length;i++)
            {
                Vector3 pos = view.WorldToScreenPoint(sites[i].transform.position + Vector3.up * 1.65f);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(root,pos,null,out var local);
                var b = pins[i];
                bool visible = Mathf.Abs(local.x)<571 && local.y > -230 && local.y<226 && !modal;
                local.y = Mathf.Min(local.y,162);
                if (Mathf.Abs(local.x-focus.x)<96 && local.y<focus.y+15 && local.y>focus.y-120)
                    local.x=focus.x+(local.x>=focus.x ? 124 : -124);
                for (int j=0;j<i;j++)
                    if (pins[j].gameObject.activeSelf && Mathf.Abs(positions[j].x-local.x)<161 &&
                        Mathf.Abs(positions[j].y-local.y)<52) local.y=positions[j].y-54;
                positions[i]=local;
                if (b.gameObject.activeSelf != visible) b.gameObject.SetActive(visible);
                if (!visible) continue;
                ((RectTransform)b.transform).localPosition = new Vector3(local.x-77,local.y+44,0);
                b.interactable = sites[i].Remaining>0;
            }
        }
        public void Visit(ScavengeNode site)
        {
            Dismiss();
            if (site.Remaining==0) { Show(run.State.industrial ? "Station complete." : "Exhausted until dawn."); return; }
            player.SetDestinationWithInteraction(site.transform.position,site);
            Show("Walking to " + site.title);
        }
        private void Page(string title)
        {
            run.Clock.IsPaused = true;
            Sheet(title,Dismiss);
            msg = Label(modal,"",30,431,780,45,18,Gold,true);
        }
        private void Dismiss() { Close(); run.Clock.IsPaused = false; }
        private void Info(string text,int y=72,int h=65) => Label(modal,text,32,y,778,h,20,Soft);
        private void Choice(int index,string text,Action action,bool lit=false)
        {
            Key(modal,text,30+394*(index%2),147+index/2*70,385,60,action,lit,18);
        }
        private void Pause()
        {
            Page("FIELD MENU");
            Info("Time is paused. Your game autosaves every minute in the field.");
            Choice(0,"SAVE GAME",()=>app.Save(),true);
            Choice(1,"SAVE AND RETURN TO TITLE",app.Menu);
            Choice(2,"RESUME",Dismiss);
            Choice(3,"HOW TO PLAY",()=>{ Page("FIELD GUIDE"); Info("Tap a label or use Routes to walk and search. Sites refresh at 06:00. Tap Home to deposit the pack before building. Repair the bunks, fit a generator, then start it under Power. Priority changes at the next hour.\n\nAt 22:00, light, guards and ammunition protect against raids. A wall holds the gate. Midnight consumes food, water and heating fuel. Rest advances to dawn. Use Log to answer the radio.",86,302); });
        }
        private void Routes()
        {
            bool away = run.State.industrial;
            Page(away ? "INDUSTRIAL ZONE    /    CANAL WORKS" : "ROUTES    /    RELAY WARD");
            Info(away ? Pumpworks.Goal(run.State)+"  Intake is dangerous at night." :
                "Choose a destination. Searching costs time. The streets are dangerous after dark.");
            if (run.State.chapter==7)
                Choice(6,away ? "RELAY WARD    /    1 HOUR" : "INDUSTRIAL ZONE    /    1 HOUR",()=>{Dismiss();app.CrossCanal();},true);
            for (int i=0;i<sites.Length;i++) { var site=sites[i]; Choice(i,site.InteractionPrompt,()=>Visit(site),site.Home); }
        }
        private void Bag()
        {
            Page($"PACK    /    {run.Pack.UsedSlots} OF {run.Pack.GetCapacity()} SLOTS");
            Info("Items are carried until you return home. Full storage leaves the excess in your pack.");
            for (int i=0;i<7;i++)
            {
                var item = run.Config.items[i];
                Label(modal,$"{item.DisplayName}     {run.Pack.GetCount(item.Id)}",34+384*(i%2),150+60*(i/2),360,54,22,null,true);
            }
            Choice(7,"RETURN AND STORE",()=>Visit(home),true);
        }
        private void InspectBunker()
        {
            Close();
            var shade=Box(root,-1300,-800,3880,2320,new Color32(11,17,21,255),true);
            modal=Rect(shade,"Bunker",1300,800,1280,720);
            var image=Rect(modal,"Interior",0,0,1280,720).gameObject.AddComponent<RawImage>();
            image.raycastTarget=false;
            var view=modal.gameObject.AddComponent<BunkerView>();
            view.Build(run,image);
            Box(modal,25,24,8,52,Gold);
            Label(modal,"RELAY WARD    /    BUNKER",47,19,530,37,24,null,true);
            Label(modal,run.Grid.Lit(Circuit.Lights) ? "LIGHTS ON" : "LANTERN LIGHT",48,53,336,26,15,Gold,true);
            Key(modal,"CLOSE",1115,22,138,52,Dismiss);
            Key(modal,"OVERVIEW",32,643,191,55,()=>view.Focus(0));
            Key(modal,"WORKBENCH",233,643,192,55,()=>view.Focus(1));
            Key(modal,"BEDS",435,643,144,55,()=>view.Focus(2));
            Key(modal,"UPGRADES",1031,643,217,55,Build,true);
        }
        private void Build()
        {
            Page("SHELTER    /    REPAIR BAY");
            Key(modal,"VIEW BUNKER",482,13,200,48,InspectBunker,true);
            if (!Here) { Info(run.State.industrial ? "Take the ferry to build or rest at home." : "Return to the bunkhouse before building or resting."); Choice(0,"RETURN HOME",()=>Visit(home),true); return; }
            Info("M = metal    /    E = electronics    /    Repair the bunks first. Rest until 06:00.");
            for (int i=0;i<7;i++)
            {
                var room = (Room)(1<<i);
                var cost = ShelterService.Cost(room);
                bool built = run.State.Has(room);
                Choice(i,built ? room+"    /    BUILT" : $"{room}     {cost.metal} M   {cost.parts} E",()=>
                {
                    if (!run.Base.Build(room)) { Show("Already built, missing materials or bunks required."); return; }
                    run.Tell(room+" completed.");
                    Build();
                },built);
            }
            Choice(7,"REST UNTIL DAWN",()=>{ Dismiss(); run.Rest(); },true);
        }
        private void Power()
        {
            var s = run.State;
            Page($"POWER    /    { (s.running?"3 UNITS PER HOUR":"GENERATOR OFF") }");
            Info($"Cell {s.battery}/6    /    Wear {s.wear}%    /    1 fuel per 2 hours. Pick first circuit for the next hour.");
            for (int i=0;i<4;i++)
            {
                int id = i;
                var c = (Circuit)i;
                string status = !run.Grid.Connected(i) ? "ABSENT" : run.Grid.Lit(c) ? "LIVE" : "DARK";
                Choice(i,$"{c}   /   {PowerGrid.Draw(i)}   /   {status}",()=>{s.priority=id; Power();},s.priority==i);
            }
            Choice(4,s.running?"STOP GENERATOR":"START GENERATOR",()=>{run.SwitchPower();Power();Show(run.Message);},true);
            Choice(5,"REPAIR    /    2 METAL",()=>{if (Here && run.Base.Repair()) {run.Tell("Repairs complete."); Power();} else Show("Return home with metal to repair wear.");});
            Info("Lights protect the gate. Radio receives calls. Clinic heals. Workshop produces electronics.",367,55);
        }
        private void CrewPage()
        {
            var s=run.State;
            Page("CREW    /    MARA" + (s.crew>0?"   +   IVO":"") + (s.crew>1?"   +   NILA":""));
            Info($"Health {s.health}    /    Wounds {s.wounds}    /    Hunger {s.hunger}    /    Thirst {s.thirst}    /    Fatigue {s.fatigue}");
            Choice(0,"FIRST AID   /   1 MED",()=>{run.Treat();CrewPage();Show(run.Message);});
            Choice(1,"MEAL   /   1 FOOD + 1 WATER",()=>{run.Eat();CrewPage();Show(run.Message);});
            if (s.crew>0)
                for (int i=0;i<3;i++) {int id=i;Choice(i+2,Crew.Duty(i),()=>{s.role=id;run.Tell("Shift assigned.");CrewPage();},i==s.role);}
            Info($"Morale {s.morale}     /     Trust {s.trust}     /     Daily food and water {2+s.crew} each. Heat uses 1 fuel.",367,55);
        }
        private void Journal()
        {
            var s=run.State;
            if (s.industrial)
            {
                Page("CANAL WORKS    /    SHIFT LOG");
                Info(Pumpworks.Goal(s));
                Info("Ivo found the foundry key on the last ferry. A maintenance note says the sluice and isolator must both be ready before the turbine can turn. Avoid the broken intake grating after dark.",148,116);
                Info(Pumpworks.Pumping(s) ? "The works are supplying Relay Ward with two water units per dawn. Check the drained locker for the last delivery manifest." :
                    "Reconnect the water tower to supply Relay Ward. The canal turbine runs independently of the shelter generator.",276,110);
                Choice(6,"OPEN ROUTES",Routes,true);
                return;
            }
            Page($"TRANSMISSIONS    /    {s.chapter+1:00}");
            Info(s.ending!=0?RelayStory.Ending(s):RelayStory.Goal(s.chapter));
            if (s.chapter==4)
            {
                Info("NILA    /    We have a running ambulance and an empty tank. Can you spare two cans? I have the tape from the morning the grid died.",155,109);
                Choice(4,"SEND 2 FUEL",()=>{run.Answer(true);Journal();Show(run.Message);},true);
                Choice(5,"KEEP THE FUEL",()=>{run.Answer(false);Journal();Show(run.Message);});
            }
            else if (s.chapter==6)
            {
                Info(RelayStory.Record(4),146,131);
                Choice(4,"BROADCAST THE CODE",()=>{run.Finish(1);Journal();},true);
                Choice(5,"LOCK THE SWITCHBOARD",()=>{run.Finish(2);Journal();});
            }
            else
            {
                for (int i=0;i<5;i++)
                {
                    int index=i;
                    if ((s.clues&(1<<i))!=0) Choice(i,sites[i+1].title+"    /    RECORD",()=>{Page("RECOVERED RECORD");Info(RelayStory.Record(index),94,221);Choice(6,"BACK TO LOG",Journal);});
                }
                if (s.clues==0) Info("The clocks stopped two years ago. Yet someone at the depot still punches tickets. Search each site to recover records.",150,140);
            }
        }
    }
}
