using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// The held start of a run: how long the car waits before it is let go, and the one moment it is released. Timing only: plain numbers, no scene objects.
    /// The manager ticks it with scaled time (so a pause stops it) and does the holding and releasing.
    /// </summary>
    public sealed class RunIntro
    {
        /// <summary>Longest step one frame may count: the hitch of building a run must not eat the hold.</summary>
        public const float MaxStep = 1f / 15f;

        /// <summary>The car is waiting for its release.</summary>
        public bool Held { get; private set; }
        /// <summary>This hold is announced (READY): only the long one, from a menu.</summary>
        public bool Announced { get; private set; }
        public float Seconds { get; private set; }
        public float Elapsed { get; private set; }
        public float Progress01 => Seconds > 0f ? Mathf.Clamp01(Elapsed / Seconds) : 1f;

        /// <summary>Starts the hold. A retry or a revive comes from the result screen: short. A run rebuilt while racing (cheat panel) is not held. Everything else is a menu: long.</summary>
        public void Begin(ScreenState from, float menuSeconds, float retrySeconds)
        {
            Seconds = Mathf.Max(0f, from == ScreenState.Playing ? 0f : from == ScreenState.GameOver ? retrySeconds : menuSeconds);
            Announced = Seconds > 0f && from != ScreenState.GameOver;
            Elapsed = 0f; Held = true;
        }

        /// <summary>Call every racing frame. True exactly once, on the frame the car must be released.</summary>
        public bool Tick(float dt)
        {
            if (!Held) return false;
            Elapsed += Mathf.Clamp(dt, 0f, MaxStep);
            if (Elapsed < Seconds) return false;
            Held = false; return true;
        }

        /// <summary>The run ended before the release (quit, game over): nothing will be released any more.</summary>
        public void Cancel() { Held = false; Announced = false; }
    }
}
