using UnityEngine;
using UnityEngine.UI;

namespace IOSVN.TuTien.Core
{
    // Decorative mesh fitted inside the painted torso. As a child of the torso slot the
    // ornament rides the existing skeleton, has no input surface and adds no game geometry.
    internal sealed class VlkHeroLacquer : MaskableGraphic
    {
        private static readonly Color Dark = new Color32(39, 27, 35, 255);
        private static readonly Color Bronze = new Color32(162, 103, 51, 255);
        private static readonly Color Gilt = new Color32(235, 192, 112, 255);
        private static readonly Color Bone = new Color32(255, 237, 172, 255);
        private Color trim, jewel;
        private int style;
        private bool insetNeckline;
        private Rect canvasRect;

        internal void SetCostume(int dress, bool female, Color clothColor, Color trimColor)
        {
            style = dress;
            // Three female torso atlas cells reserve transparent headroom for a low collar.
            insetNeckline = female && (dress == 0 || dress == 1 || dress == 4);
            trim = Color.Lerp(Gilt, trimColor, .33f);
            jewel = Color.Lerp(new Color32(68, 173, 151, 255), clothColor, .46f);
            SetVerticesDirty();
        }

        private Vector2 P(float x, float y)
        {
            if (insetNeckline) y = .045f + y * .70f;
            return new Vector2(canvasRect.xMin + x * canvasRect.width, canvasRect.yMin + y * canvasRect.height);
        }
        private void Quad(VertexHelper v, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color baseColor)
        {
            Color32 tint = baseColor * color;
            int i = v.currentVertCount;
            v.AddVert(a, tint, Vector2.zero); v.AddVert(b, tint, Vector2.zero);
            v.AddVert(c, tint, Vector2.zero); v.AddVert(d, tint, Vector2.zero);
            v.AddTriangle(i, i + 1, i + 2); v.AddTriangle(i, i + 2, i + 3);
        }

        private void Line(VertexHelper v, Vector2 a, Vector2 b, float width, Color shade)
        {
            var dir = (b - a).normalized;
            var d = new Vector2(-dir.y, dir.x) * (canvasRect.width * width * .5f);
            Quad(v, a - d, a + d, b + d, b - d, shade);
        }

        private void Kite(VertexHelper v, float x, float y, float size, Color center)
        {
            var ratio = canvasRect.width / Mathf.Max(1f, canvasRect.height);
            var dy = size * ratio;
            Quad(v, P(x-size,y), P(x,y+dy), P(x+size,y), P(x,y-dy), Dark);
            Quad(v, P(x-size*.86f,y), P(x,y+dy*.86f), P(x+size*.86f,y), P(x,y-dy*.86f), trim);
            Quad(v, P(x-size*.57f,y), P(x,y+dy*.57f), P(x+size*.57f,y), P(x,y-dy*.57f), center);
            Quad(v, P(x-size*.24f,y), P(x,y+dy*.41f), P(x+size*.38f,y), P(x,y+dy*.08f), Bone);
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            canvasRect = rectTransform.rect;
            if (canvasRect.width < 10 || canvasRect.height < 10) return;

            // Two lapels, flaring like brushed lacquer. The embroidery follows the
            // torso, and keeps the base cloth, sleeves, and selected user colors visible.
            Vector2 a = P(.68f,.88f), b = P(.52f,.66f), c = P(.35f,.43f), d = P(.24f,.31f);
            Line(vh, a,b,.045f,Dark); Line(vh,b,c,.045f,Dark); Line(vh,c,d,.045f,Dark);
            Line(vh, a,b,.022f,trim); Line(vh,b,c,.022f,trim); Line(vh,c,d,.022f,trim);
            Line(vh, P(.31f,.87f),P(.43f,.69f),.024f,Dark);
            Line(vh, P(.31f,.87f),P(.43f,.69f),.012f,Bronze);

            // Cloud-head clasps over shoulder fabric; fuller scale treatment for
            // Kiếm khách bào (2) and Giáp nhẹ (3), restrained scholar / plain versions.
            bool armored = style == 2 || style == 3;
            for (int j = 0; j < 2; j++)
            {
                float x = j == 0 ? .17f : .83f, sign = j == 0 ? 1f : -1f;
                float y = j == 0 ? .81f : .80f;
                int plates = armored ? 3 : 1;
                for (int i = 0; i < plates; i++)
                {
                    float u = x + sign*i*.018f, v = y-i*.052f;
                    Quad(vh, P(u-sign*.061f,v+.006f), P(u+sign*.014f,v+.038f),
                        P(u+sign*.077f,v+.011f), P(u+sign*.017f,v-.031f), Dark);
                    Quad(vh, P(u-sign*.049f,v+.01f), P(u+sign*.014f,v+.031f),
                        P(u+sign*.064f,v+.009f), P(u+sign*.016f,v-.02f), i == 0 ? trim : Bronze);
                    Line(vh, P(u-sign*.034f,v+.013f),P(u+sign*.016f,v+.023f),.009f,Bone);
                }
            }

            // Eight-point waist seal and tiny copper stitches, not an equippable item.
            Line(vh,P(.29f,.225f),P(.72f,.225f),.021f,Dark);
            Line(vh,P(.29f,.225f),P(.72f,.225f),.012f,Bronze);
            Kite(vh,.50f,.225f,armored ? .103f : .077f,jewel);
            Kite(vh,.32f,.225f,.029f,Bronze);
            Kite(vh,.68f,.225f,.029f,Bronze);
        }
    }
}
