using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

namespace LlamAcademy.LlamaScape.UI.Components
{
    /// <summary>
    /// A circular border that strokes clockwise from 12 o'clock, covering <see cref="Progress"/> of the full circle.
    /// Color and width are read from the --radial-border-color and --radial-border-width custom style properties.
    /// </summary>
    [UxmlElement]
    public partial class RadialBorder : VisualElement
    {
        private static readonly CustomStyleProperty<Color> StrokeColorProperty = new("--radial-border-color");
        private static readonly CustomStyleProperty<float> LineWidthProperty = new("--radial-border-width");

        private const float DEFAULT_LINE_WIDTH = 2;

        private float _Progress;
        private Color StrokeColor = Color.clear;
        private float LineWidth = DEFAULT_LINE_WIDTH;

        [UxmlAttribute, CreateProperty]
        public float Progress
        {
            get => _Progress;
            set
            {
                float clamped = Mathf.Clamp01(value);
                if (Mathf.Approximately(_Progress, clamped)) return;

                _Progress = clamped;
                MarkDirtyRepaint();
            }
        }

        public RadialBorder()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += GenerateVisualContent;
            RegisterCallback<CustomStyleResolvedEvent>(HandleCustomStyleResolved);
        }

        private void HandleCustomStyleResolved(CustomStyleResolvedEvent evt)
        {
            StrokeColor = evt.customStyle.TryGetValue(StrokeColorProperty, out Color color) ? color : Color.clear;
            LineWidth = evt.customStyle.TryGetValue(LineWidthProperty, out float width) ? width : DEFAULT_LINE_WIDTH;

            MarkDirtyRepaint();
        }

        private void GenerateVisualContent(MeshGenerationContext context)
        {
            if (_Progress <= 0 || StrokeColor.a <= 0) return;

            Rect rect = contentRect;
            float radius = Mathf.Min(rect.width, rect.height) / 2f - LineWidth / 2f;
            if (radius <= 0) return;

            Painter2D painter = context.painter2D;
            painter.lineWidth = LineWidth;
            painter.lineCap = LineCap.Butt;
            painter.strokeColor = StrokeColor;
            painter.BeginPath();
            painter.Arc(rect.center, radius, -90f, -90f + 360f * _Progress, ArcDirection.Clockwise);
            painter.Stroke();
        }
    }
}
