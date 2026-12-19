using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.InputSystem;

namespace Blackout.UI
{
    [Serializable]
    public sealed class OpeningTimeline
    {
        [Serializable] public sealed class Cue { public float start, end; public string text; }
        public Cue[] cues;
        public float duration;

        public string At(double seconds)
        {
            foreach (var cue in cues)
            {
                if (seconds < cue.start) break;
                if (seconds < cue.end) return cue.text;
            }
            return "";
        }
    }

    public static class OpeningSettings
    {
        // The current offline game has one local profile and a recovery file for that profile.
        private static string Prefix => Application.isEditor ?
            (Application.isBatchMode ? "batch.opening." : "editor.opening.") : "local.opening.";
        public static string SeenKey => Prefix + "seen";
        public static bool ShouldPlay(bool replay, bool seen, bool hasSave) => replay || (!seen && !hasSave);
        public static void MarkSeen()
        {
            PlayerPrefs.SetInt(SeenKey,1);
            PlayerPrefs.Save();
        }
        public static int Captions
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"captions",1),0,2);
            set { PlayerPrefs.SetInt(Prefix+"captions",value); PlayerPrefs.Save(); }
        }
        public static int Volume
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"voice",100),0,100);
            set { PlayerPrefs.SetInt(Prefix+"voice",Mathf.Clamp(value,0,100)); PlayerPrefs.Save(); }
        }
    }

    public sealed class Opening : FieldUI
    {
        private VideoPlayer film;
        private AudioSource voice, backing;
        private RenderTexture screen;
        private OpeningTimeline timeline;
        private Text subtitle, loading;
        private Action onFinish;
        private bool ready, fallback, ending, background, paused;
        private double elapsed, lastFrame, lastSample;
        private float waited;
        public double Elapsed => elapsed;
        public bool Playing => ready && !paused && !ending;
        public bool HasPicture => film && film.isPrepared && film.frame >= 0 && !fallback;

        public static void Show(Action finish)
        {
            var host = new GameObject("Prologue",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
            var intro = host.AddComponent<Opening>();
            intro.onFinish = finish;
            intro.Initialize();
        }

        private AudioSource Stem(string name)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = UnityEngine.Resources.Load<AudioClip>("Prologue/"+name);
            return source;
        }

        private void Initialize()
        {
            AudioListener.volume = PlayerPrefs.GetInt("sound",1);
            var camera = new GameObject("Opening Camera",typeof(Camera),typeof(AudioListener));
            camera.tag = "MainCamera";
            var lens = camera.GetComponent<Camera>();
            lens.clearFlags = CameraClearFlags.SolidColor;
            lens.backgroundColor = Color.black;
            lens.cullingMask = ~0;
            Box(root,-1920,-1080,5120,2880,Color.black);
            var picture = Rect(root,"2049",0,0,1280,720).gameObject.AddComponent<RawImage>();
            picture.raycastTarget = false;
            subtitle = Label(root,"",56,609,1168,104,27,null,true,TextAnchor.MiddleCenter);
            subtitle.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1,-2);
            loading = Label(root,"B L A C K O U T",180,300,920,120,36,Soft,true,TextAnchor.MiddleCenter);
            Key(root,"OPTIONS",30,9,144,49,Options,false,16);
            Key(root,"SKIP",1124,9,126,49,Finish,false,16);

            var info = UnityEngine.Resources.Load<TextAsset>("Prologue/Opening");
            timeline = info ? JsonUtility.FromJson<OpeningTimeline>(info.text) : null;
            voice = Stem("Narration");
            backing = Stem("Atmosphere");
            if (timeline?.cues == null || timeline.duration <= 0 || !voice.clip || !backing.clip)
            {
                Debug.LogWarning("Opening media incomplete. Continuing to menu.");
                Finish();
                return;
            }
            screen = new RenderTexture(1280,720,0,RenderTextureFormat.ARGB32);
            screen.Create();
            var previous = RenderTexture.active;
            RenderTexture.active = screen;
            GL.Clear(false,true,Color.black);
            RenderTexture.active = previous;
            picture.texture = screen;
            film = gameObject.AddComponent<VideoPlayer>();
            film.playOnAwake = false;
            film.isLooping = false;
            film.audioOutputMode = VideoAudioOutputMode.None;
            film.source = VideoSource.Url;
            film.url = Application.streamingAssetsPath+"/Prologue.mp4";
            film.renderMode = VideoRenderMode.RenderTexture;
            film.targetTexture = screen;
            film.timeReference = VideoTimeReference.ExternalTime;
            film.externalReferenceTime = 0;
            film.errorReceived += VideoError;
            film.Prepare();
        }

        private void VideoError(VideoPlayer player,string message)
        {
            if (fallback || ending) return;
            Debug.LogWarning("Opening video unavailable. Continuing with audio and captions. "+message);
            fallback = true;
            player.Stop();
            loading.text = "B L A C K O U T";
        }

        private void Update()
        {
            if (ending) return;
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                if (modal) Resume(); else Finish();
                return;
            }
            if (background || paused) return;
            if (!ready)
            {
                waited += Time.unscaledDeltaTime;
                if (!fallback && !film.isPrepared && waited > 12) VideoError(film,"Decoder timeout.");
                if (!fallback && !film.isPrepared) return;
                ready = true;
                if (!fallback) { loading.text = ""; film.Play(); }
                voice.volume = OpeningSettings.Volume / 100f;
                double start = AudioSettings.dspTime + .10;
                voice.PlayScheduled(start);
                backing.PlayScheduled(start);
                lastFrame = Time.realtimeSinceStartupAsDouble + .10;
                return;
            }

            // Use sample position for both pictures and text, with a monotonic fallback
            // for muted devices without a running audio output.
            double now = Time.realtimeSinceStartupAsDouble;
            if (now < lastFrame) return;
            double dt = now-lastFrame;
            lastFrame = now;
            double audioTime = (double)voice.timeSamples/voice.clip.frequency;
            if (audioTime > lastSample)
            {
                elapsed = audioTime;
                lastSample = audioTime;
            }
            else elapsed += dt;
            if (!fallback) film.externalReferenceTime = elapsed;
            if (elapsed >= timeline.duration) { Finish(); return; }
            int mode = OpeningSettings.Captions;
            subtitle.resizeTextMaxSize = subtitle.fontSize = mode == 2 ? 35 : 26;
            subtitle.text = mode == 0 && !fallback ? "" : timeline.At(elapsed);
        }

        private void Options()
        {
            if (!paused) { paused = true; SetPaused(true); }
            Sheet("PROLOGUE",Resume);
            CaptionControls(Options);
            Key(modal,"RESUME",32,349,766,65,Resume,true);
        }
        private void Resume()
        {
            Close();
            paused = false;
            if (!background) SetPaused(false);
        }
        private void OnApplicationPause(bool value)
        {
            background = value;
            if (!paused) SetPaused(value);
        }
        private void SetPaused(bool value)
        {
            if (!ready || ending) return;
            if (value)
            {
                voice.Pause(); backing.Pause();
                if (!fallback) film.Pause();
            }
            else
            {
                lastFrame = Time.realtimeSinceStartupAsDouble;
                voice.volume = OpeningSettings.Volume / 100f;
                voice.UnPause(); backing.UnPause();
                if (!fallback) film.Play();
            }
        }
        private void Finish()
        {
            if (ending) return;
            ending = true;
            if (film) film.Stop();
            if (voice) voice.Stop();
            if (backing) backing.Stop();
            onFinish?.Invoke();
        }
        private void OnDestroy()
        {
            if (film) { film.errorReceived -= VideoError; film.targetTexture = null; }
            if (screen) { screen.Release(); Destroy(screen); }
        }
    }
}
