using DependencyPropertyGenerator;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Windows.Controls;

namespace Desktop.Views.Controls
{
    [DependencyProperty<double>("ProfileHeight", DefaultValue = 0)]
    [DependencyProperty<double>("ProfileWidth", DefaultValue = 0)]
    public partial class ProfileLayout : UserControl
    {
        public ProfileLayout()
        {
            InitializeComponent();
        }

        [RelayCommand]
        public void OnControlLoaded()
        {
            RatioSync();
        }

        [RelayCommand]
        public void RatioSync()
        {
            const double ratio = 16 / 9.0;

            if (ActualHeight > 0 && (ActualWidth <= 0 || ActualWidth / ActualHeight >= ratio))
            {
                ProfileWidth = ActualHeight * ratio;
                ProfileHeight = ActualHeight;
            }
            else if (ActualWidth > 0)
            {
                ProfileHeight = ActualWidth / ratio;
                ProfileWidth = ActualWidth;
            }
        }
    }
}
