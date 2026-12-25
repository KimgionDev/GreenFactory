using DG.Tweening;
using GreenFactory.Application;
using GreenFactory.Domain;
using UnityEngine;

namespace GreenFactory.Components
{
    public sealed class BinView : MonoBehaviour
    {
        [SerializeField] private TrashCategory _category;
        [SerializeField] private BoxCollider2D _collider;
        [SerializeField] private Transform _visualRoot;
        [SerializeField] private SpriteRenderer _visualRenderer;
        [SerializeField] private GameObject _hoverHighlight;
        [SerializeField] private GameObject _warningBadge;
        [SerializeField] private GameObject _fullBadge;
        [SerializeField] private Sprite[] _frames;

        private ConveyorFeelSettings _feelSettings = ConveyorFeelSettings.CreateDefault();
        private Tween _feedbackTween;
        private Tween _frameTween;
        private Vector3 _restLocalPos;
        private bool _initialized;
        private bool _isHovered;

        public TrashCategory Category => _category;
        public Vector3 DropPosition => transform.position;

        private void Awake()
        {
            EnsureInitialized();
        }

        private void OnDestroy()
        {
            _feedbackTween?.Kill();
            _feedbackTween = null;
            _frameTween?.Kill();
            _frameTween = null;
        }

        public void Configure(TrashCategory category, ConveyorFeelSettings feelSettings)
        {
            _category = category;
            _feelSettings = feelSettings;
            EnsureInitialized();
            SetHovered(false);
            UpdateCapacityState(isWarning: false, isFull: false);
        }

        public void SetHovered(bool hovered)
        {
            _isHovered = hovered;
            if (_hoverHighlight != null && _hoverHighlight.activeSelf != hovered)
            {
                _hoverHighlight.SetActive(hovered);
            }

            if ((_frameTween == null || !_frameTween.IsActive()) &&
                _visualRenderer != null &&
                _frames != null &&
                _frames.Length > 1)
            {
                _visualRenderer.sprite = _frames[hovered ? 1 : 0];
            }
        }

        public void UpdateCapacityState(bool isWarning, bool isFull)
        {
            if (_fullBadge != null)
            {
                _fullBadge.SetActive(isFull);
            }

            if (_warningBadge != null)
            {
                _warningBadge.SetActive(isWarning && !isFull);
            }
        }

        public void PlayAcceptFeedback()
        {
            EnsureInitialized();
            Transform target = _visualRoot != null ? _visualRoot : transform;

            _feedbackTween?.Kill();
            target.localScale = Vector3.one;
            target.localPosition = _restLocalPos;

            float halfDuration = _feelSettings.BinBounceDurationSeconds * 0.5f;
            _feedbackTween = DOTween.Sequence()
                .Append(target.DOScale(_feelSettings.BinBounceScale, halfDuration).SetEase(Ease.OutQuad))
                .Append(target.DOScale(Vector3.one, halfDuration).SetEase(Ease.OutBack))
                .SetLink(gameObject)
                .OnKill(() => _feedbackTween = null);

            if (_visualRenderer != null && _frames != null && _frames.Length > 1)
            {
                _frameTween?.Kill();
                int lastIndex = _frames.Length - 1;
                int totalSteps = lastIndex * 2;
                int lastAppliedStep = -1;
                _frameTween = DOTween.To(
                        () => 0,
                        step =>
                        {
                            if (step == lastAppliedStep || _visualRenderer == null)
                            {
                                return;
                            }

                            lastAppliedStep = step;
                            int frameIdx = step <= lastIndex ? step : totalSteps - step;
                            _visualRenderer.sprite = _frames[Mathf.Clamp(frameIdx, 0, lastIndex)];
                        },
                        totalSteps,
                        _feelSettings.BinBounceDurationSeconds)
                    .SetEase(Ease.Linear)
                    .SetTarget(this)
                    .SetLink(gameObject)
                    .OnComplete(() =>
                    {
                        if (_visualRenderer != null && _frames != null && _frames.Length > 0)
                        {
                            _visualRenderer.sprite = _frames[_isHovered && _frames.Length > 1 ? 1 : 0];
                        }
                    })
                    .OnKill(() => _frameTween = null);
            }
        }

        public void PlayWrongFeedback()
        {
            EnsureInitialized();
            Transform target = _visualRoot != null ? _visualRoot : transform;

            _feedbackTween?.Kill();
            target.localScale = Vector3.one;
            target.localPosition = _restLocalPos;

            float shakeWorld = _feelSettings.BinWrongShakeOffsetPx / 32f;
            _feedbackTween = target.DOShakePosition(
                    _feelSettings.BinWrongShakeDurationSeconds,
                    new Vector3(shakeWorld, 0f, 0f),
                    vibrato: 12,
                    randomness: 0f,
                    fadeOut: true)
                .SetLink(gameObject)
                .OnKill(() => _feedbackTween = null);
        }

        public void PlayFullFeedback()
        {
            EnsureInitialized();
            Transform target = _visualRoot != null ? _visualRoot : transform;

            _feedbackTween?.Kill();
            target.localScale = Vector3.one;
            target.localPosition = _restLocalPos;

            _feedbackTween = target.DOPunchScale(new Vector3(0.08f, -0.06f, 0f), 0.16f, vibrato: 6, elasticity: 0.5f)
                .SetLink(gameObject)
                .OnKill(() => _feedbackTween = null);
        }

        private void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            if (_collider == null)
            {
                _collider = GetComponent<BoxCollider2D>();
            }

            Transform target = _visualRoot != null ? _visualRoot : transform;
            _restLocalPos = target.localPosition;
            _initialized = true;
        }
    }
}
