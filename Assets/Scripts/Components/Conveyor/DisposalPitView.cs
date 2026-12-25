using System;
using UnityEngine;

namespace GreenFactory.Components
{
    public sealed class DisposalPitView : MonoBehaviour
    {
        [SerializeField] private Transform _pitPoint;

        public event Action OnPitTriggered;

        public Vector3 PitPosition => _pitPoint != null ? _pitPoint.position : transform.position;

        public void NotifyPitFall()
        {
            OnPitTriggered?.Invoke();
        }
    }
}
