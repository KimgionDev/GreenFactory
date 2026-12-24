using System;
using System.Collections.Generic;
using UnityEngine;

namespace GreenFactory.Configuration
{
    /// <summary>
    /// Local catalog mapping trashId keys to sprites, plus a fallback sprite.
    /// </summary>
    [CreateAssetMenu(fileName = "TrashSpriteCatalog", menuName = "GreenFactory/Config/Trash Sprite Catalog")]
    public sealed class TrashSpriteCatalogAsset : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public string trashId;
            public Sprite sprite;
        }

        [SerializeField] private Sprite _fallbackSprite;
        [SerializeField] private List<Entry> _entries = new List<Entry>();

        public Sprite FallbackSprite => _fallbackSprite;
        public IReadOnlyList<Entry> Entries => _entries;

        public void SetEntries(Sprite fallback, List<Entry> entries)
        {
            _fallbackSprite = fallback;
            _entries.Clear();
            if (entries != null)
            {
                _entries.AddRange(entries);
            }
        }
    }
}
