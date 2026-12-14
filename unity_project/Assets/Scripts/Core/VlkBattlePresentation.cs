using System;
using UnityEngine;
using UnityEngine.UI;

namespace IOSVN.TuTien.Core
{
    /// <summary>Display sizes are separate from actor movement, collision and skill distances.</summary>
    internal static class VlkBattlePresentation
    {
        internal enum Role { Hero, Small, Beast, Boss }

        internal static float SizeAtDepth(Role role, float groundY, float fieldHeight, float viewHeight, float originalHeight)
        {
            if (fieldHeight <= 1f || viewHeight <= 1f || originalHeight <= 1f) return 1f;
            float share;
            switch (role)
            {
                case Role.Small: share = .116f; break;
                case Role.Beast: share = .184f; break;
                case Role.Boss: share = .255f; break;
                default: share = .146f; break;
            }
            float depth = Mathf.Clamp01(.5f + groundY / fieldHeight);
            float perspective = Mathf.Lerp(1.075f, .89f, Mathf.SmoothStep(0f, 1f, depth));
            return Mathf.Clamp(viewHeight * share / originalHeight, .60f, 1.24f) * perspective;
        }

        internal static void OrderFeet(RectTransform first, float firstY, RectTransform second, float secondY)
        {
            if (first == null || second == null || first.parent != second.parent || Mathf.Abs(firstY - secondY) < 2f) return;
            var back = firstY > secondY ? first : second;
            var front = back == first ? second : first;
            if (back.GetSiblingIndex() > front.GetSiblingIndex())
                back.SetSiblingIndex(front.GetSiblingIndex());
        }

        internal static void SetFootScale(RectTransform sprite, Role role, float groundY, float fieldHeight, float viewHeight)
        {
            if (sprite == null) return;
            var scale = SizeAtDepth(role, groundY, fieldHeight, viewHeight, sprite.sizeDelta.y);
            sprite.localScale = new Vector3(scale, scale, 1f);
        }
    }

    /// <summary>Decorative layers move independently of the immutable arena image.</summary>
    internal sealed class VlkLivingArena : MonoBehaviour
    {
        private enum Feature { Plain, Waterfall, Coast, Brook }
        private Feature feature;
        private RectTransform plane;
        private VlkWaterfallFlow water;
        private readonly Image[] mist = new Image[2];
        private Vector2 focus, smoothed;
        private float seconds, clock;
        private bool hasFocus;

        internal static VlkLivingArena Attach(RawImage painting)
        {
            if (painting == null || painting.texture == null) return null;
            var effect = painting.gameObject.AddComponent<VlkLivingArena>();
            // A child canvas keeps this small render update local to the scenery.
            if (painting.GetComponent<Canvas>() == null) painting.gameObject.AddComponent<Canvas>();
            if (painting.GetComponent<RectMask2D>() == null) painting.gameObject.AddComponent<RectMask2D>();
            effect.plane = painting.rectTransform;
            var artName = painting.texture.name;
            if (string.Equals(artName, "VLK-Repaint-Van-Khe-Thac-Nguoc", StringComparison.Ordinal))
            {
                effect.feature = Feature.Waterfall;
                effect.water = VlkWaterfallFlow.Attach(painting);
            }
            else if (artName.IndexOf("Hai-Trieu-Khuyet", StringComparison.Ordinal) >= 0) effect.feature = Feature.Coast;
            else if (artName.IndexOf("Thanh-Coi-Trong-Mua", StringComparison.Ordinal) >= 0) effect.feature = Feature.Brook;
            for (int i = 0; i < effect.mist.Length; i++)
            {
                var shade = InkUi.Simple(effect.plane, "RidgeMist" + i, InkUi.Cloud, Color.clear, Vector2.zero);
                var r = shade.rectTransform;
                r.anchorMin = new Vector2(-.10f, i == 0 ? .54f : .69f);
                r.anchorMax = new Vector2(1.10f, i == 0 ? .70f : .83f);
                r.offsetMin = r.offsetMax = Vector2.zero;
                shade.raycastTarget = false;
                effect.mist[i] = shade;
            }
            return effect;
        }

        internal void Track(Vector2 subject, Vector2 camera, Vector2 area)
        {
            // Subtle anticipation before entering the camera dead zone; no feedback into the arena camera.
            float x = (camera.x + .24f * subject.x) / Mathf.Max(1f, area.x);
            float y = (camera.y + .24f * subject.y) / Mathf.Max(1f, area.y);
            focus = new Vector2(Mathf.Clamp(x, -.3f, .3f), Mathf.Clamp(y, -.3f, .3f));
            if (!hasFocus) { smoothed = focus; hasFocus = true; }
        }

        private void LateUpdate()
        {
            if (plane == null || Time.deltaTime <= 0f) return;
            var dt = Mathf.Min(.10f, Time.deltaTime);
            clock += dt;
            if (clock < 1f / 30f) return;
            var step = clock;
            clock = 0f;
            seconds += step;
            smoothed = Vector2.Lerp(smoothed, focus, 1f - Mathf.Exp(-step * 4.5f));
            var width = plane.rect.width;
            for (int i = 0; i < mist.Length; i++)
            {
                if (mist[i] == null) continue;
                var drift = Mathf.Sin(seconds * (.12f + .06f * i) + 1.4f * i);
                mist[i].rectTransform.anchoredPosition = new Vector2(width * (.042f * drift - smoothed.x * (.29f + .16f * i)),
                    14f * Mathf.Sin(seconds * .18f + 2f * i) - smoothed.y * 27f);
                var a = (i == 0 ? .11f : .073f) * (.88f + .12f * drift);
                mist[i].color = feature == Feature.Coast || feature == Feature.Waterfall
                    ? new Color(.63f, .82f, .84f, a) : new Color(.78f, .79f, .74f, a * .75f);
            }
            if (water != null) water.Advance(seconds);
        }
    }

    /// <summary>Actual upward flow, drawn as a separate clipped layer over known water paths.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class VlkWaterfallFlow : MaskableGraphic
    {
        private const int FlowCount = 11, RibbonLinks = 5, RingCount = 3, RingLinks = 16, DropletCount = 9;
        private const float RefWidth = 768f, RefHeight = 432f;
        // In source-image pixels, top-left origin. Split the right fall at the stone bridge;
        // there is deliberately no moving art through or over that occluder.
        private static readonly Vector2[] Left = {
            new Vector2(182, 251), new Vector2(171, 233), new Vector2(167, 211),
            new Vector2(176, 189), new Vector2(193, 168), new Vector2(216, 151),
            new Vector2(237, 132), new Vector2(248, 108), new Vector2(248, 91),
        };
        private static readonly Vector2[] RightUnderBridge = {
            new Vector2(620, 157), new Vector2(625, 144), new Vector2(619, 128),
            new Vector2(607, 112), new Vector2(603, 100), new Vector2(607, 87),
        };
        private static readonly Vector2[] RightAboveBridge = {
            new Vector2(614, 45), new Vector2(627, 32), new Vector2(641, 20), new Vector2(646, 9),
        };
        private RawImage source;
        private Rect lastCrop, layerRect;
        private float time;

        internal static VlkWaterfallFlow Attach(RawImage painting)
        {
            var obj = new GameObject("WaterfallFlow", typeof(RectTransform), typeof(CanvasRenderer), typeof(VlkWaterfallFlow));
            obj.transform.SetParent(painting.transform, false);
            var flow = obj.GetComponent<VlkWaterfallFlow>();
            flow.rectTransform.anchorMin = Vector2.zero;
            flow.rectTransform.anchorMax = Vector2.one;
            flow.rectTransform.offsetMin = flow.rectTransform.offsetMax = Vector2.zero;
            flow.raycastTarget = false;
            flow.source = painting;
            return flow;
        }

        internal void Advance(float seconds)
        {
            time = seconds;
            SetVerticesDirty();
        }

        private void LateUpdate()
        {
            if (source == null || lastCrop == source.uvRect) return;
            lastCrop = source.uvRect;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vertices)
        {
            vertices.Clear();
            if (source == null || source.texture == null) return;
            var crop = source.uvRect;
            if (crop.width <= 0f || crop.height <= 0f) return;
            lastCrop = crop;
            layerRect = GetPixelAdjustedRect();
            DrawRibbons(vertices, Left, 1f, 7.0f);
            DrawRibbons(vertices, RightUnderBridge, .82f, 3.6f);
            DrawRibbons(vertices, RightAboveBridge, .65f, 2.4f);
            DrawPool(vertices, new Vector2(186, 253), 19f, 4.7f);
            DrawPool(vertices, new Vector2(621, 157), 9f, 2.2f);
            DrawSpray(vertices);
        }

        private void DrawRibbons(VertexHelper mesh, Vector2[] path, float intensity, float spread)
        {
            for (int i = 0; i < FlowCount; i++)
            {
                float phase = Mathf.Repeat(time * (.25f + .022f * (i % 4)) + i * .618034f, 1f);
                float lane = ((i % 5) - 2) * .46f;
                float length = .09f + .026f * (i % 4);
                var last = Sample(path, phase - length, lane, spread);
                for (int j = 1; j <= RibbonLinks; j++)
                {
                    float t = j / (float)RibbonLinks;
                    float along = phase - length * (1f - t);
                    var next = Sample(path, along, lane, spread);
                    float taper = Mathf.Sin(t * Mathf.PI);
                    float fade = Mathf.SmoothStep(0f, 1f, along * 14f) * Mathf.SmoothStep(0f, 1f, (1f - along) * 13f);
                    Stroke(mesh, last, next, (.38f + .54f * taper) * intensity, 118, 232, 239,
                        taper * fade * intensity * (.28f + .09f * (i % 3)));
                    last = next;
                }
            }
        }

        private static Vector2 Sample(Vector2[] path, float t, float lane, float spread)
        {
            var pos = Mathf.Clamp01(t) * (path.Length - 1);
            var step = Mathf.Min(Mathf.FloorToInt(pos), path.Length - 2);
            var center = Vector2.Lerp(path[step], path[step + 1], pos - step);
            // Keep lanes narrow near the mouth and ends, and smooth them across path joints.
            var tangent = (path[Mathf.Min(path.Length - 1, step + 2)] - path[Mathf.Max(0, step - 1)]).normalized;
            var across = new Vector2(-tangent.y, tangent.x);
            return center + across * (lane * spread * (.28f + .72f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t))));
        }

        private void DrawPool(VertexHelper mesh, Vector2 center, float width, float height)
        {
            for (int i = 0; i < RingCount; i++)
            {
                float age = Mathf.Repeat(time * .72f + i / (float)RingCount, 1f);
                float size = Mathf.Lerp(.18f, 1f, age);
                float alpha = .36f * Mathf.Sin(Mathf.PI * age);
                var last = center + Vector2.right * (width * size);
                for (int j = 1; j <= RingLinks; j++)
                {
                    float angle = j * (Mathf.PI * 2f / RingLinks);
                    var next = center + new Vector2(width * Mathf.Cos(angle), height * Mathf.Sin(angle)) * size;
                    Stroke(mesh, last, next, .48f, 159, 227, 225, alpha);
                    last = next;
                }
            }
        }

        private void DrawSpray(VertexHelper mesh)
        {
            for (int i = 0; i < DropletCount; i++)
            {
                float age = Mathf.Repeat(time * (.74f + .08f * (i % 3)) + i * .618034f, 1f);
                var p = new Vector2(182f + (i - 4) * (1.2f + 1.4f * age), 250f - age * (8f + 2f * (i % 4)));
                Stroke(mesh, p, p + Vector2.up * (1.4f + age), .55f, 183, 236, 232, .58f * Mathf.Sin(Mathf.PI * age));
            }
        }

        private void Stroke(VertexHelper mesh, Vector2 a, Vector2 b, float halfWidth, byte r, byte g, byte blue, float alpha)
        {
            if (alpha <= .005f || (b - a).sqrMagnitude < .0001f) return;
            var d = (b - a).normalized;
            var n = new Vector2(-d.y, d.x) * halfWidth;
            var color = new Color32(r, g, blue, (byte)Mathf.RoundToInt(alpha * 255f));
            var start = mesh.currentVertCount;
            mesh.AddVert(Project(a + n), color, Vector2.zero);
            mesh.AddVert(Project(a - n), color, Vector2.zero);
            mesh.AddVert(Project(b - n), color, Vector2.zero);
            mesh.AddVert(Project(b + n), color, Vector2.zero);
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start, start + 2, start + 3);
        }

        private Vector3 Project(Vector2 pixel)
        {
            // Transform from source art into the exact crop used by the static RawImage.
            // Parent RectMask2D clips anything outside that crop; never modify source.uvRect.
            var r = layerRect;
            var crop = lastCrop;
            return new Vector3(r.xMin + r.width * (pixel.x / RefWidth - crop.x) / crop.width,
                r.yMin + r.height * (1f - pixel.y / RefHeight - crop.y) / crop.height);
        }
    }
    /// <summary>Grounded contact mark for the offline fighter, independent of its collider and draw order.</summary>
    internal sealed class VlkOfflineContactShadow : MonoBehaviour
    {
        private RectTransform foot, shadow;

        internal static void Attach(RectTransform actor)
        {
            var ink = InkUi.Simple(actor.parent, "ContactShadow", InkUi.Shadow, new Color(.9f, .94f, .98f, .75f),
                new Vector2(actor.sizeDelta.x * .66f, actor.sizeDelta.y * .12f));
            var r = ink.rectTransform;
            r.anchorMin = actor.anchorMin; r.anchorMax = actor.anchorMax;
            r.SetSiblingIndex(2);
            ink.raycastTarget = false;
            var bind = ink.gameObject.AddComponent<VlkOfflineContactShadow>();
            bind.foot = actor;
            bind.shadow = r;
            bind.LateUpdate();
        }

        private void LateUpdate()
        {
            if (foot == null || shadow == null) return;
            shadow.anchoredPosition = foot.anchoredPosition + Vector2.up * 2f;
            var scale = Mathf.Abs(foot.localScale.x);
            shadow.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
