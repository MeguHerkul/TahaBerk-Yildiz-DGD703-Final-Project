using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Round gauge made of separate segments (like a clock dial): the first <see cref="Filled"/> segments
/// use the graphic color, the rest the empty color. Used around the life badge for "coins toward the next life".
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public class SegmentRing : MaskableGraphic
{
    [SerializeField] private int segments = 10;
    [SerializeField] private float thickness = 16f;
    [SerializeField] private float gapDegrees = 7f;
    [SerializeField] private Color emptyColor = new Color(0f, 0f, 0f, 0.25f);
    [SerializeField] private Color outlineColor = new Color(0f, 0f, 0f, 0f);   // dark band behind (shows between segments)
    [SerializeField] private float outlineWidth = 0f;

    private int filled;


    public int Segments => segments;

    public int Filled
    {
        get => filled;
        set
        {
            value = Mathf.Clamp(value, 0, segments);
            if (value == filled) return;
            filled = value;
            SetVerticesDirty();
        }
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = GetPixelAdjustedRect();
        Vector2 c = r.center;
        float outer = Mathf.Min(r.width, r.height) * 0.5f;
        float inner = outer - thickness;
        float step = 360f / segments;
        float feather = 2f / (canvas != null && canvas.renderMode != RenderMode.WorldSpace ? Mathf.Max(canvas.scaleFactor, 0.01f) : 1f);
        if (outlineWidth > 0f) Arc(vh, c, inner - outlineWidth, outer + outlineWidth, -270f, 90f, outlineColor, feather, false);
        for (int i = 0; i < segments; i++)
        {
            // clockwise from the top
            float a0 = 90f - i * step - gapDegrees * 0.5f;
            float a1 = 90f - (i + 1) * step + gapDegrees * 0.5f;
            Arc(vh, c, inner, outer, a1, a0, i < filled ? color : emptyColor, feather, true);
        }
    }

    // Ring piece from angle "from" to "to" (degrees), with soft edges on the circles and (optionally) on the ends.
    private static void Arc(VertexHelper vh, Vector2 c, float rIn, float rOut, float from, float to, Color col, float feather, bool softEnds)
    {
        Color clear = col; clear.a = 0f;
        float[] radii = { rIn - feather, rIn, rOut, rOut + feather };
        int steps = Mathf.Max(3, Mathf.CeilToInt((to - from) / 3f));
        float endPad = softEnds ? feather / Mathf.Max(rIn, 1f) * Mathf.Rad2Deg : 0f;
        // columns: optional faded column before, the arc itself, optional faded column after
        var angles = new System.Collections.Generic.List<float>();
        var fade = new System.Collections.Generic.List<bool>();
        if (softEnds) { angles.Add(from - endPad); fade.Add(true); }
        for (int s = 0; s <= steps; s++) { angles.Add(Mathf.Lerp(from, to, s / (float)steps)); fade.Add(false); }
        if (softEnds) { angles.Add(to + endPad); fade.Add(true); }

        int start = vh.currentVertCount;
        for (int i = 0; i < angles.Count; i++)
        {
            float a = angles[i] * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            for (int k = 0; k < 4; k++)
                vh.AddVert(c + dir * radii[k], fade[i] || k == 0 || k == 3 ? clear : col, Vector2.zero);
        }
        for (int i = 0; i < angles.Count - 1; i++)
            for (int k = 0; k < 3; k++)
            {
                int a = start + i * 4 + k, b = start + (i + 1) * 4 + k;
                vh.AddTriangle(a, b, b + 1);
                vh.AddTriangle(a, b + 1, a + 1);
            }
    }
}