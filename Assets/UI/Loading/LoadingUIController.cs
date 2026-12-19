using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

using Overboard.Localization;

namespace Overboard.UI.Loading
{
    /// <summary>
    /// Persistent loading screen. Builds its own UI panel the first time a scene
    /// transition starts, survives scene changes via <see cref="Object.DontDestroyOnLoad"/>,
    /// and shows load progress until the target scene has activated.
    /// </summary>
    public class LoadingUIController : MonoBehaviour
    {
        private const string VISUAL_TREE_PATH = "UI/Loading/Loading";
        private const string PANEL_SETTINGS_PATH = "UI/Common/PanelSettings";

        // LoadSceneAsync stops reporting progress at 0.9 while activation is held.
        private const float SCENE_ACTIVATION_PROGRESS = 0.9f;

        // Avoids flashing the screen on fast (cached) loads.
        private const float MINIMUM_DISPLAY_SECONDS = 0.4f;

        private const float FADE_OUT_SECONDS = 0.3f;

        // Draw above every scene panel.
        private const int SORTING_ORDER = 1000;

        private const string HIDDEN_CLASS = "hidden";
        private const string FADE_OUT_CLASS = "loading-overlay-fade";

        private PanelRenderer _panelRenderer;
        private VisualElement _overlay;
        private ProgressBar _progressBar;
        private Label _percentLabel;
        private Label _titleLabel;
        private bool _isLoading;

        public bool IsLoading => _isLoading;

        public static LoadingUIController Create()
        {
            var panelSettings = Resources.Load<PanelSettings>(PANEL_SETTINGS_PATH);
            var visualTree = Resources.Load<VisualTreeAsset>(VISUAL_TREE_PATH);

            if (panelSettings == null || visualTree == null)
            {
                Debug.LogError(
                    $"[{nameof(LoadingUIController)}] missing loading UI assets. Expected Resources/\"{PANEL_SETTINGS_PATH}\" and Resources/\"{VISUAL_TREE_PATH}\".",
                    null);
                return null;
            }

            var root = new GameObject(nameof(LoadingUIController));
            root.SetActive(false);
            DontDestroyOnLoad(root);

            var panelRenderer = root.AddComponent<PanelRenderer>();
            panelRenderer.panelSettings = panelSettings;
            panelRenderer.visualTreeAsset = visualTree;
            panelRenderer.sortingOrder = SORTING_ORDER;

            var loadingUIController = root.AddComponent<LoadingUIController>();

            root.SetActive(true);

            return loadingUIController;
        }

        private void OnEnable()
        {
            L10n.Initialize();
            L10n.LocaleChanged += ApplyLocalization;

            _panelRenderer = GetComponent<PanelRenderer>();

            if (_panelRenderer != null)
            {
                _panelRenderer.RegisterUIReloadCallback(OnUIReload);
            }
        }

        private void OnDisable()
        {
            L10n.LocaleChanged -= ApplyLocalization;

            if (_panelRenderer != null)
            {
                _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            }
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            _overlay = root.Q<VisualElement>("loadingOverlay");
            _progressBar = root.Q<ProgressBar>("loadingProgressBar");
            _percentLabel = root.Q<Label>("loadingPercentLabel");
            _titleLabel = root.Q<Label>("loadingTitleLabel");

            ApplyLocalization();
        }

        private void ApplyLocalization()
        {
            if (_titleLabel == null)
            {
                return;
            }

            string title = L10n.Get("loading.title");
            if (!string.IsNullOrEmpty(title))
            {
                _titleLabel.text = title;
            }
        }

        /// <summary>
        /// Starts loading <paramref name="sceneName"/> behind the loading screen and
        /// returns the scene operation, or null if a load is already running or the
        /// scene could not be loaded.
        /// </summary>
        public AsyncOperation Load(string sceneName)
        {
            if (_isLoading)
            {
                return null;
            }

            AsyncOperation operation = null;

            try
            {
                operation = SceneManager.LoadSceneAsync(sceneName);
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception);
            }

            if (operation == null)
            {
                Debug.LogError($"[{nameof(LoadingUIController)}] could not load scene \"{sceneName}\". Check that it is added to Build Settings.");
                return null;
            }

            _isLoading = true;

            // Hold activation so the loading screen can show progress instead of freezing.
            operation.allowSceneActivation = false;

            StartCoroutine(ShowProgressAndActivate(operation));

            return operation;
        }

        private IEnumerator ShowProgressAndActivate(AsyncOperation operation)
        {
            float startedAt = Time.realtimeSinceStartup;

            // The panel tree may not be built until the next update after creation.
            for (int attempts = 0; _overlay == null; attempts++)
            {
                if (attempts > 5)
                {
                    Debug.LogWarning($"[{nameof(LoadingUIController)}] loading UI did not become available; activating the scene without it.");
                    operation.allowSceneActivation = true;

                    while (!operation.isDone)
                    {
                        yield return null;
                    }

                    _isLoading = false;
                    yield break;
                }

                yield return null;
            }

            _overlay.RemoveFromClassList(HIDDEN_CLASS);
            _overlay.RemoveFromClassList(FADE_OUT_CLASS);
            SetProgress(0f);

            while (operation.progress < SCENE_ACTIVATION_PROGRESS - 0.001f)
            {
                SetProgress(operation.progress / SCENE_ACTIVATION_PROGRESS);
                yield return null;
            }

            SetProgress(1f);

            while (Time.realtimeSinceStartup - startedAt < MINIMUM_DISPLAY_SECONDS)
            {
                yield return null;
            }

            operation.allowSceneActivation = true;

            while (!operation.isDone)
            {
                yield return null;
            }

            // Let the new scene's first frames (spawning, shader compilation) finish behind the screen.
            yield return null;
            yield return null;

            _overlay.AddToClassList(FADE_OUT_CLASS);
            yield return new WaitForSecondsRealtime(FADE_OUT_SECONDS);

            Hide();
            _isLoading = false;
        }

        private void SetProgress(float progress)
        {
            progress = Mathf.Clamp01(progress);

            if (_progressBar != null)
            {
                _progressBar.value = progress * 100f;
            }

            if (_percentLabel != null)
            {
                _percentLabel.text = $"{Mathf.RoundToInt(progress * 100f)}%";
            }
        }

        private void Hide()
        {
            if (_overlay == null)
            {
                return;
            }

            _overlay.RemoveFromClassList(FADE_OUT_CLASS);
            _overlay.AddToClassList(HIDDEN_CLASS);
        }
    }
}
