using UnityEngine;
using UnityEngine.UI;

namespace IOSVN.TuTien.Core
{
    // Presentation only: this class never schedules or lands an attack.
    internal sealed class VlkOfflineBossArt
    {
        internal enum Kind { None, StoneDrake, AshApe }
        internal const float WindupSeconds = .34f;
        private const float ReleaseSeconds = .23f;
        private readonly RectTransform rect;
        private readonly Image primary, secondary;
        private readonly Kind kind;
        private float releasedAt = float.NegativeInfinity;

        internal static Kind Select(string monsterId, string provinceId, bool cave)
        {
            if (cave) return Kind.None;
            // Existing offline hunt populations differ from the online story encounters.
            if (monsterId == "thanh_y_thuy_giao" && provinceId == "map_4") return Kind.StoneDrake;
            if (monsterId == "thach_hau" && (provinceId == "map_2" || provinceId == "map_3")) return Kind.AshApe;
            return Kind.None;
        }

        internal static Sprite Load(Kind kind)
        {
            if (kind == Kind.None) return null;
            return Resources.Load<Sprite>(kind == Kind.StoneDrake ? "VLKStory/GiaoDa" : "VLKStory/HauThan");
        }

        internal static Vector2 Size(Kind kind) => kind == Kind.StoneDrake ? new Vector2(340, 138) : new Vector2(238, 224);

        private static Image AddCue(RectTransform parent, string name, Sprite sprite, Vector2 position, Vector2 size)
        {
            var cue = InkUi.Simple(parent, name, sprite, Color.clear, size);
            cue.rectTransform.anchorMin = cue.rectTransform.anchorMax = new Vector2(.5f, .5f);
            cue.rectTransform.anchoredPosition = position;
            cue.raycastTarget = false;
            return cue;
        }

        internal VlkOfflineBossArt(RectTransform rect, Kind kind)
        {
            this.rect = rect;
            this.kind = kind;
            bool stone = kind == Kind.StoneDrake;
            primary = AddCue(rect, "WindupOutline", InkUi.Ring,
                stone ? new Vector2(-30, -35) : new Vector2(-30, 5),
                stone ? new Vector2(232, 26) : new Vector2(95, 95));
            secondary = AddCue(rect, "WindupAccent", stone ? InkUi.Brush : InkUi.Glow,
                stone ? new Vector2(-88, -32) : new Vector2(-30, 5),
                stone ? new Vector2(115, 18) : new Vector2(91, 80));
        }

        internal void Release(float now) => releasedAt = now;

        internal void Show(float now, float remaining, bool canCharge, bool facesLeft, float artScale = 1f)
        {
            bool stone = kind == Kind.StoneDrake;
            float age = now - releasedAt;
            float release = age >= 0f && age < ReleaseSeconds ? Mathf.Sin(age / ReleaseSeconds * Mathf.PI) : 0f;
            float charge = canCharge && remaining >= 0f ? Mathf.Clamp01(1f - remaining / WindupSeconds) : 0f;
            charge = Mathf.SmoothStep(0f, 1f, charge);
            float face = facesLeft ? 1f : -1f;
            var tint = stone ? new Color(.77f, 1f, .92f, 1f) : new Color(1f, .77f, .40f, 1f);
            tint.a = Mathf.Clamp01(charge * .89f + release * .56f);
            primary.color = tint;
            tint.a *= stone ? .62f : .82f;
            secondary.color = tint;
            primary.rectTransform.localScale = Vector3.one * (1f + release * (stone ? .52f : .84f));
            secondary.rectTransform.localRotation = Quaternion.Euler(0f, 0f, stone ? 0f : 27f * release);
            rect.localScale = new Vector3(face * artScale * (1f + (stone ? .16f : .04f) * charge + .07f * release),
                artScale * (1f + (stone ? -.19f : .14f) * charge - .05f * release), 1f);
        }

        internal void Clear()
        {
            primary.color = secondary.color = Color.clear;
            var x = rect.localScale.x < 0f ? -1f : 1f;
            rect.localScale = new Vector3(x, 1f, 1f);
            releasedAt = float.NegativeInfinity;
        }
    }
}
