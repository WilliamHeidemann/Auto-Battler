using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation.UIToolkit;

[UxmlElement]
public partial class CooldownRadial : VisualElement
{
    private float _progress; // 0 = full dark overlay, 1 = completely gone
    private Color _overlayColor = new Color(0f, 0f, 0f, 0.65f);

    [UxmlAttribute]
    public float Progress
    {
        get => _progress;
        set
        {
            float clamped = Mathf.Clamp01(value);
            if (Mathf.Approximately(_progress, clamped)) return;
            _progress = clamped;
            MarkDirtyRepaint();
        }
    }

    [UxmlAttribute]
    public Color OverlayColor
    {
        get => _overlayColor;
        set
        {
            if (_overlayColor == value) return;
            _overlayColor = value;
            MarkDirtyRepaint();
        }
    }

    public CooldownRadial()
    {
        pickingMode = PickingMode.Ignore;
        generateVisualContent += OnGenerateVisualContent;
    }

    private void OnGenerateVisualContent(MeshGenerationContext ctx)
    {
        // Remaining dark portion shrinks from 1 (at progress = 0) down to 0 (at progress = 1)
        float remainingDark = 1f - _progress;
        if (remainingDark <= 0.0001f) return;

        float width = contentRect.width;
        float height = contentRect.height;
        if (width <= 0.01f || height <= 0.01f) return;

        Vector2 center = new Vector2(width * 0.5f, height * 0.5f);
        float radius = Mathf.Sqrt(width * width + height * height) * 0.5f;

        float sweepDegrees = remainingDark * 360f;
        float startDeg = -90f; // 12 o'clock
        float endDeg = startDeg - sweepDegrees;

        Painter2D painter = ctx.painter2D;
        painter.fillColor = _overlayColor;
        painter.BeginPath();
        painter.MoveTo(center);
        painter.LineTo(center + AngleToDir(startDeg) * radius);
        painter.Arc(center, radius, Angle.Degrees(startDeg), Angle.Degrees(endDeg), ArcDirection.CounterClockwise);
        painter.ClosePath();
        painter.Fill();
    }

    private static Vector2 AngleToDir(float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }
}