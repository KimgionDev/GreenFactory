using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GreenFactory.Application;
using GreenFactory.Domain;
using UnityEngine;

namespace GreenFactory.Components
{
    public sealed class TrashFactory
    {
        private readonly IGameConfigProvider _configProvider;
        private readonly ITrashSpriteProvider _spriteProvider;
        private readonly IRandomSource _randomSource;
        private readonly TrashPool _trashPool;

        private GameConfigSnapshot _snapshot;

        public bool IsInitialized => _snapshot != null;

        public TrashFactory(
            IGameConfigProvider configProvider,
            ITrashSpriteProvider spriteProvider,
            IRandomSource randomSource,
            TrashPool trashPool)
        {
            _configProvider = configProvider ?? throw new ArgumentNullException(nameof(configProvider));
            _spriteProvider = spriteProvider ?? throw new ArgumentNullException(nameof(spriteProvider));
            _randomSource = randomSource ?? throw new ArgumentNullException(nameof(randomSource));
            _trashPool = trashPool ?? throw new ArgumentNullException(nameof(trashPool));
        }

        public async Task InitializeAsync(CancellationToken ct = default)
        {
            _snapshot = await _configProvider.LoadAsync(ct);
            if (_snapshot == null)
            {
                throw new InvalidOperationException("IGameConfigProvider.LoadAsync returned null snapshot.");
            }
        }

        public IReadOnlyList<PooledTrashRecord> SpawnBaleLoot(
            long parentBaleId,
            string poolId,
            int count,
            double baleProgress)
        {
            if (_snapshot == null)
            {
                throw new InvalidOperationException("TrashFactory must be initialized before spawning loot.");
            }

            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), "Count cannot be negative.");
            }

            if (count == 0)
            {
                return Array.Empty<PooledTrashRecord>();
            }

            double clampedProgress = ClampSpawnProgress(baleProgress, _snapshot.GameplayRules.MaxTrashSpawnProgress);
            var spawned = new List<PooledTrashRecord>(count);

            try
            {
                for (int i = 0; i < count; i++)
                {
                    TrashTypeData trashType = WeightedTrashSelector.SelectTrashType(_snapshot, poolId, _randomSource.NextDouble);
                    Sprite sprite = _spriteProvider.GetSprite(trashType.TrashId);
                    PooledTrashRecord record = _trashPool.Rent(parentBaleId, trashType, clampedProgress, sprite);
                    spawned.Add(record);
                }
            }
            catch
            {
                for (int j = 0; j < spawned.Count; j++)
                {
                    _trashPool.Release(spawned[j]);
                }

                throw;
            }

            return spawned;
        }

        private static double ClampSpawnProgress(double baleProgress, float maxTrashSpawnProgress)
        {
            if (double.IsNaN(baleProgress) || baleProgress <= 0.0)
            {
                return 0.0;
            }

            double maxProgress = maxTrashSpawnProgress;
            return baleProgress >= maxProgress ? maxProgress : baleProgress;
        }
    }
}
