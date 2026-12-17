using System.Diagnostics;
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

        private readonly Helpers.Transform _transformViewModel;

        public ProfileAdorner(UIElement adornedElement, Helpers.Transform transformViewModel) : base(adornedElement)
        {
            _transformViewModel = transformViewModel;
            _visuals = new VisualCollection(this);

            _moveThumb = new Thumb { Opacity = 0 };
            _moveThumb.DragDelta += OnMoveDragDelta;
            _visuals.Add(_moveThumb);

            _topLeft = CreateHandle(Cursors.SizeNWSE, (dx, dy) => Resize(-dx, -dy, dx, dy));
            _topRight = CreateHandle(Cursors.SizeNESW, (dx, dy) => Resize(dx, -dy, 0, dy));
            _bottomLeft = CreateHandle(Cursors.SizeNESW, (dx, dy) => Resize(-dx, dy, dx, 0));
            _bottomRight = CreateHandle(Cursors.SizeNWSE, (dx, dy) => Resize(dx, dy, 0, 0));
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
            _transformViewModel.X += e.HorizontalChange;
            _transformViewModel.Y += e.VerticalChange;
        }

        private void Resize(double dWidth, double dHeight, double dLeft, double dTop)
        {
            if (AdornedElement is not FrameworkElement element)
                return;

            double x = _transformViewModel.X, w = _transformViewModel.Width;
            ResizeAxis(ref x, ref w, dWidth, dLeft);
            _transformViewModel.X = x;
            _transformViewModel.Width = w;

            double y = _transformViewModel.Y, h = _transformViewModel.Height;
            ResizeAxis(ref y, ref h, dHeight, dTop);
            _transformViewModel.Y = y;
            _transformViewModel.Height = h;
        }

        static void ResizeAxis(ref double pos, ref double size, double dSize, double dPos, double min = 64)
        {
            double newSize = Math.Max(size + dSize, min);
            double applied = newSize - size;

            if (dSize != 0)
                pos += Math.Round(dPos * (applied / dSize) * 2.0) / 2.0;

            size = Math.Round(newSize * 2.0) / 2.0;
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
