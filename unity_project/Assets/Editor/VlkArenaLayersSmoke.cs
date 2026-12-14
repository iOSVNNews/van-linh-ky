#if UNITY_EDITOR
using System;
using System.Reflection;
using IOSVN.TuTien.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace IOSVN.TuTien.Editor
{
    public static class VlkArenaLayersSmoke
    {
        private const BindingFlags Static = BindingFlags.Static | BindingFlags.NonPublic;
        private const BindingFlags Member = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly Assembly Runtime = typeof(PrototypeBootstrap).Assembly;

        [MenuItem("iOSVN/QA/Check Khe Thac Nguoc layers")]
        public static void Run()
        {
            var root = new GameObject("ArenaLayersSmoke", typeof(RectTransform), typeof(Canvas));
            try
            {
                var raw = new GameObject("StaticArt", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage))
                    .GetComponent<RawImage>();
                raw.transform.SetParent(root.transform, false);
                raw.rectTransform.sizeDelta = new Vector2(768f, 432f);
                raw.texture = Resources.Load<Texture2D>("BattleMaps/VLK-Repaint-Van-Khe-Thac-Nguoc");
                Require(raw.texture != null, "load the actual painting");
                raw.uvRect = new Rect(.08f, .06f, .84f, .88f);
                var initialCrop = raw.uvRect;
                var initialTransform = raw.rectTransform.localToWorldMatrix;
                var arena = Runtime.GetType("IOSVN.TuTien.Core.VlkLivingArena", true);
                arena.GetMethod("Attach", Static).Invoke(null, new object[] { raw });
                var flow = raw.transform.Find("WaterfallFlow").GetComponent<Graphic>();
                Require(!flow.raycastTarget && flow.transform.parent == raw.transform, "independent, untouchable water layer");
                var populate = flow.GetType().GetMethod("OnPopulateMesh", Member, null, new[] {typeof(VertexHelper)}, null);
                var advance = flow.GetType().GetMethod("Advance", Member);
                using (var first = new VertexHelper())
                using (var second = new VertexHelper())
                {
                    advance.Invoke(flow, new object[] { .19f });
                    populate.Invoke(flow, new object[] { first });
                    advance.Invoke(flow, new object[] { .36f });
                    populate.Invoke(flow, new object[] { second });
                    Require(first.currentVertCount > 0 && first.currentVertCount <= 1080 &&
                        second.currentVertCount > 0 && second.currentVertCount <= 1080, "nonempty capped flow");
                    var v = new UIVertex(); var w = new UIVertex();
                    first.PopulateUIVertex(ref v, 0); second.PopulateUIVertex(ref w, 0);
                    Require((v.position-w.position).sqrMagnitude > .0001f, "water geometry changes over time");
                }
                Require(raw.uvRect == initialCrop && raw.rectTransform.localToWorldMatrix == initialTransform,
                    "animated water does not distort or move the painting");

                var propType = Runtime.GetType("IOSVN.TuTien.Core.VlkBreakableProp", true);
                var rock = propType.GetMethod("Place", Static).Invoke(null, new object[] {
                    root.GetComponent<RectTransform>(), new Vector2(.5f,.5f), 0, "Test", "hoi_linh_dan", null,
                    new Color32(60, 150, 160, 255), null,
                });
                bool Call(string method, params object[] args) => (bool)propType.GetMethod(method, Member).Invoke(rock, args);
                var center = (Vector2)propType.GetProperty("Center", Member).GetValue(rock);
                Require(!Call("CanTake", center, 2f) && !Call("Take"), "intact prop yields nothing");
                Require(Call("InSkillRange", center) && !Call("InSkillRange", center + Vector2.right * 251), "actual target range");
                Require(Call("Shatter", 2f) && !Call("Shatter", 2f), "one break only");
                Require(!Call("CanTake", center, 2.1f) && !Call("CanTake", center + Vector2.right * 57, 3f),
                    "drop delay and pickup distance");
                Require(Call("CanTake", center, 3f) && Call("Take") && !Call("Take"), "one pickup only");
                Debug.Log("VLK_ARENA_LAYERS_SMOKE_PASS");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        private static void Require(bool passes, string step)
        {
            if (!passes) throw new InvalidOperationException("Khe Thac Nguoc: " + step);
        }
    }
}
#endif
