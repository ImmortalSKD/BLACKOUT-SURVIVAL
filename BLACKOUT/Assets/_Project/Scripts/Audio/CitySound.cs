using UnityEngine;
using Blackout.Core;
using Blackout.World;

namespace Blackout.Audio
{
    public sealed class CitySound : MonoBehaviour
    {
        private AudioSource hum, signal;
        private Session run;
        private void Start()
        {
            ServiceLocator.Instance.TryResolve(out run);
            if (run != null) run.Notice += Pulse;
            var wind = gameObject.AddComponent<AudioSource>();
            hum = gameObject.AddComponent<AudioSource>();
            signal = gameObject.AddComponent<AudioSource>();
            wind.clip = Synthesize(12,0);
            hum.clip = Synthesize(2,1);
            signal.clip = Synthesize(0.16f,2);
            wind.loop = hum.loop = true;
            wind.volume = 0.36f;
            hum.volume = 0;
            wind.Play();
            hum.Play();
            AudioListener.volume = PlayerPrefs.GetInt("sound",1);
        }
        private static AudioClip Synthesize(float duration, int kind)
        {
            const int rate = 22050;
            int count = (int)(duration * rate);
            var samples = new float[count];
            var rng = new System.Random(49);
            float wind = 0;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)rate;
                float p = 2 * Mathf.PI * t;
                wind = 0.98f * wind + 0.02f * ((float)rng.NextDouble() * 2 - 1);
                samples[i] = kind == 0 ? (wind + 0.09f * Mathf.Sin(p*55) + 0.05f * Mathf.Sin(p*82.5f) +
                    0.04f * Mathf.Sin(p*110.25f)) * (0.6f + 0.4f * Mathf.Sin(p/6)) :
                    kind == 1 ? 0.13f * Mathf.Sin(p*48) + 0.07f * Mathf.Sin(p*96 + Mathf.Sin(p*4)) :
                    0.14f * Mathf.Sin(p*660) * Mathf.Exp(-t*32);
            }
            var clip = AudioClip.Create("Ward " + kind,count,1,rate,false);
            clip.SetData(samples,0);
            return clip;
        }
        private void Pulse(string _) => signal.Play();
        private void Update()
        {
            hum.volume = Mathf.MoveTowards(hum.volume,run != null && run.State.running ? 0.45f : 0,Time.deltaTime);
        }
        private void OnDestroy()
        {
            if (run != null) run.Notice -= Pulse;
            foreach (var source in GetComponents<AudioSource>()) if (source.clip) Destroy(source.clip);
        }
    }
}
