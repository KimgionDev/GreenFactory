using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace GreenFactory.Components
{
    public sealed class ConveyorObjectPool<T> where T : class
    {
        private sealed class ReferenceEqualityComparer : IEqualityComparer<T>
        {
            public static readonly ReferenceEqualityComparer Instance = new ReferenceEqualityComparer();

            public bool Equals(T x, T y) => ReferenceEquals(x, y);

            public int GetHashCode(T obj) => RuntimeHelpers.GetHashCode(obj);
        }

        private readonly Func<T> _factory;
        private readonly Action<T> _onBeforeReturn;
        private readonly Stack<T> _available = new Stack<T>();
        private readonly Dictionary<T, long> _activeLeases = new Dictionary<T, long>(ReferenceEqualityComparer.Instance);
        private long _nextLeaseId = 1;

        public int ActiveCount => _activeLeases.Count;
        public int AvailableCount => _available.Count;

        public ConveyorObjectPool(Func<T> factory, Action<T> onBeforeReturn = null)
        {
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
            _onBeforeReturn = onBeforeReturn;
        }

        public T Rent(out long leaseId)
        {
            T item = _available.Count > 0 ? _available.Pop() : _factory();
            if (item == null)
            {
                throw new InvalidOperationException("Pool factory returned null.");
            }

            leaseId = _nextLeaseId++;
            _activeLeases[item] = leaseId;
            return item;
        }

        public void Release(T item)
        {
            if (item == null || !_activeLeases.Remove(item))
            {
                return;
            }

            _onBeforeReturn?.Invoke(item);
            _available.Push(item);
        }

        public bool IsLeaseValid(T item, long expectedLeaseId)
        {
            if (item == null || expectedLeaseId <= 0)
            {
                return false;
            }

            return _activeLeases.TryGetValue(item, out long activeLeaseId) && activeLeaseId == expectedLeaseId;
        }
    }
}
