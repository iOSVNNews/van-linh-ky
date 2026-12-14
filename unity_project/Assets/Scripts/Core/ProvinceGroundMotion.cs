using UnityEngine;
using UnityEngine.UI;

namespace IOSVN.TuTien.Core
{
    /// <summary>Painted water and foot contact marks, between the terrain and the figures.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class ProvinceGroundMotion : MaskableGraphic
    {
        private const int SampleBudget = 192;
        private const int GlintBudget = 48;
        private const float RefreshInterval = 1f / 24f;
        private const float StepLife = .32f;
        private const float StrideSpacing = .52f;
        private readonly FootMark[] footmarks = new FootMark[4];
        private int markCursor;
        private Vector2 lastFeet;
        private bool trackingFeet;
        private float walked;
        private ProvinceWorld world;

        private struct FootMark
        {
            public Vector2 Ground;
            public Vector2 Drift;
            public bool Paved;
            public float Until;
        }
        private float clock;
        private float pending;

        internal static ProvinceGroundMotion Attach(ProvinceWorld owner)
        {
            // No effect on a map with missing art or no usable terrain mask.
            if (owner.Painting.texture == null || owner.Data.Water == null || owner.Data.Road == null) return null;
            var layer = new GameObject("PaintedGroundMotion", typeof(RectTransform), typeof(CanvasRenderer),
                typeof(ProvinceGroundMotion)).GetComponent<ProvinceGroundMotion>();
            layer.transform.SetParent(owner.MapRect, false);
            var rect = layer.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
            rect.sizeDelta = owner.MapRect.sizeDelta;
            rect.anchoredPosition = Vector2.zero;
            layer.world = owner;
            layer.raycastTarget = false;
            return layer;
        }

        internal void Advance(float dt)
        {
            clock += dt;
            AdvanceFootmarks();
            pending += dt;
            if (pending < RefreshInterval) return;
            pending %= RefreshInterval;
            SetVerticesDirty();
        }

        private void AdvanceFootmarks()
        {
            var player = world.Player;
            if (player == null || player.Hidden || world.Flying || player.Lift > .5f)
            {
                trackingFeet = false;
                walked = 0f;
                return;
            }
            var delta = player.Pos - lastFeet;
            lastFeet = player.Pos;
            var distance = delta.magnitude;
            if (!trackingFeet || distance > 1.5f)
            {
                trackingFeet = true;
                walked = 0f; // spawn, mount transition or teleport: no streak
                return;
            }
            if (distance <= .001f) return;
            walked += distance;
            if (walked < StrideSpacing) return;
            walked %= StrideSpacing;
            var tile = world.TileOf(player.Pos);
            var data = world.Data;
            if (data.IsBlocked(tile.x, tile.y) || data.IsWater(tile.x, tile.y)) return;
            var direction = new Vector2(delta.x, -delta.y) / distance;
            var side = new Vector2(-direction.y, direction.x) * ((markCursor & 1) == 0 ? 2.5f : -2.5f);
            footmarks[markCursor] = new FootMark
            {
                Ground = world.TileToLocal(player.Pos) + side - direction * 2f +
                    Vector2.down * (player.Rig != null ? 0f : ProvinceWorld.T * .45f),
                Drift = -direction * 4f,
                Paved = data.Road[tile.y * data.w + tile.x],
                Until = clock + StepLife,
            };
            markCursor = (markCursor + 1) % footmarks.Length;
        }

        protected override void OnPopulateMesh(VertexHelper vertices)
        {
            vertices.Clear();
            if (world == null || world.Data == null) return;
            // Fade before low-zoom glints become subpixel shimmer. The map and UI use the same zoom.
            var zoomT = Mathf.InverseLerp(world.MinZoom, world.MaxZoom, world.Zoom);
            var opacity = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.08f, .52f, zoomT));
            if (opacity < .001f) return;
            DrawWater(vertices, opacity);
            for (var i = 0; i < footmarks.Length; i++)
            {
                var mark = footmarks[i];
                if (mark.Until <= clock) continue;
                var t = Mathf.Clamp01(1f - (mark.Until - clock) / StepLife);
                var alpha = (byte)Mathf.RoundToInt((mark.Paved ? 32f : 53f) * opacity * (1f - t));
                Stroke(vertices, mark.Ground + mark.Drift * t, 6f + 8f * t, 1.1f + 1.5f * t,
                    new Color32(225, 198, 151, alpha));
            }
        }

        private void DrawWater(VertexHelper vertices, float opacity)
        {
            var data = world.Data;
            var view = world.VisibleTiles;
            var x0 = Mathf.Max(1, Mathf.FloorToInt(view.xMin) - 1);
            var y0 = Mathf.Max(1, Mathf.FloorToInt(view.yMin) - 1);
            var x1 = Mathf.Min(data.w - 2, Mathf.CeilToInt(view.xMax) + 1);
            var y1 = Mathf.Min(data.h - 2, Mathf.CeilToInt(view.yMax) + 1);
            var step = 4;
            // Snapped, nested map grids are stable under camera translation and bound work at every zoom.
            while (((x1 - x0) / step + 1) * ((y1 - y0) / step + 1) > SampleBudget) step *= 2;
            var count = 0;
            for (var y = (y0 + step - 1) / step * step; y <= y1 && count < GlintBudget; y += step)
            {
                for (var x = (x0 + step - 1) / step * step; x <= x1 && count < GlintBudget; x += step)
                {
                    var seed = Mix(x, y);
                    var atX = x + (int)(seed % 3u) - 1;
                    var atY = y + (int)(seed / 3u % 3u) - 1;
                    // The entire motion envelope stays on interior water, never on a riverbank/bridge/road.
                    if (!OpenWater(data, atX, atY) || !OpenWater(data, atX - 1, atY) || !OpenWater(data, atX + 1, atY) ||
                        !OpenWater(data, atX, atY - 1) || !OpenWater(data, atX, atY + 1))
                        continue;

                    var phase = (clock * (.17f + (seed >> 8 & 3u) * .025f) + (seed & 255u) / 255f) % 1f;
                    var rise = Mathf.Sin(phase * Mathf.PI);
                    var center = world.TileToLocal(new Vector2(atX, atY));
                    center += new Vector2(Mathf.Lerp(-4f, 4f, phase), Mathf.Sin(phase * 2f * Mathf.PI) * 1.3f);
                    var alpha = (byte)Mathf.RoundToInt(255f * .37f * opacity * rise * rise);
                    var width = Mathf.Lerp(9f, 20f, rise);
                    var light = new Color32(174, 223, 212, alpha);
                    Stroke(vertices, center, width, .85f + rise * .55f, light);
                    if ((seed & 4u) == 0)
                    {
                        light.a /= 2;
                        Stroke(vertices, center + new Vector2(3f, -3f), width * .55f, .72f, light);
                    }
                    count++;
                }
            }
        }

        private static bool OpenWater(WorldMapData data, int x, int y) =>
            data.IsWater(x, y) && !data.Road[y * data.w + x];

        private static uint Mix(int x, int y)
        {
            unchecked
            {
                var n = (uint)x * 374761393u + (uint)y * 668265263u;
                n = (n ^ (n >> 13)) * 1274126177u;
                return n ^ (n >> 16);
            }
        }

        private static void Stroke(VertexHelper vertices, Vector2 center, float width, float height, Color32 light)
        {
            var i = vertices.currentVertCount;
            var edge = light;
            edge.a = 0;
            vertices.AddVert(center + new Vector2(-width * .5f, 0f), edge, Vector2.zero);
            vertices.AddVert(center + new Vector2(0f, height), edge, Vector2.zero);
            vertices.AddVert(center + new Vector2(width * .5f, 0f), edge, Vector2.zero);
            vertices.AddVert(center + new Vector2(0f, -height), edge, Vector2.zero);
            vertices.AddVert(center, light, Vector2.zero);
            vertices.AddTriangle(i, i + 1, i + 4);
            vertices.AddTriangle(i + 1, i + 2, i + 4);
            vertices.AddTriangle(i + 2, i + 3, i + 4);
            vertices.AddTriangle(i + 3, i, i + 4);
        }
    }
}
