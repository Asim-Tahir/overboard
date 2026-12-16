using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

using Overboard.UI.Common.Animation;

namespace Overboard.UI.MainMenu
{
    [RequireComponent(typeof(PanelRenderer))]
    public class MainMenuUIController : MonoBehaviour
    {
        [SerializeField] private string _nextSceneName = "SelectionScene";

        private PanelRenderer _panelRenderer;
        private VisualElement _root;
        private VisualElement _howToPlayPanel;
        private VisualElement _howToPlayDialog;
        private Button _playButton;
        private Button _howToPlayButton;
        private Button _quitButton;
        private Button _closeHowToPlayButton;
        private Label _footerLabel;
        private int _lastUIVersion = -1;

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
        }

        private void OnEnable()
        {
            if (_panelRenderer != null)
            {
                _panelRenderer.RegisterUIReloadCallback(OnUIReload);
            }
        }

        private void OnDisable()
        {
            if (_panelRenderer != null)
            {
                _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            }

            Unwire();
            _lastUIVersion = -1;
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            if (version == _lastUIVersion && _root != null)
            {
                return;
            }

            _lastUIVersion = version;

            Unwire();
            Wire(root);

            if (_playButton != null)
            {
                _playButton.Focus();
            }
        }

        private void Wire(VisualElement root)
        {
            _root = root;

            _howToPlayPanel = root.Q<VisualElement>("howToPlayPanel");
            _howToPlayDialog = root.Q<VisualElement>("howToPlayDialog");
            _playButton = root.Q<Button>("playButton");
            _howToPlayButton = root.Q<Button>("howToPlayButton");
            _quitButton = root.Q<Button>("quitButton");
            _closeHowToPlayButton = root.Q<Button>("closeHowToPlayButton");
            _footerLabel = root.Q<Label>("footerLabel");

            if (_playButton != null)
            {
                _playButton.clicked += Play;
            }

            if (_howToPlayButton != null)
            {
                _howToPlayButton.clicked += ShowHowToPlay;
            }

            if (_quitButton != null)
            {
                _quitButton.clicked += Quit;
            }

            if (_closeHowToPlayButton != null)
            {
                _closeHowToPlayButton.clicked += HideHowToPlay;
            }

            root.RegisterCallback<KeyDownEvent>(OnKeyDown);

            if (_footerLabel != null)
            {
                _footerLabel.text = $"OVERBOARD - v{Application.version}";
            }
        }

        private void Unwire()
        {
            if (_playButton != null)
            {
                _playButton.clicked -= Play;
            }

            if (_howToPlayButton != null)
            {
                _howToPlayButton.clicked -= ShowHowToPlay;
            }

            if (_quitButton != null)
            {
                _quitButton.clicked -= Quit;
            }

            if (_closeHowToPlayButton != null)
            {
                _closeHowToPlayButton.clicked -= HideHowToPlay;
            }

            if (_root != null)
            {
                _root.UnregisterCallback<KeyDownEvent>(OnKeyDown);
            }

            _root = null;
            _howToPlayPanel = null;
            _howToPlayDialog = null;
            _playButton = null;
            _howToPlayButton = null;
            _quitButton = null;
            _closeHowToPlayButton = null;
            _footerLabel = null;
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode == KeyCode.Escape && IsHowToPlayVisible())
            {
                HideHowToPlay();
            }
        }

        private bool IsHowToPlayVisible()
        {
            return _howToPlayPanel != null && !_howToPlayPanel.ClassListContains("hidden");
        }

        public void Play()
        {
            SceneManager.LoadScene(_nextSceneName);
        }

        public void ShowHowToPlay()
        {
            if (_howToPlayPanel == null)
            {
                return;
            }

            _howToPlayPanel.RemoveFromClassList("hidden");
            UIShowAnimation.ShowWithPop(_howToPlayDialog);
            _closeHowToPlayButton?.Focus();
        }

        public void HideHowToPlay()
        {
            if (_howToPlayPanel == null)
            {
                return;
            }

            var overlay = _howToPlayPanel;
            UIShowAnimation.HideWithPop(_howToPlayDialog, () => overlay.AddToClassList("hidden"));
            _howToPlayButton?.Focus();
        }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
