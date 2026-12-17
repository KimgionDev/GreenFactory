using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GreenFactory.Application;
using GreenFactory.Domain;

namespace GreenFactory.Configuration
{
    /// <summary>
    /// Local configuration provider. Returns a valid default snapshot in Week 1 before Excel import is wired.
    /// </summary>
    public sealed class LocalGameConfigProvider : IGameConfigProvider
    {
        private const string DefaultConfigVersion = "cai_rang_v3_3_w1_default";

        public Task<GameConfigSnapshot> LoadAsync(CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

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
