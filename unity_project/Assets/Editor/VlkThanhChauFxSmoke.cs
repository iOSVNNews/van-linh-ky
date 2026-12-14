#if UNITY_EDITOR
using System;
using System.Reflection;
using IOSVN.TuTien.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace IOSVN.TuTien.Editor
{
    public static class VlkThanhChauFxSmoke
    {
        [MenuItem("iOSVN/QA/Check Thanh Châu skill effects")]
        public static void Run()
        {
            if (!VlkThanhChauFx.Supports("map_1", false) || VlkThanhChauFx.Supports("map_1", true) ||
                VlkThanhChauFx.Supports(null, false) || VlkThanhChauFx.Supports("map_10", false))
                throw new InvalidOperationException("Thanh Châu VFX entered a non-hunting encounter.");

            var type = typeof(VlkThanhChauFx);
            var advance = type.GetMethod("Advance", BindingFlags.Instance | BindingFlags.NonPublic);
            var mesh = type.GetMethod("OnPopulateMesh", BindingFlags.Instance | BindingFlags.NonPublic);
            if (advance == null || mesh == null) throw new MissingMethodException(type.FullName);
            var arena = new GameObject("SmokeOfflineArena", typeof(RectTransform), typeof(Canvas));
            try
            {
                var rect = (RectTransform)arena.transform;
                var fx = VlkThanhChauFx.Attach(rect);
                if (fx == null || fx.raycastTarget || fx.GetComponent<GraphicRaycaster>() != null)
                    throw new InvalidOperationException("The effect layer can capture a tap or did not attach.");
                Canvas.ForceUpdateCanvases();
                var bounds = fx.rectTransform.rect;
                var from = new Vector2(bounds.xMin + bounds.width * .28f, bounds.center.y);
                var to = new Vector2(bounds.xMin + bounds.width * .72f, bounds.center.y + 40f);
                using (var vertices = new VertexHelper())
                {
                    void Tick(float dt) => advance.Invoke(fx, new object[] { dt });
                    void ReadMesh() => mesh.Invoke(fx, new object[] { vertices });
                    foreach (var form in new[] { "atk", "multi", "dot", "stun", "heal", "shield", "buff", "mana", "counter" })
                    {
                        if (form == "counter") fx.PlayCounter(to, from);
                        else fx.PlayPlayer(true, form, "moc", from, to);
                        Tick(.08f);
                        ReadMesh();
                        if (vertices.currentVertCount == 0 || vertices.currentVertCount > 350)
                            throw new InvalidOperationException(form + " does not fit its windup mesh.");
                        Tick(.12f);
                        ReadMesh();
                        if (vertices.currentVertCount == 0 || vertices.currentVertCount > 350)
                            throw new InvalidOperationException(form + " does not fit its contact mesh.");
                        Tick(.5f);
                        ReadMesh();
                        if (vertices.currentVertCount != 0) throw new InvalidOperationException(form + " did not expire.");
                    }

                    for (var i = 0; i < VlkThanhChauFx.Capacity * 5; i++) fx.PlayPlayer(true, "multi", "loi", from, to);
                    Tick(.19f);
                    ReadMesh();
                    if (vertices.currentVertCount <= 0 || vertices.currentVertCount > VlkThanhChauFx.Capacity * 350)
                        throw new InvalidOperationException("VFX burst exceeded the pool budget.");
                    var vertex = UIVertex.simpleVert;
                    for (var i = 0; i < vertices.currentVertCount; i++)
                    {
                        vertices.PopulateUIVertex(ref vertex, i);
                        var p = vertex.position;
                        if (!(p.x >= bounds.xMin && p.x <= bounds.xMax && p.y >= bounds.yMin && p.y <= bounds.yMax))
                            throw new InvalidOperationException("A particle escaped the visible arena.");
                    }
                    Tick(.5f);
                    ReadMesh();
                    if (vertices.currentVertCount != 0) throw new InvalidOperationException("Pool did not drain.");

                    fx.PlayPlayer(true, "stun", "moc", from, to);
                    Tick(.18f);
                    fx.Retire();
                    ReadMesh();
                    if (vertices.currentVertCount != 0 || fx.isActiveAndEnabled)
                        throw new InvalidOperationException("Exiting left a live mesh.");

                    var next = VlkThanhChauFx.Attach(rect);
                    mesh.Invoke(next, new object[] { vertices });
                    if (vertices.currentVertCount != 0)
                        throw new InvalidOperationException("Reentering played a stale effect.");
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(arena); }
            Debug.Log("VLK_THANH_CHAU_FX_PASS: shapes, contact, scope, bounds, expiry and burst pool.");
        }
    }
}
#endif
