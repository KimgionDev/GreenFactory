using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace GreenFactory.Domain
{
    /// <summary>
    /// Immutable configuration snapshot consumed by gameplay and application layers.
    /// </summary>
    public sealed class GameConfigSnapshot
    {
        private static readonly IReadOnlyList<TrashPoolEntryData> EmptyTrashPoolEntries =
            Array.AsReadOnly(Array.Empty<TrashPoolEntryData>());

        private readonly Dictionary<string, LevelConfigData> _levelsById;
        private readonly Dictionary<string, TrashTypeData> _trashTypesById;
        private readonly Dictionary<string, WaveConfigData> _wavesById;
        private readonly Dictionary<string, BossConfigData> _bossesById;
        private readonly Dictionary<string, OrderBoardConfigData> _orderBoardsById;
        private readonly Dictionary<string, ScoringConfigData> _scoringByLevelId;
        private readonly Dictionary<string, IReadOnlyList<TrashPoolEntryData>> _trashPoolsById;

        public string ConfigVersion { get; }
        public GameplayRulesData GameplayRules { get; }

        public IReadOnlyList<LevelConfigData> Levels { get; }
        public IReadOnlyList<TrashTypeData> TrashTypes { get; }
        public IReadOnlyList<TrashPoolEntryData> TrashPools { get; }
        public IReadOnlyList<WaveConfigData> Waves { get; }
        public IReadOnlyList<OrderBoardConfigData> OrderBoards { get; }
        public IReadOnlyList<OrderTemplateConfigData> OrderTemplates { get; }
        public IReadOnlyList<OrderPoolEntryData> OrderPools { get; }
        public IReadOnlyList<OrderLineConfigData> OrderLines { get; }
        public IReadOnlyList<RecipeConfigData> Recipes { get; }
        public IReadOnlyList<UpgradeConfigData> Upgrades { get; }
        public IReadOnlyList<BossConfigData> Bosses { get; }
        public IReadOnlyList<ScoringConfigData> Scoring { get; }

        public IReadOnlyDictionary<string, TrashTypeData> TrashTypesById { get; }

        public GameConfigSnapshot(string configVersion, IEnumerable<TrashTypeData> trashTypes)
            : this(
                configVersion,
                null,
                trashTypes,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null)
        {
        }

        public GameConfigSnapshot(
            string configVersion,
            IEnumerable<LevelConfigData> levels,
            IEnumerable<TrashTypeData> trashTypes,
            IEnumerable<TrashPoolEntryData> trashPools,
            IEnumerable<WaveConfigData> waves,
            IEnumerable<OrderBoardConfigData> orderBoards,
            IEnumerable<OrderTemplateConfigData> orderTemplates,
            IEnumerable<OrderPoolEntryData> orderPools,
            IEnumerable<OrderLineConfigData> orderLines,
            IEnumerable<RecipeConfigData> recipes,
            IEnumerable<UpgradeConfigData> upgrades,
            IEnumerable<BossConfigData> bosses,
            IEnumerable<ScoringConfigData> scoring,
            GameplayRulesData gameplayRules = null)
        {
            ConfigVersion = string.IsNullOrWhiteSpace(configVersion) ? "unknown" : configVersion;
            GameplayRules = gameplayRules ?? new GameplayRulesData(ConfigVersion);

            Levels = BuildReadOnlyList(levels);
            TrashTypes = BuildReadOnlyList(trashTypes);
            TrashPools = BuildReadOnlyList(trashPools);
            Waves = BuildReadOnlyList(waves);
            OrderBoards = BuildReadOnlyList(orderBoards);
            OrderTemplates = BuildReadOnlyList(orderTemplates);
            OrderPools = BuildReadOnlyList(orderPools);
            OrderLines = BuildReadOnlyList(orderLines);
            Recipes = BuildReadOnlyList(recipes);
            Upgrades = BuildReadOnlyList(upgrades);
            Bosses = BuildReadOnlyList(bosses);
            Scoring = BuildReadOnlyList(scoring);

            _levelsById = BuildDictionary(Levels, x => x.LevelId, "levelId");
            _trashTypesById = BuildDictionary(TrashTypes, x => x.TrashId, "trashId");
            _wavesById = BuildDictionary(Waves, x => x.WaveId, "waveId");
            _bossesById = BuildDictionary(Bosses, x => x.BossId, "bossId");
            _orderBoardsById = BuildDictionary(OrderBoards, x => x.OrderBoardId, "orderBoardId");
            _scoringByLevelId = BuildDictionary(Scoring, x => x.LevelId, "levelId");
            _trashPoolsById = BuildTrashPoolLookup(TrashPools);

            TrashTypesById = new ReadOnlyDictionary<string, TrashTypeData>(_trashTypesById);
        }

        public bool TryGetLevel(string levelId, out LevelConfigData data)
            => TryLookup(_levelsById, levelId, out data);

        public bool TryGetTrashType(string trashId, out TrashTypeData data)
            => TryLookup(_trashTypesById, trashId, out data);

        public bool TryGetWave(string waveId, out WaveConfigData data)
            => TryLookup(_wavesById, waveId, out data);

        public bool TryGetBoss(string bossId, out BossConfigData data)
            => TryLookup(_bossesById, bossId, out data);

        public bool TryGetOrderBoard(string orderBoardId, out OrderBoardConfigData data)
            => TryLookup(_orderBoardsById, orderBoardId, out data);

        public bool TryGetScoring(string levelId, out ScoringConfigData data)
            => TryLookup(_scoringByLevelId, levelId, out data);

        public IReadOnlyList<TrashPoolEntryData> GetTrashPoolEntries(string poolId)
        {
            if (string.IsNullOrEmpty(poolId))
            {
                return EmptyTrashPoolEntries;
            }

            return _trashPoolsById.TryGetValue(poolId, out IReadOnlyList<TrashPoolEntryData> entries)
                ? entries
                : EmptyTrashPoolEntries;
        }

        private static bool TryLookup<T>(Dictionary<string, T> map, string key, out T value)
        {
            if (string.IsNullOrEmpty(key))
            {
                value = default;
                return false;
            }

            return map.TryGetValue(key, out value);
        }

        private static IReadOnlyList<T> BuildReadOnlyList<T>(IEnumerable<T> source) where T : class
        {
            var list = new List<T>();
            if (source != null)
            {
                foreach (T item in source)
                {
                    if (item != null)
                    {
                        list.Add(item);
                    }
                }
            }

            return list.AsReadOnly();
        }

        private static Dictionary<string, T> BuildDictionary<T>(
            IReadOnlyList<T> items,
            Func<T, string> keySelector,
            string keyName)
        {
            var dict = new Dictionary<string, T>(StringComparer.Ordinal);
            for (int i = 0; i < items.Count; i++)
            {
                T item = items[i];
                string key = keySelector(item);
                if (string.IsNullOrEmpty(key))
                {
                    continue;
                }

                if (dict.ContainsKey(key))
                {
                    throw new ArgumentException($"Duplicate {keyName} '{key}' in GameConfigSnapshot.");
                }

                dict.Add(key, item);
            }

            return dict;
        }

        private static Dictionary<string, IReadOnlyList<TrashPoolEntryData>> BuildTrashPoolLookup(
            IReadOnlyList<TrashPoolEntryData> entries)
        {
            var grouped = new Dictionary<string, List<TrashPoolEntryData>>(StringComparer.Ordinal);
            for (int i = 0; i < entries.Count; i++)
            {
                TrashPoolEntryData entry = entries[i];
                if (string.IsNullOrEmpty(entry.PoolId))
                {
                    continue;
                }

                if (!grouped.TryGetValue(entry.PoolId, out List<TrashPoolEntryData> list))
                {
                    list = new List<TrashPoolEntryData>();
                    grouped.Add(entry.PoolId, list);
                }

                list.Add(entry);
            }

            var result = new Dictionary<string, IReadOnlyList<TrashPoolEntryData>>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, List<TrashPoolEntryData>> pair in grouped)
            {
                result.Add(pair.Key, pair.Value.AsReadOnly());
            }

            return result;
        }
    }
}
