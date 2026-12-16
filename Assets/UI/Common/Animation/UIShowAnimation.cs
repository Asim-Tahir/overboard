using System;
using UnityEngine.UIElements;

namespace Overboard.UI.Common.Animation
{
    /// <summary>Plays the <c>.pop-in</c>/<c>.pop-out</c> scale transitions when showing or hiding an element with the <c>.hidden</c> class.</summary>
    public static class UIShowAnimation
    {
        private const string HiddenClass = "hidden";
        private const string PopInClass = "pop-in";
        private const string PopInStartClass = "pop-in-start";
        private const string PopOutClass = "pop-out";
        private const string PopOutEndClass = "pop-out-end";
        private const long PopOutDurationMs = 160;

        public static void ShowWithPop(VisualElement element)
        {
            if (element == null)
                return;

            element.RemoveFromClassList(PopOutClass);
            element.RemoveFromClassList(PopOutEndClass);
            element.RemoveFromClassList(HiddenClass);
            element.AddToClassList(PopInClass);

            if (element.panel == null)
            {
                element.RemoveFromClassList(PopInStartClass);
                return;
            }

            element.AddToClassList(PopInStartClass);
            element.schedule.Execute(() => element.RemoveFromClassList(PopInStartClass)).ExecuteLater(0);
        }

        /// <summary>Plays the scale-down transition, then hides the element and invokes <paramref name="onComplete"/>.</summary>
        public static void HideWithPop(VisualElement element, Action onComplete = null)
        {
            if (element == null)
            {
                onComplete?.Invoke();
                return;
            }

            element.RemoveFromClassList(PopInClass);
            element.RemoveFromClassList(PopInStartClass);

            if (element.panel == null || element.ClassListContains(HiddenClass))
            {
                element.AddToClassList(HiddenClass);
                onComplete?.Invoke();
                return;
            }

            element.AddToClassList(PopOutClass);
            element.schedule.Execute(() => element.AddToClassList(PopOutEndClass)).ExecuteLater(0);
            element.schedule.Execute(() =>
            {
                if (!element.ClassListContains(PopOutEndClass))
                    return;

                element.RemoveFromClassList(PopOutClass);
                element.RemoveFromClassList(PopOutEndClass);
                element.AddToClassList(HiddenClass);
                onComplete?.Invoke();
            }).ExecuteLater(PopOutDurationMs);
        }
    }
}
