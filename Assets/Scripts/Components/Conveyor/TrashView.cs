using System;
using DG.Tweening;
using GreenFactory.Application;
using UnityEngine;

namespace GreenFactory.Components
{
    public sealed class TrashView : MonoBehaviour
    {
        [SerializeField] private BoxCollider2D _collider;
        [SerializeField] private SpriteRenderer _visualRenderer;
        [SerializeField] private SpriteRenderer _shadowRenderer;
        [SerializeField] private Vector3 _shadowRestLocalPosition = new Vector3(0f, -0.18f, 0f);

        private ConveyorFeelSettings _feelSettings = ConveyorFeelSettings.CreateDefault();
        private Tween _arcTween;
        private Tween _actionTween;
        private int _baseSortingOrder = 10;

        public PooledTrashRecord Record { get; private set; }
        public bool IsPlayingBurstArc { get; private set; }
        public bool IsPlayingReturnTween { get; private set; }
        public int SortingOrder => _visualRenderer != null ? _visualRenderer.sortingOrder : 0;
        public Vector3 VisualWorldPosition => _visualRenderer != null ? _visualRenderer.transform.position : transform.position;

        private void Awake()
        {
            if (_collider == null)
            {
                _collider = GetComponent<BoxCollider2D>();
            }
        }

        private void OnDisable()
        {
            CancelActiveMotion();
        }

        public void Bind(PooledTrashRecord record, ConveyorFeelSettings feelSettings, int baseSortingOrder = 10)
        {
            CancelActiveMotion();

            Record = record;
            _feelSettings = feelSettings;
            _baseSortingOrder = baseSortingOrder;

            if (_collider != null)
            {
                _collider.enabled = true;
            }

            if (_visualRenderer != null)
            {
                _visualRenderer.sprite = record != null ? record.Sprite : null;
                _visualRenderer.color = Color.white;
                _visualRenderer.sortingOrder = _baseSortingOrder;
                _visualRenderer.transform.localPosition = Vector3.zero;
                _visualRenderer.transform.localScale = Vector3.one;
                _visualRenderer.transform.localRotation = Quaternion.identity;
            }

            if (_shadowRenderer != null)
            {
                _shadowRenderer.enabled = true;
                _shadowRenderer.transform.localPosition = _shadowRestLocalPosition;
            }
        }

        public void PlayBurstArc(Vector3 startPos, Vector3 targetPos)
        {
            _arcTween?.Kill();
            transform.position = startPos;
            IsPlayingBurstArc = true;

            _arcTween = transform.DOJump(targetPos, jumpPower: 0.45f, numJumps: 1, duration: 0.18f)
                .SetEase(Ease.OutQuad)
                .SetLink(gameObject, LinkBehaviour.KillOnDisable)
                .OnKill(() =>
                {
                    _arcTween = null;
                    IsPlayingBurstArc = false;
                });
        }

        public void CancelActiveMotion()
        {
            _arcTween?.Kill();
            _arcTween = null;
            _actionTween?.Kill();
            _actionTween = null;
            IsPlayingBurstArc = false;
            IsPlayingReturnTween = false;
        }

        public void BeginDragVisual(float visualOffsetYWorld, int dragSortingOrder)
        {
            if (_visualRenderer == null)
            {
                return;
            }

            Transform visual = _visualRenderer.transform;
            _visualRenderer.sortingOrder = dragSortingOrder;
            visual.localPosition = new Vector3(0f, visualOffsetYWorld, 0f);
            visual.DOKill();
            visual.DOScale(_feelSettings.DragPickupScale, _feelSettings.DragPickupDurationSeconds)
                .SetEase(Ease.OutQuad)
                .SetLink(gameObject, LinkBehaviour.KillOnDisable);
        }

        public void UpdateDragVisualOffset(float visualOffsetYWorld)
        {
            if (_visualRenderer == null)
            {
                return;
            }

            _visualRenderer.transform.localPosition = new Vector3(0f, visualOffsetYWorld, 0f);
        }

        public void EndDragVisual()
        {
            if (_visualRenderer == null)
            {
                return;
            }

            Transform visual = _visualRenderer.transform;
            _visualRenderer.sortingOrder = _baseSortingOrder;
            visual.localPosition = Vector3.zero;
            visual.DOKill();
            visual.localScale = Vector3.one;
        }

        public void PlayReturnToConveyor(Vector3 targetPos, Action onDone)
        {
            _actionTween?.Kill();
            IsPlayingReturnTween = true;
            if (_visualRenderer != null)
            {
                _visualRenderer.sortingOrder = _baseSortingOrder;
                _visualRenderer.transform.DOLocalMove(Vector3.zero, _feelSettings.ItemReturnDurationSeconds)
                    .SetEase(Ease.OutBack)
                    .SetLink(gameObject, LinkBehaviour.KillOnDisable);
                _visualRenderer.transform.DOScale(Vector3.one, _feelSettings.ItemReturnDurationSeconds)
                    .SetEase(Ease.OutBack)
                    .SetLink(gameObject, LinkBehaviour.KillOnDisable);
            }

            _actionTween = transform.DOMove(targetPos, _feelSettings.ItemReturnDurationSeconds)
                .SetEase(Ease.OutBack)
                .SetLink(gameObject, LinkBehaviour.KillOnDisable)
                .OnKill(() =>
                {
                    _actionTween = null;
                    IsPlayingReturnTween = false;
                })
                .OnComplete(() => onDone?.Invoke());
        }

        public void PlayStoreIntoBin(Vector3 binPos, Action onDone)
        {
            if (_collider != null)
            {
                _collider.enabled = false;
            }

            _arcTween?.Kill();
            _actionTween?.Kill();

            Sequence seq = DOTween.Sequence()
                .Append(transform.DOMove(binPos, 0.14f).SetEase(Ease.InQuad));

            if (_visualRenderer != null)
            {
                seq.Join(_visualRenderer.transform.DOScale(0.3f, 0.14f).SetEase(Ease.InQuad));
                seq.Join(_visualRenderer.DOFade(0f, 0.14f).SetEase(Ease.InQuad));
            }

            _actionTween = seq
                .SetLink(gameObject, LinkBehaviour.KillOnDisable)
                .OnKill(() => _actionTween = null)
                .OnComplete(() => onDone?.Invoke());
        }

        public void PlayPitFall(Action onDone)
        {
            if (_collider != null)
            {
                _collider.enabled = false;
            }

            _arcTween?.Kill();
            _actionTween?.Kill();

            Sequence seq = DOTween.Sequence();
            if (_visualRenderer != null)
            {
                seq.Append(_visualRenderer.transform.DOLocalRotate(new Vector3(0f, 0f, -90f), 0.22f).SetEase(Ease.InQuad));
                seq.Join(_visualRenderer.transform.DOScale(Vector3.zero, 0.22f).SetEase(Ease.InQuad));
                seq.Join(_visualRenderer.DOFade(0f, 0.22f).SetEase(Ease.InQuad));
            }

            _actionTween = seq
                .SetLink(gameObject, LinkBehaviour.KillOnDisable)
                .OnKill(() => _actionTween = null)
                .OnComplete(() => onDone?.Invoke());
        }

        public void ResetVisualForPool()
        {
            CancelActiveMotion();
            Record = null;

            if (_collider != null)
            {
                _collider.enabled = false;
            }

            if (_visualRenderer != null)
            {
                _visualRenderer.transform.DOKill();
                _visualRenderer.transform.localPosition = Vector3.zero;
                _visualRenderer.transform.localScale = Vector3.one;
                _visualRenderer.transform.localRotation = Quaternion.identity;
                _visualRenderer.color = Color.white;
                _visualRenderer.sprite = null;
                _visualRenderer.sortingOrder = _baseSortingOrder;
            }

            if (_shadowRenderer != null)
            {
                _shadowRenderer.enabled = false;
                _shadowRenderer.transform.localPosition = _shadowRestLocalPosition;
            }
        }
    }
}
