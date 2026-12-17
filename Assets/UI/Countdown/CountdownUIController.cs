using UnityEngine;
using UnityEngine.UIElements;

namespace Overboard.UI.Countdown
{
    [RequireComponent(typeof(PanelRenderer))]
    public class CountdownUIController : MonoBehaviour
    {
        private PanelRenderer _panelRenderer;
        private VisualElement _panel;
        private Label _label;
        private bool _panelVisible = false;
        private string _countdownValue = string.Empty;
        private float _countdownPop = 1f;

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

            ClearCountdown();
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            _panel = root.Q<VisualElement>("countdownPanel");
            _label = root.Q<Label>("countdownLabel");

            if (_label != null)
            {
                _label.text = _countdownValue;
                ApplyPop();
            }

            ApplyPanelVisibility();
        }

        public void SetPanelVisible(bool visible)
        {
            _panelVisible = visible;
            ApplyPanelVisibility();
        }

        public void SetCountdownValue(int value)
        {
            SetCountdownText(value.ToString());
        }

        public void SetCountdownText(string value)
        {
            _countdownValue = value;
            _countdownPop = 1.5f;

            if (_label != null)
            {
                _label.text = _countdownValue;
                ApplyPop();
            }
        }

        public void SetCountdownProgress(float progress)
        {
            _countdownPop = Mathf.Lerp(1.5f, 1f, Mathf.Clamp01(progress));
            ApplyPop();
        }

        public void ResetCountdownValue()
        {
            _countdownValue = string.Empty;
            _countdownPop = 1f;

            if (_label != null)
            {
                _label.text = string.Empty;
                ApplyPop();
            }
        }

        public void ClearCountdown()
        {
            ResetCountdownValue();
            SetPanelVisible(false);
        }

        private void ApplyPop()
        {
            if (_label != null)
            {
                _label.style.scale = new Scale(new Vector2(_countdownPop, _countdownPop));
            }
        }

        private void ApplyPanelVisibility()
        {
            if (_panel != null)
            {
                _panel.style.display = _panelVisible ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
    }
}
