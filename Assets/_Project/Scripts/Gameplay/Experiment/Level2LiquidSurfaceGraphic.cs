using UnityEngine;
using UnityEngine.UI;

/// <summary>Canvas-native liquid mesh sized to the inner walls of the Level 2 beaker.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class Level2LiquidSurfaceGraphic : MaskableGraphic
{
    [SerializeField, Range(0f, 1f)] private float fillAmount;
    [SerializeField] private Color liquidColor = new Color32(58, 187, 255, 245);
    [SerializeField] private Color surfaceColor = new Color32(211, 246, 255, 250);
    [SerializeField, Range(0f, 0.05f)] private float wobbleAmount = 0.004f;
    [SerializeField, Min(0f)] private float wobbleSpeed = 3.2f;
    [SerializeField, Range(0f, 1f)] private float bottomY = 0.105f;
    [SerializeField, Range(0f, 1f)] private float topY = 0.79f;
    [SerializeField, Range(0f, 0.5f)] private float bottomHalfWidth = 0.235f;
    [SerializeField, Range(0f, 0.5f)] private float topHalfWidth = 0.305f;

    private const int Columns = 18;
    private const int Rows = 14;
    private float _wobbleVelocity;
    private float _phase;

    public float FillAmount => fillAmount;
    public Color LiquidColor => liquidColor;

    public void Configure(float initialFill, Color tint, float shapeBottom, float shapeTop,
        float shapeBottomHalfWidth, float shapeTopHalfWidth)
    {
        fillAmount = Mathf.Clamp01(initialFill);
        liquidColor = tint;
        bottomY = shapeBottom;
        topY = shapeTop;
        bottomHalfWidth = shapeBottomHalfWidth;
        topHalfWidth = shapeTopHalfWidth;
        SetVerticesDirty();
    }

    public void SetFillAmount(float value)
    {
        value = Mathf.Clamp01(value);
        if (Mathf.Approximately(fillAmount, value)) return;
        fillAmount = value;
        SetVerticesDirty();
    }

    public void SetLiquidColor(Color value)
    {
        if (liquidColor == value) return;
        liquidColor = value;
        SetVerticesDirty();
    }

    public void AddWobbleImpulse(float strength)
    {
        _wobbleVelocity += Mathf.Clamp(strength, -1f, 1f);
    }

    public Vector3 GetLiquidSurfaceWorldPos()
    {
        Rect r = rectTransform.rect;
        float y = Mathf.Lerp(bottomY, topY, fillAmount);
        return rectTransform.TransformPoint(new Vector3(r.xMin + r.width * 0.5f, r.yMin + r.height * y, 0f));
    }

    private void Update()
    {
        if (fillAmount <= 0f) return;
        float dt = Time.unscaledDeltaTime;
        _phase += dt * wobbleSpeed;
        _wobbleVelocity += (-wobbleAmount * 30f - _wobbleVelocity * 7f) * dt;
        wobbleAmount = Mathf.Clamp(wobbleAmount + _wobbleVelocity * dt, 0f, 0.05f);
        _wobbleVelocity *= Mathf.Exp(-6f * dt);
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (fillAmount <= 0.0001f) return;

        Rect r = GetPixelAdjustedRect();
        float bottom = bottomY;
        float top = Mathf.Lerp(bottom + 0.012f, topY, fillAmount);
        float wave = Mathf.Min(wobbleAmount, 0.035f) * Mathf.Sin(_phase);
        Color body = liquidColor * color;
        body.a = liquidColor.a * color.a;

        for (int row = 0; row <= Rows; row++)
        {
            float v = (float)row / Rows;
            for (int col = 0; col <= Columns; col++)
            {
                float u = (float)col / Columns;
                float y = Mathf.Lerp(bottom, top, v);
                float t = Mathf.InverseLerp(bottom, topY, y);
                float halfWidth = Mathf.Lerp(bottomHalfWidth, topHalfWidth, Mathf.Clamp01(t));
                float x = 0.5f + Mathf.Lerp(-halfWidth, halfWidth, u);
                float ripple = Mathf.Sin(u * Mathf.PI * 2f + _phase * 1.8f) * wobbleAmount;
                float rowY = v >= 0.999f ? y + ripple + wave : y;
                Color vertexColor = Color.Lerp(body * 0.91f, body * 1.06f, v);
                if (row == Rows) vertexColor = body;
                vh.AddVert(new Vector3(r.xMin + r.width * x, r.yMin + r.height * rowY), vertexColor, new Vector2(u, v));
            }
        }

        int rowWidth = Columns + 1;
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                int a = row * rowWidth + col;
                int b = a + 1;
                int c = a + rowWidth;
                int d = c + 1;
                vh.AddTriangle(a, b, c);
                vh.AddTriangle(b, d, c);
            }
        }

        // Thin, curved meniscus highlight follows the animated horizontal surface.
        int meniscusStart = vh.currentVertCount;
        float meniscusThickness = 0.012f;
        for (int col = 0; col <= Columns; col++)
        {
            float u = (float)col / Columns;
            float y = top + Mathf.Sin(u * Mathf.PI * 2f + _phase * 1.8f) * wobbleAmount + wave;
            float x = 0.5f + Mathf.Lerp(-topHalfWidth, topHalfWidth, u);
            Color c = surfaceColor * color;
            c.a *= Mathf.Sin(u * Mathf.PI) * 0.88f;
            vh.AddVert(new Vector3(r.xMin + r.width * x, r.yMin + r.height * (y - meniscusThickness)), c, new Vector2(u, 0f));
            vh.AddVert(new Vector3(r.xMin + r.width * x, r.yMin + r.height * y), c, new Vector2(u, 1f));
        }
        for (int col = 0; col < Columns; col++)
        {
            int a = meniscusStart + col * 2;
            int b = a + 1;
            int c = a + 2;
            int d = a + 3;
            vh.AddTriangle(a, c, b);
            vh.AddTriangle(b, c, d);
        }
    }
}
