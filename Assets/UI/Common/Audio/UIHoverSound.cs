using UnityEngine;
using UnityEngine.UIElements;
using Unity.Scripting.LifecycleManagement;

using Overboard.Audio;

namespace Overboard.UI.Common.Audio
{
    /// <summary>Plays the hover sound when the pointer moves over an enabled button, slider, dropdown or inactive tab header.</summary>
    [NoAutoStaticsCleanup]
    public static class UIHoverSound
    {
        // Moving inside one element raises many over events, so keep one sound per short interval.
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

            root.RegisterCallback<PointerOverEvent>(OnPointerOver);

            foreach (var tab in root.Query<Tab>().Build())
            {
                tab.tabHeader?.RegisterCallback<PointerOverEvent>(OnTabHeaderPointerOver);
            }
        }

        public static void Detach(VisualElement root)
        {
            if (root == null)
                return;

            root.UnregisterCallback<PointerOverEvent>(OnPointerOver);

            foreach (var tab in root.Query<Tab>().Build())
            {
                tab.tabHeader?.UnregisterCallback<PointerOverEvent>(OnTabHeaderPointerOver);
            }
        }

        private static void OnTabHeaderPointerOver(PointerOverEvent evt)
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
                    PlayHover();

                return;
            }
        }

        private static void OnPointerOver(PointerOverEvent evt)
        {
            if (!IsHoverTarget(evt.target as VisualElement))
                return;

            PlayHover();
        }

        private static void PlayHover()
        {
            float now = Time.unscaledTime;
            if (now - _lastPlayTime < MinInterval)
                return;

            _lastPlayTime = now;
            SoundEffectManager.Instance?.PlayHover();
        }

        private static bool IsHoverTarget(VisualElement element)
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
