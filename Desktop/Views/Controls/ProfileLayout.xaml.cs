using DependencyPropertyGenerator;
using Desktop.Models;
using System.Windows.Controls;

namespace Desktop.Views.Controls
{
    
    [DependencyProperty<bool>("IsEditorMode", DefaultValue = true)]
    [DependencyProperty<ProfileDefinition>("ProfileDefinition")]

    [DependencyProperty<double>("ProjectedHeight", DefaultValue = 0, IsReadOnly = true)]
    [DependencyProperty<double>("ProjectedWidth", DefaultValue = 0, IsReadOnly = true)]

    [DependencyProperty<double>("BorderThickness", DefaultValue = 0)]
    [DependencyProperty<double>("CornerRadius", DefaultValue = 0)]
    [DependencyProperty<double>("ProjectedBorderThickness", DefaultValue = 0, IsReadOnly = true)]
    [DependencyProperty<double>("ProjectedCornerRadius", DefaultValue = 0, IsReadOnly = true)]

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
            BorderSync();
        }

        partial void OnProfileDefinitionChanged() => RatioSync();

        partial void OnBorderThicknessChanged() => BorderSync();
        partial void OnCornerRadiusChanged() => BorderSync();

        [RelayCommand]
        public void RatioSync()
        {
            ProjectedWidth = ProfileDefinition!.AspectWidth * 100.0;
            ProjectedHeight = ProfileDefinition!.AspectHeight * 100.0;
        }

        [RelayCommand]
        public void BorderSync()
        {
            if (ActualHeight <= 0)
                return;

            double heightDifference = ActualHeight > ProjectedHeight
                ? ActualHeight / ProjectedHeight
                : ProjectedHeight / ActualHeight;

            ProjectedBorderThickness = heightDifference * BorderThickness;
            ProjectedCornerRadius = heightDifference * CornerRadius;

        }
    }
}
