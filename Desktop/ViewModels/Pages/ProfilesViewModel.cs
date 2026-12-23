using Desktop.Models;
using Desktop.Controls;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System.Collections.ObjectModel;
using System.Windows.Data;
using System.Windows.Media;
using Wpf.Ui;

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

            var dialog = new CustomProfileDialog(_contentDialogService.GetDialogHostEx());
            dialog.SetBinding(CustomProfileDialog.ProfileProperty, new Binding
            {
                Source = CreateProfilePreview,
                Mode = BindingMode.OneWay,
            });

            await dialog.ShowAsync();
        }
    }
}
