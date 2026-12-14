using System;
using UnityEngine;
using UnityEngine.UI;

namespace IOSVN.TuTien.Core
{
    /// <summary>
    /// Thanh Châu hunting-field lacquer strokes. One bounded mesh per fight; no sprite sheets,
    /// per-hit objects, coroutines, physics or gameplay events. All distances are canvas units.
    /// </summary>
    public sealed class VlkThanhChauFx : MaskableGraphic
    {
        public enum Form { Cut, TwinCut, Seal, FallingLeaves, Renewal, Ward, Counter }

        public const int Capacity = 4;
        private const float StrikeBeat = .16f; // Mirrors the offline lunge; presentation only.
        private static readonly Color32 Jade = new Color32(111, 212, 176, 255);
        private static readonly Color32 DeepJade = new Color32(21, 56, 47, 255);
        private static readonly Color32 Bronze = new Color32(219, 163, 83, 255);
        private static readonly Color32 Cream = new Color32(255, 235, 184, 255);
        private static readonly Color32 Brick = new Color32(221, 117, 82, 255);
        private static readonly Color32 BlackRed = new Color32(67, 35, 38, 255);

        private struct Pulse
        {
            internal bool Alive;
            internal Form Form;
            internal Vector2 From, To, Axis;
            internal Color32 Accent;
            internal float Age, Life, Reach;
        }
        private readonly Pulse[] pulses = new Pulse[Capacity];
        private int cursor;

        public static bool Supports(string provinceId, bool cave) =>
            !cave && string.Equals(provinceId, "map_1", StringComparison.Ordinal);

        public static Form ReadForm(string kind)
        {
            switch (kind)
            {
                case "multi": return Form.TwinCut;
                case "dot": return Form.FallingLeaves;
                case "stun": return Form.Seal;
                case "heal": return Form.Renewal;
                case "shield":
                case "buff":
                case "mana": return Form.Ward;
                default: return Form.Cut;
            }
        }

        public static VlkThanhChauFx Attach(RectTransform arena)
        {
            if (arena == null) return null;
            var layer = new GameObject("ThanhChauLacquerFx", typeof(RectTransform), typeof(Canvas), typeof(CanvasRenderer));
            var rect = layer.GetComponent<RectTransform>();
            rect.SetParent(arena, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            // Above the scene shade, behind actors and controls. This child canvas isolates
            // the updating mesh from the fight HUD's static canvas batch.
            var shade = arena.Find("BattleShade");
            rect.SetSiblingIndex(shade != null ? shade.GetSiblingIndex() + 1 : 1);
            var fx = layer.AddComponent<VlkThanhChauFx>();
            fx.raycastTarget = false;
            return fx;
        }

        public void PlayPlayer(bool skill, string skillKind, string affinity, Vector2 from, Vector2 to)
        {
            var form = skill ? ReadForm(skillKind) : Form.Cut;
            Push(form, skill ? AccentOf(affinity) : Bronze, from, to,
                !skill ? .25f : form == Form.Seal ? .44f : .37f, skill ? 1f : .66f);
        }

        public void Retire() => gameObject.SetActive(false);

        protected override void OnDisable()
        {
            Array.Clear(pulses, 0, pulses.Length);
            cursor = 0;
            base.OnDisable();
        }

        public void PlayCounter(Vector2 from, Vector2 to) =>
            Push(Form.Counter, Brick, from, to, .27f, .78f);

        private void Push(Form form, Color32 accent, Vector2 from, Vector2 to, float life, float reach)
        {
            if (!isActiveAndEnabled) return;
            if (pulses[cursor].Alive)
            {
                // Never grow the mesh budget if the arena is handed more pulses than fit.
                for (var i = 0; i < pulses.Length; i++)
                    if (!pulses[i].Alive) { cursor = i; break; }
            }
            var dir = to - from;
            var axis = dir.sqrMagnitude > .1f ? dir.normalized : Vector2.right;
            pulses[cursor] = new Pulse { Alive = true, Form = form, From = from, To = to, Axis = axis, Accent = accent, Life = life, Reach = reach };
            cursor = (cursor + 1) % pulses.Length;
            SetVerticesDirty();
        }

        private void Update() => Advance(Time.deltaTime);

        private void Advance(float dt)
        {
            if (dt <= 0) return;
            var dirty = false;
            for (var i = 0; i < pulses.Length; i++)
            {
                if (!pulses[i].Alive) continue;
                dirty = true;
                pulses[i].Age += dt;
                if (pulses[i].Age >= pulses[i].Life) pulses[i].Alive = false;
            }
            if (dirty) SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var clip = rectTransform.rect;
            for (var i = 0; i < pulses.Length; i++)
                if (pulses[i].Alive) Draw(vh, clip, pulses[i]);
        }

        private static void Draw(VertexHelper vh, Rect clip, Pulse p)
        {
            var edge = p.Form == Form.Counter ? BlackRed : DeepJade;
            var ink = p.Accent;
            var along = p.Axis;
            var up = new Vector2(-along.y, along.x);
            var age = p.Age;
            var t = Mathf.Clamp01(age / p.Life);
            var travel = Ease(Mathf.Clamp01(age / StrikeBeat));
            var opacity = Mathf.Clamp01(age / .025f) * (1f - Ease(Mathf.InverseLerp(.64f, 1f, t)));
            var tip = Vector2.Lerp(p.From, p.To, travel);
            if (p.Form == Form.Counter)
            {
                DrawCounter(vh, clip, p, along, up, opacity);
                return;
            }

            if (p.Form == Form.Renewal || p.Form == Form.Ward)
            {
                var radius = 31f + 38f * Ease(t);
                var origin = p.From - Vector2.up * 29f;
                Arc(vh, clip, origin, Vector2.right, Vector2.up, radius, radius * .47f, -.1f, 6.18f, 5.8f, edge, .66f * opacity, 18, false);
                Arc(vh, clip, origin, Vector2.right, Vector2.up, radius + 2f, radius * .47f + 2f, .4f, 5.74f, 3.9f, ink, opacity, 18, false);
                for (var i = 0; i < 5; i++)
                {
                    var x = (i - 2) * 20f;
                    var drift = Mathf.Sin(t * 2.6f + i * .88f);
                    var leaf = origin + new Vector2(x + 8f * drift, 15f + t * 89f + i * 2.8f);
                    Diamond(vh, clip, leaf, new Vector2(drift * .4f, 1f), 6f + (i % 2) * 3f, 2.3f, i % 2 == 0 ? ink : Cream, opacity);
                }
            }
            else
            {
                var reach = p.Reach;
                var flare = 38f * Mathf.Sin(travel * Mathf.PI);
                var center = tip - along * (29f * reach) + up * flare;
                Stroke(vh, clip, center, along, up, 58f * reach, 32f * reach, ink, edge, opacity, .2f);
                if (p.Form == Form.TwinCut)
                    Stroke(vh, clip, center - along * 27f - up * 23f, along, up, 63f * reach, 25f * reach, Bronze, edge, opacity * .80f, -.4f);
            }

            // Separate contact beat. No new damage, status, screen shake or full-screen flash.
            if (age < StrikeBeat) return;
            var hit = Mathf.Clamp01((age - StrikeBeat) / (p.Life - StrikeBeat));
            var visible = (1f - Ease(hit)) * p.Reach;
            var radiusAtHit = Mathf.Lerp(23f, p.Form == Form.Seal ? 79f : 63f, Ease(hit)) * p.Reach;
            if (p.Form == Form.Seal)
            {
                var point = p.To - Vector2.up * 25f;
                for (var i = 0; i < 4; i++)
                {
                    var angle = i * Mathf.PI * .5f + .45f * hit;
                    Arc(vh, clip, point, Vector2.right, Vector2.up, radiusAtHit, radiusAtHit * .58f, angle, angle + 1.08f, 5f, Bronze, visible, 6, true);
                    var corner = Polar(point, Vector2.right, Vector2.up, radiusAtHit, radiusAtHit * .58f, angle + .54f);
                    Diamond(vh, clip, corner, Vector2.up, 8f, 3f, Cream, visible);
                }
            }
            else
            {
                Arc(vh, clip, p.To, along, up, radiusAtHit, radiusAtHit * .51f, .35f, 4.54f, 5.3f, ink, visible, 13, true);
            }
            for (var i = 0; i < (p.Form == Form.FallingLeaves ? 8 : 5); i++)
            {
                var angle = -.95f + i * .47f;
                var axis = along * Mathf.Cos(angle) + up * Mathf.Sin(angle);
                var distance = (21f + hit * (62f + i * 6f)) * p.Reach;
                var point = p.To + axis * distance - up * (p.Form == Form.FallingLeaves ? 29f * hit * hit : 0f);
                Diamond(vh, clip, point, axis, (9f - 3f * hit) * p.Reach, 2.8f, i % 2 == 0 ? Cream : ink, visible);
            }
        }

        private static void DrawCounter(VertexHelper vh, Rect clip, Pulse p, Vector2 along, Vector2 up, float opacity)
        {
            var age = Mathf.Clamp01(p.Age / p.Life);
            var r = Mathf.Lerp(18f, 69f, Ease(age));
            for (var i = -1; i <= 1; i++)
            {
                var at = p.To + up * (i * 16f) + along * (r * .45f);
                Arc(vh, clip, at, along, up, r, 14f + 10f * age, 1.5f, 4.25f, 5f, BlackRed, opacity * .85f, 9, true);
                Arc(vh, clip, at + along * 4f, along, up, r, 14f + 10f * age, 1.75f, 4.04f, 3.7f, Brick, opacity, 8, true);
            }
        }

        private static void Stroke(VertexHelper vh, Rect clip, Vector2 center, Vector2 along, Vector2 up, float x, float y, Color32 ink, Color32 edge, float opacity, float skew)
        {
            Arc(vh, clip, center, along, up, x + 4f, y + 4f, -1.9f + skew, 1.3f + skew, 12f, edge, opacity * .82f, 16, true);
            Arc(vh, clip, center, along, up, x, y, -1.9f + skew, 1.3f + skew, 8f, ink, opacity, 16, true);
            Arc(vh, clip, center, along, up, x - 3f, y - 2f, -1.51f + skew, .70f + skew, 2.6f, Cream, opacity * .88f, 11, true);
        }

        // Three interpolated lanes (transparent outer feather, opaque centre, transparent inner
        // feather) prevent the procedural curves from looking like thin un-antialiased wires.
        private static void Arc(VertexHelper vh, Rect clip, Vector2 origin, Vector2 axis, Vector2 up, float rx, float ry,
            float begin, float end, float width, Color32 ink, float opacity, int steps, bool taper)
        {
            if (opacity <= .005f) return;
            var first = vh.currentVertCount;
            for (var i = 0; i <= steps; i++)
            {
                var t = i / (float)steps;
                var angle = Mathf.Lerp(begin, end, t);
                var x = Mathf.Cos(angle);
                var y = Mathf.Sin(angle);
                var outward = axis * x + up * y;
                var center = origin + axis * (rx * x) + up * (ry * y);
                var feather = width * (taper ? Mathf.Lerp(.12f, 1f, Mathf.Sin(t * Mathf.PI)) : 1f) * .5f;
                Vertex(vh, clip, center + outward * feather, Alpha(ink, 0f));
                Vertex(vh, clip, center, Alpha(ink, opacity));
                Vertex(vh, clip, center - outward * feather, Alpha(ink, 0f));
                if (i == 0) continue;
                var a = first + (i - 1) * 3;
                for (var lane = 0; lane < 2; lane++)
                {
                    var b = a + lane;
                    vh.AddTriangle(b, b + 1, b + 3);
                    vh.AddTriangle(b + 1, b + 4, b + 3);
                }
            }
        }

        private static void Diamond(VertexHelper vh, Rect clip, Vector2 origin, Vector2 direction, float length, float width, Color32 ink, float opacity)
        {
            if (opacity <= .005f) return;
            var side = new Vector2(-direction.y, direction.x);
            var first = vh.currentVertCount;
            Vertex(vh, clip, origin + length * direction, Alpha(ink, 0f));
            Vertex(vh, clip, origin + width * side, Alpha(ink, 0f));
            Vertex(vh, clip, origin - length * .58f * direction, Alpha(ink, 0f));
            Vertex(vh, clip, origin - width * side, Alpha(ink, 0f));
            Vertex(vh, clip, origin, Alpha(ink, opacity));
            for (var i = 0; i < 4; i++) vh.AddTriangle(first + i, first + (i + 1) % 4, first + 4);
        }

        private static void Vertex(VertexHelper vh, Rect clip, Vector2 v, Color32 color)
        {
            var vertex = UIVertex.simpleVert;
            vertex.position = new Vector3(Mathf.Clamp(v.x, clip.xMin, clip.xMax), Mathf.Clamp(v.y, clip.yMin, clip.yMax));
            vertex.color = color;
            vh.AddVert(vertex);
        }

        private static Vector2 Polar(Vector2 origin, Vector2 axis, Vector2 up, float rx, float ry, float angle) =>
            origin + axis * (rx * Mathf.Cos(angle)) + up * (ry * Mathf.Sin(angle));

        private static float Ease(float t) => t * t * (3f - 2f * t);

        private static Color32 Alpha(Color32 c, float opacity)
        {
            c.a = (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(opacity));
            return c;
        }

        private static Color32 AccentOf(string element)
        {
            switch (element)
            {
                case "hoa": return new Color32(237, 138, 89, 255);
                case "loi":
                case "ma": return new Color32(183, 149, 203, 255);
                case "thuy":
                case "bang": return new Color32(108, 194, 217, 255);
                case "tho":
                case "kim":
                case "thien": return Bronze;
                default: return Jade;
            }
        }
    }
}
