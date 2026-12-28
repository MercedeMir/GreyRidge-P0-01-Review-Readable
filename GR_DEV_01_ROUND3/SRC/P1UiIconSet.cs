using System;
using System.Collections.Generic;
using UnityEngine;

namespace GreyRidge.P1
{
    /// <summary>
    /// GR-DEV-01 ROUND 3 (B2) — dedicated, consistent 32x32 RGBA military UI icon set.
    /// No third-party art, no font glyph substitution and no ad-hoc Unicode symbols: every icon is a
    /// deterministic vector-like silhouette rasterised from primitives into a crisp bilinear sprite.
    /// </summary>
    public static class P1UiIconSet
    {
        public const int Version = 1;
        public const int PixelSize = 32;
        private const int G = 64; // supersampled design grid

        public static readonly string[] RequiredKeys =
        {
            "infantry", "tank", "antitank", "fieldgun", "engineer", "supply",
            "building", "production", "build", "tech", "command", "minimap"
        };

        public static readonly string[] ExtraKeys = { "menu", "close", "move", "attack", "defend", "squad", "rotate", "confirm" };

        private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static bool HasIcon(string key)
        {
            return key != null && Array.IndexOf(RequiredKeys, key) >= 0 || key != null && Array.IndexOf(ExtraKeys, key) >= 0;
        }

        public static Sprite Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            Sprite sp;
            if (cache.TryGetValue(key, out sp) && sp != null) return sp;
            bool[,] bmp = BuildBitmap(key);
            if (bmp == null) return null;
            sp = Rasterise(bmp);
            sp.name = "Icon_" + key;
            cache[key] = sp;
            return sp;
        }

        public static void ClearCache()
        {
            cache.Clear();
        }

        private sealed class Bmp
        {
            public readonly bool[,] p = new bool[G, G];
            public void Rect(float x0, float y0, float x1, float y1) { ForEach((x, y) => x >= x0 && x <= x1 && y >= y0 && y <= y1); }
            public void ClearRect(float x0, float y0, float x1, float y1) { ForEachClear((x, y) => x >= x0 && x <= x1 && y >= y0 && y <= y1); }
            public void Circle(float cx, float cy, float r) { float r2 = r * r; ForEach((x, y) => { float dx = x - cx, dy = y - cy; return dx * dx + dy * dy <= r2; }); }
            public void ClearCircle(float cx, float cy, float r) { float r2 = r * r; ForEachClear((x, y) => { float dx = x - cx, dy = y - cy; return dx * dx + dy * dy <= r2; }); }
            public void Ring(float cx, float cy, float ro, float ri) { float ro2 = ro * ro, ri2 = ri * ri; ForEach((x, y) => { float dx = x - cx, dy = y - cy, d = dx * dx + dy * dy; return d <= ro2 && d >= ri2; }); }
            public void Line(float x0, float y0, float x1, float y1, float th)
            {
                float h = th * 0.5f; float vx = x1 - x0, vy = y1 - y0; float l2 = vx * vx + vy * vy;
                ForEach((x, y) =>
                {
                    float t = l2 > 0.0001f ? Mathf.Clamp01(((x - x0) * vx + (y - y0) * vy) / l2) : 0f;
                    float px = x0 + vx * t, py = y0 + vy * t; float dx = x - px, dy = y - py;
                    return dx * dx + dy * dy <= h * h;
                });
            }
            public void ClearLine(float x0, float y0, float x1, float y1, float th)
            {
                float h = th * 0.5f; float vx = x1 - x0, vy = y1 - y0; float l2 = vx * vx + vy * vy;
                ForEachClear((x, y) =>
                {
                    float t = l2 > 0.0001f ? Mathf.Clamp01(((x - x0) * vx + (y - y0) * vy) / l2) : 0f;
                    float px = x0 + vx * t, py = y0 + vy * t; float dx = x - px, dy = y - py;
                    return dx * dx + dy * dy <= h * h;
                });
            }
            public void Tri(float ax, float ay, float bx, float by, float cx, float cy)
            {
                ForEach((x, y) => PointInTri(x, y, ax, ay, bx, by, cx, cy));
            }
            public void ClearTri(float ax, float ay, float bx, float by, float cx, float cy)
            {
                ForEachClear((x, y) => PointInTri(x, y, ax, ay, bx, by, cx, cy));
            }
            public void RotRect(float cx, float cy, float hw, float hh, float deg)
            {
                float r = deg * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
                ForEach((x, y) =>
                {
                    float dx = x - cx, dy = y - cy; float lx = dx * c + dy * s, ly = -dx * s + dy * c;
                    return Mathf.Abs(lx) <= hw && Mathf.Abs(ly) <= hh;
                });
            }
            public void ClearRotRect(float cx, float cy, float hw, float hh, float deg)
            {
                float r = deg * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
                ForEachClear((x, y) =>
                {
                    float dx = x - cx, dy = y - cy; float lx = dx * c + dy * s, ly = -dx * s + dy * c;
                    return Mathf.Abs(lx) <= hw && Mathf.Abs(ly) <= hh;
                });
            }
            public void EllipseRing(float cx, float cy, float a, float b, float deg, float th)
            {
                float r = deg * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
                ForEach((x, y) =>
                {
                    float dx = x - cx, dy = y - cy; float lx = dx * c + dy * s, ly = -dx * s + dy * c;
                    float e = Mathf.Sqrt((lx * lx) / (a * a) + (ly * ly) / (b * b));
                    return Mathf.Abs(e - 1f) <= th;
                });
            }
            private void ForEach(Func<float, float, bool> f)
            {
                for (int y = 0; y < G; y++) for (int x = 0; x < G; x++) if (f(x + 0.5f, y + 0.5f)) p[x, y] = true;
            }
            private void ForEachClear(Func<float, float, bool> f)
            {
                for (int y = 0; y < G; y++) for (int x = 0; x < G; x++) if (f(x + 0.5f, y + 0.5f)) p[x, y] = false;
            }
            private static bool PointInTri(float px, float py, float ax, float ay, float bx, float by, float cx, float cy)
            {
                float d1 = (px - bx) * (ay - by) - (ax - bx) * (py - by);
                float d2 = (px - cx) * (by - cy) - (bx - cx) * (py - cy);
                float d3 = (px - ax) * (cy - ay) - (cx - ax) * (py - ay);
                bool neg = d1 < 0 || d2 < 0 || d3 < 0; bool pos = d1 > 0 || d2 > 0 || d3 > 0;
                return !(neg && pos);
            }
        }

        private static bool[,] BuildBitmap(string key)
        {
            Bmp b = new Bmp();
            switch (key)
            {
                case "infantry":
                    b.Circle(32, 20, 8);
                    b.Rect(21, 16, 43, 21);                       // helmet brim
                    b.Tri(10, 58, 22, 31, 42, 31); b.Tri(54, 58, 22, 31, 42, 31);
                    b.Line(42, 49, 54, 15, 4); b.Rect(47, 50, 56, 58);  // rifle
                    break;
                case "tank":
                    b.Rect(10, 33, 52, 43); b.Rect(8, 43, 56, 52);
                    b.ClearCircle(15, 47.5f, 2.5f); b.ClearCircle(25, 47.5f, 2.5f); b.ClearCircle(35, 47.5f, 2.5f); b.ClearCircle(45, 47.5f, 2.5f);
                    b.Rect(22, 23, 40, 33); b.Circle(31, 27, 8);
                    b.Rect(38, 25, 60, 29); b.Rect(56, 23.5f, 61, 30.5f);
                    break;
                case "antitank":
                    // corner tracking brackets + anti-tank rocket
                    b.Line(6, 16, 6, 6, 4); b.Line(6, 6, 16, 6, 4); b.Line(58, 16, 58, 6, 4); b.Line(58, 6, 48, 6, 4);
                    b.Line(6, 48, 6, 58, 4); b.Line(6, 58, 16, 58, 4); b.Line(58, 48, 58, 58, 4); b.Line(58, 58, 48, 58, 4);
                    b.Line(17, 47, 41, 23, 7); b.Tri(36, 18, 52, 12, 52, 28);
                    b.Line(15, 49, 22, 56, 4); b.Line(13, 42, 15, 49, 4); b.Line(22, 56, 29, 58, 4);
                    break;
                case "fieldgun":
                    b.Ring(21, 44, 11, 4.5f); b.Circle(21, 44, 3);
                    b.Line(27, 39, 58, 14, 6); b.Rect(54, 11, 60, 17);
                    b.RotRect(32, 34, 5, 13, -24);
                    b.Line(21, 45, 57, 56, 4); b.Line(57, 56, 57, 48, 4);
                    break;
                case "engineer":
                    // open-end wrench
                    b.Line(18, 49, 44, 23, 8); b.Circle(47, 20, 12); b.ClearCircle(47, 20, 6.5f); b.ClearCircle(58, 8, 8);
                    break;
                case "supply":
                    b.Rect(10, 14, 54, 54); b.ClearRect(14, 18, 50, 22); b.ClearRect(14, 46, 50, 50); b.ClearRect(14, 18, 18, 50); b.ClearRect(46, 18, 50, 50);
                    b.Line(15, 21, 49, 49, 3.2f); b.Line(49, 21, 15, 49, 3.2f); b.Rect(28, 14, 36, 54);
                    break;
                case "building":
                    b.Rect(7, 25, 57, 57); b.Tri(7, 25, 7, 12, 24, 25); b.Tri(24, 25, 24, 12, 41, 25); b.Tri(41, 25, 41, 12, 57, 25);
                    b.Rect(46, 7, 53, 26);
                    b.ClearRect(14, 35, 22, 43); b.ClearRect(27, 35, 35, 43); b.ClearRect(40, 35, 48, 43);
                    b.ClearRect(26, 46, 38, 57);
                    break;
                case "production":
                    b.Ring(32, 32, 18, 8);
                    for (int k = 0; k < 8; k++)
                    {
                        float a = k * 45f * Mathf.Deg2Rad; float cx = 32 + Mathf.Cos(a) * 20f, cy = 32 + Mathf.Sin(a) * 20f;
                        b.RotRect(cx, cy, 4.8f, 4.8f, k * 45f);
                    }
                    b.ClearCircle(32, 32, 7);
                    break;
                case "build":
                    // blueprint sheet + add / build cross
                    b.Rect(8, 10, 56, 54); b.ClearRect(12, 14, 52, 50);
                    b.Rect(29, 20, 35, 44); b.Rect(21, 29, 43, 35);
                    b.Line(14, 50, 22, 50, 3);
                    break;
                case "tech":
                    b.Circle(32, 32, 4.2f);
                    b.EllipseRing(32, 32, 26, 10, 0, 0.17f);
                    b.EllipseRing(32, 32, 26, 10, 60, 0.17f);
                    b.EllipseRing(32, 32, 26, 10, 120, 0.17f);
                    break;
                case "command":
                    b.Line(16, 9, 16, 57, 5);
                    b.Rect(16, 12, 50, 27); b.ClearTri(50, 12, 39, 19.5f, 50, 27);
                    b.Line(25, 40, 42, 48, 4.5f); b.Line(42, 48, 25, 56, 4.5f);
                    break;
                case "minimap":
                    b.Line(8, 15, 24, 10, 4); b.Line(24, 10, 40, 16, 4); b.Line(40, 16, 56, 10, 4);
                    b.Line(8, 49, 24, 44, 4); b.Line(24, 44, 40, 50, 4); b.Line(40, 50, 56, 44, 4);
                    b.Line(8, 15, 8, 49, 4); b.Line(24, 10, 24, 44, 4); b.Line(40, 16, 40, 50, 4); b.Line(56, 10, 56, 44, 4);
                    b.Circle(32, 25, 5.5f); b.Tri(27, 28, 37, 28, 32, 42);
                    break;
                case "menu":
                    b.Rect(12, 15, 52, 21); b.Rect(12, 29, 52, 35); b.Rect(12, 43, 52, 49);
                    break;
                case "close":
                    b.Line(15, 15, 49, 49, 6.5f); b.Line(49, 15, 15, 49, 6.5f);
                    break;
                case "move":
                    b.Rect(28, 16, 36, 48); b.Rect(16, 28, 48, 36);
                    b.Tri(32, 5, 23, 18, 41, 18); b.Tri(32, 59, 23, 46, 41, 46);
                    b.Tri(5, 32, 18, 23, 18, 41); b.Tri(59, 32, 46, 23, 46, 41);
                    break;
                case "attack":
                    b.Ring(32, 32, 22, 17); b.Circle(32, 32, 4.5f);
                    b.Rect(30, 4, 34, 16); b.Rect(30, 48, 34, 60); b.Rect(4, 30, 16, 34); b.Rect(48, 30, 60, 34);
                    break;
                case "defend":
                    b.Tri(32, 6, 8, 16, 14, 42); b.Tri(32, 6, 8, 16, 32, 58); b.Tri(32, 6, 56, 16, 50, 42);
                    b.Tri(32, 6, 56, 16, 32, 58); b.Tri(8, 16, 14, 42, 32, 58); b.Tri(56, 16, 50, 42, 32, 58); b.Rect(14, 16, 50, 42);
                    b.Line(22, 30, 30, 39, 4); b.Line(30, 39, 43, 23, 4);
                    break;
                case "squad":
                    for (int i = -1; i <= 1; i++)
                    {
                        float cx = 32 + i * 17f; float cy = 22 + (i == 0 ? -2 : 2);
                        b.Circle(cx, cy, 5.5f); b.Tri(cx - 10, 56, cx - 6, cy + 8, cx + 6, cy + 8); b.Tri(cx + 10, 56, cx - 6, cy + 8, cx + 6, cy + 8);
                    }
                    break;
                case "rotate":
                    b.Ring(32, 32, 21, 15); b.ClearRotRect(48, 16, 20, 13, 45); b.Tri(37, 3, 55, 11, 39, 21);
                    break;
                case "confirm":
                    b.Line(12, 34, 26, 48, 7); b.Line(26, 48, 53, 16, 7);
                    break;
                default:
                    return null;
            }
            return b.p;
        }

        private static Sprite Rasterise(bool[,] bmp)
        {
            Texture2D tex = new Texture2D(PixelSize, PixelSize, TextureFormat.RGBA32, false, false);
            tex.name = "P1UiIcon";
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color32[] px = new Color32[PixelSize * PixelSize];
            for (int y = 0; y < PixelSize; y++)
            {
                for (int x = 0; x < PixelSize; x++)
                {
                    int count = 0;
                    for (int dy = 0; dy < 2; dy++) for (int dx = 0; dx < 2; dx++)
                        if (bmp[x * 2 + dx, (PixelSize - 1 - y) * 2 + dy]) count++;
                    byte a = (byte)(count * 255 / 4);
                    px[y * PixelSize + x] = new Color32(255, 255, 255, a);
                }
            }
            tex.SetPixels32(px); tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, PixelSize, PixelSize), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }
    }
}