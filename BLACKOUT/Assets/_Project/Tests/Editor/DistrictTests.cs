using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using Blackout.Core;
using Blackout.SaveLoad;
using Blackout.World;
using Blackout.Inventory;
using Blackout.Survival;
using Blackout.Power;
using Blackout.Shelter;
using Blackout.Resources;
using R = Blackout.Resources.ResourceType;

namespace Blackout.Tests
{
    public sealed class DistrictTests
    {
        private SurvivalTuning config;
        private LootTable loot;
        private Session run;
        private string temp;
        private SaveLoadService store;
        private EventBus bus;
        [SetUp]
        public void Setup()
        {
            config = ScriptableObject.CreateInstance<SurvivalTuning>();
            config.items = new ItemDefinition[(int)R.Count];
            for (int i = 0; i < config.items.Length; i++) config.items[i] = ScriptableObject.CreateInstance<ItemDefinition>();
            bus = new EventBus();
            run = new Session(config,bus);
            loot = ScriptableObject.CreateInstance<LootTable>();
            loot.entries = new[] { new LootTable.LootEntry { item=config.items[0],min=1,max=3,chance=100 } };
            temp = Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
            store = new SaveLoadService(temp,config);
        }
        [TearDown]
        public void Clear()
        {
            run.Dispose();
            if (Directory.Exists(temp)) Directory.Delete(temp,true);
            foreach (var item in config.items) UnityEngine.Object.DestroyImmediate(item);
            UnityEngine.Object.DestroyImmediate(config);
            UnityEngine.Object.DestroyImmediate(loot);
        }

        [Test] public void MigrateOriginalWardAndRejectAlteredRecord()
        {
            Directory.CreateDirectory(temp);
            var json = JsonUtility.ToJson(run.Snapshot());
            var old = json.Substring(0,json.IndexOf(",\"industrial\":",StringComparison.Ordinal))+"}";
            uint code = 0xffffffff;
            foreach (byte value in System.Text.Encoding.UTF8.GetBytes(old))
            {
                code ^= value;
                for (int bit=0;bit<8;bit++) code = (code>>1) ^ ((code&1)==0 ? 0 : 0xedb88320u);
            }
            string file = Path.Combine(temp,"savedata.json");
            string legacy = old.Substring(0,old.Length-1)+",\"hash\":\""+(~code).ToString("X8")+"\"}";
            File.WriteAllText(file,legacy);
            var restored = store.Load();
            Assert.IsNotNull(restored);
            Assert.IsFalse(restored.industrial);
            Assert.Zero(restored.works);
            File.WriteAllText(file,legacy.Replace("\"health\":100","\"health\":95"));
            Assert.IsNull(store.Load());
        }

        [Test] public void CanalIsLockedUntilTheDecision()
        {
            Assert.IsFalse(Pumpworks.Visit(run,0));
            run.State.industrial = true;
            Assert.IsFalse(run.Snapshot().Valid(config));
            run.State.industrial = false;
            run.State.works = 8;
            Assert.IsFalse(run.Snapshot().Valid(config));
        }

        [Test] public void SluiceAndIsolatorCanBeRecoveredInEitherOrder()
        {
            var d = run.State;
            d.chapter=7; d.ending=1; d.rooms=7; d.crew=1; d.decided=true;
            d.industrial=true;
            Assert.False(Pumpworks.Visit(run,2));
            Assert.True(Pumpworks.Visit(run,1));
            Assert.False(Pumpworks.Visit(run,1));
            Assert.True(Pumpworks.Visit(run,0));
            Assert.False(Pumpworks.Visit(run,3));
            Assert.True(Pumpworks.Visit(run,2));
            Assert.True(Pumpworks.Visit(run,3));
            Assert.True(Pumpworks.Visit(run,4));
            Assert.False(Pumpworks.Visit(run,4));
            Assert.AreEqual(31,d.works);
            Assert.True(store.Save(run.Snapshot()));
            Assert.AreEqual(31,store.Load().works);
            int water = run.Stock.GetAmount(R.Water);
            run.Clock.Restore(d.day,5.9f/24);
            run.Advance(run.Clock.DayLengthSeconds/48);
            Assert.AreEqual(water+2,run.Stock.GetAmount(R.Water));
        }

        [Test] public void InvalidResourceAndOverflow()
        {
            var stock = new ResourceService();
            stock.Add(R.Food,10);
            stock.Add(R.Food,int.MaxValue);
            Assert.AreEqual(int.MaxValue,stock.GetAmount(R.Food));
            Assert.Throws<ArgumentOutOfRangeException>(()=>stock.Add(R.Count,1));
            Assert.Throws<ArgumentOutOfRangeException>(()=>stock.TrySpend((R)(-1),1));
        }
        [Test] public void SplitMergeTransferOrReject()
        {
            var id = new ItemId("tin");
            var bag = new InventoryService(2);
            var box = new InventoryService(1);
            bag.Define(id,3);
            box.Define(id,3);
            bag.Add(id,5);
            Assert.AreEqual(2,bag.StackSize(id,1));
            Assert.False(bag.TransferTo(box,id,4));
            Assert.True(bag.TransferTo(box,id,3));
            Assert.AreEqual(1,bag.UsedSlots);
            Assert.False(bag.TransferTo(box,id,1));
            Assert.AreEqual(2,bag.GetCount(id));
            Assert.True(box.TransferTo(bag,id,2));
            Assert.AreEqual(1,bag.StackSize(id,1));
            Assert.Throws<ArgumentOutOfRangeException>(()=>bag.SetCapacity(1));
            Assert.Throws<ArgumentException>(()=>bag.Add(default,1));
        }
        [Test] public void LargeStackNeverWraps()
        {
            var id = new ItemId("coil");
            run.Pack.Define(id,int.MaxValue);
            run.Pack.Add(id,int.MaxValue);
            run.Pack.Add(id,1);
            Assert.AreEqual(int.MaxValue,run.Pack.GetCount(id));
        }
        [Test] public void LootIsSeededAndTimeCostsApply()
        {
            loot.seed = 198;
            Assert.AreEqual(loot.Roll(8),loot.Roll(8));
            var before = run.State.time;
            int count = 0;
            bus.Subscribe<InventoryChangedEvent>(e=>{ if (e.Reason=="scavenge") count++; });
            Assert.True(run.Search.Collect(0,loot));
            Assert.AreEqual(before + 12f/600,run.State.time,0.0001);
            Assert.True(run.Search.Collect(0,loot));
            Assert.False(run.Search.Collect(0,loot));
            Assert.AreEqual(2,count);
            run.Deposit();
            Assert.AreEqual(0,run.Pack.UsedSlots);
            Assert.Greater(run.Stock.GetAmount(R.Fuel),3);
        }
        [Test] public void BadLootRejected()
        {
            loot.entries[0].min = -1;
            Assert.Throws<ArgumentException>(()=>loot.Roll());
        }
        [Test] public void UndefendedRaidCostsFood()
        {
            run.Advance(160);
            Assert.AreEqual(3,run.Stock.GetAmount(R.Food));
            Assert.AreEqual(92,run.State.health);
        }
        [Test] public void RationsTickOnceAtMidnight()
        {
            run.State.rooms = (int)Room.Wall; // Isolate rations from the 22:00 raid.
            run.Advance(205);
            Assert.AreEqual(2,run.Stock.GetAmount(R.Food));
            Assert.AreEqual(2,run.Stock.GetAmount(R.Fuel));
            Assert.AreEqual(2,run.Stock.GetAmount(R.Water));
            Assert.AreEqual(1,run.State.day);
        }
        [Test] public void ShortageReportsActualRemaining()
        {
            run.Stock.TrySpend(R.Food,3);
            int notices = 0;
            AtThresholdEvent seen = default;
            bus.Subscribe<AtThresholdEvent>(e=>{ notices++; seen=e; });
            run.Needs.NeedsTick();
            Assert.AreEqual(1,notices);
            Assert.AreEqual(1,seen.OldAmount);
            Assert.AreEqual(0,seen.NewAmount);
            Assert.AreEqual("hunger at zero",seen.Reason);
            Assert.AreEqual(0,run.Stock.GetAmount(R.Food));
            Assert.Throws<ArgumentOutOfRangeException>(()=>new SurvivalNeedsService(run.Clock,run.Stock,bus,-1,1,1));
        }
        [Test] public void GeneratorShedsLoadThenRunsDry()
        {
            run.State.rooms = 127;
            run.State.priority = 2;
            run.Stock.TrySpend(R.Fuel,2);
            run.SwitchPower();
            Assert.True(run.Grid.Lit(Circuit.Clinic));
            Assert.False(run.Grid.Lit(Circuit.Radio));
            run.Advance(53);
            Assert.False(run.State.running);
            Assert.AreEqual(0,run.State.output);
        }
        [Test] public void BatteryKeepsLightOnAfterShutdown()
        {
            run.State.rooms = 3;
            run.SwitchPower();
            run.SwitchPower();
            run.Advance(27);
            Assert.True(run.Grid.Lit(Circuit.Lights));
            Assert.AreEqual(1,run.State.battery);
        }
        [TestCase(1,true)] [TestCase(1,false)] [TestCase(2,false)]
        public void ChapterCanFinish(int ending,bool share)
        {
            run.Rest();
            run.Stock.Add(R.Scrap,20);
            run.Stock.Add(R.Components,10);
            run.Stock.Add(R.Fuel,10);
            foreach (var room in new[]{ Room.Bunks,Room.Generator,Room.Radio }) Assert.True(run.Base.Build(room));
            Assert.False(run.Base.Build(Room.Radio));
            run.SwitchPower();
            Assert.True(run.Search.Collect(0,loot));
            run.Answer(share);
            Assert.AreEqual(share ? 2 : 1,run.State.crew);
            Assert.True(run.Search.Collect(4,loot));
            run.Finish(ending);
            Assert.AreEqual(7,run.State.chapter);
            Assert.AreEqual(ending,run.State.ending);
            Assert.True(store.Save(run.Snapshot()));
        }
        [Test] public void ThreeDaysResumeAndReplay()
        {
            run.Advance(1804);
            run.Search.Collect(1,loot);
            Assert.AreEqual(3,run.State.day);
            Assert.True(store.Save(run.Snapshot()),store.Status);
            using var resumed = new Session(config,new EventBus(),store.Load());
            run.Advance(150);
            resumed.Advance(150);
            Assert.AreEqual(SaveLoadService.Encode(run.Snapshot()),SaveLoadService.Encode(resumed.Snapshot()));
        }
        [Test] public void BrokenPrimaryKeepsLastGoodBackup()
        {
            Assert.True(store.Save(run.Snapshot()));
            run.State.health = 39;
            Assert.True(store.Save(run.Snapshot()));
            File.WriteAllText(Path.Combine(temp,"savedata.json"),"{");
            Assert.AreEqual(100,store.Load().health);
            Assert.True(store.Save(run.Snapshot()));
            Assert.AreEqual(100,store.Load(true).health);
            Assert.AreEqual(39,store.Load().health);
        }
        [TestCase("truncated")] [TestCase("missing")] [TestCase("checksum")]
        [TestCase("negative")] [TestCase("version")] [TestCase("nan")] [TestCase("oversize")]
        public void InvalidFilesNeverReachSession(string kind)
        {
            Directory.CreateDirectory(temp);
            var data = run.Snapshot();
            if (kind=="negative") data.stock[1]=-1;
            if (kind=="version") data.v=2;
            if (kind=="nan") data.time=float.NaN;
            string json = SaveLoadService.Encode(data);
            if (kind=="checksum") json=json.Replace("\"health\":100","\"health\":90");
            if (kind=="missing") json=json.Replace("\"day\":0,","");
            if (kind=="truncated") json=json.Substring(0,42);
            if (kind=="oversize") json=new string('x',33000);
            File.WriteAllText(Path.Combine(temp,"savedata.json"),json);
            Assert.IsNull(store.Load());
        }
    }
}
