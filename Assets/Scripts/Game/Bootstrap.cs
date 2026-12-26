using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RoadBuilderGame
{
    /// <summary>
    /// Lives alone in the Boot scene. Applies process-wide settings once, then loads the game scene in the background at once and never waits for a show.
    /// Services that must exist before the game (ads, analytics, cloud save) are initialised here later.
    /// </summary>
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private string firstScene = "Main";

        /// <summary>Raised when the game scene starts loading, with the operation, so a splash can show the real progress.</summary>
        public static event Action<AsyncOperation> Loading;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private void Start()
        {
            var before = Application.backgroundLoadingPriority;
            Application.backgroundLoadingPriority = UnityEngine.ThreadPriority.High;      // nothing else is running: a cold start must not get slower
            var load = SceneManager.LoadSceneAsync(firstScene);
            if (load == null) { Application.backgroundLoadingPriority = before; return; }      // Unity has already logged which scene is missing
            load.allowSceneActivation = true;
            load.completed += _ => Application.backgroundLoadingPriority = before;
            Loading?.Invoke(load);
        }
    }
}
