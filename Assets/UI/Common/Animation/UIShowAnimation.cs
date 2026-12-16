using UnityEngine.UIElements;

namespace Overboard.UI.Common.Animation
{
    /// <summary>Reveals an element that was hidden with the <c>.hidden</c> class, playing the <c>.pop-in</c> scale-up transition.</summary>
    public static class UIShowAnimation
    {
        private const string HiddenClass = "hidden";
        private const string PopInClass = "pop-in";
        private const string PopInStartClass = "pop-in-start";

        public static void ShowWithPop(VisualElement element)
        {
            if (element == null)
                return;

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
    }
}
