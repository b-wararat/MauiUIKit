using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MauiUIKit.Helpers
{
    public class SignatureDrawable : IDrawable
    {
        private readonly List<List<PointF>> _strokes = new();
        private List<PointF>? _current;

        public void BeginStroke(float x, float y)
        {
            _current = new List<PointF> { new(x, y) };
            _strokes.Add(_current);
        }

        public void AddPoint(float x, float y)
        {
            _current?.Add(new PointF(x, y));
        }

        public void EndStroke() => _current = null;

        public void Clear()
        {
            _strokes.Clear();
            _current = null;
        }

        public bool HasInk => _strokes.Any(s => s.Count > 1);

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.StrokeColor = Colors.Black;
            canvas.StrokeSize = 3;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.StrokeLineJoin = LineJoin.Round;

            foreach (var stroke in _strokes)
            {
                if (stroke.Count < 2)
                {
                    if (stroke.Count == 1)
                        canvas.FillCircle(stroke[0], 1.5f);
                    continue;
                }

                for (int i = 1; i < stroke.Count; i++)
                {
                    canvas.DrawLine(stroke[i - 1], stroke[i]);
                }
            }
        }
    }

}