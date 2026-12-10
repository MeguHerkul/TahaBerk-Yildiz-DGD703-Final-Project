using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI shape drawn from code with a thick outline: a slightly crooked speech bubble, a slanted name tag or a circle.
/// Stays sharp at every resolution (no sprite needed).
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public class PolygonGraphic : MaskableGraphic
{
    public enum Shape { Bubble, Tag, Circle, Heart, Star, Octagon, Banner, PuffyHeart, Rect, Dome, Wedge }

    [SerializeField] private Shape shape = Shape.Bubble;
    [SerializeField] private Color outlineColor = Color.black;
    [SerializeField] private float outlineWidth = 8f;
    [SerializeField] private Color ringColor = Color.white;   // optional second (inner) outline, sticker look
    [SerializeField] private float ringWidth = 0f;
    [SerializeField, Range(0, 4)] private int smooth = 0;     // rounds the corners (puffy, toy-like shapes)
    [SerializeField] private bool gradient;                    // vertical gradient fill (menu banners)
    [SerializeField] private Color topColor = Color.white;
    [SerializeField] private Color bottomColor = Color.white;

    // Corners of the bubble / tag, in 0..1 of the rect (clockwise). Slightly uneven on purpose: hand-drawn look.
    private static readonly Vector2[] BubblePoints =
    {
        new Vector2(0.012f, 0.88f), new Vector2(0.45f, 0.985f), new Vector2(0.985f, 0.95f), new Vector2(1f, 0.80f),
        new Vector2(0.98f, 0.04f), new Vector2(0.55f, 0f), new Vector2(0.03f, 0.06f), new Vector2(0f, 0.50f)
    };
    private static readonly Vector2[] TagPoints =
    {
        new Vector2(0f, 0.92f), new Vector2(0.97f, 1f), new Vector2(1f, 0.06f), new Vector2(0.04f, 0f)
    };

    // Figma menu banner: slanted left edge, arrow tip on the right.
    private static readonly Vector2[] BannerPoints =
    {
        new Vector2(0.0436f, 1f), new Vector2(0.909f, 1f), new Vector2(1f, 0.5f), new Vector2(0.909f, 0f), new Vector2(0f, 0f)
    };

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = GetPixelAdjustedRect();
        Vector2[] pts = Points(r);
        // Each edge gets a thin ring that fades to transparent: smooth (anti-aliased) edges instead of pixel steps.
        if (outlineWidth > 0f)
        {
            float total = outlineWidth + ringWidth;
            Vector2[] outer = Expand(pts, total);
            AddPolygon(vh, outer, outlineColor);
            AddRing(vh, outer, Expand(pts, total + Feather), outlineColor, WithAlpha(outlineColor, 0f));
            if (ringWidth > 0f)
            {
                Vector2[] ring = Expand(pts, ringWidth);
                AddPolygon(vh, ring, ringColor);
                AddRing(vh, ring, Expand(pts, ringWidth + Feather), ringColor, WithAlpha(ringColor, 0f));
            }
            AddFill(vh, pts, r);
        }
        else AddFill(vh, pts, r);
    }

    // Width of the soft edge: about 2 screen pixels whatever the canvas scale (smooth, not pixelated, edges).
    private float Feather => 2f / (canvas != null && canvas.renderMode != RenderMode.WorldSpace ? Mathf.Max(canvas.scaleFactor, 0.01f) : 1f);

    private Color FillAt(Vector2 p, Rect r)
    {
        if (!gradient) return color;
        return Color.Lerp(bottomColor, topColor, Mathf.InverseLerp(r.yMin, r.yMax, p.y)) * color;
    }

    // Fill polygon + soft edge, colored per vertex (so a gradient works).
    private void AddFill(VertexHelper vh, Vector2[] pts, Rect r)
    {
        int start = vh.currentVertCount;
        Vector2 center = Center(pts);
        vh.AddVert(center, FillAt(center, r), Vector2.zero);
        foreach (var p in pts) vh.AddVert(p, FillAt(p, r), Vector2.zero);
        for (int i = 0; i < pts.Length; i++)
            vh.AddTriangle(start, start + 1 + i, start + 1 + (i + 1) % pts.Length);

        Vector2[] outer = Expand(pts, Feather);
        start = vh.currentVertCount;
        for (int i = 0; i < pts.Length; i++)
        {
            Color c = FillAt(pts[i], r);
            vh.AddVert(pts[i], c, Vector2.zero);
            vh.AddVert(outer[i], WithAlpha(c, 0f), Vector2.zero);
        }
        for (int i = 0; i < pts.Length; i++)
        {
            int a = start + i * 2, b = start + ((i + 1) % pts.Length) * 2;
            vh.AddTriangle(a, b, b + 1);
            vh.AddTriangle(a, b + 1, a + 1);
        }
    }

    private static Color WithAlpha(Color c, float a) { c.a = a; return c; }

    private static void AddRing(VertexHelper vh, Vector2[] inner, Vector2[] outer, Color cIn, Color cOut)
    {
        int start = vh.currentVertCount;
        int n = inner.Length;
        for (int i = 0; i < n; i++)
        {
            vh.AddVert(inner[i], cIn, Vector2.zero);
            vh.AddVert(outer[i], cOut, Vector2.zero);
        }
        for (int i = 0; i < n; i++)
        {
            int a = start + i * 2, b = start + ((i + 1) % n) * 2;
            vh.AddTriangle(a, b, b + 1);
            vh.AddTriangle(a, b + 1, a + 1);
        }
    }

    private Vector2[] Points(Rect r)
    {
        Vector2[] unit;
        if (shape == Shape.Circle)
        {
            unit = new Vector2[48];
            for (int i = 0; i < unit.Length; i++)
            {
                float a = -i / (float)unit.Length * Mathf.PI * 2f;
                unit[i] = new Vector2(0.5f + Mathf.Cos(a) * 0.5f, 0.5f + Mathf.Sin(a) * 0.5f);
            }
        }
        else if (shape == Shape.Heart) unit = HeartPoints();
        else if (shape == Shape.PuffyHeart) unit = PuffyHeartPoints();
        else if (shape == Shape.Star) unit = StarPoints();
        else if (shape == Shape.Octagon)
        {
            unit = new Vector2[8];
            for (int i = 0; i < 8; i++)
            {
                float a = Mathf.PI / 8f - i * Mathf.PI / 4f;
                unit[i] = new Vector2(0.5f + Mathf.Cos(a) * 0.5f, 0.5f + Mathf.Sin(a) * 0.5f);
            }
        }
        else if (shape == Shape.Banner) unit = BannerPoints;
        else if (shape == Shape.Rect) unit = new[] { new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f), new Vector2(0f, 0f) };
        else if (shape == Shape.Dome) unit = DomePoints();
        else if (shape == Shape.Wedge) unit = new[] { new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.62f, 0f), new Vector2(0.38f, 0f) };
        else unit = shape == Shape.Bubble ? BubblePoints : TagPoints;

        for (int s = 0; s < smooth; s++) unit = Chaikin(unit);

        var pts = new Vector2[unit.Length];
        for (int i = 0; i < unit.Length; i++)
            pts[i] = new Vector2(r.xMin + unit[i].x * r.width, r.yMin + unit[i].y * r.height);
        return pts;
    }

    // Cuts every corner (Chaikin): each pass makes the outline rounder.
    private static Vector2[] Chaikin(Vector2[] p)
    {
        var result = new Vector2[p.Length * 2];
        for (int i = 0; i < p.Length; i++)
        {
            Vector2 a = p[i], b = p[(i + 1) % p.Length];
            result[i * 2] = Vector2.Lerp(a, b, 0.25f);
            result[i * 2 + 1] = Vector2.Lerp(a, b, 0.75f);
        }
        return result;
    }

    // Classic heart curve, fitted into 0..1.
    private static Vector2[] HeartPoints()
    {
        const int n = 56;
        var pts = new Vector2[n];
        for (int i = 0; i < n; i++)
        {
            float t = -i / (float)n * Mathf.PI * 2f;
            float x = 16f * Mathf.Pow(Mathf.Sin(t), 3f);
            float y = 13f * Mathf.Cos(t) - 5f * Mathf.Cos(2f * t) - 2f * Mathf.Cos(3f * t) - Mathf.Cos(4f * t);
            pts[i] = new Vector2(0.5f + x / 34f, 0.56f + y / 34f);
        }
        return pts;
    }

    // Half ellipse, flat side down (parachute canopy, lever base).
    private static Vector2[] DomePoints()
    {
        const int n = 24;
        var pts = new Vector2[n + 1];
        for (int i = 0; i <= n; i++)
        {
            float a = Mathf.PI - i / (float)n * Mathf.PI;
            pts[i] = new Vector2(0.5f + Mathf.Cos(a) * 0.5f, Mathf.Sin(a));
        }
        return pts;
    }

    // Rounder, toy-like heart: the classic curve pulled 30% toward a circle (soft bottom tip, fat lobes).
    private static Vector2[] PuffyHeartPoints()
    {
        Vector2[] heart = HeartPoints();
        var pts = new Vector2[heart.Length];
        Vector2 c = new Vector2(0.5f, 0.5f);
        for (int i = 0; i < heart.Length; i++)
        {
            Vector2 d = heart[i] - c;
            Vector2 onCircle = c + d.normalized * 0.48f;
            pts[i] = Vector2.Lerp(heart[i], onCircle, 0.3f);
        }
        // stretch back to fill 0..1
        float minX = 1, maxX = 0, minY = 1, maxY = 0;
        foreach (var q in pts) { minX = Mathf.Min(minX, q.x); maxX = Mathf.Max(maxX, q.x); minY = Mathf.Min(minY, q.y); maxY = Mathf.Max(maxY, q.y); }
        for (int i = 0; i < pts.Length; i++)
            pts[i] = new Vector2(Mathf.InverseLerp(minX, maxX, pts[i].x), Mathf.InverseLerp(minY, maxY, pts[i].y));
        return pts;
    }

    // Five-pointed star with slightly rounded proportions, fitted into 0..1.
    private static Vector2[] StarPoints()
    {
        var pts = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float a = Mathf.PI / 2f - i * Mathf.PI / 5f;
            float rad = i % 2 == 0 ? 0.56f : 0.3f;   // chubby star; the tips get rounded off by smoothing
            pts[i] = new Vector2(0.5f + Mathf.Cos(a) * rad, 0.47f + Mathf.Sin(a) * rad);
        }
        return pts;
    }

    // Pushes every corner outwards by "width" pixels (for the outline behind the fill).
    private static Vector2[] Expand(Vector2[] pts, float width)
    {
        Vector2 center = Center(pts);
        var result = new Vector2[pts.Length];
        for (int i = 0; i < pts.Length; i++)
        {
            Vector2 prev = pts[(i - 1 + pts.Length) % pts.Length], cur = pts[i], next = pts[(i + 1) % pts.Length];
            Vector2 n1 = Outward(prev, cur, center), n2 = Outward(cur, next, center);
            Vector2 bis = (n1 + n2).normalized;
            float d = Mathf.Max(Vector2.Dot(bis, n1), 0.35f);
            result[i] = cur + bis * (width / d);
        }
        return result;
    }

    private static Vector2 Outward(Vector2 a, Vector2 b, Vector2 center)
    {
        Vector2 e = b - a;
        Vector2 n = new Vector2(e.y, -e.x).normalized;
        if (Vector2.Dot(n, (a + b) * 0.5f - center) < 0f) n = -n;
        return n;
    }

    private static Vector2 Center(Vector2[] pts)
    {
        Vector2 c = Vector2.zero;
        foreach (var p in pts) c += p;
        return c / pts.Length;
    }

    private static void AddPolygon(VertexHelper vh, Vector2[] pts, Color c)
    {
        int start = vh.currentVertCount;
        vh.AddVert(Center(pts), c, Vector2.zero);
        foreach (var p in pts) vh.AddVert(p, c, Vector2.zero);
        for (int i = 0; i < pts.Length; i++)
            vh.AddTriangle(start, start + 1 + i, start + 1 + (i + 1) % pts.Length);
    }
}
