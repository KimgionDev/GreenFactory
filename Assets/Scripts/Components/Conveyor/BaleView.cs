using System;
using DG.Tweening;
using GreenFactory.Application;
using GreenFactory.Domain;
using UnityEngine;

namespace GreenFactory.Components
{
    public sealed class BaleView : MonoBehaviour
    {
        [SerializeField] private BoxCollider2D _collider;
        [SerializeField] private SpriteRenderer _visualRenderer;
        [SerializeField] private Sprite[] _intactFrames;
        [SerializeField] private Sprite[] _crackedFrames;
        [SerializeField] private float _frameRate = 8f;

        private Sprite _intactSprite;
        private Sprite _crackedSprite;
        private ConveyorFeelSettings _feelSettings = ConveyorFeelSettings.CreateDefault();
        private Tween _activeTween;
        private float _frameTimerSeconds;
        private int _frameIndex;
        private BaleState _lastAnimatedState;

        public BaleHealth Health { get; private set; }
        public long LeaseId { get; private set; }
        public double Progress { get; set; }

        private void Awake()
        {
            if (_collider == null)
            {
                _collider = GetComponent<BoxCollider2D>();
            }

            if (_visualRenderer == null)
            {
                _visualRenderer = GetComponentInChildren<SpriteRenderer>();
            }
        }

        private void OnDisable()
        {
            _activeTween?.Kill();
            _activeTween = null;
        }

        public void Bind(
            BaleHealth health,
            long leaseId,
            Sprite intactSprite,
            Sprite crackedSprite,
            ConveyorFeelSettings feelSettings)
        {
            _activeTween?.Kill();
            _activeTween = null;

            Health = health;
            LeaseId = leaseId;
            Progress = 0.0;
            _intactSprite = intactSprite;
            _crackedSprite = crackedSprite;
            _feelSettings = feelSettings;
            _frameTimerSeconds = 0f;
            _frameIndex = 0;
            _lastAnimatedState = BaleState.Intact;

            if (_collider != null)
            {
                _collider.enabled = true;
            }

            if (_visualRenderer != null)
            {
                _visualRenderer.transform.localScale = Vector3.one;
                _visualRenderer.transform.localPosition = Vector3.zero;
                _visualRenderer.transform.localRotation = Quaternion.identity;
                _visualRenderer.color = Color.white;
                if (_intactFrames != null && _intactFrames.Length > 0)
                {
                    _visualRenderer.sprite = _intactFrames[0];
                }
                else if (_intactSprite != null)
                {
                    _visualRenderer.sprite = _intactSprite;
                }
            }
        }

        public void AdvanceAnimation(float deltaSeconds, bool isPaused)
        {
            if (isPaused || _visualRenderer == null || Health == null || deltaSeconds <= 0f || _frameRate <= 0f)
            {
                return;
            }

            float frameDuration = 1f / _frameRate;
            if (Health.State == BaleState.Intact)
            {
                if (_intactFrames == null || _intactFrames.Length == 0)
                {
                    return;
                }

                _frameTimerSeconds += deltaSeconds;
                while (_frameTimerSeconds >= frameDuration)
                {
                    _frameTimerSeconds -= frameDuration;
                    _frameIndex = (_frameIndex + 1) % _intactFrames.Length;
                    _visualRenderer.sprite = _intactFrames[_frameIndex];
                }
            }
            else if (Health.State == BaleState.Cracked)
            {
                if (_crackedFrames == null || _crackedFrames.Length == 0)
                {
                    return;
                }

                if (_lastAnimatedState != BaleState.Cracked)
                {
                    _lastAnimatedState = BaleState.Cracked;
                    _frameTimerSeconds = 0f;
                    _frameIndex = 0;
                    _visualRenderer.sprite = _crackedFrames[0];
                    return;
                }

                if (_frameIndex >= _crackedFrames.Length - 1)
                {
                    return;
                }

                _frameTimerSeconds += deltaSeconds;
                while (_frameTimerSeconds >= frameDuration && _frameIndex < _crackedFrames.Length - 1)
                {
                    _frameTimerSeconds -= frameDuration;
                    _frameIndex++;
                    _visualRenderer.sprite = _crackedFrames[_frameIndex];
                }
            }
        }

        public void PlayTapHit()
        {
            if (_visualRenderer != null && Health != null && Health.State == BaleState.Cracked)
            {
                _lastAnimatedState = BaleState.Cracked;
                _frameTimerSeconds = 0f;
                _frameIndex = 0;
                if (_crackedFrames != null && _crackedFrames.Length > 0)
                {
                    _visualRenderer.sprite = _crackedFrames[0];
                }
                else if (_crackedSprite != null)
                {
                    _visualRenderer.sprite = _crackedSprite;
                }
            }

            if (_visualRenderer == null)
            {
                return;
            }

            _activeTween?.Kill();
            Transform visual = _visualRenderer.transform;
            visual.localScale = Vector3.one;

            var squash = new Vector3(_feelSettings.BaleHitSquashScaleX, _feelSettings.BaleHitSquashScaleY, 1f);
            _activeTween = DOTween.Sequence()
                .Append(visual.DOScale(squash, _feelSettings.BaleHitDownDurationSeconds).SetEase(Ease.OutQuad))
                .Append(visual.DOScale(Vector3.one, _feelSettings.BaleHitRecoverDurationSeconds).SetEase(Ease.OutBack))
                .SetLink(gameObject, LinkBehaviour.KillOnDisable)
                .OnKill(() => _activeTween = null);
        }

        public void PlayBreak(Action onDone)
        {
            if (_collider != null)
            {
                _collider.enabled = false;
            }

            if (_visualRenderer == null)
            {
                onDone?.Invoke();
                return;
            }

            _activeTween?.Kill();
            Transform visual = _visualRenderer.transform;
            _activeTween = DOTween.Sequence()
                .Append(visual.DOScale(new Vector3(1.2f, 0.75f, 1f), 0.08f).SetEase(Ease.OutQuad))
                .Join(_visualRenderer.DOFade(0f, 0.10f).SetEase(Ease.InQuad))
                .SetLink(gameObject, LinkBehaviour.KillOnDisable)
                .OnKill(() => _activeTween = null)
                .OnComplete(() => onDone?.Invoke());
        }

        public void PlayPitFall(Action onDone)
        {
            if (_collider != null)
            {
                _collider.enabled = false;
            }

            if (_visualRenderer == null)
            {
                onDone?.Invoke();
                return;
            }

            _activeTween?.Kill();
            Transform visual = _visualRenderer.transform;
            _activeTween = DOTween.Sequence()
                .Append(visual.DOLocalRotate(new Vector3(0f, 0f, -90f), 0.22f).SetEase(Ease.InQuad))
                .Join(visual.DOScale(Vector3.zero, 0.22f).SetEase(Ease.InQuad))
                .Join(_visualRenderer.DOFade(0f, 0.22f).SetEase(Ease.InQuad))
                .SetLink(gameObject, LinkBehaviour.KillOnDisable)
                .OnKill(() => _activeTween = null)
                .OnComplete(() => onDone?.Invoke());
        }

        public void ResetVisualForPool()
        {
            _activeTween?.Kill();
            _activeTween = null;
            Health = null;
            LeaseId = 0;
            Progress = 0.0;
            _frameTimerSeconds = 0f;
            _frameIndex = 0;
            _lastAnimatedState = BaleState.Intact;

            if (_collider != null)
            {
                _collider.enabled = false;
            }

            if (_visualRenderer != null)
            {
                _visualRenderer.transform.localScale = Vector3.one;
                _visualRenderer.transform.localPosition = Vector3.zero;
                _visualRenderer.transform.localRotation = Quaternion.identity;
                _visualRenderer.color = Color.white;
            }
        }
    }
}
