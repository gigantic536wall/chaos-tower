using UnityEngine;

namespace ChaosTower.UI.Widgets
{
    // Fits its RectTransform into Screen.safeArea (notches, rounded corners, iOS home bar). Applied by UIRoot when the
    // screen changes. A safe area that does not fit the screen (editor simulators) is ignored.
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        public void Apply()
        {
            var rect = (RectTransform)transform;
            Rect area = Screen.safeArea;
            float width = Mathf.Max(1, Screen.width);
            float height = Mathf.Max(1, Screen.height);
            bool fits = area.width > 0f && area.height > 0f && area.xMax <= width + 1f && area.yMax <= height + 1f;
            if (!fits)
                area = new Rect(0f, 0f, width, height);
            rect.anchorMin = new Vector2(area.xMin / width, area.yMin / height);
            rect.anchorMax = new Vector2(area.xMax / width, area.yMax / height);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
