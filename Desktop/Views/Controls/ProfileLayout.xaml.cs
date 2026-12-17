using DependencyPropertyGenerator;
using Desktop.Helpers;
using Desktop.Models;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;

namespace Desktop.Views.Controls
{
    [DependencyProperty<ProfileDefinition>("ProfileDefinition")]
    public partial class ProfileLayout : UserControl
    {
        public ProfileLayout()
        {
            InitializeComponent();
        }

        [RelayCommand]
        public static void RequestFocus(MouseButtonEventArgs ev)
        {
            if (ev.Source is not Decorator source)
                return;

            source.Focus();

            ev.Handled = true;
        }

        [RelayCommand]
        public static void ShowAdorner((RoutedEventArgs ev, Transform transformViewModel) args)
        {
            if (args.ev.Source is not Decorator source)
                return;

            var myAdornerLayer = AdornerLayer.GetAdornerLayer(source);
            myAdornerLayer.Add(new ProfileAdorner(source, args.transformViewModel));
        }

        [RelayCommand]
        public static void HideAdorner(RoutedEventArgs ev)
        {
            if (ev.Source is not Decorator source)
                return;

            var myAdornerLayer = AdornerLayer.GetAdornerLayer(source);
            Adorner[] toRemoveArray = myAdornerLayer.GetAdorners(source);
            Adorner toRemove;
            if (toRemoveArray != null)
            {
                toRemove = toRemoveArray[0];
                myAdornerLayer.Remove(toRemove);
            }
        }
    }
}
