using DependencyPropertyGenerator;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Windows.Controls;

namespace Desktop.Views.Controls
{
    [DependencyProperty<double>("ProfileHeight", DefaultValue = 0)]
    public partial class ProfileLayout : UserControl
    {
        public ProfileLayout()
        {
            InitializeComponent();
        }

        [RelayCommand]
        public void OnControlLoaded()
        {
            HeightSyncRatio();
        }

        [RelayCommand]
        public void HeightSyncRatio()
        {
            ProfileHeight = ActualWidth / (16 / 9.0);
        }
    }
}
