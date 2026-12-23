using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

using Overboard.Localization;
using Overboard.Player;
using Overboard.Race;
using Overboard.UI.Settings;
using Overboard.UI.Common.Audio;

namespace Overboard.UI.HUD
{
    [RequireComponent(typeof(PanelRenderer))]
    public class HUDUIController : MonoBehaviour
    {
        private const string PIP_CLASS = "lap-pip";
        private const string PIP_CURRENT_CLASS = "lap-pip-current";
        private const string PIP_COMPLETED_CLASS = "lap-pip-completed";

        private const string RANKING_ROW_CLASS = "ranking-row";
        private const string RANKING_ROW_PLAYER_CLASS = "ranking-row-player";
        private const string RANKING_ROW_HEADER_CLASS = "ranking-row-header";
        private const string RANKING_RANK_CLASS = "ranking-rank";
        private const string RANKING_NAME_CLASS = "ranking-name";
        private const string RANKING_LAP_CLASS = "ranking-lap";
        private const string RANKING_TRACK_CLASS = "ranking-track";
        private const string RANKING_FILL_CLASS = "ranking-fill";
        private const string RANKING_ROW_RANK_CHANGED_CLASS = "ranking-row-rank-changed";
        private const string RANKING_ROW_REORDERING_CLASS = "ranking-row-reordering";
        private const long RANK_FLASH_DURATION_MS = 450;
        private const long REORDER_DURATION_MS = 400;

        private sealed class RankingRow
        {
            public (bool IsPlayer, string Name) Key;
            public VisualElement Root;
            public Label Rank;
            public Label Name;
            public Label Lap;
            public VisualElement Fill;
            public int LastRank;
            public int DisplayedLaps;
            public bool DisplayedFinished;
            public int DisplayedProgress;
            public float PreviousY;
            public IVisualElementScheduledItem FlashSchedule;
        }

        public VisualElement Root { get; private set; }

        private PanelRenderer _panelRenderer;
        private Label _lapLabel;
        private Label _speedTitleLabel;
        private Label _rankingsTitleLabel;
        private VisualElement _lapPips;
        private VisualElement _progressFill;
        private Label _speedLabel;
        private Button _settingsButton;
        private PlayerSkateboardController _playerSkateboard;
        private int _lastUIVersion = -1;
        private int _displayedLap;
        private int _displayedTotal;
        private int _displayedSpeed;
        private bool _displayedFinished;

        private VisualElement _rankingRows;
        private readonly List<RankingRow> _rankingRowElements = new();
        private readonly Dictionary<(bool IsPlayer, string Name), RankingRow> _rankingRowsByKey = new();

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
        }

        private void OnEnable()
        {
            L10n.Initialize();
            L10n.LocaleChanged += OnLocaleChanged;

            if (_panelRenderer != null)
            {
                _panelRenderer.RegisterUIReloadCallback(OnUIReload);
            }
        }

        private void OnDisable()
        {
            L10n.LocaleChanged -= OnLocaleChanged;

            if (_panelRenderer != null)
            {
                _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            }

            Root = null;
            _lastUIVersion = -1;
            _lapLabel = null;
            _lapPips = null;
            _progressFill = null;
            _speedLabel = null;
            UnwireSettingsButton();
            _playerSkateboard = null;
            _rankingRows = null;
            _rankingRowElements.Clear();
            _rankingRowsByKey.Clear();
            _displayedLap = 0;
            _displayedTotal = 0;
            _displayedSpeed = 0;
            _displayedFinished = false;
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            if (version == _lastUIVersion && Root != null)
            {
                return;
            }

            _lastUIVersion = version;

            UIHoverSound.Detach(Root);
            UIClickSound.Detach(Root);
            Root = root;
            UIHoverSound.Attach(Root);
            UIClickSound.Attach(Root);
            UnwireSettingsButton();

            _settingsButton = root.Q<Button>("settingsButton");
            if (_settingsButton != null)
            {
                _settingsButton.clicked += OpenSettings;
            }

            _lapLabel = root.Q<Label>("lapLabel");
            _speedTitleLabel = root.Q<Label>("speedTitleLabel");
            _rankingsTitleLabel = root.Q<Label>("rankingsTitleLabel");
            _lapPips = root.Q<VisualElement>("lapPips");
            _progressFill = root.Q<VisualElement>("lapProgressFill");
            _speedLabel = root.Q<Label>("speedLabel");
            _rankingRows = root.Q<VisualElement>("rankingRows");
            _rankingRowElements.Clear();
            _rankingRowsByKey.Clear();
            _displayedLap = 0;
            _displayedTotal = 0;
            _displayedSpeed = 0;
            _displayedFinished = false;

            ApplyLocalization();
            Refresh();
        }

        private void UnwireSettingsButton()
        {
            if (_settingsButton == null)
            {
                return;
            }

            _settingsButton.clicked -= OpenSettings;
            _settingsButton = null;
        }

        /// <summary>Opens the shared settings overlay and pauses the race while it is visible.</summary>
        public void OpenSettings()
        {
            SettingsUIController.Open(_settingsButton, true);
        }

        private void OnLocaleChanged()
        {
            ApplyLocalization();

            // Force the dynamic labels to re-render with the new language.
            _displayedLap = 0;
            _displayedTotal = 0;
            _displayedSpeed = -1;
            _displayedFinished = false;
            foreach (var row in _rankingRowElements)
            {
                row.DisplayedLaps = -1;
                row.DisplayedFinished = false;
            }

            Refresh();
        }

        private void ApplyLocalization()
        {
            if (_speedTitleLabel != null)
            {
                _speedTitleLabel.text = L10n.Get("hud.speed");
            }

            if (_rankingsTitleLabel != null)
            {
                _rankingsTitleLabel.text = L10n.Get("hud.rankings");
            }

            if (_settingsButton != null)
            {
                _settingsButton.tooltip = L10n.Get("menu.settings");
            }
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
                    _lapLabel.text = L10n.Get("hud.lap", new { lap, total });
                }

                UpdatePips(lap, total, finished);
            }

            if (_progressFill != null)
            {
                float progress = finished ? 1f : Mathf.Clamp01(raceManager.PlayerProgress);
                _progressFill.style.width = Length.Percent(progress * 100f);
            }

            RefreshSpeed();
            RefreshRanking(raceManager);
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

            int speed = _playerSkateboard != null ? Mathf.RoundToInt(_playerSkateboard.Speed) : 0;

            if (speed == _displayedSpeed)
            {
                return;
            }

            _displayedSpeed = speed;
            _speedLabel.text = L10n.Get("hud.speedUnit", new { speed });
        }

        /// <summary>
        /// Keeps one row per racer (keyed by name), reorders the existing rows to match the
        /// rankings, and flashes a row whenever its rank changes.
        /// </summary>
        private void RefreshRanking(RaceManager raceManager)
        {
            if (_rankingRows == null)
            {
                return;
            }

            var rankings = raceManager.Rankings;
            int totalLaps = Mathf.Max(1, raceManager.LapsToFinish);

            // Remember where every row currently sits so a moved row can animate from there.
            foreach (var row in _rankingRowElements)
            {
                row.PreviousY = row.Root.parent == _rankingRows ? row.Root.layout.y : float.NaN;
            }

            for (int i = _rankingRowElements.Count - 1; i >= 0; i--)
            {
                var row = _rankingRowElements[i];

                if (IndexOfRacer(rankings, row.Key) >= 0)
                {
                    continue;
                }

                row.FlashSchedule?.Pause();
                row.Root.RemoveFromHierarchy();
                _rankingRowsByKey.Remove(row.Key);
                _rankingRowElements.RemoveAt(i);
            }

            for (int i = 0; i < rankings.Count; i++)
            {
                var ranking = rankings[i];
                (bool IsPlayer, string Name) key = GetRacerKey(ranking);
                var row = FindRow(key) ?? CreateRow(ranking, key);

                UpdateRow(row, ranking, i + 1, totalLaps);

                if (_rankingRows.IndexOf(row.Root) != i)
                {
                    bool hadPosition = !float.IsNaN(row.PreviousY);
                    row.Root.RemoveFromHierarchy();
                    _rankingRows.Insert(i, row.Root);

                    if (hadPosition)
                    {
                        SlideIntoRank(row);
                    }
                }
            }
        }

        private static (bool IsPlayer, string Name) GetRacerKey(RaceRanking ranking)
        {
            return (ranking.IsPlayer, ranking.Name);
        }

        private static int IndexOfRacer(IReadOnlyList<RaceRanking> rankings, (bool IsPlayer, string Name) key)
        {
            for (int i = 0; i < rankings.Count; i++)
            {
                if (GetRacerKey(rankings[i]) == key)
                {
                    return i;
                }
            }

            return -1;
        }

        private RankingRow FindRow((bool IsPlayer, string Name) key)
        {
            return _rankingRowsByKey.TryGetValue(key, out var row) ? row : null;
        }

        private RankingRow CreateRow(RaceRanking ranking, (bool IsPlayer, string Name) key)
        {
            var root = new VisualElement();
            root.AddToClassList(RANKING_ROW_CLASS);

            if (ranking.IsPlayer)
            {
                root.AddToClassList(RANKING_ROW_PLAYER_CLASS);
            }

            var header = new VisualElement();
            header.AddToClassList(RANKING_ROW_HEADER_CLASS);

            var rank = new Label();
            rank.AddToClassList(RANKING_RANK_CLASS);

            var name = new Label(ranking.Name);
            name.AddToClassList(RANKING_NAME_CLASS);

            var lap = new Label();
            lap.AddToClassList(RANKING_LAP_CLASS);

            if (ranking.IsPlayer)
            {
                // The player's own lap count already lives in the top-left HUD panel.
                lap.style.display = DisplayStyle.None;
            }

            header.Add(rank);
            header.Add(name);
            header.Add(lap);

            var track = new VisualElement();
            track.AddToClassList(RANKING_TRACK_CLASS);

            var fill = new VisualElement();
            fill.AddToClassList(RANKING_FILL_CLASS);
            track.Add(fill);

            root.Add(header);
            root.Add(track);

            var row = new RankingRow
            {
                Key = key,
                Root = root,
                Rank = rank,
                Name = name,
                Lap = lap,
                Fill = fill,
                DisplayedLaps = -1,
                DisplayedProgress = -1
            };

            _rankingRowElements.Add(row);
            _rankingRowsByKey[key] = row;
            return row;
        }

        private void UpdateRow(RankingRow row, RaceRanking ranking, int rank, int totalLaps)
        {
            row.Rank.text = rank.ToString();

            if (row.DisplayedLaps != ranking.Laps || row.DisplayedFinished != ranking.Finished)
            {
                row.DisplayedLaps = ranking.Laps;
                row.DisplayedFinished = ranking.Finished;
                row.Lap.text = ranking.Finished
                    ? L10n.Get("hud.finished")
                    : L10n.Get("hud.lapShort", new { lap = Mathf.Clamp(ranking.Laps + 1, 1, totalLaps), total = totalLaps });
            }

            float raceProgress = ranking.Finished ? 1f : Mathf.Clamp01(ranking.TotalProgress / totalLaps);
            int percent = Mathf.RoundToInt(raceProgress * 100f);

            if (percent != row.DisplayedProgress)
            {
                row.DisplayedProgress = percent;
                row.Fill.style.width = Length.Percent(percent);
            }

            if (row.LastRank != 0 && row.LastRank != rank)
            {
                FlashRankChange(row);
            }

            row.LastRank = rank;
        }

        private void FlashRankChange(RankingRow row)
        {
            row.FlashSchedule?.Pause();
            row.Root.AddToClassList(RANKING_ROW_RANK_CHANGED_CLASS);
            row.FlashSchedule = row.Root
                .schedule
                .Execute(() => row.Root.RemoveFromClassList(RANKING_ROW_RANK_CHANGED_CLASS))
                .StartingIn(RANK_FLASH_DURATION_MS);
        }

        /// <summary>
        /// FLIP-style slide: pin the row at its previous slot, then let the USS
        /// transition move it into its new one once the new layout is known.
        /// </summary>
        private void SlideIntoRank(RankingRow row)
        {
            float previousY = row.PreviousY;

            row.Root.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);

            void OnGeometryChanged(GeometryChangedEvent evt)
            {
                row.Root.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);

                float offset = previousY - row.Root.layout.y;

                if (Mathf.Abs(offset) < 0.5f)
                {
                    return;
                }

                row.Root.style.translate = new Translate(0f, offset);
                row.Root.schedule.Execute(() => ReleaseReorder(row)).ExecuteLater(16);
            }
        }

        private void ReleaseReorder(RankingRow row)
        {
            row.Root.AddToClassList(RANKING_ROW_REORDERING_CLASS);
            row.Root.style.translate = new Translate(0f, 0f);
            row.Root
                .schedule
                .Execute(() => row.Root.RemoveFromClassList(RANKING_ROW_REORDERING_CLASS))
                .StartingIn(REORDER_DURATION_MS);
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
                    pip.AddToClassList(PIP_CLASS);
                    _lapPips.Add(pip);
                }
            }

            for (int i = 0; i < _lapPips.childCount; i++)
            {
                var pip = _lapPips[i];
                pip.EnableInClassList(PIP_COMPLETED_CLASS, finished || i < lap - 1);
                pip.EnableInClassList(PIP_CURRENT_CLASS, !finished && i == lap - 1);
            }
        }
    }
}
