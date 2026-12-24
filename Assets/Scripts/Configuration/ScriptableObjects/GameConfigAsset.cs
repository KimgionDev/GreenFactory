using System;
using System.Collections.Generic;
using GreenFactory.Domain;
using UnityEngine;

namespace GreenFactory.Configuration
{
    /// <summary>
    /// ScriptableObject holding all 12 imported balance tables for offline/local configuration.
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "GreenFactory/Config/Game Config")]
    public sealed class GameConfigAsset : ScriptableObject
    {
        [Serializable]
        public struct LevelRecord
        {
            public string levelId;
            public string displayName;
            public string configVersion;
            public int initialGold;
            public int bossTargetGold;
            public int initialScore;
            public int organicCapacity;
            public int recyclableCapacity;
            public int hazardousCapacity;
            public int initialBlockSlots;
            public string waveId;
            public string bossId;
            public string orderBoardId;
        }

        [Serializable]
        public struct TrashTypeRecord
        {
            public string trashId;
            public string displayName;
            public string category;
            public int scrapGoldPerItem;
            public int disposalGoldPerItem;
            public int blockSize;
            public int blocksPerSlot;
        }

        [Serializable]
        public struct TrashPoolRecord
        {
            public string poolId;
            public string trashId;
            public double weight;
        }

        [Serializable]
        public struct WaveRecord
        {
            public string waveId;
            public int balesPerBurst;
            public double burstDurationSeconds;
            public double restSeconds;
            public int trashPerBale;
            public int baleTapCount;
            public double baleLifetimeSeconds;
            public double trashLifetimeSeconds;
            public string trashPoolId;
            public bool repeatForever;
        }

        [Serializable]
        public struct OrderBoardRecord
        {
            public string orderBoardId;
            public int activeOrderCount;
            public int refreshEveryBursts;
            public bool allowManualRefresh;
            public int manualRefreshGold;
            public string orderPoolId;
        }

        [Serializable]
        public struct OrderTemplateRecord
        {
            public string orderId;
            public string displayName;
            public double weight;
            public double rewardMultiplierMin;
            public double rewardMultiplierMax;
        }

        [Serializable]
        public struct OrderPoolRecord
        {
            public string orderPoolId;
            public string orderId;
        }

        [Serializable]
        public struct OrderLineRecord
        {
            public string orderId;
            public int lineIndex;
            public string itemForm;
            public string category;
            public int quantityMin;
            public int quantityMax;
            public int goldPerUnit;
        }

        [Serializable]
        public struct RecipeRecord
        {
            public string recipeId;
            public string inputCategory;
            public string inputForm;
            public int inputQuantity;
            public string outputForm;
            public int outputQuantity;
            public int goldCost;
        }

        [Serializable]
        public struct UpgradeRecord
        {
            public string upgradeId;
            public string category;
            public int targetLevel;
            public int goldCost;
            public int capacityAdded;
            public int blockSlotsAdded;
            public int workerCountAdded;
            public double workerCycleSeconds;
            public double conveyorSpeedMultiplier;
        }

        [Serializable]
        public struct BossRecord
        {
            public string bossId;
            public int hitPoints;
            public int totalBales;
            public int balesPerBurst;
            public double burstDurationSeconds;
            public double restSeconds;
            public int trashPerBale;
            public int correctItemsRequired;
            public int damagePerPassedBale;
            public double timeLimitSeconds;
            public string trashPoolId;
            public int baleTapCount;
            public double baleLifetimeSeconds;
            public double trashLifetimeSeconds;
            public int neutralizerDamage;
            public int neutralizerCancelBales;
            public int neutralizerCarryLimit;
            public int pitHealHp;
            public int pitBaleHealHp;
            public double neutralizerStunSeconds;
            public string skillId;
        }

        [Serializable]
        public struct ScoringRecord
        {
            public string levelId;
            public int wrongDropGoldPenalty;
            public int wrongDropScorePenalty;
            public int pitItemGoldPenalty;
            public int pitItemScorePenalty;
            public int unopenedBaleGoldPenalty;
            public int unopenedBaleScorePenalty;
            public int oneStarMinScore;
            public int twoStarMinScore;
            public int threeStarMinScore;
        }

        [SerializeField] private List<LevelRecord> _levels = new List<LevelRecord>();
        [SerializeField] private List<TrashTypeRecord> _trashTypes = new List<TrashTypeRecord>();
        [SerializeField] private List<TrashPoolRecord> _trashPools = new List<TrashPoolRecord>();
        [SerializeField] private List<WaveRecord> _waves = new List<WaveRecord>();
        [SerializeField] private List<OrderBoardRecord> _orderBoards = new List<OrderBoardRecord>();
        [SerializeField] private List<OrderTemplateRecord> _orderTemplates = new List<OrderTemplateRecord>();
        [SerializeField] private List<OrderPoolRecord> _orderPools = new List<OrderPoolRecord>();
        [SerializeField] private List<OrderLineRecord> _orderLines = new List<OrderLineRecord>();
        [SerializeField] private List<RecipeRecord> _recipes = new List<RecipeRecord>();
        [SerializeField] private List<UpgradeRecord> _upgrades = new List<UpgradeRecord>();
        [SerializeField] private List<BossRecord> _bosses = new List<BossRecord>();
        [SerializeField] private List<ScoringRecord> _scoring = new List<ScoringRecord>();

        public void ApplyFromData(
            List<LevelRecord> levels,
            List<TrashTypeRecord> trashTypes,
            List<TrashPoolRecord> trashPools,
            List<WaveRecord> waves,
            List<OrderBoardRecord> orderBoards,
            List<OrderTemplateRecord> orderTemplates,
            List<OrderPoolRecord> orderPools,
            List<OrderLineRecord> orderLines,
            List<RecipeRecord> recipes,
            List<UpgradeRecord> upgrades,
            List<BossRecord> bosses,
            List<ScoringRecord> scoring)
        {
            ReplaceList(_levels, levels);
            ReplaceList(_trashTypes, trashTypes);
            ReplaceList(_trashPools, trashPools);
            ReplaceList(_waves, waves);
            ReplaceList(_orderBoards, orderBoards);
            ReplaceList(_orderTemplates, orderTemplates);
            ReplaceList(_orderPools, orderPools);
            ReplaceList(_orderLines, orderLines);
            ReplaceList(_recipes, recipes);
            ReplaceList(_upgrades, upgrades);
            ReplaceList(_bosses, bosses);
            ReplaceList(_scoring, scoring);
        }

        public GameConfigSnapshot ToSnapshot(GameplayRulesAsset rules = null)
        {
            string configVersion = _levels.Count > 0 && !string.IsNullOrWhiteSpace(_levels[0].configVersion)
                ? _levels[0].configVersion
                : "unknown";

            var levels = new List<LevelConfigData>(_levels.Count);
            for (int i = 0; i < _levels.Count; i++)
            {
                LevelRecord r = _levels[i];
                levels.Add(new LevelConfigData(
                    r.levelId, r.displayName, r.configVersion, r.initialGold, r.bossTargetGold,
                    r.initialScore, r.organicCapacity, r.recyclableCapacity, r.hazardousCapacity,
                    r.initialBlockSlots, r.waveId, r.bossId, r.orderBoardId));
            }

            var trashTypes = new List<TrashTypeData>(_trashTypes.Count);
            for (int i = 0; i < _trashTypes.Count; i++)
            {
                TrashTypeRecord r = _trashTypes[i];
                if (string.IsNullOrWhiteSpace(r.trashId))
                {
                    continue;
                }

                trashTypes.Add(new TrashTypeData(
                    r.trashId,
                    r.displayName,
                    ParseCategory(r.category),
                    r.scrapGoldPerItem,
                    r.disposalGoldPerItem,
                    r.blockSize,
                    r.blocksPerSlot));
            }

            var trashPools = new List<TrashPoolEntryData>(_trashPools.Count);
            for (int i = 0; i < _trashPools.Count; i++)
            {
                TrashPoolRecord r = _trashPools[i];
                trashPools.Add(new TrashPoolEntryData(r.poolId, r.trashId, r.weight));
            }

            var waves = new List<WaveConfigData>(_waves.Count);
            for (int i = 0; i < _waves.Count; i++)
            {
                WaveRecord r = _waves[i];
                waves.Add(new WaveConfigData(
                    r.waveId, r.balesPerBurst, r.burstDurationSeconds, r.restSeconds, r.trashPerBale,
                    r.baleTapCount, r.baleLifetimeSeconds, r.trashLifetimeSeconds, r.trashPoolId, r.repeatForever));
            }

            var orderBoards = new List<OrderBoardConfigData>(_orderBoards.Count);
            for (int i = 0; i < _orderBoards.Count; i++)
            {
                OrderBoardRecord r = _orderBoards[i];
                orderBoards.Add(new OrderBoardConfigData(
                    r.orderBoardId, r.activeOrderCount, r.refreshEveryBursts,
                    r.allowManualRefresh, r.manualRefreshGold, r.orderPoolId));
            }

            var orderTemplates = new List<OrderTemplateConfigData>(_orderTemplates.Count);
            for (int i = 0; i < _orderTemplates.Count; i++)
            {
                OrderTemplateRecord r = _orderTemplates[i];
                orderTemplates.Add(new OrderTemplateConfigData(
                    r.orderId, r.displayName, r.weight, r.rewardMultiplierMin, r.rewardMultiplierMax));
            }

            var orderPools = new List<OrderPoolEntryData>(_orderPools.Count);
            for (int i = 0; i < _orderPools.Count; i++)
            {
                OrderPoolRecord r = _orderPools[i];
                orderPools.Add(new OrderPoolEntryData(r.orderPoolId, r.orderId));
            }

            var orderLines = new List<OrderLineConfigData>(_orderLines.Count);
            for (int i = 0; i < _orderLines.Count; i++)
            {
                OrderLineRecord r = _orderLines[i];
                orderLines.Add(new OrderLineConfigData(
                    r.orderId, r.lineIndex, r.itemForm, ParseCategory(r.category),
                    r.quantityMin, r.quantityMax, r.goldPerUnit));
            }

            var recipes = new List<RecipeConfigData>(_recipes.Count);
            for (int i = 0; i < _recipes.Count; i++)
            {
                RecipeRecord r = _recipes[i];
                recipes.Add(new RecipeConfigData(
                    r.recipeId, ParseCategory(r.inputCategory), r.inputForm, r.inputQuantity,
                    r.outputForm, r.outputQuantity, r.goldCost));
            }

            var upgrades = new List<UpgradeConfigData>(_upgrades.Count);
            for (int i = 0; i < _upgrades.Count; i++)
            {
                UpgradeRecord r = _upgrades[i];
                upgrades.Add(new UpgradeConfigData(
                    r.upgradeId, r.category, r.targetLevel, r.goldCost, r.capacityAdded,
                    r.blockSlotsAdded, r.workerCountAdded, r.workerCycleSeconds, r.conveyorSpeedMultiplier));
            }

            var bosses = new List<BossConfigData>(_bosses.Count);
            for (int i = 0; i < _bosses.Count; i++)
            {
                BossRecord r = _bosses[i];
                bosses.Add(new BossConfigData(
                    r.bossId, r.hitPoints, r.totalBales, r.balesPerBurst, r.burstDurationSeconds,
                    r.restSeconds, r.trashPerBale, r.correctItemsRequired, r.damagePerPassedBale,
                    r.timeLimitSeconds, r.trashPoolId, r.baleTapCount, r.baleLifetimeSeconds,
                    r.trashLifetimeSeconds, r.neutralizerDamage, r.neutralizerCancelBales,
                    r.neutralizerCarryLimit, r.pitHealHp, r.pitBaleHealHp,
                    r.neutralizerStunSeconds, r.skillId));
            }

            var scoring = new List<ScoringConfigData>(_scoring.Count);
            for (int i = 0; i < _scoring.Count; i++)
            {
                ScoringRecord r = _scoring[i];
                scoring.Add(new ScoringConfigData(
                    r.levelId, r.wrongDropGoldPenalty, r.wrongDropScorePenalty,
                    r.pitItemGoldPenalty, r.pitItemScorePenalty, r.unopenedBaleGoldPenalty,
                    r.unopenedBaleScorePenalty, r.oneStarMinScore, r.twoStarMinScore, r.threeStarMinScore));
            }

            GameplayRulesData rulesData = rules != null
                ? rules.ToDomainData()
                : new GameplayRulesData(configVersion);

            return new GameConfigSnapshot(
                configVersion,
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
                scoring,
                rulesData);
        }

        private static void ReplaceList<T>(List<T> target, List<T> source)
        {
            target.Clear();
            if (source != null)
            {
                target.AddRange(source);
            }
        }

        private static TrashCategory ParseCategory(string value)
        {
            return Enum.TryParse(value, ignoreCase: false, out TrashCategory parsed)
                ? parsed
                : TrashCategory.Organic;
        }
    }
}
