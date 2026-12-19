using DependencyPropertyGenerator;
using Desktop.Models;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace Desktop.Views.Controls
{
    [DependencyProperty<ProfileDefinition>("ProfileDefinition")]
    public partial class ProfileLayout : UserControl
    {
        private readonly ConditionalWeakTable<FrameworkElement, ProfileAdorner> _elementAdorner = [];

        public ProfileLayout()
        {
            InitializeComponent();
        }

        [RelayCommand]
        public static void RequestFocus(MouseButtonEventArgs ev)
        {
            if (ev.ChangedButton == MouseButton.Middle)
                return;

            if (ev.Source is not Decorator source)
                return;

            source.Focus();

            ev.Handled = true;
        }

        [RelayCommand]
        public void ShowAdorner((RoutedEventArgs ev, Helpers.Transform transformViewModel) args)
        {
            if (args.ev.Source is not FrameworkElement source)
                return;

            var parentAdornerLayer = AdornerLayer.GetAdornerLayer(GetGridParent(source));

            if (_elementAdorner.TryGetValue(source, out var adorner))
            {
                parentAdornerLayer.Add(adorner);
            }
            else
            {
                var newAdorner = new ProfileAdorner(source, args.transformViewModel);
                _elementAdorner.AddOrUpdate(source, newAdorner);
                parentAdornerLayer.Add(newAdorner);
            }
        }

        [RelayCommand]
        public void HideAdorner(RoutedEventArgs ev)
        {
            if (ev.Source is not FrameworkElement source)
                return;

            if (!_elementAdorner.TryGetValue(source, out var adorner))
                return;

            var parentAdornerLayer = AdornerLayer.GetAdornerLayer(GetGridParent(source));
            parentAdornerLayer.Remove(adorner);
        }

        private static Grid GetGridParent(DependencyObject element)
        {
            while (element is not Grid)
                element = VisualTreeHelper.GetParent(element);

            return (Grid)element;
        }
    }
}
