using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI
{
    public static class UIElementUtils
    {
        /// <summary>
        /// Returns the cursor anchor in <paramref name="element"/>'s parent-local space, for
        /// assigning to `style.left` / `style.top`. The element is expected to anchor itself centered-below
        /// that point via the USS `translate: -50% 0`, so this method never needs to read the
        /// element's size for the anchor itself. When <paramref name="clampToBounds"/> is true the
        /// point is clamped (using the element's measured size) so the box stays within
        /// <paramref name="root"/>.
        /// </summary>
        public static Vector2 GetAnchorPosition(Vector2 panelMousePosition, VisualElement element, VisualElement root, bool clampToBounds)
        {
            Vector2 point = panelMousePosition;
            if (clampToBounds)
            {
                float halfWidth = element.resolvedStyle.width / 2f;
                float height = element.resolvedStyle.height;
                Rect bounds = root.worldBound;
                point.x = Mathf.Clamp(point.x, bounds.xMin + halfWidth, bounds.xMax - halfWidth);
                point.y = Mathf.Clamp(point.y, bounds.yMin, bounds.yMax - height);
            }

            return element.parent.WorldToLocal(point);
        }
    }
}
