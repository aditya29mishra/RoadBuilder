using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// Every sound effect of the game as data: which clips a key plays, whether it is an important one, how much the pitch varies and how often it may repeat.
    /// Swap a clip here (for example for an ElevenLabs file) and no code changes. Asset: Resources/Audio/SoundBank.asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Road Builder/Sound Bank", fileName = "SoundBank")]
    public class SoundBankSO : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            public string key;
            [Tooltip("One is picked at random each time.")] public AudioClip[] clips = Array.Empty<AudioClip>();
            [Tooltip("Coins, rewards, hits and warnings: played at the important level instead of the normal one.")] public bool important;
            [Range(0f, 0.3f)] public float pitchJitter;
            [Tooltip("Seconds before the same key may sound again.")] public float minInterval = 0.03f;
        }

        public Entry[] entries = Array.Empty<Entry>();
        [Header("Engine (two loops, crossfaded by speed)")]
        public AudioClip engineIdle, engineDrive;
        [Header("Mix: one level per group, chosen by the owner")]
        [Range(0f, 1f)] public float musicVolume = 0.8f;
        [Range(0f, 1f), Tooltip("The announcer.")] public float voiceVolume = 0.6f;
        [Range(0f, 1f), Tooltip("Effects marked important: coins, rewards, hits, warnings.")] public float importantVolume = 0.6f;
        [Range(0f, 1f), Tooltip("All other effects, and the engine.")] public float sfxVolume = 0.4f;
        [Range(0f, 1f), Tooltip("Music level while the announcer talks.")] public float duckLevel = 0.5f;
        [Tooltip("Coin notes in semitones above the clip's own pitch: a run of coins climbs this ladder.")] public int[] coinSteps = { 0, 2, 4, 7, 9, 12 };

        private Dictionary<string, Entry> _byKey;
        public Entry Find(string key)
        {
            if (_byKey == null) { _byKey = new Dictionary<string, Entry>(); foreach (var e in entries) if (e != null && !string.IsNullOrEmpty(e.key)) _byKey[e.key] = e; }
            return key != null && _byKey.TryGetValue(key, out var found) ? found : null;
        }
        /// <summary>The level an effect plays at, before a softer landing or the like.</summary>
        public float Level(Entry e) { return e.important ? importantVolume : sfxVolume; }
        private void OnValidate() { _byKey = null; }
    }
}
