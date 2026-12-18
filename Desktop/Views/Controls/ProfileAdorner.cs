using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace Desktop.Views.Controls
{
    class ProfileAdorner : Adorner
    {
        private static readonly double thumbSize = 8;
        private static readonly double thumbCenter = thumbSize / 2.0;
        private readonly VisualCollection _visuals;
        private readonly Thumb _moveThumb, _topLeft, _topRight, _bottomLeft, _bottomRight;

        private readonly Canvas _parentCanvas;

        private readonly Helpers.Transform _transform;

        public ProfileAdorner(UIElement adornedElement, Helpers.Transform transform) : base(adornedElement)
        {
            var element = adornedElement;
            while (VisualTreeHelper.GetParent(element) is not Canvas)
                element = (FrameworkElement)VisualTreeHelper.GetParent(element);

            _parentCanvas = (Canvas)VisualTreeHelper.GetParent(element);

            _transform = transform;
            _visuals = new VisualCollection(this);

            _moveThumb = new Thumb { Opacity = 0 };
            _moveThumb.DragDelta += OnMoveDragDelta;
            _visuals.Add(_moveThumb);

            _topLeft = CreateHandle(Cursors.SizeNWSE, (dx, dy) => OnResize(-dx, -dy, dx, dy));
            _topRight = CreateHandle(Cursors.SizeNESW, (dx, dy) => OnResize(dx, -dy, 0, dy));
            _bottomLeft = CreateHandle(Cursors.SizeNESW, (dx, dy) => OnResize(-dx, dy, dx, 0));
            _bottomRight = CreateHandle(Cursors.SizeNWSE, (dx, dy) => OnResize(dx, dy, 0, 0));
        }

        private Thumb CreateHandle(Cursor cursor, Action<double, double> onDrag)
        {
            var thumb = new Thumb
            {
                Width = thumbSize,
                Height = thumbSize,
                Cursor = cursor,
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush(Color.FromRgb(13, 153, 255)),
                BorderThickness = new Thickness(2),
                RenderTransformOrigin = new Point(0.5, 0.5),
            };
            thumb.DragDelta += (s, e) => onDrag(e.HorizontalChange, e.VerticalChange);
            _visuals.Add(thumb);
            return thumb;
        }

        private void OnMoveDragDelta(object sender, DragDeltaEventArgs e)
        {
            double changeX = _transform.X + e.HorizontalChange;
            double changeY = _transform.Y + e.VerticalChange;

            _transform.X = Math.Clamp(changeX, 0, _parentCanvas.ActualWidth - _transform.Width);
            _transform.Y = Math.Clamp(changeY, 0, _parentCanvas.ActualHeight - _transform.Height);
        }

        private void OnResize(double dWidth, double dHeight, double dLeft, double dTop)
        {
            double x = _transform.X, w = _transform.Width;
            ResizeAxis(_parentCanvas.ActualWidth, ref x, ref w, dWidth, dLeft, 64);
            _transform.X = x;
            _transform.Width = w;

            double y = _transform.Y, h = _transform.Height;
            ResizeAxis(_parentCanvas.ActualHeight, ref y, ref h, dHeight, dTop, 64);
            _transform.Y = y;
            _transform.Height = h;
        }

        private static void ResizeAxis(double parent, ref double pos, ref double size,
                               double dSize, double dPos, double min)
        {
            const double Step = 0.5;
            if (dSize == 0) return;

            double k = dPos / dSize;

            double lower = min - size;
            double upper = double.PositiveInfinity;

            if (k < 0)
                upper = Math.Min(upper, pos / -k);

            if (k > -1)
                upper = Math.Min(upper, (parent - pos - size) / (k + 1));

            double applied = Math.Min(Math.Max(dSize, lower), upper);

            double newPos = Math.Round((pos + k * applied) / Step) * Step;
            double newSize = Math.Round((size + applied) / Step) * Step;

            newPos = Math.Clamp(newPos, 0, Math.Max(0, parent));
            newSize = Math.Min(newSize, parent - newPos);

            pos = newPos;
            size = newSize;
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            var rect = new Rect(AdornedElement.RenderSize);
            var pen = new Pen(new SolidColorBrush(Color.FromRgb(13, 153, 255)), 2);
            drawingContext.DrawRectangle(null, pen, rect);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            _moveThumb.Arrange(new Rect(finalSize));

            _topLeft.Arrange(new Rect(-thumbCenter, -thumbCenter, thumbSize, thumbSize));
            _topRight.Arrange(new Rect(finalSize.Width - thumbCenter, -thumbCenter, thumbSize, thumbSize));
            _bottomLeft.Arrange(new Rect(-thumbCenter, finalSize.Height - thumbCenter, thumbSize, thumbSize));
            _bottomRight.Arrange(new Rect(finalSize.Width - thumbCenter, finalSize.Height - thumbCenter, thumbSize, thumbSize));

            return finalSize;
        }

        public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
        {
            var result = new GeneralTransformGroup();
            result.Children.Add(base.GetDesiredTransform(transform));

            var viewbox = FindParent<Viewbox>(AdornedElement);
            if (viewbox != null && viewbox.Child is FrameworkElement child && child.ActualWidth > 0)
            {
                double scaleX = viewbox.ActualWidth / child.ActualWidth;
                double scaleY = viewbox.ActualHeight / child.ActualHeight;

                double scale = Math.Min(scaleX, scaleY);

                var inverseScale = new ScaleTransform(1.0 / scale, 1.0 / scale);
                _topLeft.RenderTransform = inverseScale;
                _topRight.RenderTransform = inverseScale;
                _bottomLeft.RenderTransform = inverseScale;
                _bottomRight.RenderTransform = inverseScale;
            }

            return result;
        }

        private static T? FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            while (parent != null)
            {
                if (parent is T typedParent) return typedParent;
                parent = VisualTreeHelper.GetParent(parent);
            }
            return null;
        }

        protected override int VisualChildrenCount => _visuals.Count;
        protected override Visual GetVisualChild(int index) => _visuals[index];
    }
}
