using System;
using System.Collections.Generic;

namespace GreenFactory.Editor.BalanceImporter
{
    /// <summary>
    /// Validates all 12 balance tables: keys, foreign keys, enums, weights, min<=max, and value ranges.
    /// </summary>
    public sealed class BalanceValidator
    {
        private static readonly HashSet<string> ValidTrashCategories = new HashSet<string>(StringComparer.Ordinal)
        {
            "Organic", "Recyclable", "Hazardous"
        };

        private static readonly HashSet<string> ValidItemForms = new HashSet<string>(StringComparer.Ordinal)
        {
            "Loose", "Block", "Neutralizer"
        };

        private static readonly HashSet<string> ValidUpgradeCategories = new HashSet<string>(StringComparer.Ordinal)
        {
            "Organic", "Recyclable", "Hazardous", "Any", "OrganicOrRecyclable"
        };

        public BalanceValidationResult Validate(BalanceWorkbookData workbook, BalanceValidationResult existingResult = null)
        {
            BalanceValidationResult result = existingResult ?? new BalanceValidationResult();
            if (workbook == null)
            {
                result.AddError("Workbook", 0, "Workbook data is null.");
                return result;
            }

            ValidateRequiredNonEmpty(workbook.Levels, "Levels", result);
            ValidateRequiredNonEmpty(workbook.TrashTypes, "TrashTypes", result);
            ValidateRequiredNonEmpty(workbook.TrashPools, "TrashPools", result);
            ValidateRequiredNonEmpty(workbook.Waves, "Waves", result);
            ValidateRequiredNonEmpty(workbook.OrderBoards, "OrderBoards", result);
            ValidateRequiredNonEmpty(workbook.OrderTemplates, "OrderTemplates", result);
            ValidateRequiredNonEmpty(workbook.OrderPools, "OrderPools", result);
            ValidateRequiredNonEmpty(workbook.OrderLines, "OrderLines", result);
            ValidateRequiredNonEmpty(workbook.Recipes, "Recipes", result);
            ValidateRequiredNonEmpty(workbook.Upgrades, "Upgrades", result);
            ValidateRequiredNonEmpty(workbook.Bosses, "Bosses", result);
            ValidateRequiredNonEmpty(workbook.Scoring, "Scoring", result);

            Dictionary<string, TrashTypeRow> trashTypes = ValidateTrashTypes(workbook.TrashTypes, result);
            HashSet<string> trashPoolIds = ValidateTrashPools(workbook.TrashPools, trashTypes, result);
            Dictionary<string, WaveRow> waves = ValidateWaves(workbook.Waves, trashPoolIds, result);
            Dictionary<string, BossRow> bosses = ValidateBosses(workbook.Bosses, trashPoolIds, result);
            Dictionary<string, OrderTemplateRow> orderTemplates = ValidateOrderTemplates(workbook.OrderTemplates, result);
            HashSet<string> orderPoolIds = ValidateOrderPools(workbook.OrderPools, orderTemplates, result);
            Dictionary<string, OrderBoardRow> orderBoards = ValidateOrderBoards(workbook.OrderBoards, orderPoolIds, result);
            ValidateOrderLines(workbook.OrderLines, orderTemplates, result);
            ValidateRecipes(workbook.Recipes, result);
            ValidateUpgrades(workbook.Upgrades, result);
            Dictionary<string, LevelRow> levels = ValidateLevels(workbook.Levels, waves, bosses, orderBoards, result);
            ValidateScoring(workbook.Scoring, levels, result);

            return result;
        }

        private static void ValidateRequiredNonEmpty<T>(List<T> rows, string sheetName, BalanceValidationResult result)
        {
            if (rows == null || rows.Count == 0)
            {
                result.AddError(sheetName, 2, $"Sheet '{sheetName}' must contain at least one data row.");
            }
        }

        private static Dictionary<string, TrashTypeRow> ValidateTrashTypes(
            List<TrashTypeRow> rows,
            BalanceValidationResult result)
        {
            var byId = new Dictionary<string, TrashTypeRow>(StringComparer.Ordinal);
            if (rows == null)
            {
                return byId;
            }

            foreach (TrashTypeRow row in rows)
            {
                if (string.IsNullOrEmpty(row.TrashId))
                {
                    result.AddError("TrashTypes", row.RowNumber, "trashId", "trashId cannot be empty.");
                    continue;
                }

                if (!byId.TryAdd(row.TrashId, row))
                {
                    result.AddError("TrashTypes", row.RowNumber, "trashId", $"Duplicate trashId '{row.TrashId}'.");
                }

                if (!ValidTrashCategories.Contains(row.Category))
                {
                    result.AddError("TrashTypes", row.RowNumber, "category", $"Invalid category '{row.Category}'.");
                }

                if (row.ScrapGoldPerItem < 0)
                {
                    result.AddError("TrashTypes", row.RowNumber, "scrapGoldPerItem", "scrapGoldPerItem must be >= 0.");
                }

                if (row.DisposalGoldPerItem < 0)
                {
                    result.AddError("TrashTypes", row.RowNumber, "disposalGoldPerItem", "disposalGoldPerItem must be >= 0.");
                }

                if (row.BlockSize <= 0)
                {
                    result.AddError("TrashTypes", row.RowNumber, "blockSize", "blockSize must be > 0.");
                }

                if (row.BlocksPerSlot <= 0)
                {
                    result.AddError("TrashTypes", row.RowNumber, "blocksPerSlot", "blocksPerSlot must be > 0.");
                }
            }

            return byId;
        }

        private static HashSet<string> ValidateTrashPools(
            List<TrashPoolRow> rows,
            Dictionary<string, TrashTypeRow> trashTypes,
            BalanceValidationResult result)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            var weightSums = new Dictionary<string, double>(StringComparer.Ordinal);
            var firstRowByPool = new Dictionary<string, int>(StringComparer.Ordinal);
            if (rows == null)
            {
                return new HashSet<string>(StringComparer.Ordinal);
            }

            foreach (TrashPoolRow row in rows)
            {
                if (string.IsNullOrEmpty(row.PoolId))
                {
                    result.AddError("TrashPools", row.RowNumber, "poolId", "poolId cannot be empty.");
                    continue;
                }

                if (string.IsNullOrEmpty(row.TrashId))
                {
                    result.AddError("TrashPools", row.RowNumber, "trashId", "trashId cannot be empty.");
                    continue;
                }

                string compositeKey = $"{row.PoolId}\u001F{row.TrashId}";
                if (!keys.Add(compositeKey))
                {
                    result.AddError(
                        "TrashPools",
                        row.RowNumber,
                        "trashId",
                        $"Duplicate (poolId, trashId) = ('{row.PoolId}', '{row.TrashId}').");
                }

                if (!trashTypes.ContainsKey(row.TrashId))
                {
                    result.AddError(
                        "TrashPools",
                        row.RowNumber,
                        "trashId",
                        $"Unknown trashId '{row.TrashId}' not found in TrashTypes.");
                }

                if (row.Weight < 0)
                {
                    result.AddError("TrashPools", row.RowNumber, "weight", $"weight must be >= 0 (found {row.Weight}).");
                }

                if (!firstRowByPool.ContainsKey(row.PoolId))
                {
                    firstRowByPool[row.PoolId] = row.RowNumber;
                    weightSums[row.PoolId] = 0d;
                }

                weightSums[row.PoolId] += row.Weight;
            }

            foreach (KeyValuePair<string, double> pair in weightSums)
            {
                if (pair.Value <= 0d)
                {
                    result.AddError(
                        "TrashPools",
                        firstRowByPool[pair.Key],
                        "weight",
                        $"Total weight for pool '{pair.Key}' must be > 0 (found {pair.Value}).");
                }
            }

            return new HashSet<string>(weightSums.Keys, StringComparer.Ordinal);
        }

        private static Dictionary<string, WaveRow> ValidateWaves(
            List<WaveRow> rows,
            HashSet<string> trashPoolIds,
            BalanceValidationResult result)
        {
            var byId = new Dictionary<string, WaveRow>(StringComparer.Ordinal);
            if (rows == null)
            {
                return byId;
            }

            foreach (WaveRow row in rows)
            {
                if (string.IsNullOrEmpty(row.WaveId))
                {
                    result.AddError("Waves", row.RowNumber, "waveId", "waveId cannot be empty.");
                    continue;
                }

                if (!byId.TryAdd(row.WaveId, row))
                {
                    result.AddError("Waves", row.RowNumber, "waveId", $"Duplicate waveId '{row.WaveId}'.");
                }

                if (row.BalesPerBurst <= 0)
                {
                    result.AddError("Waves", row.RowNumber, "balesPerBurst", "balesPerBurst must be > 0.");
                }

                if (row.BurstDurationSeconds <= 0)
                {
                    result.AddError("Waves", row.RowNumber, "burstDurationSeconds", "burstDurationSeconds must be > 0.");
                }

                if (row.RestSeconds < 0)
                {
                    result.AddError("Waves", row.RowNumber, "restSeconds", "restSeconds must be >= 0.");
                }

                if (row.TrashPerBale <= 0)
                {
                    result.AddError("Waves", row.RowNumber, "trashPerBale", "trashPerBale must be > 0.");
                }

                if (row.BaleTapCount <= 0)
                {
                    result.AddError("Waves", row.RowNumber, "baleTapCount", "baleTapCount must be > 0.");
                }

                if (row.BaleLifetimeSeconds <= 0)
                {
                    result.AddError("Waves", row.RowNumber, "baleLifetimeSeconds", "baleLifetimeSeconds must be > 0.");
                }

                if (row.TrashLifetimeSeconds <= 0)
                {
                    result.AddError("Waves", row.RowNumber, "trashLifetimeSeconds", "trashLifetimeSeconds must be > 0.");
                }

                if (!trashPoolIds.Contains(row.TrashPoolId))
                {
                    result.AddError(
                        "Waves",
                        row.RowNumber,
                        "trashPoolId",
                        $"Unknown trashPoolId '{row.TrashPoolId}' not found in TrashPools.");
                }
            }

            return byId;
        }

        private static Dictionary<string, BossRow> ValidateBosses(
            List<BossRow> rows,
            HashSet<string> trashPoolIds,
            BalanceValidationResult result)
        {
            var byId = new Dictionary<string, BossRow>(StringComparer.Ordinal);
            if (rows == null)
            {
                return byId;
            }

            foreach (BossRow row in rows)
            {
                if (string.IsNullOrEmpty(row.BossId))
                {
                    result.AddError("Bosses", row.RowNumber, "bossId", "bossId cannot be empty.");
                    continue;
                }

                if (!byId.TryAdd(row.BossId, row))
                {
                    result.AddError("Bosses", row.RowNumber, "bossId", $"Duplicate bossId '{row.BossId}'.");
                }

                if (row.HitPoints <= 0)
                {
                    result.AddError("Bosses", row.RowNumber, "hitPoints", "hitPoints must be > 0.");
                }

                if (row.TotalBales < 0)
                {
                    result.AddError("Bosses", row.RowNumber, "totalBales", "totalBales must be >= 0.");
                }

                if (row.BalesPerBurst <= 0)
                {
                    result.AddError("Bosses", row.RowNumber, "balesPerBurst", "balesPerBurst must be > 0.");
                }

                if (row.BurstDurationSeconds <= 0)
                {
                    result.AddError("Bosses", row.RowNumber, "burstDurationSeconds", "burstDurationSeconds must be > 0.");
                }

                if (row.RestSeconds < 0)
                {
                    result.AddError("Bosses", row.RowNumber, "restSeconds", "restSeconds must be >= 0.");
                }

                if (row.TrashPerBale <= 0)
                {
                    result.AddError("Bosses", row.RowNumber, "trashPerBale", "trashPerBale must be > 0.");
                }

                if (row.CorrectItemsRequired < 1 || row.CorrectItemsRequired > row.TrashPerBale)
                {
                    result.AddError(
                        "Bosses",
                        row.RowNumber,
                        "correctItemsRequired",
                        $"correctItemsRequired ({row.CorrectItemsRequired}) must be in 1..{row.TrashPerBale}.");
                }

                if (row.DamagePerPassedBale <= 0)
                {
                    result.AddError("Bosses", row.RowNumber, "damagePerPassedBale", "damagePerPassedBale must be > 0.");
                }

                if (row.TimeLimitSeconds <= 0)
                {
                    result.AddError("Bosses", row.RowNumber, "timeLimitSeconds", "timeLimitSeconds must be > 0.");
                }

                if (!trashPoolIds.Contains(row.TrashPoolId))
                {
                    result.AddError(
                        "Bosses",
                        row.RowNumber,
                        "trashPoolId",
                        $"Unknown trashPoolId '{row.TrashPoolId}' not found in TrashPools.");
                }

                if (row.BaleTapCount <= 0)
                {
                    result.AddError("Bosses", row.RowNumber, "baleTapCount", "baleTapCount must be > 0.");
                }

                if (row.BaleLifetimeSeconds <= 0)
                {
                    result.AddError("Bosses", row.RowNumber, "baleLifetimeSeconds", "baleLifetimeSeconds must be > 0.");
                }

                if (row.TrashLifetimeSeconds <= 0)
                {
                    result.AddError("Bosses", row.RowNumber, "trashLifetimeSeconds", "trashLifetimeSeconds must be > 0.");
                }

                if (row.NeutralizerDamage < 0 || row.NeutralizerCancelBales < 0 || row.NeutralizerCarryLimit < 0
                    || row.PitHealHp < 0 || row.PitBaleHealHp < 0 || row.NeutralizerStunSeconds < 0)
                {
                    result.AddError("Bosses", row.RowNumber, "Neutralizer/Pit values must be >= 0.");
                }
            }

            return byId;
        }

        private static Dictionary<string, OrderTemplateRow> ValidateOrderTemplates(
            List<OrderTemplateRow> rows,
            BalanceValidationResult result)
        {
            var byId = new Dictionary<string, OrderTemplateRow>(StringComparer.Ordinal);
            if (rows == null)
            {
                return byId;
            }

            foreach (OrderTemplateRow row in rows)
            {
                if (string.IsNullOrEmpty(row.OrderId))
                {
                    result.AddError("OrderTemplates", row.RowNumber, "orderId", "orderId cannot be empty.");
                    continue;
                }

                if (!byId.TryAdd(row.OrderId, row))
                {
                    result.AddError("OrderTemplates", row.RowNumber, "orderId", $"Duplicate orderId '{row.OrderId}'.");
                }

                if (row.Weight < 0)
                {
                    result.AddError("OrderTemplates", row.RowNumber, "weight", "weight must be >= 0.");
                }

                if (row.RewardMultiplierMin <= 0)
                {
                    result.AddError("OrderTemplates", row.RowNumber, "rewardMultiplierMin", "rewardMultiplierMin must be > 0.");
                }

                if (row.RewardMultiplierMin > row.RewardMultiplierMax)
                {
                    result.AddError(
                        "OrderTemplates",
                        row.RowNumber,
                        "rewardMultiplierMin",
                        $"rewardMultiplierMin ({row.RewardMultiplierMin}) must be <= rewardMultiplierMax ({row.RewardMultiplierMax}).");
                }
            }

            return byId;
        }

        private static HashSet<string> ValidateOrderPools(
            List<OrderPoolRow> rows,
            Dictionary<string, OrderTemplateRow> orderTemplates,
            BalanceValidationResult result)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            var weightSums = new Dictionary<string, double>(StringComparer.Ordinal);
            var firstRowByPool = new Dictionary<string, int>(StringComparer.Ordinal);
            if (rows == null)
            {
                return new HashSet<string>(StringComparer.Ordinal);
            }

            foreach (OrderPoolRow row in rows)
            {
                if (string.IsNullOrEmpty(row.OrderPoolId))
                {
                    result.AddError("OrderPools", row.RowNumber, "orderPoolId", "orderPoolId cannot be empty.");
                    continue;
                }

                if (string.IsNullOrEmpty(row.OrderId))
                {
                    result.AddError("OrderPools", row.RowNumber, "orderId", "orderId cannot be empty.");
                    continue;
                }

                string compositeKey = $"{row.OrderPoolId}\u001F{row.OrderId}";
                if (!keys.Add(compositeKey))
                {
                    result.AddError(
                        "OrderPools",
                        row.RowNumber,
                        "orderId",
                        $"Duplicate (orderPoolId, orderId) = ('{row.OrderPoolId}', '{row.OrderId}').");
                }

                if (!firstRowByPool.ContainsKey(row.OrderPoolId))
                {
                    firstRowByPool[row.OrderPoolId] = row.RowNumber;
                    weightSums[row.OrderPoolId] = 0d;
                }

                if (!orderTemplates.TryGetValue(row.OrderId, out OrderTemplateRow template))
                {
                    result.AddError(
                        "OrderPools",
                        row.RowNumber,
                        "orderId",
                        $"Unknown orderId '{row.OrderId}' not found in OrderTemplates.");
                }
                else
                {
                    weightSums[row.OrderPoolId] += template.Weight;
                }
            }

            foreach (KeyValuePair<string, double> pair in weightSums)
            {
                if (pair.Value <= 0d)
                {
                    result.AddError(
                        "OrderPools",
                        firstRowByPool[pair.Key],
                        "orderPoolId",
                        $"Total weight for orderPoolId '{pair.Key}' must be > 0 (found {pair.Value}).");
                }
            }

            return new HashSet<string>(weightSums.Keys, StringComparer.Ordinal);
        }

        private static Dictionary<string, OrderBoardRow> ValidateOrderBoards(
            List<OrderBoardRow> rows,
            HashSet<string> orderPoolIds,
            BalanceValidationResult result)
        {
            var byId = new Dictionary<string, OrderBoardRow>(StringComparer.Ordinal);
            if (rows == null)
            {
                return byId;
            }

            foreach (OrderBoardRow row in rows)
            {
                if (string.IsNullOrEmpty(row.OrderBoardId))
                {
                    result.AddError("OrderBoards", row.RowNumber, "orderBoardId", "orderBoardId cannot be empty.");
                    continue;
                }

                if (!byId.TryAdd(row.OrderBoardId, row))
                {
                    result.AddError(
                        "OrderBoards",
                        row.RowNumber,
                        "orderBoardId",
                        $"Duplicate orderBoardId '{row.OrderBoardId}'.");
                }

                if (row.ActiveOrderCount <= 0)
                {
                    result.AddError("OrderBoards", row.RowNumber, "activeOrderCount", "activeOrderCount must be > 0.");
                }

                if (row.RefreshEveryBursts < 1)
                {
                    result.AddError("OrderBoards", row.RowNumber, "refreshEveryBursts", "refreshEveryBursts must be >= 1.");
                }

                if (row.ManualRefreshGold < 0)
                {
                    result.AddError("OrderBoards", row.RowNumber, "manualRefreshGold", "manualRefreshGold must be >= 0.");
                }

                if (!orderPoolIds.Contains(row.OrderPoolId))
                {
                    result.AddError(
                        "OrderBoards",
                        row.RowNumber,
                        "orderPoolId",
                        $"Unknown orderPoolId '{row.OrderPoolId}' not found in OrderPools.");
                }
            }

            return byId;
        }

        private static void ValidateOrderLines(
            List<OrderLineRow> rows,
            Dictionary<string, OrderTemplateRow> orderTemplates,
            BalanceValidationResult result)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            var templatesWithLines = new HashSet<string>(StringComparer.Ordinal);
            if (rows != null)
            foreach (OrderLineRow row in rows)
            {
                if (string.IsNullOrEmpty(row.OrderId))
                {
                    result.AddError("OrderLines", row.RowNumber, "orderId", "orderId cannot be empty.");
                    continue;
                }

                string compositeKey = $"{row.OrderId}\u001F{row.LineIndex}";
                if (!keys.Add(compositeKey))
                {
                    result.AddError(
                        "OrderLines",
                        row.RowNumber,
                        "lineIndex",
                        $"Duplicate (orderId, lineIndex) = ('{row.OrderId}', {row.LineIndex}).");
                }

                if (!orderTemplates.ContainsKey(row.OrderId))
                {
                    result.AddError(
                        "OrderLines",
                        row.RowNumber,
                        "orderId",
                        $"Unknown orderId '{row.OrderId}' not found in OrderTemplates.");
                }
                else
                {
                    templatesWithLines.Add(row.OrderId);
                }

                if (!ValidItemForms.Contains(row.ItemForm))
                {
                    result.AddError("OrderLines", row.RowNumber, "itemForm", $"Invalid itemForm '{row.ItemForm}'.");
                }

                if (!ValidTrashCategories.Contains(row.Category))
                {
                    result.AddError("OrderLines", row.RowNumber, "category", $"Invalid category '{row.Category}'.");
                }

                if (row.LineIndex < 1)
                {
                    result.AddError("OrderLines", row.RowNumber, "lineIndex", "lineIndex must be >= 1.");
                }

                if (row.QuantityMin < 1)
                {
                    result.AddError("OrderLines", row.RowNumber, "quantityMin", "quantityMin must be >= 1.");
                }

                if (row.QuantityMin > row.QuantityMax)
                {
                    result.AddError(
                        "OrderLines",
                        row.RowNumber,
                        "quantityMin",
                        $"quantityMin ({row.QuantityMin}) must be <= quantityMax ({row.QuantityMax}).");
                }

                if (row.GoldPerUnit < 0)
                {
                    result.AddError("OrderLines", row.RowNumber, "goldPerUnit", "goldPerUnit must be >= 0.");
                }
            }

            foreach (KeyValuePair<string, OrderTemplateRow> pair in orderTemplates)
            {
                if (!templatesWithLines.Contains(pair.Key))
                {
                    result.AddError(
                        "OrderTemplates",
                        pair.Value.RowNumber,
                        "orderId",
                        $"OrderTemplate '{pair.Key}' has no rows in OrderLines.");
                }
            }
        }

        private static void ValidateRecipes(List<RecipeRow> rows, BalanceValidationResult result)
        {
            if (rows == null)
            {
                return;
            }

            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (RecipeRow row in rows)
            {
                if (string.IsNullOrEmpty(row.RecipeId))
                {
                    result.AddError("Recipes", row.RowNumber, "recipeId", "recipeId cannot be empty.");
                    continue;
                }

                if (!ids.Add(row.RecipeId))
                {
                    result.AddError("Recipes", row.RowNumber, "recipeId", $"Duplicate recipeId '{row.RecipeId}'.");
                }

                if (!ValidTrashCategories.Contains(row.InputCategory))
                {
                    result.AddError("Recipes", row.RowNumber, "inputCategory", $"Invalid inputCategory '{row.InputCategory}'.");
                }

                if (!ValidItemForms.Contains(row.InputForm))
                {
                    result.AddError("Recipes", row.RowNumber, "inputForm", $"Invalid inputForm '{row.InputForm}'.");
                }

                if (!ValidItemForms.Contains(row.OutputForm))
                {
                    result.AddError("Recipes", row.RowNumber, "outputForm", $"Invalid outputForm '{row.OutputForm}'.");
                }

                if (row.InputQuantity <= 0)
                {
                    result.AddError("Recipes", row.RowNumber, "inputQuantity", "inputQuantity must be > 0.");
                }

                if (row.OutputQuantity <= 0)
                {
                    result.AddError("Recipes", row.RowNumber, "outputQuantity", "outputQuantity must be > 0.");
                }

                if (row.GoldCost < 0)
                {
                    result.AddError("Recipes", row.RowNumber, "goldCost", "goldCost must be >= 0.");
                }
            }
        }

        private static void ValidateUpgrades(List<UpgradeRow> rows, BalanceValidationResult result)
        {
            if (rows == null)
            {
                return;
            }

            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (UpgradeRow row in rows)
            {
                if (string.IsNullOrEmpty(row.UpgradeId))
                {
                    result.AddError("Upgrades", row.RowNumber, "upgradeId", "upgradeId cannot be empty.");
                    continue;
                }

                string compositeKey = $"{row.UpgradeId}\u001F{row.Category}\u001F{row.TargetLevel}";
                if (!keys.Add(compositeKey))
                {
                    result.AddError(
                        "Upgrades",
                        row.RowNumber,
                        "upgradeId",
                        $"Duplicate (upgradeId, category, targetLevel) = ('{row.UpgradeId}', '{row.Category}', {row.TargetLevel}).");
                }

                if (!ValidUpgradeCategories.Contains(row.Category))
                {
                    result.AddError("Upgrades", row.RowNumber, "category", $"Invalid category '{row.Category}'.");
                }

                if (row.TargetLevel < 1)
                {
                    result.AddError("Upgrades", row.RowNumber, "targetLevel", "targetLevel must be >= 1.");
                }

                if (row.GoldCost < 0 || row.CapacityAdded < 0 || row.BlockSlotsAdded < 0
                    || row.WorkerCountAdded < 0 || row.WorkerCycleSeconds < 0)
                {
                    result.AddError("Upgrades", row.RowNumber, "Numeric upgrade values must be >= 0.");
                }

                if (string.Equals(row.UpgradeId, "conveyor_control", StringComparison.Ordinal)
                    && (row.ConveyorSpeedMultiplier <= 0d || row.ConveyorSpeedMultiplier > 1d))
                {
                    result.AddError(
                        "Upgrades",
                        row.RowNumber,
                        "conveyorSpeedMultiplier",
                        $"conveyor_control multiplier must be in (0, 1] (found {row.ConveyorSpeedMultiplier}).");
                }
            }
        }

        private static Dictionary<string, LevelRow> ValidateLevels(
            List<LevelRow> rows,
            Dictionary<string, WaveRow> waves,
            Dictionary<string, BossRow> bosses,
            Dictionary<string, OrderBoardRow> orderBoards,
            BalanceValidationResult result)
        {
            var byId = new Dictionary<string, LevelRow>(StringComparer.Ordinal);
            if (rows == null)
            {
                return byId;
            }

            foreach (LevelRow row in rows)
            {
                if (string.IsNullOrEmpty(row.LevelId))
                {
                    result.AddError("Levels", row.RowNumber, "levelId", "levelId cannot be empty.");
                    continue;
                }

                if (!byId.TryAdd(row.LevelId, row))
                {
                    result.AddError("Levels", row.RowNumber, "levelId", $"Duplicate levelId '{row.LevelId}'.");
                }

                if (string.IsNullOrEmpty(row.ConfigVersion))
                {
                    result.AddError("Levels", row.RowNumber, "configVersion", "configVersion cannot be empty.");
                }

                if (row.InitialGold < 0 || row.BossTargetGold < 0 || row.InitialScore < 0)
                {
                    result.AddError("Levels", row.RowNumber, "InitialGold, BossTargetGold, and InitialScore must be >= 0.");
                }

                if (row.OrganicCapacity <= 0 || row.RecyclableCapacity <= 0 || row.HazardousCapacity <= 0
                    || row.InitialBlockSlots <= 0)
                {
                    result.AddError("Levels", row.RowNumber, "Capacities and initialBlockSlots must be > 0.");
                }

                if (!waves.ContainsKey(row.WaveId))
                {
                    result.AddError("Levels", row.RowNumber, "waveId", $"Unknown waveId '{row.WaveId}' not found in Waves.");
                }

                if (!bosses.ContainsKey(row.BossId))
                {
                    result.AddError("Levels", row.RowNumber, "bossId", $"Unknown bossId '{row.BossId}' not found in Bosses.");
                }

                if (!orderBoards.ContainsKey(row.OrderBoardId))
                {
                    result.AddError(
                        "Levels",
                        row.RowNumber,
                        "orderBoardId",
                        $"Unknown orderBoardId '{row.OrderBoardId}' not found in OrderBoards.");
                }
            }

            return byId;
        }

        private static void ValidateScoring(
            List<ScoringRow> rows,
            Dictionary<string, LevelRow> levels,
            BalanceValidationResult result)
        {
            var seenLevels = new HashSet<string>(StringComparer.Ordinal);
            if (rows != null)
            foreach (ScoringRow row in rows)
            {
                if (string.IsNullOrEmpty(row.LevelId))
                {
                    result.AddError("Scoring", row.RowNumber, "levelId", "levelId cannot be empty.");
                    continue;
                }

                if (!seenLevels.Add(row.LevelId))
                {
                    result.AddError("Scoring", row.RowNumber, "levelId", $"Duplicate levelId '{row.LevelId}'.");
                }

                if (!levels.TryGetValue(row.LevelId, out LevelRow level))
                {
                    result.AddError("Scoring", row.RowNumber, "levelId", $"Unknown levelId '{row.LevelId}' not found in Levels.");
                }

                if (row.WrongDropGoldPenalty < 0 || row.WrongDropScorePenalty < 0
                    || row.PitItemGoldPenalty < 0 || row.PitItemScorePenalty < 0
                    || row.UnopenedBaleGoldPenalty < 0 || row.UnopenedBaleScorePenalty < 0)
                {
                    result.AddError("Scoring", row.RowNumber, "Penalties must be >= 0.");
                }

                if (row.OneStarMinScore < 0
                    || row.OneStarMinScore > row.TwoStarMinScore
                    || row.TwoStarMinScore > row.ThreeStarMinScore)
                {
                    result.AddError(
                        "Scoring",
                        row.RowNumber,
                        "oneStarMinScore",
                        $"Star thresholds must satisfy 0 <= {row.OneStarMinScore} <= {row.TwoStarMinScore} <= {row.ThreeStarMinScore}.");
                }

                if (level != null && row.ThreeStarMinScore > level.InitialScore)
                {
                    result.AddError(
                        "Scoring",
                        row.RowNumber,
                        "threeStarMinScore",
                        $"threeStarMinScore ({row.ThreeStarMinScore}) must be <= level.initialScore ({level.InitialScore}).");
                }
            }

            foreach (KeyValuePair<string, LevelRow> pair in levels)
            {
                if (!seenLevels.Contains(pair.Key))
                {
                    result.AddError(
                        "Levels",
                        pair.Value.RowNumber,
                        "levelId",
                        $"Level '{pair.Key}' has no matching row in Scoring.");
                }
            }
        }
    }
}
