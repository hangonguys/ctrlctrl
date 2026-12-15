using DependencyPropertyGenerator;
using System.Windows.Controls;

namespace Desktop.Views.Controls
{
    [DependencyProperty<double>("AspectWidth")]
    [DependencyProperty<double>("AspectHeight")]

    [DependencyProperty<double>("Content")]

    [DependencyProperty<double>("InternalHeight", DefaultValue = 0, IsReadOnly = true)]
    [DependencyProperty<double>("InternalWidth", DefaultValue = 0, IsReadOnly = true)]

    [DependencyProperty<double>("BorderThickness", DefaultValue = 2)]
    [DependencyProperty<double>("CornerRadius", DefaultValue = 24)]
    [DependencyProperty<double>("InternalBorderThickness", DefaultValue = 0, IsReadOnly = true)]
    [DependencyProperty<double>("InternalCornerRadius", DefaultValue = 0, IsReadOnly = true)]

    public partial class ProfileFrame : UserControl
    {
        public ProfileFrame()
        {
            InitializeComponent();
        }

        [RelayCommand]
        public void OnControlLoaded()
        {
            RatioSync();
            BorderSync();
        }

        partial void OnAspectWidthChanged() => RatioSync();
        partial void OnAspectHeightChanged() => RatioSync();

        partial void OnBorderThicknessChanged() => BorderSync();
        partial void OnCornerRadiusChanged() => BorderSync();

        [RelayCommand]
        public void RatioSync()
        {
            InternalWidth = AspectWidth * 100.0;
            InternalHeight = AspectHeight * 100.0;
        }

        [RelayCommand]
        public void BorderSync()
        {
            double projectedArea = InternalWidth * InternalHeight;
            double actualArea = ActualWidth * ActualHeight;

            if (projectedArea <= 0 || actualArea <= 0)
                return;

            double scale = actualArea / projectedArea;

            InternalBorderThickness = scale * BorderThickness;
            InternalCornerRadius = scale * CornerRadius;

        }
    }
}
