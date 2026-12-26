using System.Collections.Generic;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// All sound output: one-shot SFX by name, looping engine, crossfading music (one track per world) and the robot announcer.
    /// Knows nothing about gameplay; <c>AudioDirector</c> (Game layer) tells it what to play.
    /// Effects come from the <see cref="SoundBankSO"/>; music and announcer clips are streamed from Resources/RoadBuilder/Audio/{Music,VO} by id. A missing clip is silently skipped.
    /// All audio sources are scene children assigned in the Inspector.
    /// </summary>
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        private const string Root = "RoadBuilder/Audio/";
        [SerializeField] private SoundBankSO bank;
        [SerializeField, Tooltip("One effect each, so a pitch change never bends another sound.")] private AudioSource[] voices;
        [SerializeField] private AudioSource engineIdle, engineDrive, _drawSource, _voSource, _musicA, _musicB;
        private float MusicVolume => bank.musicVolume;

        private float[] _voiceSince; private readonly Dictionary<string, float> _lastPlayed = new Dictionary<string, float>();
        private float _engine01, _engineTarget; private bool _engineOn;
        private AudioSource _musicLive;               // the source currently fading in / playing
        private string _musicKey = "";
        private float _duck = 1f, _duckTarget = 1f;   // music duck while the announcer talks or a stinger plays
        private float _pitchTarget = 1f, _unduckAt;
        private readonly Dictionary<string, AudioClip[]> _vo = new Dictionary<string, AudioClip[]>();
        private readonly Dictionary<string, float> _voLast = new Dictionary<string, float>();
        private float _voBusyUntil;
        private int _lastVoIndex = -1;
        private string _lastVoKey = "";

        public void Init()
        {
            Instance = this;
            _voiceSince = new float[voices.Length];
            _musicA.ignoreListenerPause = _musicB.ignoreListenerPause = true;
            engineIdle.clip = bank.engineIdle; engineDrive.clip = bank.engineDrive;
            engineIdle.volume = engineDrive.volume = _musicA.volume = _musicB.volume = 0f;
        }

        // ---------------------------------------------------------------- SFX

        /// <summary>Plays an effect by bank key. The level comes from the bank (important or normal); <paramref name="strength"/> below 1 is for a softer hit, not for mixing; <paramref name="semitones"/> shifts the note.</summary>
        public void PlaySfx(string key, float strength = 1f, float pitchJitter = 0f, float semitones = 0f)
        {
            var e = bank.Find(key);
            if (e == null || e.clips.Length == 0) return;
            float now = Time.unscaledTime;
            if (_lastPlayed.TryGetValue(key, out var last) && now - last < e.minInterval && now >= last) return;
            var clip = e.clips[e.clips.Length == 1 ? 0 : Random.Range(0, e.clips.Length)];
            if (clip == null) return;
            _lastPlayed[key] = now;
            int v = 0;                                       // a free voice, or the one that started first
            for (int i = 0; i < voices.Length; i++)
            {
                if (!voices[i].isPlaying) { v = i; break; }
                if (_voiceSince[i] < _voiceSince[v]) v = i;
            }
            _voiceSince[v] = now;
            var s = voices[v];
            float jitter = Mathf.Max(e.pitchJitter, pitchJitter);
            s.pitch = Mathf.Pow(2f, semitones / 12f) * (jitter > 0f ? 1f + Random.Range(-jitter, jitter) : 1f);
            s.volume = bank.Level(e) * Mathf.Clamp01(strength);
            s.clip = clip; s.Play();
        }

        /// <summary>A coin note: each coin of a combo sounds one step higher, up to the top of the ladder.</summary>
        public void PlayCoin(int combo = 0) => PlaySfx("coin", 1f, 0f, bank.coinSteps.Length > 0 ? bank.coinSteps[Mathf.Clamp(combo - 1, 0, bank.coinSteps.Length - 1)] : 0);
        public void PlayCrash() => PlaySfx("crash");
        public void PlayHeart() => PlaySfx("heart");
        public void PlayClick() => PlaySfx("click");
        public void PlayUpgrade() => PlaySfx("upgrade");

        public void PlayDraw()
        {
            if (_drawSource.isPlaying) return;
            var e = bank.Find("draw"); if (e == null || e.clips.Length == 0) return;
            _drawSource.clip = e.clips[Random.Range(0, e.clips.Length)];
            _drawSource.pitch = Random.Range(0.9f, 1.15f); _drawSource.volume = bank.Level(e);
            _drawSource.Play();
        }

        /// <summary>Engine on or off and how hard it works (0 to 1). The two loops are blended in Update.</summary>
        public void SetEngineRunning(bool running, float speedRatio)
        {
            _engineTarget = Mathf.Clamp01(speedRatio);
            if (running == _engineOn) return;
            _engineOn = running;
            if (running) { _engine01 = 0f; engineIdle.Play(); engineDrive.Play(); }
            else { engineIdle.Stop(); engineDrive.Stop(); }
        }

        private void TickEngine(float dt)
        {
            if (!_engineOn) return;
            _engine01 = Mathf.MoveTowards(_engine01, _engineTarget, dt * (_engineTarget > _engine01 ? 1.6f : 0.9f));
            float d = _engine01, v = bank.sfxVolume;
            engineIdle.volume = v * Mathf.Cos(d * Mathf.PI * 0.5f) * 0.8f; engineIdle.pitch = 0.9f + 0.5f * d;
            engineDrive.volume = v * Mathf.Sin(d * Mathf.PI * 0.5f); engineDrive.pitch = 0.75f + 0.65f * d;
        }

        // ---------------------------------------------------------------- Music

        /// <summary>Crossfades to the track for this key (a world id or "menu"). Same key again is a no-op.</summary>
        public void PlayMusic(string key, float fadeSeconds = 1.2f)
        {
            if (key == _musicKey) return;
            var clip = Resources.Load<AudioClip>(Root + "Music/" + key);
            if (clip == null) clip = Resources.Load<AudioClip>(Root + "Music/menu");   // unknown world: fall back to the menu loop
            if (clip == null) return;
            _musicKey = key;
            var next = _musicLive == _musicA ? _musicB : _musicA;
            next.clip = clip;
            next.volume = 0f;
            next.pitch = 1f;
            next.Play();
            _fadeFrom = _musicLive;
            _musicLive = next;
            _fade = 0f;
            _fadeSeconds = Mathf.Max(0.05f, fadeSeconds);
        }

        private AudioSource _fadeFrom;
        private float _fade = 1f, _fadeSeconds = 1f;

        /// <summary>Music is quieter while true (announcer talking, game over).</summary>
        public void DuckMusic(bool duck) => _duckTarget = duck ? bank.duckLevel : 1f;

        /// <summary>0 = normal, 1 = frenzy: music speeds up a little and gets brighter.</summary>
        public void SetMusicIntensity(float intensity01)
        {
            _pitchTarget = 1f + 0.08f * Mathf.Clamp01(intensity01);
        }

        public void StopMusic(float fadeSeconds = 0.6f)
        {
            _musicKey = "";
            _fadeFrom = _musicLive;
            _musicLive = null;
            _fade = 0f;
            _fadeSeconds = Mathf.Max(0.05f, fadeSeconds);
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            TickEngine(dt);
            if (_unduckAt > 0f && Time.unscaledTime >= _unduckAt) { _unduckAt = 0f; _duckTarget = 1f; }
            _duck = Mathf.MoveTowards(_duck, _duckTarget, dt * 2.5f);
            if (_fade < 1f)
            {
                _fade = Mathf.Min(1f, _fade + dt / _fadeSeconds);
                if (_fadeFrom != null) _fadeFrom.volume = MusicVolume * _duck * (1f - _fade);
                if (_fade >= 1f && _fadeFrom != null) { _fadeFrom.Stop(); _fadeFrom = null; }
            }
            if (_musicLive != null)
            {
                _musicLive.volume = MusicVolume * _duck * Mathf.Min(1f, _fade);
                _musicLive.pitch = Mathf.MoveTowards(_musicLive.pitch, _pitchTarget, dt * 0.2f);
            }
        }

        // ---------------------------------------------------------------- Robot announcer

        private AudioClip[] VoClips(string key)
        {
            if (_vo.TryGetValue(key, out var set)) return set;
            var list = new List<AudioClip>();
            for (int i = 0; i < 8; i++)
            {
                var c = Resources.Load<AudioClip>(Root + "VO/" + key + "_" + i);
                if (c == null) break;
                list.Add(c);
            }
            _vo[key] = set = list.ToArray();
            return set;
        }

        /// <summary>
        /// The robot says a line. A line is skipped while another one is playing unless <paramref name="important"/>, and the same
        /// line never repeats within <paramref name="cooldown"/> seconds, so the announcer stays a treat and not noise.
        /// </summary>
        public bool Say(string key, bool important = false, float cooldown = 9f)
        {
            float now = Time.unscaledTime;
            if (!important && now < _voBusyUntil) return false;
            if (_voLast.TryGetValue(key, out var last) && now - last < cooldown) return false;
            var set = VoClips(key);
            if (set.Length == 0) return false;
            int i = Random.Range(0, set.Length);
            if (set.Length > 1 && key == _lastVoKey && i == _lastVoIndex) i = (i + 1) % set.Length;
            _lastVoKey = key; _lastVoIndex = i;
            _voLast[key] = now;
            _voSource.Stop();
            _voSource.clip = set[i];
            _voSource.volume = bank.voiceVolume;
            _voSource.Play();
            _voBusyUntil = now + set[i].length + 0.4f;
            DuckMusic(true);
            _unduckAt = now + set[i].length + 0.2f;
            return true;
        }
    }
}
