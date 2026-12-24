using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GreenFactory.Application;
using GreenFactory.Domain;

namespace GreenFactory.Configuration
{
    /// <summary>
    /// Local configuration provider backed by GameConfigAsset and GameplayRulesAsset, with a minimal Week 1 fallback.
    /// </summary>
    public sealed class LocalGameConfigProvider : IGameConfigProvider
    {
        private const string DefaultConfigVersion = "cai_rang_v3_3_w1_default";

        private readonly GameConfigAsset _configAsset;
        private readonly GameplayRulesAsset _rulesAsset;

        public LocalGameConfigProvider(GameConfigAsset configAsset = null, GameplayRulesAsset rulesAsset = null)
        {
            _configAsset = configAsset;
            _rulesAsset = rulesAsset;
        }

        public Task<GameConfigSnapshot> LoadAsync(CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            if (_configAsset != null)
            {
                return Task.FromResult(_configAsset.ToSnapshot(_rulesAsset));
            }

            var defaultTrashTypes = new List<TrashTypeData>
            {
                new TrashTypeData("org_leaf", "La cay", TrashCategory.Organic, 2, 1f),
                new TrashTypeData("rec_bottle", "Chai nhua", TrashCategory.Recyclable, 3, 1f),
                new TrashTypeData("haz_battery", "Pin cu", TrashCategory.Hazardous, 5, 1f)
            };

            var snapshot = new GameConfigSnapshot(DefaultConfigVersion, defaultTrashTypes);
            return Task.FromResult(snapshot);
        }
    }
}
