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

        private Helpers.TransformSnapshot _snapTransform;
        private double _passDWidth, _passDHeight, _anchorX, _anchorY;
        private int _dirX = 1, _dirY = 1;
        private bool _keepRatio = false;
        private Point _startMouse;

        private readonly Window _hostWindow = Application.Current.Windows[0];

        public ProfileAdorner(FrameworkElement adornedElement, Helpers.Transform transform) : base(adornedElement)
        {
            IsClipEnabled = true;

            var element = adornedElement;
            while (VisualTreeHelper.GetParent(element) is not Canvas)
                element = (FrameworkElement)VisualTreeHelper.GetParent(element);

            _parentCanvas = (Canvas)VisualTreeHelper.GetParent(element);

            _transform = transform;
            _snapTransform = _transform.Snapshot();
            _visuals = new VisualCollection(this);

            _moveThumb = new Thumb { Opacity = 0 };
            _moveThumb.DragDelta += OnMoveDragDelta;
            EditorMouseIgnoreHook(_moveThumb);
            _visuals.Add(_moveThumb);

            _topLeft = CreateHandle(Cursors.SizeNWSE, (dx, dy) => OnResize(-dx, -dy));
            _topRight = CreateHandle(Cursors.SizeNESW, (dx, dy) => OnResize(dx, -dy));
            _bottomLeft = CreateHandle(Cursors.SizeNESW, (dx, dy) => OnResize(-dx, dy));
            _bottomRight = CreateHandle(Cursors.SizeNWSE, (dx, dy) => OnResize(dx, dy));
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
            thumb.DragDelta += (s, e) =>
            {
                var p = Mouse.GetPosition(_parentCanvas);
                onDrag(p.X - _startMouse.X, p.Y - _startMouse.Y);
            };
            thumb.DragStarted += RememberShape;
            thumb.DragCompleted += StopResizing;

            EditorMouseIgnoreHook(thumb);
            _visuals.Add(thumb);
            return thumb;
        }

        private void RememberShape(object sender, DragStartedEventArgs _)
        {
            _hostWindow.PreviewKeyDown += LockRatio;
            _hostWindow.PreviewKeyUp += ReleaseRatio;

            _startMouse = Mouse.GetPosition(_parentCanvas);

            _snapTransform = _transform.Snapshot();
            _passDWidth = _passDHeight = 0;

            _keepRatio = Keyboard.IsKeyDown(Key.LeftShift);

            bool left = sender == _topLeft || sender == _bottomLeft;
            bool top = sender == _topLeft || sender == _topRight;

            _dirX = left ? -1 : 1;
            _dirY = top ? -1 : 1;
            _anchorX = left ? _snapTransform.X + _snapTransform.Width : _snapTransform.X;
            _anchorY = top ? _snapTransform.Y + _snapTransform.Height : _snapTransform.Y;
        }

        private void StopResizing(object _1, DragCompletedEventArgs _2)
        {
            _hostWindow.PreviewKeyDown -= LockRatio;
            _hostWindow.PreviewKeyUp -= ReleaseRatio;
            _keepRatio = false;
        }

        private void LockRatio(object _1, KeyEventArgs ev)
        {
            if (ev.IsRepeat) return;

            if (ev.Key == Key.LeftShift)
            {
                _keepRatio = true;
                Apply();
            }
        }

        private void ReleaseRatio(object _1, KeyEventArgs ev)
        {
            if (ev.Key == Key.LeftShift)
            {
                _keepRatio = false;
                Apply();
            }
        }

        private void EditorMouseIgnoreHook(Thumb thumb)
        {
            thumb.PreviewMouseDown += ForwardMiddle;
            thumb.PreviewMouseUp += ForwardMiddle;
            thumb.PreviewMouseWheel += ForwardWheel;
        }

        private void ForwardMiddle(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Middle) return;
            e.Handled = true;

            bool down = e.RoutedEvent == Mouse.PreviewMouseDownEvent;

            if (!RaiseMiddle(e, down ? Mouse.PreviewMouseDownEvent : Mouse.PreviewMouseUpEvent))
                RaiseMiddle(e, down ? Mouse.MouseDownEvent : Mouse.MouseUpEvent);
        }

        private bool RaiseMiddle(MouseButtonEventArgs e, RoutedEvent routedEvent)
        {
            var args = new MouseButtonEventArgs(e.MouseDevice, e.Timestamp, e.ChangedButton)
            {
                RoutedEvent = routedEvent,
                Source = AdornedElement,
            };
            AdornedElement.RaiseEvent(args);
            return args.Handled;
        }

        private void ForwardWheel(object sender, MouseWheelEventArgs e)
        {
            e.Handled = true;

            if (!RaiseWheel(e, Mouse.PreviewMouseWheelEvent))
                RaiseWheel(e, Mouse.MouseWheelEvent);
        }

        private bool RaiseWheel(MouseWheelEventArgs e, RoutedEvent routedEvent)
        {
            var args = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
            {
                RoutedEvent = routedEvent,
                Source = AdornedElement
            };

            AdornedElement.RaiseEvent(args);
            return args.Handled;
        }

        private void OnMoveDragDelta(object sender, DragDeltaEventArgs e)
        {
            double changeX = _transform.X + e.HorizontalChange;
            double changeY = _transform.Y + e.VerticalChange;

            _transform.X = Math.Clamp(changeX, 0, Math.Max(0, _parentCanvas.ActualWidth - _transform.Width));
            _transform.Y = Math.Clamp(changeY, 0, Math.Max(0, _parentCanvas.ActualHeight - _transform.Height));
        }

        private void OnResize(double dWidth, double dHeight)
        {
            _passDWidth = dWidth;
            _passDHeight = dHeight;
            Apply();
        }

        private void Apply()
        {
            double minWidth = Math.Max(1, 64);
            double minHeight = Math.Max(1, 64);

            double snapshotWidth = Math.Max(_snapTransform.Width, 1);
            double snapshotHeight = Math.Max(_snapTransform.Height, 1);

            double desireWidth = _snapTransform.Width + _passDWidth;
            double desireHeight = _snapTransform.Height + _passDHeight;
            
            double signWidth = desireWidth < 0 ? -1 : 1;
            double signHeight = desireHeight < 0 ? -1 : 1;
            double maxW = Math.Max(minWidth, (_dirX * signWidth) > 0 ? _parentCanvas.ActualWidth - _anchorX : _anchorX);
            double maxH = Math.Max(minHeight, (_dirY * signHeight) > 0 ? _parentCanvas.ActualHeight - _anchorY : _anchorY);

            double absW, absH;

            if (_keepRatio)
            {
                double scale = Math.Max(Math.Abs(desireWidth) / snapshotWidth, Math.Abs(desireHeight) / snapshotHeight);

                double minScale = Math.Max(minWidth / snapshotWidth, minHeight / snapshotHeight);
                double maxScale = Math.Min(maxW / snapshotWidth, maxH / snapshotHeight);

                scale = Math.Max(minScale, Math.Min(scale, maxScale));

                absW = snapshotWidth * scale;
                absH = snapshotHeight * scale;
            }
            else
            {
                absW = Math.Max(minWidth, Math.Min(Math.Abs(desireWidth), maxW));
                absH = Math.Max(minHeight, Math.Min(Math.Abs(desireHeight), maxH));
            }

            desireWidth = signWidth * absW;
            desireHeight = signHeight * absH;

            double movingX = _anchorX + _dirX * desireWidth;
            double movingY = _anchorY + _dirY * desireHeight;

            double x = Math.Min(_anchorX, movingX);
            double y = Math.Min(_anchorY, movingY);

            x = Math.Clamp(x, 0, Math.Max(0, _parentCanvas.ActualWidth - absW));
            y = Math.Clamp(y, 0, Math.Max(0, _parentCanvas.ActualHeight - absH));

            if (double.IsNaN(x + y + absW + absH) || double.IsInfinity(x + y + absW + absH)) return;

            _transform.X = x;
            _transform.Y = y;
            _transform.Width = absW;
            _transform.Height = absH;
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

        protected override int VisualChildrenCount => _visuals.Count;
        protected override Visual GetVisualChild(int index) => _visuals[index];
    }
}
