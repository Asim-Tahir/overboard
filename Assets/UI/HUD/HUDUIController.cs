using UnityEngine;
using UnityEngine.UIElements;

using Overboard.Player;
using Overboard.Race;

namespace Overboard.UI.HUD
{
    [RequireComponent(typeof(PanelRenderer))]
    public class HUDUIController : MonoBehaviour
    {
        private const string PipClass = "lap-pip";
        private const string PipCurrentClass = "lap-pip-current";
        private const string PipCompletedClass = "lap-pip-completed";

        private PanelRenderer _panelRenderer;
        private Label _lapLabel;
        private VisualElement _lapPips;
        private VisualElement _progressFill;
        private Label _speedLabel;
        private PlayerSkateboardController _playerSkateboard;
        private int _displayedLap;
        private int _displayedTotal;
        private int _displayedSpeed;
        private bool _displayedFinished;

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

            _lapLabel = null;
            _lapPips = null;
            _progressFill = null;
            _speedLabel = null;
            _playerSkateboard = null;
            _displayedLap = 0;
            _displayedTotal = 0;
            _displayedSpeed = 0;
            _displayedFinished = false;
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            _lapLabel = root.Q<Label>("lapLabel");
            _lapPips = root.Q<VisualElement>("lapPips");
            _progressFill = root.Q<VisualElement>("lapProgressFill");
            _speedLabel = root.Q<Label>("speedLabel");
            _displayedLap = 0;
            _displayedTotal = 0;
            _displayedSpeed = 0;
            _displayedFinished = false;

            Refresh();
        }

        private void Update()
        {
            Refresh();
        }

        private void Refresh()
        {
            var raceManager = RaceManager.Instance;

            if (raceManager == null)
            {
                return;
            }

            int total = Mathf.Max(1, raceManager.LapsToFinish);
            int lap = Mathf.Clamp(raceManager.PlayerLaps + 1, 1, total);
            bool finished = raceManager.State == RaceState.Finished;

            if (lap != _displayedLap || total != _displayedTotal || finished != _displayedFinished)
            {
                _displayedLap = lap;
                _displayedTotal = total;
                _displayedFinished = finished;

                if (_lapLabel != null)
                {
                    _lapLabel.text = $"LAP {lap}/{total}";
                }

                UpdatePips(lap, total, finished);
            }

            if (_progressFill != null)
            {
                float progress = finished ? 1f : Mathf.Clamp01(raceManager.PlayerProgress);
                _progressFill.style.width = Length.Percent(progress * 100f);
            }

            RefreshSpeed();
        }

        private void RefreshSpeed()
        {
            if (_speedLabel == null)
            {
                return;
            }

            if (_playerSkateboard == null)
            {
                _playerSkateboard = FindAnyObjectByType<PlayerSkateboardController>();
            }

            int speedKmh = _playerSkateboard != null ? Mathf.RoundToInt(_playerSkateboard.Speed * 3.6f) : 0;

            if (speedKmh == _displayedSpeed)
            {
                return;
            }

            _displayedSpeed = speedKmh;
            _speedLabel.text = $"{speedKmh} km/h";
        }

        private void UpdatePips(int lap, int total, bool finished)
        {
            if (_lapPips == null)
            {
                return;
            }

            if (_lapPips.childCount != total)
            {
                _lapPips.Clear();

                for (int i = 0; i < total; i++)
                {
                    var pip = new VisualElement();
                    pip.AddToClassList(PipClass);
                    _lapPips.Add(pip);
                }
            }

            for (int i = 0; i < _lapPips.childCount; i++)
            {
                var pip = _lapPips[i];
                pip.EnableInClassList(PipCompletedClass, finished || i < lap - 1);
                pip.EnableInClassList(PipCurrentClass, !finished && i == lap - 1);
            }
        }
    }
}
