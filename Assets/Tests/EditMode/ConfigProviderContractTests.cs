using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using GreenFactory.Application;
using GreenFactory.Configuration;
using GreenFactory.Domain;
using GreenFactory.Editor.BalanceImporter;
using NUnit.Framework;
using UnityEngine;

namespace GreenFactory.Tests.EditMode
{
    public sealed class ConfigProviderContractTests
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
            private readonly Sprite _stubSprite;

            public StubTrashSpriteProvider(Sprite stubSprite)
            {
                _stubSprite = stubSprite;
            }

            public Sprite GetSprite(string trashId) => _stubSprite;
        }

        [Test]
        public async Task LocalGameConfigProvider_LoadAsync_TraVeSnapshotDayDu12Bang()
        {
            GameConfigAsset configAsset = ScriptableObject.CreateInstance<GameConfigAsset>();
            GameplayRulesAsset rulesAsset = ScriptableObject.CreateInstance<GameplayRulesAsset>();
            try
            {
                BalanceImportResult importResult = BalanceImporter.ImportToAsset(
                    BalanceImporter.DefaultBalancePath,
                    configAsset);
                Assert.That(importResult.IsSuccess, Is.True);

                IGameConfigProvider provider = new LocalGameConfigProvider(configAsset, rulesAsset);
                GameConfigSnapshot snapshot = await provider.LoadAsync();

                Assert.That(snapshot.ConfigVersion, Is.EqualTo("cai_rang_v3_3"));
                Assert.That(snapshot.Levels.Count, Is.EqualTo(1));
                Assert.That(snapshot.TrashTypes.Count, Is.EqualTo(9));
                Assert.That(snapshot.TrashPools.Count, Is.EqualTo(9));
                Assert.That(snapshot.Waves.Count, Is.EqualTo(1));
                Assert.That(snapshot.OrderBoards.Count, Is.EqualTo(1));
                Assert.That(snapshot.OrderTemplates.Count, Is.EqualTo(4));
                Assert.That(snapshot.OrderPools.Count, Is.EqualTo(4));
                Assert.That(snapshot.OrderLines.Count, Is.EqualTo(4));
                Assert.That(snapshot.Recipes.Count, Is.EqualTo(4));
                Assert.That(snapshot.Upgrades.Count, Is.EqualTo(13));
                Assert.That(snapshot.Bosses.Count, Is.EqualTo(1));
                Assert.That(snapshot.Scoring.Count, Is.EqualTo(1));
                Assert.That(snapshot.GameplayRules.TouchDragOffsetY, Is.EqualTo(-50f));
            }
            finally
            {
                Object.DestroyImmediate(configAsset);
                Object.DestroyImmediate(rulesAsset);
            }
        }

        [Test]
        public async Task ProviderContract_HoanDoiProviderGia_KhongSuaCodeTieuThu()
        {
            var texture = new Texture2D(1, 1);
            var stubSprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), Vector2.one * 0.5f, 32f);
            try
            {
                var stubSnapshot = new GameConfigSnapshot(
                    "stub_v1",
                    new[] { new TrashTypeData("stub_item", "Stub", TrashCategory.Recyclable, 5, 0, 16, 8) });

                IGameConfigProvider configProvider = new StubGameConfigProvider(stubSnapshot);
                ITrashSpriteProvider spriteProvider = new StubTrashSpriteProvider(stubSprite);

                GameConfigSnapshot loaded = await configProvider.LoadAsync();
                Sprite resolvedSprite = spriteProvider.GetSprite("stub_item");

                Assert.That(loaded.ConfigVersion, Is.EqualTo("stub_v1"));
                Assert.That(loaded.TryGetTrashType("stub_item", out _), Is.True);
                Assert.That(resolvedSprite, Is.SameAs(stubSprite));
            }
            finally
            {
                Object.DestroyImmediate(stubSprite);
                Object.DestroyImmediate(texture);
            }
        }

        [Test]
        public void SchemaSql_LevelConfigCaiRang_Khop100PhanTramVoiExcel()
        {
            BalanceImportResult importResult = BalanceImporter.ImportAndValidate(BalanceImporter.DefaultBalancePath);
            Assert.That(importResult.IsSuccess, Is.True);

            LevelRow level = importResult.Workbook.Levels[0];
            BossRow boss = importResult.Workbook.Bosses[0];
            ScoringRow scoring = importResult.Workbook.Scoring[0];

            string sql = File.ReadAllText("docs/schema.postgresql.sql");
            Match match = Regex.Match(
                sql,
                @"VALUES\s*\(\s*'([^']+)'\s*,\s*'([^']+)'\s*,\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*\)\s*;");

            Assert.That(match.Success, Is.True, "Could not find LevelConfig seed VALUES in docs/schema.postgresql.sql.");
            Assert.That(match.Groups[1].Value, Is.EqualTo(level.LevelId));
            Assert.That(match.Groups[2].Value, Is.EqualTo(level.ConfigVersion));
            Assert.That(int.Parse(match.Groups[3].Value), Is.EqualTo((int)(boss.TimeLimitSeconds * 1000)));
            Assert.That(int.Parse(match.Groups[4].Value), Is.EqualTo(level.InitialScore));
            Assert.That(int.Parse(match.Groups[5].Value), Is.EqualTo(scoring.OneStarMinScore));
            Assert.That(int.Parse(match.Groups[6].Value), Is.EqualTo(scoring.TwoStarMinScore));
            Assert.That(int.Parse(match.Groups[7].Value), Is.EqualTo(scoring.ThreeStarMinScore));
        }

        [Test]
        public void TrashSprites_ChinMaRacTrongExcel_TonTaiDuChinFilePng()
        {
            BalanceImportResult importResult = BalanceImporter.ImportAndValidate(BalanceImporter.DefaultBalancePath);
            Assert.That(importResult.IsSuccess, Is.True);
            Assert.That(importResult.Workbook.TrashTypes.Count, Is.EqualTo(9));

            foreach (TrashTypeRow trash in importResult.Workbook.TrashTypes)
            {
                string path = $"{BalanceImporter.TrashSpritesFolderPath}/{trash.TrashId}.png";
                Assert.That(File.Exists(path), Is.True, $"Missing sprite file: {path}");
            }
        }
    }
}
