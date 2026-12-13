using Desktop.Models;
using Desktop.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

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

                foreach (var profile in smth.Profiles.AsNoTracking().Take(10))
                {
                    ObservableProfiles.Add(profile);
                }
            });
        }
    }
}
