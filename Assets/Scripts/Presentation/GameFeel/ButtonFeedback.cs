using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GreenFactory.Presentation
{
    /// <summary>
    /// GF-29 tactile scale feedback for UI buttons, tabs, and toggles.
    /// </summary>
    public sealed class ButtonFeedback : MonoBehaviour,
        IPointerDownHandler,
        IPointerUpHandler,
        IPointerExitHandler,
        ICancelHandler
    {
        [SerializeField] private float _pressedScale = 0.9f;
        [SerializeField] private float _pressDurationSeconds = 0.08f;
        [SerializeField] private float _releaseDurationSeconds = 0.15f;

        private Selectable _selectable;
        private Vector3 _originalScale;
        private Tween _scaleTween;
        private bool _isPressed;
        private bool _hasCapturedScale;

        private void Awake()
        {
            _selectable = GetComponent<Selectable>();
            CaptureOriginalScale();
        }

        private void OnDisable()
        {
            _isPressed = false;
            _scaleTween?.Kill();
            if (_hasCapturedScale)
            {
                transform.localScale = _originalScale;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_selectable != null && !_selectable.IsInteractable())
            {
                return;
            }

            CaptureOriginalScale();
            _isPressed = true;
            PlayScaleTween(_originalScale * _pressedScale, _pressDurationSeconds, Ease.InQuad);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ReleaseToOriginal();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ReleaseToOriginal();
        }

        public void OnCancel(BaseEventData eventData)
        {
            ReleaseToOriginal();
        }

        private void ReleaseToOriginal()
        {
            if (!_isPressed)
            {
                return;
            }

            _isPressed = false;
            PlayScaleTween(_originalScale, _releaseDurationSeconds, Ease.OutBack);
        }

        private void PlayScaleTween(Vector3 targetScale, float durationSeconds, Ease ease)
        {
            _scaleTween?.Kill();
            _scaleTween = transform.DOScale(targetScale, durationSeconds)
                .SetEase(ease)
                .SetUpdate(true)
                .SetLink(gameObject)
                .OnKill(() => _scaleTween = null);
        }

        private void CaptureOriginalScale()
        {
            if (_hasCapturedScale)
            {
                return;
            }

            _originalScale = transform.localScale;
            _hasCapturedScale = true;
        }
    }
}
