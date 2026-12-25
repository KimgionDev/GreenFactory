using DG.Tweening;
using UnityEngine;

namespace GreenFactory.Components
{
    public sealed class RobotArmView : MonoBehaviour
    {
        [SerializeField] private Transform _railTransform;
        [SerializeField] private Transform _carriageTransform;
        [SerializeField] private Transform _armSegmentTransform;
        [SerializeField] private Transform _clawTransform;
        [SerializeField] private SpriteRenderer _clawRenderer;
        [SerializeField] private Sprite[] _clawFrames;
        [SerializeField] private float _plungeDurationSeconds = 0.07f;
        [SerializeField] private float _retractDurationSeconds = 0.12f;

        private Tween _armTween;
        private Tween _clawFrameTween;
        private Vector3 _restCarriageLocalPos;
        private bool _initialized;

        private void Awake()
        {
            EnsureInitialized();
        }

        private void OnDestroy()
        {
            _armTween?.Kill();
            _armTween = null;
            _clawFrameTween?.Kill();
            _clawFrameTween = null;
        }

        public void GrabTarget(Vector3 visualWorldPos)
        {
            EnsureInitialized();
            _armTween?.Kill();

            if (_carriageTransform != null)
            {
                Vector3 carriagePos = _carriageTransform.position;
                carriagePos.x = visualWorldPos.x;
                _carriageTransform.position = carriagePos;
            }

            if (_clawRenderer != null && _clawFrames != null && _clawFrames.Length > 0)
            {
                _clawFrameTween?.Kill();
                int maxGrabIndex = Mathf.Min(4, _clawFrames.Length - 1);
                int lastSet = -1;
                _clawFrameTween = DOTween.To(
                        () => 0,
                        idx =>
                        {
                            if (idx != lastSet && _clawRenderer != null)
                            {
                                lastSet = idx;
                                _clawRenderer.sprite = _clawFrames[idx];
                            }
                        },
                        maxGrabIndex,
                        _plungeDurationSeconds)
                    .SetEase(Ease.Linear)
                    .SetTarget(this)
                    .SetLink(gameObject)
                    .OnKill(() => _clawFrameTween = null);
            }

            if (_clawTransform != null)
            {
                _armTween = _clawTransform.DOMove(visualWorldPos, _plungeDurationSeconds)
                    .SetEase(Ease.OutQuad)
                    .SetLink(gameObject)
                    .OnUpdate(UpdateArmSegment)
                    .OnKill(() => _armTween = null);
            }
        }

        public void UpdateTarget(Vector3 visualWorldPos)
        {
            EnsureInitialized();

            if (_carriageTransform != null)
            {
                Vector3 carriagePos = _carriageTransform.position;
                carriagePos.x = visualWorldPos.x;
                _carriageTransform.position = carriagePos;
            }

            if (_clawTransform != null && (_armTween == null || !_armTween.IsActive()))
            {
                _clawTransform.position = visualWorldPos;
                UpdateArmSegment();
            }
        }

        public void ReleaseToRest(bool immediate = false)
        {
            EnsureInitialized();
            _armTween?.Kill();
            _armTween = null;
            _clawFrameTween?.Kill();
            _clawFrameTween = null;

            if (_clawTransform == null || _carriageTransform == null)
            {
                return;
            }

            Vector3 restWorldPos = _carriageTransform.position;
            if (immediate)
            {
                if (_clawRenderer != null && _clawFrames != null && _clawFrames.Length > 0)
                {
                    _clawRenderer.sprite = _clawFrames[0];
                }

                _clawTransform.position = restWorldPos;
                UpdateArmSegment();
                return;
            }

            if (_clawRenderer != null && _clawFrames != null && _clawFrames.Length > 0)
            {
                _clawRenderer.sprite = _clawFrames[Mathf.Min(5, _clawFrames.Length - 1)];
            }

            _armTween = _clawTransform.DOMove(restWorldPos, _retractDurationSeconds)
                .SetEase(Ease.InQuad)
                .SetLink(gameObject)
                .OnUpdate(UpdateArmSegment)
                .OnComplete(() =>
                {
                    if (_clawRenderer != null && _clawFrames != null && _clawFrames.Length > 0)
                    {
                        _clawRenderer.sprite = _clawFrames[0];
                    }
                })
                .OnKill(() => _armTween = null);
        }

        private void UpdateArmSegment()
        {
            if (_armSegmentTransform == null || _carriageTransform == null || _clawTransform == null)
            {
                return;
            }

            Vector3 start = _carriageTransform.position;
            Vector3 end = _clawTransform.position;
            Vector3 mid = (start + end) * 0.5f;
            float distance = Vector3.Distance(start, end);

            _armSegmentTransform.position = mid;
            Vector3 scale = _armSegmentTransform.localScale;
            scale.y = Mathf.Max(0.05f, distance);
            _armSegmentTransform.localScale = scale;
        }

        private void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            if (_carriageTransform != null)
            {
                _restCarriageLocalPos = _carriageTransform.localPosition;
            }

            _initialized = true;
        }
    }
}
