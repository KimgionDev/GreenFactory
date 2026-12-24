using System;
using System.Collections.Generic;
using System.IO;
using GreenFactory.Configuration;
using UnityEditor;
using UnityEngine;

namespace GreenFactory.Editor.BalanceImporter
{
    /// <summary>
    /// Entry point and Unity Editor menu commands for validating and importing GreenFactory_Balance.xlsx.
    /// </summary>
    public static class BalanceImporter
    {
        public const string DefaultBalancePath = "docs/GreenFactory_Balance.xlsx";
        public const string DataFolderPath = "Assets/Data";
        public const string GameFeelFolderPath = "Assets/Data/GameFeel";
        public const string GameConfigAssetPath = "Assets/Data/GameConfig.asset";
        public const string GameplayRulesAssetPath = "Assets/Data/GameplayRules.asset";
        public const string TrashSpriteCatalogAssetPath = "Assets/Data/TrashSpriteCatalog.asset";
        public const string GameFeelConfigAssetPath = "Assets/Data/GameFeel/GameFeelConfig.asset";
        public const string CameraShakeConfigAssetPath = "Assets/Data/GameFeel/CameraShakeConfig.asset";
        public const string UIFeedbackConfigAssetPath = "Assets/Data/GameFeel/UIFeedbackConfig.asset";
        public const string TrashSpritesFolderPath = "Assets/Art/Sprites/Trash";

        public static BalanceImportResult ImportAndValidate(string xlsxPath)
        {
            var validation = new BalanceValidationResult();
            var reader = new BalanceExcelReader();
            BalanceWorkbookData workbook = reader.Read(xlsxPath, validation);

            if (workbook != null)
            {
                var validator = new BalanceValidator();
                validator.Validate(workbook, validation);
            }

            return new BalanceImportResult(workbook, validation);
        }

        public static BalanceImportResult ImportToAsset(string xlsxPath, GameConfigAsset targetAsset)
        {
            BalanceImportResult result = ImportAndValidate(xlsxPath);
            if (!result.IsSuccess || targetAsset == null)
            {
                return result;
            }

            ApplyWorkbookToAsset(result.Workbook, targetAsset);
            return result;
        }

        public static BalanceImportResult ImportWorkbookToAsset(BalanceWorkbookData workbook, GameConfigAsset targetAsset)
        {
            var validation = new BalanceValidationResult();
            new BalanceValidator().Validate(workbook, validation);
            var result = new BalanceImportResult(workbook, validation);
            if (!result.IsSuccess || targetAsset == null)
            {
                return result;
            }

            ApplyWorkbookToAsset(workbook, targetAsset);
            return result;
        }

        public static void ApplyWorkbookToAsset(BalanceWorkbookData wb, GameConfigAsset targetAsset)
        {
            if (wb == null)
            {
                throw new ArgumentNullException(nameof(wb));
            }

            if (targetAsset == null)
            {
                throw new ArgumentNullException(nameof(targetAsset));
            }

            var levels = new List<GameConfigAsset.LevelRecord>(wb.Levels.Count);
            foreach (LevelRow r in wb.Levels)
            {
                levels.Add(new GameConfigAsset.LevelRecord
                {
                    levelId = r.LevelId,
                    displayName = r.DisplayName,
                    configVersion = r.ConfigVersion,
                    initialGold = r.InitialGold,
                    bossTargetGold = r.BossTargetGold,
                    initialScore = r.InitialScore,
                    organicCapacity = r.OrganicCapacity,
                    recyclableCapacity = r.RecyclableCapacity,
                    hazardousCapacity = r.HazardousCapacity,
                    initialBlockSlots = r.InitialBlockSlots,
                    waveId = r.WaveId,
                    bossId = r.BossId,
                    orderBoardId = r.OrderBoardId
                });
            }

            var trashTypes = new List<GameConfigAsset.TrashTypeRecord>(wb.TrashTypes.Count);
            foreach (TrashTypeRow r in wb.TrashTypes)
            {
                trashTypes.Add(new GameConfigAsset.TrashTypeRecord
                {
                    trashId = r.TrashId,
                    displayName = r.DisplayName,
                    category = r.Category,
                    scrapGoldPerItem = r.ScrapGoldPerItem,
                    disposalGoldPerItem = r.DisposalGoldPerItem,
                    blockSize = r.BlockSize,
                    blocksPerSlot = r.BlocksPerSlot
                });
            }

            var trashPools = new List<GameConfigAsset.TrashPoolRecord>(wb.TrashPools.Count);
            foreach (TrashPoolRow r in wb.TrashPools)
            {
                trashPools.Add(new GameConfigAsset.TrashPoolRecord
                {
                    poolId = r.PoolId,
                    trashId = r.TrashId,
                    weight = r.Weight
                });
            }

            var waves = new List<GameConfigAsset.WaveRecord>(wb.Waves.Count);
            foreach (WaveRow r in wb.Waves)
            {
                waves.Add(new GameConfigAsset.WaveRecord
                {
                    waveId = r.WaveId,
                    balesPerBurst = r.BalesPerBurst,
                    burstDurationSeconds = r.BurstDurationSeconds,
                    restSeconds = r.RestSeconds,
                    trashPerBale = r.TrashPerBale,
                    baleTapCount = r.BaleTapCount,
                    baleLifetimeSeconds = r.BaleLifetimeSeconds,
                    trashLifetimeSeconds = r.TrashLifetimeSeconds,
                    trashPoolId = r.TrashPoolId,
                    repeatForever = r.RepeatForever
                });
            }

            var orderBoards = new List<GameConfigAsset.OrderBoardRecord>(wb.OrderBoards.Count);
            foreach (OrderBoardRow r in wb.OrderBoards)
            {
                orderBoards.Add(new GameConfigAsset.OrderBoardRecord
                {
                    orderBoardId = r.OrderBoardId,
                    activeOrderCount = r.ActiveOrderCount,
                    refreshEveryBursts = r.RefreshEveryBursts,
                    allowManualRefresh = r.AllowManualRefresh,
                    manualRefreshGold = r.ManualRefreshGold,
                    orderPoolId = r.OrderPoolId
                });
            }

            var orderTemplates = new List<GameConfigAsset.OrderTemplateRecord>(wb.OrderTemplates.Count);
            foreach (OrderTemplateRow r in wb.OrderTemplates)
            {
                orderTemplates.Add(new GameConfigAsset.OrderTemplateRecord
                {
                    orderId = r.OrderId,
                    displayName = r.DisplayName,
                    weight = r.Weight,
                    rewardMultiplierMin = r.RewardMultiplierMin,
                    rewardMultiplierMax = r.RewardMultiplierMax
                });
            }

            var orderPools = new List<GameConfigAsset.OrderPoolRecord>(wb.OrderPools.Count);
            foreach (OrderPoolRow r in wb.OrderPools)
            {
                orderPools.Add(new GameConfigAsset.OrderPoolRecord
                {
                    orderPoolId = r.OrderPoolId,
                    orderId = r.OrderId
                });
            }

            var orderLines = new List<GameConfigAsset.OrderLineRecord>(wb.OrderLines.Count);
            foreach (OrderLineRow r in wb.OrderLines)
            {
                orderLines.Add(new GameConfigAsset.OrderLineRecord
                {
                    orderId = r.OrderId,
                    lineIndex = r.LineIndex,
                    itemForm = r.ItemForm,
                    category = r.Category,
                    quantityMin = r.QuantityMin,
                    quantityMax = r.QuantityMax,
                    goldPerUnit = r.GoldPerUnit
                });
            }

            var recipes = new List<GameConfigAsset.RecipeRecord>(wb.Recipes.Count);
            foreach (RecipeRow r in wb.Recipes)
            {
                recipes.Add(new GameConfigAsset.RecipeRecord
                {
                    recipeId = r.RecipeId,
                    inputCategory = r.InputCategory,
                    inputForm = r.InputForm,
                    inputQuantity = r.InputQuantity,
                    outputForm = r.OutputForm,
                    outputQuantity = r.OutputQuantity,
                    goldCost = r.GoldCost
                });
            }

            var upgrades = new List<GameConfigAsset.UpgradeRecord>(wb.Upgrades.Count);
            foreach (UpgradeRow r in wb.Upgrades)
            {
                upgrades.Add(new GameConfigAsset.UpgradeRecord
                {
                    upgradeId = r.UpgradeId,
                    category = r.Category,
                    targetLevel = r.TargetLevel,
                    goldCost = r.GoldCost,
                    capacityAdded = r.CapacityAdded,
                    blockSlotsAdded = r.BlockSlotsAdded,
                    workerCountAdded = r.WorkerCountAdded,
                    workerCycleSeconds = r.WorkerCycleSeconds,
                    conveyorSpeedMultiplier = r.ConveyorSpeedMultiplier
                });
            }

            var bosses = new List<GameConfigAsset.BossRecord>(wb.Bosses.Count);
            foreach (BossRow r in wb.Bosses)
            {
                bosses.Add(new GameConfigAsset.BossRecord
                {
                    bossId = r.BossId,
                    hitPoints = r.HitPoints,
                    totalBales = r.TotalBales,
                    balesPerBurst = r.BalesPerBurst,
                    burstDurationSeconds = r.BurstDurationSeconds,
                    restSeconds = r.RestSeconds,
                    trashPerBale = r.TrashPerBale,
                    correctItemsRequired = r.CorrectItemsRequired,
                    damagePerPassedBale = r.DamagePerPassedBale,
                    timeLimitSeconds = r.TimeLimitSeconds,
                    trashPoolId = r.TrashPoolId,
                    baleTapCount = r.BaleTapCount,
                    baleLifetimeSeconds = r.BaleLifetimeSeconds,
                    trashLifetimeSeconds = r.TrashLifetimeSeconds,
                    neutralizerDamage = r.NeutralizerDamage,
                    neutralizerCancelBales = r.NeutralizerCancelBales,
                    neutralizerCarryLimit = r.NeutralizerCarryLimit,
                    pitHealHp = r.PitHealHp,
                    pitBaleHealHp = r.PitBaleHealHp,
                    neutralizerStunSeconds = r.NeutralizerStunSeconds,
                    skillId = r.SkillId
                });
            }

            var scoring = new List<GameConfigAsset.ScoringRecord>(wb.Scoring.Count);
            foreach (ScoringRow r in wb.Scoring)
            {
                scoring.Add(new GameConfigAsset.ScoringRecord
                {
                    levelId = r.LevelId,
                    wrongDropGoldPenalty = r.WrongDropGoldPenalty,
                    wrongDropScorePenalty = r.WrongDropScorePenalty,
                    pitItemGoldPenalty = r.PitItemGoldPenalty,
                    pitItemScorePenalty = r.PitItemScorePenalty,
                    unopenedBaleGoldPenalty = r.UnopenedBaleGoldPenalty,
                    unopenedBaleScorePenalty = r.UnopenedBaleScorePenalty,
                    oneStarMinScore = r.OneStarMinScore,
                    twoStarMinScore = r.TwoStarMinScore,
                    threeStarMinScore = r.ThreeStarMinScore
                });
            }

            targetAsset.ApplyFromData(
                levels,
                trashTypes,
                trashPools,
                waves,
                orderBoards,
                orderTemplates,
                orderPools,
                orderLines,
                recipes,
                upgrades,
                bosses,
                scoring);
        }

        [MenuItem("GreenFactory/Balance/Validate Balance Excel")]
        public static void ValidateDefaultBalanceMenu()
        {
            BalanceImportResult result = ImportAndValidate(DefaultBalancePath);
            if (!result.IsSuccess)
            {
                LogValidationErrors(result.Validation);
                return;
            }

            LogWorkbookSummary("Validation passed", result.Workbook);
        }

        [MenuItem("GreenFactory/Balance/Import Balance Excel")]
        public static void ImportDefaultBalanceMenu()
        {
            BalanceImportResult result = ImportAndValidate(DefaultBalancePath);
            if (!result.IsSuccess)
            {
                LogValidationErrors(result.Validation);
                return;
            }

            EnsureFolderExists(DataFolderPath);
            EnsureFolderExists(GameFeelFolderPath);

            GameConfigAsset gameConfig = GetOrCreateAsset<GameConfigAsset>(GameConfigAssetPath);
            ApplyWorkbookToAsset(result.Workbook, gameConfig);
            EditorUtility.SetDirty(gameConfig);

            EnsureDefaultAssetExists<GameplayRulesAsset>(GameplayRulesAssetPath);

            TrashSpriteCatalogAsset spriteCatalog = GetOrCreateAsset<TrashSpriteCatalogAsset>(TrashSpriteCatalogAssetPath);
            PopulateSpriteCatalog(result.Workbook, spriteCatalog);
            EditorUtility.SetDirty(spriteCatalog);

            EnsureDefaultAssetExists<GameFeelConfigAsset>(GameFeelConfigAssetPath);
            EnsureDefaultAssetExists<CameraShakeConfigAsset>(CameraShakeConfigAssetPath);
            EnsureDefaultAssetExists<UIFeedbackConfigAsset>(UIFeedbackConfigAssetPath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            LogWorkbookSummary("Import completed", result.Workbook);
        }

        private static void PopulateSpriteCatalog(BalanceWorkbookData wb, TrashSpriteCatalogAsset catalog)
        {
            var entries = new List<TrashSpriteCatalogAsset.Entry>(wb.TrashTypes.Count);
            Sprite fallback = null;

            foreach (TrashTypeRow row in wb.TrashTypes)
            {
                string spritePath = $"{TrashSpritesFolderPath}/{row.TrashId}.png";
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                if (sprite == null)
                {
                    Debug.LogWarning($"[BalanceImporter] Missing sprite for trashId '{row.TrashId}' at '{spritePath}'.");
                }
                else
                {
                    if (string.Equals(row.TrashId, "fruit_peel", StringComparison.Ordinal) || fallback == null)
                    {
                        fallback = sprite;
                    }
                }

                entries.Add(new TrashSpriteCatalogAsset.Entry
                {
                    trashId = row.TrashId,
                    sprite = sprite
                });
            }

            catalog.SetEntries(fallback, entries);
        }

        private static T GetOrCreateAsset<T>(string assetPath) where T : ScriptableObject
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (existing != null)
            {
                return existing;
            }

            T created = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(created, assetPath);
            return created;
        }

        private static void EnsureDefaultAssetExists<T>(string assetPath) where T : ScriptableObject
        {
            if (AssetDatabase.LoadAssetAtPath<T>(assetPath) != null)
            {
                return;
            }

            T created = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(created, assetPath);
            EditorUtility.SetDirty(created);
        }

        private static void EnsureFolderExists(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folderPath)?.Replace('\\', '/');
            string folderName = Path.GetFileName(folderPath);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolderExists(parent);
            }

            AssetDatabase.CreateFolder(parent, folderName);
        }

        private static void LogValidationErrors(BalanceValidationResult validation)
        {
            foreach (BalanceValidationError error in validation.Errors)
            {
                Debug.LogError(error.ToString());
            }

            Debug.LogError(
                $"[BalanceImporter] Validation failed with {validation.Errors.Count} error(s). Aborting without modifying existing assets.");
        }

        private static void LogWorkbookSummary(string prefix, BalanceWorkbookData wb)
        {
            Debug.Log(
                $"[BalanceImporter] {prefix}: " +
                $"Levels={wb.Levels.Count}, TrashTypes={wb.TrashTypes.Count}, TrashPools={wb.TrashPools.Count}, " +
                $"Waves={wb.Waves.Count}, OrderBoards={wb.OrderBoards.Count}, OrderTemplates={wb.OrderTemplates.Count}, " +
                $"OrderPools={wb.OrderPools.Count}, OrderLines={wb.OrderLines.Count}, Recipes={wb.Recipes.Count}, " +
                $"Upgrades={wb.Upgrades.Count}, Bosses={wb.Bosses.Count}, Scoring={wb.Scoring.Count}.");
        }
    }
}
