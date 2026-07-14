using UnityEngine;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Presentation.Units
{
    public static class UnitFactory
    {
        private const float BAR_PIXELS_PER_UNIT = 100f;

        private static Sprite _barBgSprite;
        private static Sprite _barFillSprite;

        public static UnitView Create(Unit model, Color tint, string name = "Unit")
        {
            EnsureBarSprites();

            var root = new GameObject(name);
            var sr = root.AddComponent<SpriteRenderer>();
            sr.sprite = CreatePlaceholderSprite();
            sr.color = tint;
            sr.sortingOrder = 1;
            root.transform.localScale = new Vector3(0.9f, 0.9f, 1f);

            var bar = CreateBar(root.transform, tint);
            var view = root.AddComponent<UnitView>();
            view.Bind(model);
            return view;
        }

        private static GameObject CreateBar(Transform parent, Color ownerTint)
        {
            var bg = new GameObject("BarBg");
            bg.transform.SetParent(parent, false);
            bg.transform.localPosition = new Vector3(0f, 0.65f, 0f);
            var bgSr = bg.AddComponent<SpriteRenderer>();
            bgSr.sprite = _barBgSprite;
            bgSr.color = new Color(0.05f, 0.05f, 0.05f, 0.85f);
            bgSr.sortingOrder = 2;

            var fill = new GameObject("BarFill");
            fill.transform.SetParent(bg.transform, false);
            fill.transform.localPosition = new Vector3(-0.4f, 0f, -0.01f);
            var fillSr = fill.AddComponent<SpriteRenderer>();
            fillSr.sprite = _barFillSprite;
            fillSr.color = ownerTint;
            fillSr.sortingOrder = 3;

            var barView = bg.AddComponent<HealthBarView>();
            return bg;
        }

        private static Sprite CreatePlaceholderSprite()
        {
            var tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color[64 * 64];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply(false, false);
            tex.name = "UnitPlaceholderSprite";
            return Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64f);
        }

        private static void EnsureBarSprites()
        {
            if (_barBgSprite != null) return;
            _barBgSprite = CreateSquareSprite(80, 10, Color.white, BAR_PIXELS_PER_UNIT, new Vector2(0.5f, 0.5f));
            _barFillSprite = CreateSquareSprite(80, 10, Color.white, BAR_PIXELS_PER_UNIT, new Vector2(0f, 0.5f));
        }

        private static Sprite CreateSquareSprite(int w, int h, Color color, float ppu, Vector2 pivot)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
            tex.SetPixels(pixels);
            tex.Apply(false, false);
            tex.name = $"RuntimeSprite_{w}x{h}";
            return Sprite.Create(tex, new Rect(0, 0, w, h), pivot, ppu, 0, SpriteMeshType.FullRect);
        }
    }
}