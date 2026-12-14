using Desktop.Models;
using Desktop.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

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

                await smth.Profiles.AddAsync(new("Hello", 19.5, 9));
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
