using System.Diagnostics;
using System.Windows.Media;

namespace Desktop.Helpers
{
    public static class AnimatedSize
    {
        private sealed class AxisState
        {
            public double Target;
            public bool IsAnimating;
            public EventHandler? Handler;
        }

        private static readonly DependencyProperty WidthStateProperty =
            DependencyProperty.RegisterAttached("WidthState", typeof(AxisState), typeof(AnimatedSize));
        private static readonly DependencyProperty HeightStateProperty =
            DependencyProperty.RegisterAttached("HeightState", typeof(AxisState), typeof(AnimatedSize));

        public static readonly DependencyProperty PowerProperty =
            DependencyProperty.RegisterAttached("Power", typeof(double), typeof(AnimatedSize),
                new PropertyMetadata(0.08));

        public static readonly DependencyProperty WidthProperty =
            DependencyProperty.RegisterAttached("Width", typeof(double), typeof(AnimatedSize),
                new PropertyMetadata(double.NaN,
                    (d, e) => OnChanged(d, FrameworkElement.WidthProperty, WidthStateProperty, e)));

        public static readonly DependencyProperty HeightProperty =
           DependencyProperty.RegisterAttached("Height", typeof(double), typeof(AnimatedSize),
               new PropertyMetadata(double.NaN,
                   (d, e) => OnChanged(d, FrameworkElement.HeightProperty, HeightStateProperty, e)));

        public static void SetPower(DependencyObject d, double v) => d.SetValue(PowerProperty, v);
        public static double GetPower(DependencyObject d) => (double)d.GetValue(PowerProperty);
        public static void SetWidth(DependencyObject d, double v) => d.SetValue(WidthProperty, v);
        public static double GetWidth(DependencyObject d) => (double)d.GetValue(WidthProperty);
        public static void SetHeight(DependencyObject d, double v) => d.SetValue(HeightProperty, v);
        public static double GetHeight(DependencyObject d) => (double)d.GetValue(HeightProperty);

        private static void OnChanged(DependencyObject d, DependencyProperty prop,
                                      DependencyProperty stateProp, DependencyPropertyChangedEventArgs e)
        {
            if (d is not FrameworkElement fe) return;

            double to = (double)e.NewValue;
            double current = (double)fe.GetValue(prop);

            var axis = (AxisState?)fe.GetValue(stateProp);
            if (axis == null)
            {
                axis = new AxisState();
                fe.SetValue(stateProp, axis);
            }

            if (double.IsNaN(to) || double.IsNaN(current))
            {
                Stop(axis);
                fe.SetValue(prop, to);
                return;
            }

            Animate(fe, axis, prop, GetPower(fe), to);
        }

        private static void Animate(FrameworkElement fe, AxisState axis, DependencyProperty prop,
                                    double smoothTime, double to)
        {
            axis.Target = to;
            if (axis.IsAnimating) return;

            axis.IsAnimating = true;
            long last = Stopwatch.GetTimestamp();

            void handler(object? _1, EventArgs _2)
            {
                long now = Stopwatch.GetTimestamp();
                double dt = (now - last) / (double)Stopwatch.Frequency;
                last = now;

                double pos = (double)fe.GetValue(prop);
                double next = pos + (axis.Target - pos) * (1 - Math.Exp(-dt / smoothTime));

                if (Math.Abs(axis.Target - next) < 0.5)
                {
                    next = axis.Target;
                    Stop(axis);
                }

                fe.SetValue(prop, next);
            }

            axis.Handler = handler;
            CompositionTarget.Rendering += handler;

            void unloaded(object? s, RoutedEventArgs a)
            {
                fe.Unloaded -= unloaded;
                if (axis.IsAnimating)
                {
                    Stop(axis);
                    fe.SetValue(prop, axis.Target);
                }
            }
            fe.Unloaded += unloaded;
        }

        private static void Stop(AxisState axis)
        {
            if (axis.Handler != null)
            {
                CompositionTarget.Rendering -= axis.Handler;
                axis.Handler = null;
            }
            axis.IsAnimating = false;
        }
    }
}
