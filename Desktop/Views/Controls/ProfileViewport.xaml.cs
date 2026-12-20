using DependencyPropertyGenerator;
using Desktop.Models;
using System.Windows.Controls;

namespace Desktop.Views.Controls
{
    [DependencyProperty<ProfileDefinition>("ProfileDefinition")]
    [DependencyProperty<bool>("IsEditable", DefaultValue = false)]

    [DependencyProperty<double>("BorderThickness", DefaultValue = 2)]
    [DependencyProperty<double>("CornerRadius", DefaultValue = 12)]
    [DependencyProperty<double>("InternalBorderThickness", DefaultValue = 0, IsReadOnly = true)]
    [DependencyProperty<double>("InternalCornerRadius", DefaultValue = 0, IsReadOnly = true)]
    public partial class ProfileViewport : UserControl
    {
        public ProfileViewport()
        {
            InitializeComponent();
        }

        partial void OnProfileDefinitionChanged() => BorderSync();

        partial void OnBorderThicknessChanged() => BorderSync();
        partial void OnCornerRadiusChanged() => BorderSync();

        [RelayCommand]
        public void BorderSync()
        {
            if (ProfileDefinition is null)
                return;

            if (ProfileDefinition.Width <= 0 || ProfileDefinition.Height <= 0)
                return;
            if (ActualWidth <= 0 || ActualHeight <= 0)
                return;

            double scale = Math.Min(
                ActualWidth / ProfileDefinition.Width,
                ActualHeight / ProfileDefinition.Height
            );

            if (scale <= 0)
                return;

            double inverse = 1.0 / scale;

            InternalBorderThickness = BorderThickness * inverse;
            InternalCornerRadius = CornerRadius * inverse;
        }
    }
}
