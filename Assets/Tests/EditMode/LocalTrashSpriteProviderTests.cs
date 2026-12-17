using System.Reflection;
using GreenFactory.Configuration;
using NUnit.Framework;
using UnityEngine;

namespace GreenFactory.Tests.EditMode
{
    public sealed class LocalTrashSpriteProviderTests
    {
        private Texture2D _fallbackTexture;
        private Sprite _fallbackSprite;
        private Texture2D _itemTexture;
        private Sprite _itemSprite;
        private TrashSpriteCatalogAsset _catalog;

        [SetUp]
        public void SetUp()
        {
            _fallbackTexture = new Texture2D(1, 1);
            _fallbackSprite = Sprite.Create(_fallbackTexture, new Rect(0, 0, 1, 1), Vector2.one * 0.5f, 32f);

            _itemTexture = new Texture2D(1, 1);
            _itemSprite = Sprite.Create(_itemTexture, new Rect(0, 0, 1, 1), Vector2.one * 0.5f, 32f);

            _catalog = ScriptableObject.CreateInstance<TrashSpriteCatalogAsset>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_catalog != null) Object.DestroyImmediate(_catalog);
            if (_fallbackSprite != null) Object.DestroyImmediate(_fallbackSprite);
            if (_fallbackTexture != null) Object.DestroyImmediate(_fallbackTexture);
            if (_itemSprite != null) Object.DestroyImmediate(_itemSprite);
            if (_itemTexture != null) Object.DestroyImmediate(_itemTexture);
        }

        [Test]
        public void GetSprite_CatalogNull_TraVeRuntimeFallbackKhongNull()
        {
            var provider = new LocalTrashSpriteProvider(null);

            Sprite result = provider.GetSprite("org_leaf");

            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public void GetSprite_TrashIdNullHoacRong_TraVeFallbackSprite()
        {
            SetCatalogFields(_catalog, _fallbackSprite, new TrashSpriteCatalogAsset.Entry[0]);
            var provider = new LocalTrashSpriteProvider(_catalog);

            Assert.That(provider.GetSprite(null), Is.SameAs(_fallbackSprite));
            Assert.That(provider.GetSprite(string.Empty), Is.SameAs(_fallbackSprite));
        }

        [Test]
        public void GetSprite_TrashIdKhongTonTai_TraVeFallbackSprite()
        {
            SetCatalogFields(
                _catalog,
                _fallbackSprite,
                new[] { new TrashSpriteCatalogAsset.Entry { trashId = "org_leaf", sprite = _itemSprite } });
            var provider = new LocalTrashSpriteProvider(_catalog);

            Sprite result = provider.GetSprite("unknown_id");

            Assert.That(result, Is.SameAs(_fallbackSprite));
        }

        [Test]
        public void GetSprite_TrashIdSaiHoaThuong_TraVeFallbackTheoOrdinal()
        {
            SetCatalogFields(
                _catalog,
                _fallbackSprite,
                new[] { new TrashSpriteCatalogAsset.Entry { trashId = "org_leaf", sprite = _itemSprite } });
            var provider = new LocalTrashSpriteProvider(_catalog);

            Assert.That(provider.GetSprite("org_leaf"), Is.SameAs(_itemSprite));
            Assert.That(provider.GetSprite("ORG_LEAF"), Is.SameAs(_fallbackSprite));
        }

        private static void SetCatalogFields(
            TrashSpriteCatalogAsset catalog,
            Sprite fallback,
            TrashSpriteCatalogAsset.Entry[] entries)
        {
            typeof(TrashSpriteCatalogAsset)
                .GetField("_fallbackSprite", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(catalog, fallback);

            var list = typeof(TrashSpriteCatalogAsset)
                .GetField("_entries", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.GetValue(catalog) as System.Collections.Generic.List<TrashSpriteCatalogAsset.Entry>;

            if (list != null)
            {
                list.Clear();
                list.AddRange(entries);
            }
        }
    }
}
