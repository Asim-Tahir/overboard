using UnityEngine.UIElements;

namespace Overboard.UI.Extensions
{
    /// <summary>Small text helpers shared by the UI controllers.</summary>
    public static class TextElementExtensions
    {
        /// <summary>Sets the text only when both the element and the text are present.</summary>
        public static void SetText(this TextElement element, string text)
        {
            if (element != null && !string.IsNullOrEmpty(text))
            {
                element.text = text;
            }
        }
    }
}
