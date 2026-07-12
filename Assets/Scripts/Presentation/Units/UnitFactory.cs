using UnityEngine;
using ClashTico.Domain.Entities;
using ClashTico.Domain.Enums;
using ClashTico.Domain.ValueObjects;

namespace ClashTico.Presentation.Units
{
    public static class UnitFactory
    {
        private const float BODY_PIXELS_PER_UNIT = 64f;
        private const float BAR_PIXELS_PER_UNIT = 100f;

        private static Sprite _bodySprite;
        private static Sprite _barBgSprite;
        private static Sprite _barFillSprite;

        public static UnitView Create(Unit model, Color tint, string name = "Unit")
        {
            EnsureSprites();

            var root = new GameObject(name);
            var sr = root.AddComponent<SpriteRenderer>();
            sr.sprite = _bodySprite;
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

        public static GameObject CreateFloor(int widthTiles, int heightTiles, Color color)
        {
            EnsureSprites();
            var floor = new GameObject("Floor");
            var sr = floor.AddComponent<SpriteRenderer>();
            sr.sprite = _bodySprite;
            sr.color = color;
            sr.sortingOrder = 0;
            float worldW = widthTiles * (64f / BODY_PIXELS_PER_UNIT);
            float worldH = heightTiles * (64f / BODY_PIXELS_PER_UNIT);
            floor.transform.localScale = new Vector3(worldW, worldH, 1f);
            floor.transform.position = new Vector3(widthTiles / 2f, heightTiles / 2f, 0f);
            return floor;
        }

        public static GameObject CreateSpawnMarker(TilePosition tile, Color color, string label)
        {
            EnsureSprites();
            var marker = new GameObject($"Spawn_{label}");
            var sr = marker.AddComponent<SpriteRenderer>();
            sr.sprite = _bodySprite;
            sr.color = new Color(color.r, color.g, color.b, 0.25f);
            sr.sortingOrder = 0;
            marker.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
            marker.transform.position = new Vector3(tile.X, tile.Y, 0f);
            return marker;
        }

        private static void EnsureSprites()
        {
            if (_bodySprite != null) return;
            _bodySprite = CreateSquareSprite(64, 64, Color.white, BODY_PIXELS_PER_UNIT, new Vector2(0.5f, 0.5f));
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