using NUnit.Framework;
using UnityEngine;
using Blackout.UI;

namespace Blackout.Tests
{
    public sealed class OpeningTests
    {
        [TestCase(false,false,false,true)]
        [TestCase(false,false,true,false)]
        [TestCase(false,true,false,false)]
        [TestCase(false,true,true,false)]
        [TestCase(true,true,true,true)]
        public void FirstVisitOrExplicitReplay(bool replay,bool seen,bool save,bool expected)
        {
            Assert.AreEqual(expected,OpeningSettings.ShouldPlay(replay,seen,save));
        }

        [Test] public void TimingsAreOrderedAndStemsAgree()
        {
            var json = UnityEngine.Resources.Load<TextAsset>("Prologue/Opening");
            var data = JsonUtility.FromJson<OpeningTimeline>(json.text);
            Assert.AreEqual(48,data.cues.Length);
            Assert.AreEqual("YEAR 2049",data.cues[0].text);
            Assert.AreEqual("WHEN THE LIGHTS GO OUT, HUMANITY FIGHTS TO SURVIVE.",data.cues[47].text);
            float last = 0;
            foreach (var c in data.cues)
            {
                Assert.GreaterOrEqual(c.start,last);
                Assert.Greater(c.end,c.start);
                Assert.AreEqual(c.text,data.At(c.start));
                Assert.AreNotEqual(c.text,data.At(c.end));
                last = c.end;
            }
            Assert.Less(last,data.duration);
            foreach (var name in new[]{"Narration","Atmosphere"})
                Assert.AreEqual(data.duration,UnityEngine.Resources.Load<AudioClip>("Prologue/"+name).length,.15);
            Assert.IsTrue(System.IO.File.Exists(Application.streamingAssetsPath+"/Prologue.mp4"));
        }
    }
}
