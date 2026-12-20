using DependencyPropertyGenerator;
using Desktop.Helpers;
using Desktop.Models;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace Desktop.Views.Controls
{
    [DependencyProperty<ProfileDefinition>("ProfileDefinition")]
    [DependencyProperty<bool>("IsEditable", DefaultValue = false)]
    public partial class ProfileLayout : UserControl
    {
        private readonly ConditionalWeakTable<FrameworkElement, ProfileAdorner> _elementAdorner = [];

        private Grid? _editorGrid;

        public ProfileLayout()
        {
            InitializeComponent();
        }

        [RelayCommand]
        public void RequestFocus(MouseButtonEventArgs ev)
        {
            if (!IsEditable)
                return;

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
            if (!IsEditable)
                return;

            if (args.ev.Source is not FrameworkElement source)
                return;

            _editorGrid ??= GetGridParent(source);

            var parentAdornerLayer = AdornerLayer.GetAdornerLayer(_editorGrid);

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
            if (!IsEditable)
                return;

            if (ev.Source is not FrameworkElement source)
                return;

            if (!_elementAdorner.TryGetValue(source, out var adorner))
                return;

            _editorGrid ??= GetGridParent(source);

            var parentAdornerLayer = AdornerLayer.GetAdornerLayer(_editorGrid);
            parentAdornerLayer.Remove(adorner);
        }

        private static Grid GetGridParent(DependencyObject element)
        {
            while (element is not Grid || (string)element.GetValue(NameProperty) != "EditorGrid")
                element = VisualTreeHelper.GetParent(element);

            return (Grid)element;
        }
    }
}
