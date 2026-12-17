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
        private readonly Dictionary<string, TrashTypeData> _trashTypesById;

        public string ConfigVersion { get; }
        public IReadOnlyList<TrashTypeData> TrashTypes { get; }
        public IReadOnlyDictionary<string, TrashTypeData> TrashTypesById { get; }

        public GameConfigSnapshot(string configVersion, IEnumerable<TrashTypeData> trashTypes)
        {
            ConfigVersion = string.IsNullOrWhiteSpace(configVersion) ? "unknown" : configVersion;

            var list = new List<TrashTypeData>();
            _trashTypesById = new Dictionary<string, TrashTypeData>(StringComparer.Ordinal);

            if (trashTypes != null)
            {
                foreach (TrashTypeData item in trashTypes)
                {
                    if (item == null)
                    {
                        continue;
                    }

                    if (_trashTypesById.ContainsKey(item.TrashId))
                    {
                        throw new ArgumentException(
                            $"Duplicate trashId '{item.TrashId}' in GameConfigSnapshot.",
                            nameof(trashTypes));
                    }

                    list.Add(item);
                    _trashTypesById.Add(item.TrashId, item);
                }
            }

            TrashTypes = list.AsReadOnly();
            TrashTypesById = new ReadOnlyDictionary<string, TrashTypeData>(_trashTypesById);
        }

        public bool TryGetTrashType(string trashId, out TrashTypeData data)
        {
            if (string.IsNullOrEmpty(trashId))
            {
                data = null;
                return false;
            }

            return _trashTypesById.TryGetValue(trashId, out data);
        }
    }
}
