using System;
using System.Collections.Generic;
using GreenFactory.Application;
using UnityEngine;

namespace GreenFactory.Configuration
{
    /// <summary>
    /// Local sprite provider backed by TrashSpriteCatalogAsset with guaranteed non-null fallback.
    /// </summary>
    public sealed class LocalTrashSpriteProvider : ITrashSpriteProvider
    {
        private readonly Dictionary<string, Sprite> _spritesById;
        private readonly Sprite _configuredFallback;
        private Sprite _runtimeFallback;

        public LocalTrashSpriteProvider(TrashSpriteCatalogAsset catalog = null)
        {
            _spritesById = new Dictionary<string, Sprite>(StringComparer.Ordinal);

            if (catalog == null)
            {
                return;
            }

            _configuredFallback = catalog.FallbackSprite;

            IReadOnlyList<TrashSpriteCatalogAsset.Entry> entries = catalog.Entries;
            if (entries == null)
            {
                return;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                TrashSpriteCatalogAsset.Entry entry = entries[i];
                if (string.IsNullOrEmpty(entry.trashId) || entry.sprite == null)
                {
                    continue;
                }

                _spritesById[entry.trashId] = entry.sprite;
            }
        }

        public Sprite GetSprite(string trashId)
        {
            if (!string.IsNullOrEmpty(trashId)
                && _spritesById.TryGetValue(trashId, out Sprite sprite)
                && sprite != null)
            {
                return sprite;
            }

            return GetFallbackSprite();
        }

        private Sprite GetFallbackSprite()
        {
            if (_configuredFallback != null)
            {
                return _configuredFallback;
            }

            if (_runtimeFallback == null)
            {
                var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
                {
                    filterMode = FilterMode.Point,
                    hideFlags = HideFlags.HideAndDontSave
                };
                texture.SetPixel(0, 0, Color.white);
                texture.Apply();

                _runtimeFallback = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, 1f, 1f),
                    new Vector2(0.5f, 0.5f),
                    32f);
                _runtimeFallback.hideFlags = HideFlags.HideAndDontSave;
            }

            return _runtimeFallback;
        }
    }
}
