using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GreenFactory.Application;
using GreenFactory.Components;
using GreenFactory.Domain;
using NUnit.Framework;
using UnityEngine;

namespace GreenFactory.Tests.EditMode
{
    public sealed class TrashFactoryTests
    {
        private sealed class StubGameConfigProvider : IGameConfigProvider
        {
            private readonly GameConfigSnapshot _snapshot;

            public StubGameConfigProvider(GameConfigSnapshot snapshot)
            {
                _snapshot = snapshot;
            }

            public Task<GameConfigSnapshot> LoadAsync(CancellationToken ct = default)
            {
                ct.ThrowIfCancellationRequested();
                return Task.FromResult(_snapshot);
            }
        }

        private sealed class StubTrashSpriteProvider : ITrashSpriteProvider
        {
            private readonly Dictionary<string, Sprite> _sprites;
            private readonly Sprite _fallbackSprite;

            public StubTrashSpriteProvider(Dictionary<string, Sprite> sprites, Sprite fallbackSprite = null)
            {
                _sprites = sprites;
                _fallbackSprite = fallbackSprite;
            }

            public Sprite GetSprite(string trashId)
            {
                return _sprites.TryGetValue(trashId, out Sprite sprite) ? sprite : _fallbackSprite;
            }
        }

        private static GameConfigSnapshot CreateWeightedSnapshot()
        {
            var trashTypes = new[]
            {
                new TrashTypeData("organic_leaf", "Organic Leaf", TrashCategory.Organic, 5, 0, 16, 8),
                new TrashTypeData("recyclable_can", "Recyclable Can", TrashCategory.Recyclable, 10, 0, 16, 8),
                new TrashTypeData("hazardous_battery", "Hazardous Battery", TrashCategory.Hazardous, 15, 0, 16, 8)
            };

            var trashPools = new[]
            {
                new TrashPoolEntryData("pool_main", "organic_leaf", 45.0),
                new TrashPoolEntryData("pool_main", "recyclable_can", 45.0),
                new TrashPoolEntryData("pool_main", "hazardous_battery", 10.0)
            };

            return new GameConfigSnapshot(
                configVersion: "test_v1",
                levels: null,
                trashTypes: trashTypes,
                trashPools: trashPools,
                waves: null,
                orderBoards: null,
                orderTemplates: null,
                orderPools: null,
                orderLines: null,
                recipes: null,
                upgrades: null,
                bosses: null,
                scoring: null,
                gameplayRules: new GameplayRulesData(maxTrashSpawnProgress: 0.70f));
        }

        [Test]
        public async Task SpawnBaleLoot_SameSeedSixItems_IsDeterministicWithParentBaleIdAndClampedProgress()
        {
            var texture = new Texture2D(1, 1);
            var sprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), Vector2.one * 0.5f, 32f);
            try
            {
                GameConfigSnapshot snapshot = CreateWeightedSnapshot();
                var configProvider = new StubGameConfigProvider(snapshot);
                var spriteProvider = new StubTrashSpriteProvider(new Dictionary<string, Sprite>
                {
                    { "organic_leaf", sprite },
                    { "recyclable_can", sprite },
                    { "hazardous_battery", sprite }
                });

                var factoryA = new TrashFactory(configProvider, spriteProvider, new SeededRandomSource(12345), new TrashPool());
                var factoryB = new TrashFactory(configProvider, spriteProvider, new SeededRandomSource(12345), new TrashPool());

                await factoryA.InitializeAsync();
                await factoryB.InitializeAsync();

                IReadOnlyList<PooledTrashRecord> lootA = factoryA.SpawnBaleLoot(parentBaleId: 77, poolId: "pool_main", count: 6, baleProgress: 0.95);
                IReadOnlyList<PooledTrashRecord> lootB = factoryB.SpawnBaleLoot(parentBaleId: 77, poolId: "pool_main", count: 6, baleProgress: 0.95);

                Assert.That(lootA.Count, Is.EqualTo(6));
                Assert.That(lootB.Count, Is.EqualTo(6));

                for (int i = 0; i < 6; i++)
                {
                    Assert.That(lootA[i].Item.TrashId, Is.EqualTo(lootB[i].Item.TrashId));
                    Assert.That(lootA[i].Item.ParentBaleId, Is.EqualTo(77));
                    Assert.That(lootA[i].Item.Progress, Is.EqualTo(0.70).Within(1e-6));
                    Assert.That(lootA[i].Sprite, Is.SameAs(sprite));
                }
            }
            finally
            {
                Object.DestroyImmediate(sprite);
                Object.DestroyImmediate(texture);
            }
        }

        [Test]
        public async Task SpawnBaleLoot_TwoThousandSamples_MatchesWeightedCategoryDistribution()
        {
            GameConfigSnapshot snapshot = CreateWeightedSnapshot();
            var configProvider = new StubGameConfigProvider(snapshot);
            var spriteProvider = new StubTrashSpriteProvider(new Dictionary<string, Sprite>());
            var trashPool = new TrashPool();
            var factory = new TrashFactory(configProvider, spriteProvider, new SeededRandomSource(98765), trashPool);

            await factory.InitializeAsync();

            const int sampleCount = 2000;
            IReadOnlyList<PooledTrashRecord> loot = factory.SpawnBaleLoot(parentBaleId: 1, poolId: "pool_main", count: sampleCount, baleProgress: 0.50);

            int organicCount = 0;
            int recyclableCount = 0;
            int hazardousCount = 0;

            for (int i = 0; i < loot.Count; i++)
            {
                switch (loot[i].Item.Category)
                {
                    case TrashCategory.Organic:
                        organicCount++;
                        break;
                    case TrashCategory.Recyclable:
                        recyclableCount++;
                        break;
                    case TrashCategory.Hazardous:
                        hazardousCount++;
                        break;
                }

                trashPool.Release(loot[i]);
            }

            double organicRatio = (double)organicCount / sampleCount;
            double recyclableRatio = (double)recyclableCount / sampleCount;
            double hazardousRatio = (double)hazardousCount / sampleCount;

            Assert.That(organicRatio, Is.EqualTo(0.45).Within(0.035));
            Assert.That(recyclableRatio, Is.EqualTo(0.45).Within(0.035));
            Assert.That(hazardousRatio, Is.EqualTo(0.10).Within(0.025));
        }

        [Test]
        public async Task SpawnBaleLoot_MissingTrashSprite_ResolvesFallbackSpriteFromProvider()
        {
            var texture = new Texture2D(1, 1);
            var fallbackSprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), Vector2.one * 0.5f, 32f);
            try
            {
                GameConfigSnapshot snapshot = CreateWeightedSnapshot();
                var configProvider = new StubGameConfigProvider(snapshot);
                var spriteProvider = new StubTrashSpriteProvider(
                    new Dictionary<string, Sprite>(),
                    fallbackSprite);
                var factory = new TrashFactory(configProvider, spriteProvider, new SeededRandomSource(42), new TrashPool());

                await factory.InitializeAsync();
                IReadOnlyList<PooledTrashRecord> loot = factory.SpawnBaleLoot(
                    parentBaleId: 12,
                    poolId: "pool_main",
                    count: 3,
                    baleProgress: 0.40);

                Assert.That(loot.Count, Is.EqualTo(3));
                for (int i = 0; i < loot.Count; i++)
                {
                    Assert.That(loot[i].Sprite, Is.Not.Null);
                    Assert.That(loot[i].Sprite, Is.SameAs(fallbackSprite));
                }
            }
            finally
            {
                Object.DestroyImmediate(fallbackSprite);
                Object.DestroyImmediate(texture);
            }
        }
    }
}
