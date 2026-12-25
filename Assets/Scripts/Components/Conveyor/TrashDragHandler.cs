using System;
using GreenFactory.Application;
using GreenFactory.Domain;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace GreenFactory.Components
{
    public sealed class TrashDragHandler : MonoBehaviour
    {
        private const int NoActivePointer = int.MinValue;
        private const int MousePointerId = -1;
        private const float ReferenceScreenHeight = 360f;
        private const int DragSortingOrder = 100;

        [SerializeField] private Camera _worldCamera;
        [SerializeField] private LayerMask _trashLayerMask;
        [SerializeField] private LayerMask _baleLayerMask;
        [SerializeField] private LayerMask _binLayerMask;
        [SerializeField] private RobotArmView _robotArmView;

        private ConveyorFeelSettings _feelSettings = ConveyorFeelSettings.CreateDefault();
        private Action<BaleView> _onBaleTapped;
        private Action<TrashView, BinView> _onTrashDroppedOnBin;
        private Action<TrashView> _onTrashReleasedToConveyor;
        private Action _onTrashGrabbed;

        private TrashView _draggedTrash;
        private BinView _hoveredBin;
        private int _activePointerId = NoActivePointer;
        private bool _activeIsTouch;
        private bool _isPaused;

        public bool IsDragging => _draggedTrash != null;

        public void Initialize(
            Camera worldCamera,
            RobotArmView robotArmView,
            ConveyorFeelSettings feelSettings,
            Action<BaleView> onBaleTapped,
            Action<TrashView, BinView> onTrashDroppedOnBin,
            Action<TrashView> onTrashReleasedToConveyor,
            Action onTrashGrabbed = null)
        {
            _worldCamera = worldCamera;
            _robotArmView = robotArmView;
            _feelSettings = feelSettings;
            _onBaleTapped = onBaleTapped;
            _onTrashDroppedOnBin = onTrashDroppedOnBin;
            _onTrashReleasedToConveyor = onTrashReleasedToConveyor;
            _onTrashGrabbed = onTrashGrabbed;
        }

        public void SetPaused(bool paused)
        {
            _isPaused = paused;
            if (paused)
            {
                CancelActiveDragPenaltyFree();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                CancelActiveDragPenaltyFree();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                CancelActiveDragPenaltyFree();
            }
        }

        private void Update()
        {
            if (_isPaused)
            {
                return;
            }

            Camera cam = _worldCamera != null ? _worldCamera : Camera.main;
            if (cam == null)
            {
                return;
            }

            if (TryProcessTouchInput(cam))
            {
                return;
            }

            ProcessMouseInput(cam);
        }

        public void CancelActiveDragPenaltyFree()
        {
            ClearHoveredBin();

            if (_draggedTrash != null)
            {
                TrashView released = _draggedTrash;
                _draggedTrash = null;
                _activePointerId = NoActivePointer;

                if (released.Record != null && released.Record.Item != null)
                {
                    released.Record.Item.ReleaseToConveyor();
                }

                released.EndDragVisual();
                _onTrashReleasedToConveyor?.Invoke(released);
            }
            else
            {
                _activePointerId = NoActivePointer;
            }

            if (_robotArmView != null)
            {
                _robotArmView.ReleaseToRest(immediate: true);
            }
        }

        private bool TryProcessTouchInput(Camera cam)
        {
            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen == null)
            {
                return false;
            }

            var touches = touchscreen.touches;
            if (_activePointerId != NoActivePointer && _activeIsTouch)
            {
                for (int i = 0; i < touches.Count; i++)
                {
                    TouchControl touch = touches[i];
                    if (touch.touchId.ReadValue() != _activePointerId)
                    {
                        continue;
                    }

                    UnityEngine.InputSystem.TouchPhase phase = touch.phase.ReadValue();
                    if (!TryScreenToWorld(cam, touch.position.ReadValue(), out Vector3 worldPos))
                    {
                        if (phase == UnityEngine.InputSystem.TouchPhase.Ended ||
                            phase == UnityEngine.InputSystem.TouchPhase.Canceled)
                        {
                            CancelActiveDragPenaltyFree();
                        }

                        return true;
                    }

                    if (phase == UnityEngine.InputSystem.TouchPhase.Moved ||
                        phase == UnityEngine.InputSystem.TouchPhase.Stationary)
                    {
                        UpdateDrag(worldPos, isTouch: true, cam);
                    }
                    else if (phase == UnityEngine.InputSystem.TouchPhase.Ended ||
                             phase == UnityEngine.InputSystem.TouchPhase.Canceled)
                    {
                        EndDrag(worldPos);
                    }

                    return true;
                }

                CancelActiveDragPenaltyFree();
                return true;
            }

            if (_activePointerId == NoActivePointer)
            {
                for (int i = 0; i < touches.Count; i++)
                {
                    TouchControl touch = touches[i];
                    if (touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began)
                    {
                        if (TryScreenToWorld(cam, touch.position.ReadValue(), out Vector3 worldPos))
                        {
                            TryBeginPointerAction(worldPos, touch.touchId.ReadValue(), isTouch: true, cam);
                        }

                        return true;
                    }
                }
            }

            return false;
        }

        private void ProcessMouseInput(Camera cam)
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            if (_activePointerId == NoActivePointer && mouse.leftButton.wasPressedThisFrame)
            {
                if (TryScreenToWorld(cam, mouse.position.ReadValue(), out Vector3 worldPos))
                {
                    TryBeginPointerAction(worldPos, MousePointerId, isTouch: false, cam);
                }

                return;
            }

            if (_activePointerId == MousePointerId && !_activeIsTouch)
            {
                if (!TryScreenToWorld(cam, mouse.position.ReadValue(), out Vector3 worldPos))
                {
                    if (!mouse.leftButton.isPressed)
                    {
                        CancelActiveDragPenaltyFree();
                    }

                    return;
                }

                if (mouse.leftButton.isPressed)
                {
                    UpdateDrag(worldPos, isTouch: false, cam);
                }
                else if (mouse.leftButton.wasReleasedThisFrame || !mouse.leftButton.isPressed)
                {
                    EndDrag(worldPos);
                }
            }
        }

        private void TryBeginPointerAction(Vector3 worldPos, int pointerId, bool isTouch, Camera cam)
        {
            TrashView pickedTrash = PickTopOnConveyorTrash(worldPos);
            if (pickedTrash != null &&
                pickedTrash.Record != null &&
                pickedTrash.Record.Item.TryClaim(TrashOwner.Player))
            {
                pickedTrash.CancelActiveMotion();
                _draggedTrash = pickedTrash;
                _activePointerId = pointerId;
                _activeIsTouch = isTouch;

                float offsetWorld = GetVisualOffsetYWorld(isTouch, cam);
                pickedTrash.transform.position = worldPos;
                pickedTrash.BeginDragVisual(offsetWorld, DragSortingOrder);

                if (_robotArmView != null)
                {
                    _robotArmView.GrabTarget(worldPos + new Vector3(0f, offsetWorld, 0f));
                }

                _onTrashGrabbed?.Invoke();
                UpdateHoveredBin(worldPos);
                return;
            }

            Collider2D baleCollider = Physics2D.OverlapPoint(worldPos, _baleLayerMask);
            if (baleCollider != null)
            {
                BaleView baleView = baleCollider.GetComponentInParent<BaleView>();
                if (baleView != null)
                {
                    _onBaleTapped?.Invoke(baleView);
                }
            }
        }

        private void UpdateDrag(Vector3 worldPos, bool isTouch, Camera cam)
        {
            if (_draggedTrash == null)
            {
                return;
            }

            float offsetWorld = GetVisualOffsetYWorld(isTouch, cam);
            _draggedTrash.transform.position = worldPos;
            _draggedTrash.UpdateDragVisualOffset(offsetWorld);

            if (_robotArmView != null)
            {
                _robotArmView.UpdateTarget(worldPos + new Vector3(0f, offsetWorld, 0f));
            }

            UpdateHoveredBin(worldPos);
        }

        private void EndDrag(Vector3 worldPos)
        {
            TrashView released = _draggedTrash;
            _draggedTrash = null;
            _activePointerId = NoActivePointer;

            BinView dropBin = FindBinAt(worldPos);
            ClearHoveredBin();

            if (_robotArmView != null)
            {
                _robotArmView.ReleaseToRest(immediate: false);
            }

            if (released == null)
            {
                return;
            }

            if (dropBin != null)
            {
                _onTrashDroppedOnBin?.Invoke(released, dropBin);
            }
            else
            {
                if (released.Record != null && released.Record.Item != null)
                {
                    released.Record.Item.ReleaseToConveyor();
                }

                released.EndDragVisual();
                _onTrashReleasedToConveyor?.Invoke(released);
            }
        }

        private TrashView PickTopOnConveyorTrash(Vector3 worldPos)
        {
            Collider2D[] hits = Physics2D.OverlapPointAll(worldPos, _trashLayerMask);
            TrashView best = null;
            int bestOrder = int.MinValue;

            for (int i = 0; i < hits.Length; i++)
            {
                TrashView candidate = hits[i].GetComponentInParent<TrashView>();
                if (candidate == null || candidate.Record == null)
                {
                    continue;
                }

                TrashRuntimeItem item = candidate.Record.Item;
                if (item.State != TrashLifecycleState.OnConveyor || item.Owner != TrashOwner.None)
                {
                    continue;
                }

                if (candidate.SortingOrder > bestOrder)
                {
                    bestOrder = candidate.SortingOrder;
                    best = candidate;
                }
            }

            return best;
        }

        private BinView FindBinAt(Vector3 worldPos)
        {
            Collider2D hit = Physics2D.OverlapPoint(worldPos, _binLayerMask);
            return hit != null ? hit.GetComponentInParent<BinView>() : null;
        }

        private void UpdateHoveredBin(Vector3 worldPos)
        {
            BinView nextHovered = FindBinAt(worldPos);
            if (_hoveredBin == nextHovered)
            {
                return;
            }

            if (_hoveredBin != null)
            {
                _hoveredBin.SetHovered(false);
            }

            _hoveredBin = nextHovered;
            if (_hoveredBin != null)
            {
                _hoveredBin.SetHovered(true);
            }
        }

        private void ClearHoveredBin()
        {
            if (_hoveredBin != null)
            {
                _hoveredBin.SetHovered(false);
                _hoveredBin = null;
            }
        }

        private float GetVisualOffsetYWorld(bool isTouch, Camera cam)
        {
            float offsetPx = isTouch ? _feelSettings.TouchDragOffsetY : _feelSettings.MouseDragOffsetY;
            float upwardPx = Mathf.Abs(offsetPx);
            float worldScreenHeight = cam.orthographic ? cam.orthographicSize * 2f : 11.25f;
            return (upwardPx / ReferenceScreenHeight) * worldScreenHeight;
        }

        private static bool TryScreenToWorld(Camera cam, Vector2 screenPos, out Vector3 worldPos)
        {
            if (cam == null ||
                cam.pixelWidth <= 0 ||
                cam.pixelHeight <= 0 ||
                float.IsNaN(screenPos.x) ||
                float.IsInfinity(screenPos.x) ||
                float.IsNaN(screenPos.y) ||
                float.IsInfinity(screenPos.y))
            {
                worldPos = Vector3.zero;
                return false;
            }

            worldPos = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, Mathf.Abs(cam.transform.position.z)));
            worldPos.z = 0f;
            return true;
        }
    }
}
