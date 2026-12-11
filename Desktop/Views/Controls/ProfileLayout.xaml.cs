using DependencyPropertyGenerator;
using System.Windows.Controls;

namespace Desktop.Views.Controls
{
    [DependencyProperty<double>("ProfileHeight", DefaultValue = 0)]
    [DependencyProperty<double>("ProfileWidth", DefaultValue = 0)]
    [DependencyProperty<double>("BorderThickness", DefaultValue = 0)]
    [DependencyProperty<double>("CornerRadius", DefaultValue = 0)]
    public partial class ProfileLayout : UserControl
    {
        public ProfileLayout()
        {
            InitializeComponent();
        }

        [RelayCommand]
        public void OnControlLoaded()
        {
            double ratioWidth = 19.5;
            double ratioHeight = 9;

            ProfileWidth = ratioWidth * 100.0;
            ProfileHeight = ratioHeight * 100.0;

            BorderSync();
        }

        [RelayCommand]
        public void BorderSync()
        {
            if (ActualHeight <= 0)
                return;

            double heightDifference = ActualHeight > ProfileHeight
                ? ActualHeight / ProfileHeight
                : ProfileHeight / ActualHeight;

            BorderThickness = heightDifference * 2;
            CornerRadius = heightDifference * 12;

        }
    }
}
