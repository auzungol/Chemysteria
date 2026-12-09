using UnityEngine;
using UnityEngine.UI;

/// <summary>Animated, tapered Canvas ribbon for the Level 2 liquid stream and impact splash.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class Level2PourStreamGraphic : MaskableGraphic
{
    private const int Segments = 14;
    private Vector3 _startWorld;
    private Vector3 _endWorld;
    private Color _fluidColor = new Color32(63, 190, 255, 245);
    private float _flow;
    private float _width = 24f;
    private float _phase;
    private bool _flowing;

    public void SetFlow(Vector3 startWorld, Vector3 endWorld, Color fluidColor, float progress, float width = 15f)
    {
        _startWorld = startWorld;
        _endWorld = endWorld;
        _fluidColor = fluidColor;
        _flow = Mathf.Clamp01(progress);
        _width = width;
        _flowing = true;
        SetVerticesDirty();
    }

    public void StopFlow()
    {
        _flowing = false;
        SetVerticesDirty();
    }

    private void Update()
    {
        if (!_flowing) return;
        _phase += Time.unscaledDeltaTime * 11f;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (!_flowing) return;
        Rect r = GetPixelAdjustedRect();
        Vector2 start = rectTransform.InverseTransformPoint(_startWorld);
        Vector2 end = rectTransform.InverseTransformPoint(_endWorld);
        float length = Vector2.Distance(start, end);
        if (length < 4f) return;
        Vector2 direction = (end - start) / length;
        Vector2 normal = new Vector2(-direction.y, direction.x);
        float bend = Mathf.Clamp(length * 0.035f, 12f, 38f);

        AddRibbon(vh, r, start, end, normal, bend, _width * 1.45f, _fluidColor, true);
        AddRibbon(vh, r, start, end, normal, bend, _width * 0.52f,
            Color.Lerp(_fluidColor, Color.white, 0.44f), false);
        AddImpact(vh, r, end, normal);
    }

    private void AddRibbon(VertexHelper vh, Rect rect, Vector2 start, Vector2 end, Vector2 normal,
        float bend, float width, Color tint, bool outer)
    {
        int first = vh.currentVertCount;
        for (int i = 0; i <= Segments; i++)
        {
            float t = (float)i / Segments;
            Vector2 center = Vector2.Lerp(start, end, t) + normal * (Mathf.Sin(t * Mathf.PI) * bend + Mathf.Sin(_phase - t * 17f) * 1.6f);
            float taper = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t));
            float localWidth = width * (0.34f + 0.66f * Mathf.Sin(Mathf.PI * (0.06f + 0.88f * t)));
            Color c = tint;
            c.a *= outer ? Mathf.Lerp(0.68f, 0.88f, taper) : Mathf.Lerp(0.38f, 0.86f, taper);
            Vector2 edge = normal * (localWidth * 0.5f);
            vh.AddVert(ToRect(rect, center - edge), c, new Vector2(0f, t + _phase));
            vh.AddVert(ToRect(rect, center + edge), c, new Vector2(1f, t + _phase));
        }
        for (int i = 0; i < Segments; i++)
        {
            int a = first + i * 2;
            int b = a + 1;
            int c = a + 2;
            int d = a + 3;
            vh.AddTriangle(a, c, b);
            vh.AddTriangle(b, c, d);
        }
    }

    private void AddImpact(VertexHelper vh, Rect rect, Vector2 point, Vector2 normal)
    {
        float pulse = 0.72f + 0.28f * Mathf.Sin(_phase * 1.35f);
        float radius = _width * (1.45f + 0.28f * pulse);
        Color ring = Color.Lerp(_fluidColor, Color.white, 0.55f);
        ring.a *= 0.74f;
        AddEllipse(vh, rect, point, radius * 1.65f, _width * 0.27f, ring, 12);
        for (int i = 0; i < 5; i++)
        {
            float orbit = _phase * 0.55f + i * (Mathf.PI * 2f / 5f);
            float arc = Mathf.Abs(Mathf.Sin(orbit));
            Vector2 drop = point + normal * (Mathf.Cos(orbit) * radius * 0.68f) + Vector2.up * (arc * radius * 0.9f);
            float dropSize = _width * (0.12f + 0.08f * ((i % 3) / 2f));
            AddEllipse(vh, rect, drop, dropSize, dropSize * 1.65f,
                new Color(ring.r, ring.g, ring.b, ring.a * arc), 7);
        }
    }

    private static void AddEllipse(VertexHelper vh, Rect rect, Vector2 center, float rx, float ry, Color tint, int sides)
    {
        int first = vh.currentVertCount;
        vh.AddVert(ToRect(rect, center), tint, Vector2.one * 0.5f);
        for (int i = 0; i <= sides; i++)
        {
            float a = (float)i / sides * Mathf.PI * 2f;
            Vector2 p = center + new Vector2(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry);
            vh.AddVert(ToRect(rect, p), tint, new Vector2(0.5f + Mathf.Cos(a) * 0.5f, 0.5f + Mathf.Sin(a) * 0.5f));
        }
        for (int i = 0; i < sides; i++) vh.AddTriangle(first, first + i + 1, first + i + 2);
    }

    private static Vector3 ToRect(Rect rect, Vector2 local) => new Vector3(local.x, local.y, 0f);
}
