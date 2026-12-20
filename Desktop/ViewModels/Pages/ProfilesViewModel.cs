using Desktop.Models;
using Desktop.Views.Controls;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace Desktop.ViewModels.Pages
{
    public partial class ProfilesViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial ObservableCollection<ProfileDefinition> ObservableProfiles { get; private set; } = [];

        [ObservableProperty]
        public partial ProfileDefinition TestProfile { get; set; } = new("Hello", 1920, 1080)
        {
            Buttons = [ new() {
                        KeyCode = Xbox360Button.A,
                        Transform = new() { Height = 100, Width = 100, X = 0, Y = 0, Rotation = 0},
                        Properties = new() { BorderColor = Color.FromRgb(255, 0, 0), FilledColor = Color.FromRgb(0, 255, 0) },
                    } ]
        };

        [ObservableProperty]
        public partial ProfileDefinition? CreateProfilePreview { get; set; }

        [ObservableProperty]
        public partial double CreateProfileWidth { get; set; } = 2340;

        [ObservableProperty]
        public partial double CreateProfileHeight { get; set; } = 1080;

        public ProfilesViewModel(IDbContextFactory<StoreContext> store)
        {
            Task.Run(async () =>
            {
                var smth = await store.CreateDbContextAsync();

                await smth.Profiles.AddAsync(TestProfile);

                await smth.SaveChangesAsync();

                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    foreach (var profile in smth.Profiles.AsNoTracking().Take(10))
                    {
                        ObservableProfiles.Add(profile);
                    }
                });
            });
        }

        private readonly IContentDialogService _contentDialogService = App.Services.GetRequiredService<IContentDialogService>();

        [RelayCommand]
        private async Task OnCreateDialog()
        {
            CreateProfilePreview = new("Unnamed profile", 2340, 1080);

            var preview = new ProfileViewport { IsEditable = false };
            preview.SetBinding(ProfileViewport.ProfileDefinitionProperty, new Binding
            {
                Source = CreateProfilePreview,
                Mode = BindingMode.OneWay,
            });

            var editName = new Wpf.Ui.Controls.TextBox();
            editName.SetBinding(Wpf.Ui.Controls.TextBox.TextProperty, new Binding(nameof(CreateProfilePreview.ProfileName))
            {
                Source = CreateProfilePreview,
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
            });

            var editWidth = new Wpf.Ui.Controls.TextBox();
            editWidth.SetBinding(Wpf.Ui.Controls.TextBox.TextProperty, new Binding(nameof(CreateProfilePreview.Width))
            {
                Source = CreateProfilePreview,
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
            });

            var editHeight = new Wpf.Ui.Controls.TextBox();
            editHeight.SetBinding(Wpf.Ui.Controls.TextBox.TextProperty, new Binding(nameof(CreateProfilePreview.Height))
            {
                Source = CreateProfilePreview,
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
            });

            var editDimensionGroup = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                },
                Children =
                {
                    GridElementWithText("Width", 0, 0, editWidth, new Thickness(left: 0, top: 0, right: 4, bottom: 0)),
                    GridElementWithText("Height", 0, 1, editHeight, new Thickness(left: 4, top: 0, right: 0, bottom: 0)),
                },
            };
            Grid.SetRow(editDimensionGroup, 2);

            var createProfile = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition { Height = new GridLength(1, GridUnitType.Star) },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                },
                Children =
                {
                    new Grid { Children = { preview } },
                    GridElementWithText("Profile name", 1, 0, editName, new Thickness(left: 0, top: 0, right: 0, bottom: 8)),
                    editDimensionGroup,
                },
            };

            var dialog = new ContentDialog(_contentDialogService.GetDialogHostEx())
            {
                Title = "Create Profile",
                Content = new Border
                {
                    Width = 600,
                    Height = 360,
                    Margin = new Thickness(left: 12, top: 0, right: 0, bottom: 0),
                    Child = createProfile,
                },
                PrimaryButtonText = "Create",
                CloseButtonText = "Close",
            };

            await dialog.ShowAsync();
        }

        private static Grid GridElementWithText(string text, int row, int column, UIElement ui, Thickness margin)
        {
            var textBlock = new Wpf.Ui.Controls.TextBlock
            {
                Text = text
            };
            Grid.SetRow(textBlock, 0);

            Grid.SetRow(ui, 1);

            var grid = new Grid
            {
                Margin = margin,
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                },
                Children =
                {
                    textBlock,
                    ui
                }
            };

            Grid.SetRow(grid, row);
            Grid.SetColumn(grid, column);

            return grid;
        }
    }
}
