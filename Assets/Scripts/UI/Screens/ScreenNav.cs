using System;
using UnityEngine;

namespace RoadBuilderGame.UI
{
    /// <summary>Something that can hide the whole screen for a moment.</summary>
    public interface IScreenWipe
    {
        /// <summary>Hides the screen, runs the action behind the cover, then shows the screen again. Ignored while already covering.</summary>
        void Cover(Action whenCovered);
    }

    /// <summary>
    /// The one door between full screens: buttons that change the screen call <see cref="Go"/>, and the change happens behind the wipe.
    /// Without a wipe (tests, a bare scene) the action runs at once. Retry and popups do not come through here.
    /// </summary>
    public static class ScreenNav
    {
        private static IScreenWipe _wipe;

        /// <summary>True while the action runs behind the cover: screens then switch without their own fade.</summary>
        public static bool Covered { get; internal set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { _wipe = null; Covered = false; }

        public static void Register(IScreenWipe wipe) { _wipe = wipe; }
        public static void Unregister(IScreenWipe wipe) { if (ReferenceEquals(_wipe, wipe)) _wipe = null; }

        public static void Go(Action change)
        {
            if (change == null) return;
            if (_wipe != null) _wipe.Cover(change); else change();
        }
    }
}
