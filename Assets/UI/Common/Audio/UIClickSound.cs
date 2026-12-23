using UnityEngine;
using UnityEngine.UIElements;
using Unity.Scripting.LifecycleManagement;

using Overboard.Audio;

namespace Overboard.UI.Common.Audio
{
    /// <summary>Plays the click sound when an enabled button, slider, dropdown or inactive tab header is clicked.</summary>
    [NoAutoStaticsCleanup]
    public static class UIClickSound
    {
        // A pointer press can raise more than one click event, so keep one sound per short interval.
        private const float MinInterval = 0.05f;

        private static float _lastPlayTime = float.NegativeInfinity;

        public static void Attach(VisualElement root)
        {
            if (root == null)
            {
                return;
            }

            // Statics survive between play sessions when domain reload is disabled, so start fresh.
            _lastPlayTime = float.NegativeInfinity;

            root.RegisterCallback<ClickEvent>(OnClick);

            foreach (var tab in root.Query<Tab>().Build())
            {
                tab.tabHeader?.RegisterCallback<ClickEvent>(OnTabHeaderClick);
            }
        }

        public static void Detach(VisualElement root)
        {
            if (root == null)
                return;

            root.UnregisterCallback<ClickEvent>(OnClick);

            foreach (var tab in root.Query<Tab>().Build())
            {
                tab.tabHeader?.UnregisterCallback<ClickEvent>(OnTabHeaderClick);
            }
        }

        private static void OnTabHeaderClick(ClickEvent evt)
        {
            var tabHeader = evt.currentTarget as VisualElement;
            var tabView = tabHeader?.GetFirstAncestorOfType<TabView>();
            if (tabView == null)
                return;

            foreach (var tab in tabView.Query<Tab>().Build())
            {
                if (tab.tabHeader != tabHeader)
                    continue;

                if (tab != tabView.activeTab)
                    PlayClick();

                return;
            }
        }

        private static void OnClick(ClickEvent evt)
        {
            if (!IsClickTarget(evt.target as VisualElement))
                return;

            PlayClick();
        }

        private static void PlayClick()
        {
            float now = Time.unscaledTime;
            if (now - _lastPlayTime < MinInterval)
                return;

            _lastPlayTime = now;
            SoundEffectManager.Instance?.PlayClick();
        }

        private static bool IsClickTarget(VisualElement element)
        {
            while (element != null)
            {
                if (element is Button or Slider or DropdownField)
                    return element.enabledSelf;

                element = element.parent;
            }

            return false;
        }
    }
}
