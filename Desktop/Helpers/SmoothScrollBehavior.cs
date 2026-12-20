// This Source Code Form is subject to the terms of the MIT License.
// If a copy of the MIT was not distributed with this file, You can obtain one at https://opensource.org/licenses/MIT.
// Copyright (C) Huỳnh Công Xuân Mai. PR: https://github.com/lepoco/wpfui/pull/1578
// All Rights Reserved.
//
// The animation implementation was changed to use exponential smoothing instead of
// easing-based animation from the original PR code, to better match the behavior of
// the native Windows 10/11 scroll animation.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Desktop.Helpers
{
    public static class SmoothScrollBehavior
    {
        private sealed class AxisState
        {
            public double Target;
            public bool IsAnimating;
            public int Version;
        }

        private sealed class ScrollData
        {
            public readonly AxisState Vertical = new();
            public readonly AxisState Horizontal = new();
            public bool Initialized;
        }

        private static readonly ConditionalWeakTable<ScrollViewer, ScrollData> Table = [];

        public static readonly DependencyProperty IsEnabledProperty =
            DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(SmoothScrollBehavior),
                new PropertyMetadata(false, OnIsEnabledChanged));

        public static readonly DependencyProperty ScrollPowerProperty =
            DependencyProperty.RegisterAttached("ScrollPower", typeof(double), typeof(SmoothScrollBehavior),
                new PropertyMetadata(0.065));

        public static readonly DependencyProperty TargetMultiplierProperty =
            DependencyProperty.RegisterAttached("TargetMultiplier", typeof(double), typeof(SmoothScrollBehavior),
                new PropertyMetadata(1.0));

        public static bool GetIsEnabled(DependencyObject o) => (bool)o.GetValue(IsEnabledProperty);
        public static void SetIsEnabled(DependencyObject o, bool v) => o.SetValue(IsEnabledProperty, v);
        public static double GetScrollPower(DependencyObject o) => (double)o.GetValue(ScrollPowerProperty);
        public static void SetScrollPower(DependencyObject o, double v) => o.SetValue(ScrollPowerProperty, v);
        public static double GetTargetMultiplier(DependencyObject o) => (double)o.GetValue(TargetMultiplierProperty);
        public static void SetTargetMultiplier(DependencyObject o, double v) => o.SetValue(TargetMultiplierProperty, v);

        private static readonly DependencyProperty AnimatedVerticalOffsetProperty =
            DependencyProperty.RegisterAttached("AnimatedVerticalOffset", typeof(double), typeof(SmoothScrollBehavior),
                new PropertyMetadata(0.0, (d, e) =>
                {
                    if (d is ScrollViewer sv) sv.ScrollToVerticalOffset((double)e.NewValue);
                }));

        private static readonly DependencyProperty AnimatedHorizontalOffsetProperty =
            DependencyProperty.RegisterAttached("AnimatedHorizontalOffset", typeof(double), typeof(SmoothScrollBehavior),
                new PropertyMetadata(0.0, (d, e) =>
                {
                    if (d is ScrollViewer sv) sv.ScrollToHorizontalOffset((double)e.NewValue);
                }));

        private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not FrameworkElement host) return;

            if ((bool)e.NewValue)
            {
                host.PreviewMouseWheel += OnPreviewMouseWheel;
                VirtualizingPanel.SetScrollUnit(host, ScrollUnit.Pixel);
            }
            else
            {
                host.PreviewMouseWheel -= OnPreviewMouseWheel;
                VirtualizingPanel.SetScrollUnit(host, ScrollUnit.Item);
            }
        }

        private static void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (sender is not FrameworkElement host || e.Delta == 0) return;

            bool horizontal = Keyboard.Modifiers == ModifierKeys.Shift;

            DependencyObject? current = e.OriginalSource as DependencyObject;
            while (current != null)
            {
                if (current is ScrollViewer sv && TryScroll(sv, host, e.Delta, horizontal))
                {
                    e.Handled = true;
                    return;
                }

                if (current == host) break;
                current = GetParent(current);
            }
        }

        private static bool TryScroll(ScrollViewer sv, FrameworkElement host, int delta, bool horizontal)
        {
            double scrollable = horizontal ? sv.ScrollableWidth : sv.ScrollableHeight;
            if (scrollable <= 0) return false;

            ScrollData data = Table.GetOrCreateValue(sv);
            if (!data.Initialized)
            {
                data.Initialized = true;
                ApplyPixelScrollUnit(sv);
            }

            AxisState axis = horizontal ? data.Horizontal : data.Vertical;
            double currentOffset = horizontal ? sv.HorizontalOffset : sv.VerticalOffset;

            if (!axis.IsAnimating) axis.Target = currentOffset;

            double newTarget = Math.Clamp(axis.Target - delta * GetTargetMultiplier(host), 0, scrollable);

            if (Math.Abs(newTarget - axis.Target) < 0.1)
            {
                return axis.IsAnimating;
            }

            axis.Target = newTarget;
            DependencyProperty prop = horizontal ? AnimatedHorizontalOffsetProperty : AnimatedVerticalOffsetProperty;

            if (Math.Abs(delta) < 120)
            {
                axis.Version++;
                axis.IsAnimating = false;
                sv.BeginAnimation(prop, null);
                if (horizontal) sv.ScrollToHorizontalOffset(newTarget);
                else sv.ScrollToVerticalOffset(newTarget);
                return true;
            }

            double scrollPower = GetScrollPower(host);

            if (scrollPower < 0 || scrollPower > 1)
                throw new ArgumentOutOfRangeException(nameof(scrollPower), "ScrollPower must be between 0 and 1.");

            Animate(sv, axis, prop, scrollPower, newTarget);
            return true;
        }

        private static void Animate(ScrollViewer sv, AxisState axis, DependencyProperty prop, double scrollPower, double to)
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

                double pos = (double)sv.GetValue(prop);
                double next = pos + (axis.Target - pos) * (1 - Math.Exp(-dt / scrollPower));

                if (Math.Abs(axis.Target - next) < 0.5)
                {
                    next = axis.Target;
                    CompositionTarget.Rendering -= handler;
                    axis.IsAnimating = false;
                }

                sv.SetValue(prop, next);
            }
            CompositionTarget.Rendering += handler;
        }

        private static void ApplyPixelScrollUnit(ScrollViewer sv)
        {
            VirtualizingPanel.SetScrollUnit(sv, ScrollUnit.Pixel);

            if (sv.TemplatedParent is DependencyObject owner)
                VirtualizingPanel.SetScrollUnit(owner, ScrollUnit.Pixel);

            if (FindVisualChild<VirtualizingPanel>(sv) is { } panel)
                VirtualizingPanel.SetScrollUnit(panel, ScrollUnit.Pixel);
        }

        private static DependencyObject? GetParent(DependencyObject element) =>
            element is Visual or Visual3D
                ? VisualTreeHelper.GetParent(element) ?? LogicalTreeHelper.GetParent(element)
                : LogicalTreeHelper.GetParent(element);

        private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                if (child is T t) return t;
                if (FindVisualChild<T>(child) is { } result) return result;
            }
            return null;
        }
    }
}