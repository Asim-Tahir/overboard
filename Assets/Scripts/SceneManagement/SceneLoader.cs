using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Scripting.LifecycleManagement;

using Overboard.UI.Loading;

namespace Overboard.SceneManagement
{
    /// <summary>
    /// Entry point for scene transitions. Loads the target scene asynchronously
    /// behind the shared <see cref="LoadingUIController"/> instead of blocking the main
    /// thread with <c>SceneManager.LoadScene</c>.
    /// </summary>
    [NoAutoStaticsCleanup]
    public static class SceneLoader
    {
        private static LoadingUIController _loadingUIController;

        public static bool IsLoading => _loadingUIController != null && _loadingUIController.IsLoading;

        /// <summary>
        /// Starts an asynchronous transition to <paramref name="sceneName"/> and returns
        /// the underlying operation. The operation completes once the loading screen has
        /// activated the target scene. Returns null if a transition is already running or
        /// the scene could not be loaded.
        /// </summary>
        public static AsyncOperation LoadSceneAsync(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError($"[{nameof(SceneLoader)}] cannot load a scene without a name.");
                return null;
            }

            if (IsLoading)
            {
                return null;
            }

            if (_loadingUIController == null)
            {
                _loadingUIController = LoadingUIController.Create();
            }

            if (_loadingUIController == null)
            {
                // No loading UI available: fall back to a plain asynchronous load.
                return SceneManager.LoadSceneAsync(sceneName);
            }

            return _loadingUIController.Load(sceneName);
        }

        /// <summary>Fire-and-forget variant of <see cref="LoadSceneAsync"/>.</summary>
        public static void LoadScene(string sceneName)
        {
            LoadSceneAsync(sceneName);
        }
    }
}
