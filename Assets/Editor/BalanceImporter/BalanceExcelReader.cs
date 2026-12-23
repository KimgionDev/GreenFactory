using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using ExcelDataReader;

namespace GreenFactory.Editor.BalanceImporter
{
    /// <summary>
    /// Reads all 12 balance tables from an Excel .xlsx file using ExcelDataReader.
    /// </summary>
    public sealed class BalanceExcelReader
    {
        private static bool _encodingRegistered;

        private static readonly Dictionary<string, string[]> ExpectedHeaders =
            new Dictionary<string, string[]>(StringComparer.Ordinal)
            {
                ["Levels"] = new[]
                {
                    "levelId", "displayName", "configVersion", "initialGold", "bossTargetGold",
                    "initialScore", "organicCapacity", "recyclableCapacity", "hazardousCapacity",
                    "initialBlockSlots", "waveId", "bossId", "orderBoardId"
                },
                ["TrashTypes"] = new[]
                {
                    "trashId", "displayName", "category", "scrapGoldPerItem",
                    "disposalGoldPerItem", "blockSize", "blocksPerSlot"
                },
                ["TrashPools"] = new[] { "poolId", "trashId", "weight" },
                ["Waves"] = new[]
                {
                    "waveId", "balesPerBurst", "burstDurationSeconds", "restSeconds", "trashPerBale",
                    "baleTapCount", "baleLifetimeSeconds", "trashLifetimeSeconds", "trashPoolId", "repeatForever"
                },
                ["OrderBoards"] = new[]
                {
                    "orderBoardId", "activeOrderCount", "refreshEveryBursts",
                    "allowManualRefresh", "manualRefreshGold", "orderPoolId"
                },
                ["OrderTemplates"] = new[]
                {
                    "orderId", "displayName", "weight", "rewardMultiplierMin", "rewardMultiplierMax"
                },
                ["OrderPools"] = new[] { "orderPoolId", "orderId" },
                ["OrderLines"] = new[]
                {
                    "orderId", "lineIndex", "itemForm", "category", "quantityMin", "quantityMax", "goldPerUnit"
                },
                ["Recipes"] = new[]
                {
                    "recipeId", "inputCategory", "inputForm", "inputQuantity",
                    "outputForm", "outputQuantity", "goldCost"
                },
                ["Upgrades"] = new[]
                {
                    "upgradeId", "category", "targetLevel", "goldCost", "capacityAdded",
                    "blockSlotsAdded", "workerCountAdded", "workerCycleSeconds", "conveyorSpeedMultiplier"
                },
                ["Bosses"] = new[]
                {
                    "bossId", "hitPoints", "totalBales", "balesPerBurst", "burstDurationSeconds",
                    "restSeconds", "trashPerBale", "correctItemsRequired", "damagePerPassedBale",
                    "timeLimitSeconds", "trashPoolId", "baleTapCount", "baleLifetimeSeconds",
                    "trashLifetimeSeconds", "neutralizerDamage", "neutralizerCancelBales",
                    "neutralizerCarryLimit", "pitHealHp", "pitBaleHealHp", "neutralizerStunSeconds", "skillId"
                },
                ["Scoring"] = new[]
                {
                    "levelId", "wrongDropGoldPenalty", "wrongDropScorePenalty",
                    "pitItemGoldPenalty", "pitItemScorePenalty", "unopenedBaleGoldPenalty",
                    "unopenedBaleScorePenalty", "oneStarMinScore", "twoStarMinScore", "threeStarMinScore"
                }
            };

        public BalanceWorkbookData Read(string xlsxPath, BalanceValidationResult validation)
        {
            if (validation == null)
            {
                throw new ArgumentNullException(nameof(validation));
            }

            if (string.IsNullOrWhiteSpace(xlsxPath) || !File.Exists(xlsxPath))
            {
                validation.AddError("Workbook", 0, $"Balance Excel file not found: '{xlsxPath}'.");
                return null;
            }

            EnsureCodePagesRegistered();

            DataSet dataSet;
            try
            {
                using (var stream = new FileStream(xlsxPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream))
                {
                    dataSet = reader.AsDataSet();
                }
            }
            catch (Exception ex)
            {
                validation.AddError("Workbook", 0, $"Failed to read Excel file: {ex.Message}");
                return null;
            }

            var workbook = new BalanceWorkbookData();

            ReadSheet(dataSet, "Levels", validation, (table, rowIdx, rowNum) =>
            {
                if (TryReadLevel(table, rowIdx, rowNum, validation, out LevelRow row))
                {
                    workbook.Levels.Add(row);
                }
            });

            ReadSheet(dataSet, "TrashTypes", validation, (table, rowIdx, rowNum) =>
            {
                if (TryReadTrashType(table, rowIdx, rowNum, validation, out TrashTypeRow row))
                {
                    workbook.TrashTypes.Add(row);
                }
            });

            ReadSheet(dataSet, "TrashPools", validation, (table, rowIdx, rowNum) =>
            {
                if (TryReadTrashPool(table, rowIdx, rowNum, validation, out TrashPoolRow row))
                {
                    workbook.TrashPools.Add(row);
                }
            });

            ReadSheet(dataSet, "Waves", validation, (table, rowIdx, rowNum) =>
            {
                if (TryReadWave(table, rowIdx, rowNum, validation, out WaveRow row))
                {
                    workbook.Waves.Add(row);
                }
            });

            ReadSheet(dataSet, "OrderBoards", validation, (table, rowIdx, rowNum) =>
            {
                if (TryReadOrderBoard(table, rowIdx, rowNum, validation, out OrderBoardRow row))
                {
                    workbook.OrderBoards.Add(row);
                }
            });

            ReadSheet(dataSet, "OrderTemplates", validation, (table, rowIdx, rowNum) =>
            {
                if (TryReadOrderTemplate(table, rowIdx, rowNum, validation, out OrderTemplateRow row))
                {
                    workbook.OrderTemplates.Add(row);
                }
            });

            ReadSheet(dataSet, "OrderPools", validation, (table, rowIdx, rowNum) =>
            {
                if (TryReadOrderPool(table, rowIdx, rowNum, validation, out OrderPoolRow row))
                {
                    workbook.OrderPools.Add(row);
                }
            });

            ReadSheet(dataSet, "OrderLines", validation, (table, rowIdx, rowNum) =>
            {
                if (TryReadOrderLine(table, rowIdx, rowNum, validation, out OrderLineRow row))
                {
                    workbook.OrderLines.Add(row);
                }
            });

            ReadSheet(dataSet, "Recipes", validation, (table, rowIdx, rowNum) =>
            {
                if (TryReadRecipe(table, rowIdx, rowNum, validation, out RecipeRow row))
                {
                    workbook.Recipes.Add(row);
                }
            });

            ReadSheet(dataSet, "Upgrades", validation, (table, rowIdx, rowNum) =>
            {
                if (TryReadUpgrade(table, rowIdx, rowNum, validation, out UpgradeRow row))
                {
                    workbook.Upgrades.Add(row);
                }
            });

            ReadSheet(dataSet, "Bosses", validation, (table, rowIdx, rowNum) =>
            {
                if (TryReadBoss(table, rowIdx, rowNum, validation, out BossRow row))
                {
                    workbook.Bosses.Add(row);
                }
            });

            ReadSheet(dataSet, "Scoring", validation, (table, rowIdx, rowNum) =>
            {
                if (TryReadScoring(table, rowIdx, rowNum, validation, out ScoringRow row))
                {
                    workbook.Scoring.Add(row);
                }
            });

            return workbook;
        }

        private static void EnsureCodePagesRegistered()
        {
            if (_encodingRegistered)
            {
                return;
            }

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            _encodingRegistered = true;
        }

        private static void ReadSheet(
            DataSet dataSet,
            string sheetName,
            BalanceValidationResult validation,
            Action<DataTable, int, int> rowHandler)
        {
            if (!dataSet.Tables.Contains(sheetName))
            {
                validation.AddError(sheetName, 0, $"Missing required sheet '{sheetName}'.");
                return;
            }

            DataTable table = dataSet.Tables[sheetName];
            string[] expectedHeaders = ExpectedHeaders[sheetName];
            if (!ValidateHeaders(table, sheetName, expectedHeaders, validation))
            {
                return;
            }

            for (int r = 1; r < table.Rows.Count; r++)
            {
                DataRow dataRow = table.Rows[r];
                if (IsRowEmpty(dataRow, expectedHeaders.Length))
                {
                    continue;
                }

                rowHandler(table, r, r + 1);
            }
        }

        private static bool ValidateHeaders(
            DataTable table,
            string sheetName,
            string[] expectedHeaders,
            BalanceValidationResult validation)
        {
            if (table.Rows.Count == 0)
            {
                validation.AddError(sheetName, 1, "Sheet is empty; expected header row at row 1.");
                return false;
            }

            if (table.Columns.Count < expectedHeaders.Length)
            {
                validation.AddError(
                    sheetName,
                    1,
                    $"Expected at least {expectedHeaders.Length} columns, found {table.Columns.Count}.");
                return false;
            }

            DataRow headerRow = table.Rows[0];
            bool allValid = true;
            for (int c = 0; c < expectedHeaders.Length; c++)
            {
                string actual = GetCellString(headerRow[c]);
                string expected = expectedHeaders[c];
                if (!string.Equals(actual, expected, StringComparison.Ordinal))
                {
                    validation.AddError(
                        sheetName,
                        1,
                        expected,
                        $"Header mismatch at column {c + 1}: expected '{expected}', found '{actual}'.");
                    allValid = false;
                }
            }

            return allValid;
        }

        private static bool IsRowEmpty(DataRow row, int columnCount)
        {
            int limit = Math.Min(columnCount, row.Table.Columns.Count);
            for (int c = 0; c < limit; c++)
            {
                object val = row[c];
                if (val != null && val != DBNull.Value && !string.IsNullOrWhiteSpace(val.ToString()))
                {
                    return false;
                }
            }

            return true;
        }

        private static string GetCellString(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }

            return value.ToString().Trim();
        }

        private static bool TryGetInt(
            DataRow row,
            int col,
            string sheetName,
            int rowNum,
            string colName,
            BalanceValidationResult validation,
            out int result)
        {
            object raw = row[col];
            if (raw != null && raw != DBNull.Value)
            {
                if (raw is int i)
                {
                    result = i;
                    return true;
                }

                if (raw is double d)
                {
                    if (Math.Abs(d - Math.Round(d)) < 1e-9 && d >= int.MinValue && d <= int.MaxValue)
                    {
                        result = (int)Math.Round(d);
                        return true;
                    }
                }
                else
                {
                    string text = raw.ToString().Trim();
                    if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
                    {
                        return true;
                    }
                }
            }

            validation.AddError(sheetName, rowNum, colName, $"Invalid integer value '{GetCellString(raw)}'.");
            result = 0;
            return false;
        }

        private static bool TryGetDouble(
            DataRow row,
            int col,
            string sheetName,
            int rowNum,
            string colName,
            BalanceValidationResult validation,
            out double result)
        {
            object raw = row[col];
            if (raw != null && raw != DBNull.Value)
            {
                if (raw is double d)
                {
                    if (!double.IsNaN(d) && !double.IsInfinity(d))
                    {
                        result = d;
                        return true;
                    }
                }
                else if (raw is int i)
                {
                    result = i;
                    return true;
                }
                else
                {
                    string text = raw.ToString().Trim();
                    if (double.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out result)
                        && !double.IsNaN(result)
                        && !double.IsInfinity(result))
                    {
                        return true;
                    }
                }
            }

            validation.AddError(sheetName, rowNum, colName, $"Invalid number value '{GetCellString(raw)}'.");
            result = 0d;
            return false;
        }

        private static bool TryGetBool(
            DataRow row,
            int col,
            string sheetName,
            int rowNum,
            string colName,
            BalanceValidationResult validation,
            out bool result)
        {
            object raw = row[col];
            if (raw != null && raw != DBNull.Value)
            {
                if (raw is bool b)
                {
                    result = b;
                    return true;
                }

                string text = raw.ToString().Trim();
                if (bool.TryParse(text, out result))
                {
                    return true;
                }

                if (text == "1")
                {
                    result = true;
                    return true;
                }

                if (text == "0")
                {
                    result = false;
                    return true;
                }
            }

            validation.AddError(sheetName, rowNum, colName, $"Invalid boolean value '{GetCellString(raw)}'.");
            result = false;
            return false;
        }

        private static bool TryReadLevel(DataTable table, int rowIdx, int rowNum, BalanceValidationResult v, out LevelRow row)
        {
            DataRow r = table.Rows[rowIdx];
            string[] h = ExpectedHeaders["Levels"];
            bool ok = true;
            ok &= TryGetInt(r, 3, "Levels", rowNum, h[3], v, out int initialGold);
            ok &= TryGetInt(r, 4, "Levels", rowNum, h[4], v, out int bossTargetGold);
            ok &= TryGetInt(r, 5, "Levels", rowNum, h[5], v, out int initialScore);
            ok &= TryGetInt(r, 6, "Levels", rowNum, h[6], v, out int organicCapacity);
            ok &= TryGetInt(r, 7, "Levels", rowNum, h[7], v, out int recyclableCapacity);
            ok &= TryGetInt(r, 8, "Levels", rowNum, h[8], v, out int hazardousCapacity);
            ok &= TryGetInt(r, 9, "Levels", rowNum, h[9], v, out int initialBlockSlots);

            row = new LevelRow
            {
                RowNumber = rowNum,
                LevelId = GetCellString(r[0]),
                DisplayName = GetCellString(r[1]),
                ConfigVersion = GetCellString(r[2]),
                InitialGold = initialGold,
                BossTargetGold = bossTargetGold,
                InitialScore = initialScore,
                OrganicCapacity = organicCapacity,
                RecyclableCapacity = recyclableCapacity,
                HazardousCapacity = hazardousCapacity,
                InitialBlockSlots = initialBlockSlots,
                WaveId = GetCellString(r[10]),
                BossId = GetCellString(r[11]),
                OrderBoardId = GetCellString(r[12])
            };
            return ok;
        }

        private static bool TryReadTrashType(DataTable table, int rowIdx, int rowNum, BalanceValidationResult v, out TrashTypeRow row)
        {
            DataRow r = table.Rows[rowIdx];
            string[] h = ExpectedHeaders["TrashTypes"];
            bool ok = true;
            ok &= TryGetInt(r, 3, "TrashTypes", rowNum, h[3], v, out int scrapGoldPerItem);
            ok &= TryGetInt(r, 4, "TrashTypes", rowNum, h[4], v, out int disposalGoldPerItem);
            ok &= TryGetInt(r, 5, "TrashTypes", rowNum, h[5], v, out int blockSize);
            ok &= TryGetInt(r, 6, "TrashTypes", rowNum, h[6], v, out int blocksPerSlot);

            row = new TrashTypeRow
            {
                RowNumber = rowNum,
                TrashId = GetCellString(r[0]),
                DisplayName = GetCellString(r[1]),
                Category = GetCellString(r[2]),
                ScrapGoldPerItem = scrapGoldPerItem,
                DisposalGoldPerItem = disposalGoldPerItem,
                BlockSize = blockSize,
                BlocksPerSlot = blocksPerSlot
            };
            return ok;
        }

        private static bool TryReadTrashPool(DataTable table, int rowIdx, int rowNum, BalanceValidationResult v, out TrashPoolRow row)
        {
            DataRow r = table.Rows[rowIdx];
            string[] h = ExpectedHeaders["TrashPools"];
            bool ok = TryGetDouble(r, 2, "TrashPools", rowNum, h[2], v, out double weight);

            row = new TrashPoolRow
            {
                RowNumber = rowNum,
                PoolId = GetCellString(r[0]),
                TrashId = GetCellString(r[1]),
                Weight = weight
            };
            return ok;
        }

        private static bool TryReadWave(DataTable table, int rowIdx, int rowNum, BalanceValidationResult v, out WaveRow row)
        {
            DataRow r = table.Rows[rowIdx];
            string[] h = ExpectedHeaders["Waves"];
            bool ok = true;
            ok &= TryGetInt(r, 1, "Waves", rowNum, h[1], v, out int balesPerBurst);
            ok &= TryGetDouble(r, 2, "Waves", rowNum, h[2], v, out double burstDurationSeconds);
            ok &= TryGetDouble(r, 3, "Waves", rowNum, h[3], v, out double restSeconds);
            ok &= TryGetInt(r, 4, "Waves", rowNum, h[4], v, out int trashPerBale);
            ok &= TryGetInt(r, 5, "Waves", rowNum, h[5], v, out int baleTapCount);
            ok &= TryGetDouble(r, 6, "Waves", rowNum, h[6], v, out double baleLifetimeSeconds);
            ok &= TryGetDouble(r, 7, "Waves", rowNum, h[7], v, out double trashLifetimeSeconds);
            ok &= TryGetBool(r, 9, "Waves", rowNum, h[9], v, out bool repeatForever);

            row = new WaveRow
            {
                RowNumber = rowNum,
                WaveId = GetCellString(r[0]),
                BalesPerBurst = balesPerBurst,
                BurstDurationSeconds = burstDurationSeconds,
                RestSeconds = restSeconds,
                TrashPerBale = trashPerBale,
                BaleTapCount = baleTapCount,
                BaleLifetimeSeconds = baleLifetimeSeconds,
                TrashLifetimeSeconds = trashLifetimeSeconds,
                TrashPoolId = GetCellString(r[8]),
                RepeatForever = repeatForever
            };
            return ok;
        }

        private static bool TryReadOrderBoard(DataTable table, int rowIdx, int rowNum, BalanceValidationResult v, out OrderBoardRow row)
        {
            DataRow r = table.Rows[rowIdx];
            string[] h = ExpectedHeaders["OrderBoards"];
            bool ok = true;
            ok &= TryGetInt(r, 1, "OrderBoards", rowNum, h[1], v, out int activeOrderCount);
            ok &= TryGetInt(r, 2, "OrderBoards", rowNum, h[2], v, out int refreshEveryBursts);
            ok &= TryGetBool(r, 3, "OrderBoards", rowNum, h[3], v, out bool allowManualRefresh);
            ok &= TryGetInt(r, 4, "OrderBoards", rowNum, h[4], v, out int manualRefreshGold);

            row = new OrderBoardRow
            {
                RowNumber = rowNum,
                OrderBoardId = GetCellString(r[0]),
                ActiveOrderCount = activeOrderCount,
                RefreshEveryBursts = refreshEveryBursts,
                AllowManualRefresh = allowManualRefresh,
                ManualRefreshGold = manualRefreshGold,
                OrderPoolId = GetCellString(r[5])
            };
            return ok;
        }

        private static bool TryReadOrderTemplate(DataTable table, int rowIdx, int rowNum, BalanceValidationResult v, out OrderTemplateRow row)
        {
            DataRow r = table.Rows[rowIdx];
            string[] h = ExpectedHeaders["OrderTemplates"];
            bool ok = true;
            ok &= TryGetDouble(r, 2, "OrderTemplates", rowNum, h[2], v, out double weight);
            ok &= TryGetDouble(r, 3, "OrderTemplates", rowNum, h[3], v, out double rewardMultiplierMin);
            ok &= TryGetDouble(r, 4, "OrderTemplates", rowNum, h[4], v, out double rewardMultiplierMax);

            row = new OrderTemplateRow
            {
                RowNumber = rowNum,
                OrderId = GetCellString(r[0]),
                DisplayName = GetCellString(r[1]),
                Weight = weight,
                RewardMultiplierMin = rewardMultiplierMin,
                RewardMultiplierMax = rewardMultiplierMax
            };
            return ok;
        }

        private static bool TryReadOrderPool(DataTable table, int rowIdx, int rowNum, BalanceValidationResult v, out OrderPoolRow row)
        {
            DataRow r = table.Rows[rowIdx];
            row = new OrderPoolRow
            {
                RowNumber = rowNum,
                OrderPoolId = GetCellString(r[0]),
                OrderId = GetCellString(r[1])
            };
            return true;
        }

        private static bool TryReadOrderLine(DataTable table, int rowIdx, int rowNum, BalanceValidationResult v, out OrderLineRow row)
        {
            DataRow r = table.Rows[rowIdx];
            string[] h = ExpectedHeaders["OrderLines"];
            bool ok = true;
            ok &= TryGetInt(r, 1, "OrderLines", rowNum, h[1], v, out int lineIndex);
            ok &= TryGetInt(r, 4, "OrderLines", rowNum, h[4], v, out int quantityMin);
            ok &= TryGetInt(r, 5, "OrderLines", rowNum, h[5], v, out int quantityMax);
            ok &= TryGetInt(r, 6, "OrderLines", rowNum, h[6], v, out int goldPerUnit);

            row = new OrderLineRow
            {
                RowNumber = rowNum,
                OrderId = GetCellString(r[0]),
                LineIndex = lineIndex,
                ItemForm = GetCellString(r[2]),
                Category = GetCellString(r[3]),
                QuantityMin = quantityMin,
                QuantityMax = quantityMax,
                GoldPerUnit = goldPerUnit
            };
            return ok;
        }

        private static bool TryReadRecipe(DataTable table, int rowIdx, int rowNum, BalanceValidationResult v, out RecipeRow row)
        {
            DataRow r = table.Rows[rowIdx];
            string[] h = ExpectedHeaders["Recipes"];
            bool ok = true;
            ok &= TryGetInt(r, 3, "Recipes", rowNum, h[3], v, out int inputQuantity);
            ok &= TryGetInt(r, 5, "Recipes", rowNum, h[5], v, out int outputQuantity);
            ok &= TryGetInt(r, 6, "Recipes", rowNum, h[6], v, out int goldCost);

            row = new RecipeRow
            {
                RowNumber = rowNum,
                RecipeId = GetCellString(r[0]),
                InputCategory = GetCellString(r[1]),
                InputForm = GetCellString(r[2]),
                InputQuantity = inputQuantity,
                OutputForm = GetCellString(r[4]),
                OutputQuantity = outputQuantity,
                GoldCost = goldCost
            };
            return ok;
        }

        private static bool TryReadUpgrade(DataTable table, int rowIdx, int rowNum, BalanceValidationResult v, out UpgradeRow row)
        {
            DataRow r = table.Rows[rowIdx];
            string[] h = ExpectedHeaders["Upgrades"];
            bool ok = true;
            ok &= TryGetInt(r, 2, "Upgrades", rowNum, h[2], v, out int targetLevel);
            ok &= TryGetInt(r, 3, "Upgrades", rowNum, h[3], v, out int goldCost);
            ok &= TryGetInt(r, 4, "Upgrades", rowNum, h[4], v, out int capacityAdded);
            ok &= TryGetInt(r, 5, "Upgrades", rowNum, h[5], v, out int blockSlotsAdded);
            ok &= TryGetInt(r, 6, "Upgrades", rowNum, h[6], v, out int workerCountAdded);
            ok &= TryGetDouble(r, 7, "Upgrades", rowNum, h[7], v, out double workerCycleSeconds);
            ok &= TryGetDouble(r, 8, "Upgrades", rowNum, h[8], v, out double conveyorSpeedMultiplier);

            row = new UpgradeRow
            {
                RowNumber = rowNum,
                UpgradeId = GetCellString(r[0]),
                Category = GetCellString(r[1]),
                TargetLevel = targetLevel,
                GoldCost = goldCost,
                CapacityAdded = capacityAdded,
                BlockSlotsAdded = blockSlotsAdded,
                WorkerCountAdded = workerCountAdded,
                WorkerCycleSeconds = workerCycleSeconds,
                ConveyorSpeedMultiplier = conveyorSpeedMultiplier
            };
            return ok;
        }

        private static bool TryReadBoss(DataTable table, int rowIdx, int rowNum, BalanceValidationResult v, out BossRow row)
        {
            DataRow r = table.Rows[rowIdx];
            string[] h = ExpectedHeaders["Bosses"];
            bool ok = true;
            ok &= TryGetInt(r, 1, "Bosses", rowNum, h[1], v, out int hitPoints);
            ok &= TryGetInt(r, 2, "Bosses", rowNum, h[2], v, out int totalBales);
            ok &= TryGetInt(r, 3, "Bosses", rowNum, h[3], v, out int balesPerBurst);
            ok &= TryGetDouble(r, 4, "Bosses", rowNum, h[4], v, out double burstDurationSeconds);
            ok &= TryGetDouble(r, 5, "Bosses", rowNum, h[5], v, out double restSeconds);
            ok &= TryGetInt(r, 6, "Bosses", rowNum, h[6], v, out int trashPerBale);
            ok &= TryGetInt(r, 7, "Bosses", rowNum, h[7], v, out int correctItemsRequired);
            ok &= TryGetInt(r, 8, "Bosses", rowNum, h[8], v, out int damagePerPassedBale);
            ok &= TryGetDouble(r, 9, "Bosses", rowNum, h[9], v, out double timeLimitSeconds);
            ok &= TryGetInt(r, 11, "Bosses", rowNum, h[11], v, out int baleTapCount);
            ok &= TryGetDouble(r, 12, "Bosses", rowNum, h[12], v, out double baleLifetimeSeconds);
            ok &= TryGetDouble(r, 13, "Bosses", rowNum, h[13], v, out double trashLifetimeSeconds);
            ok &= TryGetInt(r, 14, "Bosses", rowNum, h[14], v, out int neutralizerDamage);
            ok &= TryGetInt(r, 15, "Bosses", rowNum, h[15], v, out int neutralizerCancelBales);
            ok &= TryGetInt(r, 16, "Bosses", rowNum, h[16], v, out int neutralizerCarryLimit);
            ok &= TryGetInt(r, 17, "Bosses", rowNum, h[17], v, out int pitHealHp);
            ok &= TryGetInt(r, 18, "Bosses", rowNum, h[18], v, out int pitBaleHealHp);
            ok &= TryGetDouble(r, 19, "Bosses", rowNum, h[19], v, out double neutralizerStunSeconds);

            row = new BossRow
            {
                RowNumber = rowNum,
                BossId = GetCellString(r[0]),
                HitPoints = hitPoints,
                TotalBales = totalBales,
                BalesPerBurst = balesPerBurst,
                BurstDurationSeconds = burstDurationSeconds,
                RestSeconds = restSeconds,
                TrashPerBale = trashPerBale,
                CorrectItemsRequired = correctItemsRequired,
                DamagePerPassedBale = damagePerPassedBale,
                TimeLimitSeconds = timeLimitSeconds,
                TrashPoolId = GetCellString(r[10]),
                BaleTapCount = baleTapCount,
                BaleLifetimeSeconds = baleLifetimeSeconds,
                TrashLifetimeSeconds = trashLifetimeSeconds,
                NeutralizerDamage = neutralizerDamage,
                NeutralizerCancelBales = neutralizerCancelBales,
                NeutralizerCarryLimit = neutralizerCarryLimit,
                PitHealHp = pitHealHp,
                PitBaleHealHp = pitBaleHealHp,
                NeutralizerStunSeconds = neutralizerStunSeconds,
                SkillId = GetCellString(r[20])
            };
            return ok;
        }

        private static bool TryReadScoring(DataTable table, int rowIdx, int rowNum, BalanceValidationResult v, out ScoringRow row)
        {
            DataRow r = table.Rows[rowIdx];
            string[] h = ExpectedHeaders["Scoring"];
            bool ok = true;
            ok &= TryGetInt(r, 1, "Scoring", rowNum, h[1], v, out int wrongDropGoldPenalty);
            ok &= TryGetInt(r, 2, "Scoring", rowNum, h[2], v, out int wrongDropScorePenalty);
            ok &= TryGetInt(r, 3, "Scoring", rowNum, h[3], v, out int pitItemGoldPenalty);
            ok &= TryGetInt(r, 4, "Scoring", rowNum, h[4], v, out int pitItemScorePenalty);
            ok &= TryGetInt(r, 5, "Scoring", rowNum, h[5], v, out int unopenedBaleGoldPenalty);
            ok &= TryGetInt(r, 6, "Scoring", rowNum, h[6], v, out int unopenedBaleScorePenalty);
            ok &= TryGetInt(r, 7, "Scoring", rowNum, h[7], v, out int oneStarMinScore);
            ok &= TryGetInt(r, 8, "Scoring", rowNum, h[8], v, out int twoStarMinScore);
            ok &= TryGetInt(r, 9, "Scoring", rowNum, h[9], v, out int threeStarMinScore);

            row = new ScoringRow
            {
                RowNumber = rowNum,
                LevelId = GetCellString(r[0]),
                WrongDropGoldPenalty = wrongDropGoldPenalty,
                WrongDropScorePenalty = wrongDropScorePenalty,
                PitItemGoldPenalty = pitItemGoldPenalty,
                PitItemScorePenalty = pitItemScorePenalty,
                UnopenedBaleGoldPenalty = unopenedBaleGoldPenalty,
                UnopenedBaleScorePenalty = unopenedBaleScorePenalty,
                OneStarMinScore = oneStarMinScore,
                TwoStarMinScore = twoStarMinScore,
                ThreeStarMinScore = threeStarMinScore
            };
            return ok;
        }
    }
}
