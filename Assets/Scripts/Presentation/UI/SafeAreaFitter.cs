using UnityEngine;

namespace GreenFactory.Presentation
{
    /// <summary>
    /// Fits a RectTransform to Screen.safeArea with zero Update allocations.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform _rectTransform;
        private Rect _lastSafeArea;
        private int _lastWidth;
        private int _lastHeight;
        private ScreenOrientation _lastOrientation;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            ApplyIfChanged(force: true);
        }

        private void OnEnable()
        {
            ApplyIfChanged(force: true);
        }

        private void Update()
        {
            ApplyIfChanged(force: false);
        }

        private void ApplyIfChanged(bool force)
        {
            int width = Screen.width;
            int height = Screen.height;
            if (width <= 0 || height <= 0)
            {
                return;
            }

            Rect safeArea = Screen.safeArea;
            ScreenOrientation orientation = Screen.orientation;

            if (!force
                && safeArea == _lastSafeArea
                && width == _lastWidth
                && height == _lastHeight
                && orientation == _lastOrientation)
            {
                return;
            }

            _lastSafeArea = safeArea;
            _lastWidth = width;
            _lastHeight = height;
            _lastOrientation = orientation;

            Vector2 anchorMin = new Vector2(safeArea.xMin / width, safeArea.yMin / height);
            Vector2 anchorMax = new Vector2(safeArea.xMax / width, safeArea.yMax / height);

            _rectTransform.anchorMin = anchorMin;
            _rectTransform.anchorMax = anchorMax;
            _rectTransform.offsetMin = Vector2.zero;
            _rectTransform.offsetMax = Vector2.zero;
        }
    }
}
