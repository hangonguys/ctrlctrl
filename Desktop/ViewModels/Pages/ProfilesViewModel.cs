using Desktop.Models;
using Microsoft.EntityFrameworkCore;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System.Collections.ObjectModel;
using System.Drawing;

namespace Desktop.ViewModels.Pages
{
    public partial class ProfilesViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial ObservableCollection<ProfileDefinition> ObservableProfiles { get; private set; } = [];

        public ProfilesViewModel(IDbContextFactory<StoreContext> store)
        {
            Task.Run(async () =>
            {
                var smth = await store.CreateDbContextAsync();

                await smth.Profiles.AddAsync(new("Hello", 1920, 1080)
                {
                    Buttons = [ new() {
                        KeyCode = Xbox360Button.A,
                        Transform = new() { Height = 100, Width = 100, X = 0, Y = 0, Rotation = 0},
                        Properties = new() { BorderColor = Color.Red, FilledColor = Color.Red },
                    } ]
                });
                await smth.Profiles.AddAsync(new("Hello", 16, 9));
                await smth.Profiles.AddAsync(new("Hello", 15, 9));
                await smth.Profiles.AddAsync(new("Hello", 20, 10));
                await smth.Profiles.AddAsync(new("Hello", 19.5, 9));
                await smth.Profiles.AddAsync(new("Hello", 19.5, 9));
                await smth.Profiles.AddAsync(new("Hello", 19.5, 9));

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
    }
}
