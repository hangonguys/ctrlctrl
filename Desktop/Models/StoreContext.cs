using Desktop.Helpers;
using Desktop.Helpers.Converters;
using Microsoft.EntityFrameworkCore;
using Nefarius.ViGEm.Client.Targets.Xbox360;
using System.Drawing;
using System.IO;

namespace Desktop.Models
{
    public class StoreContext() : DbContext
    {
        public DbSet<ProfileDefinition> Profiles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ctrlctrl", "store.db"
            );
            optionsBuilder.UseSqlite(
                $"Data Source={dbPath}"
            );
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<Color>().HaveConversion<ColorToIntConverter>();

            
            configurationBuilder.Properties<Xbox360Button>().HaveConversion<Xbox360ButtonToIntConverter>();
            configurationBuilder.Properties<Xbox360Slider>().HaveConversion<Xbox360SliderToIntConverter>();
            configurationBuilder.Properties<Xbox360Axis>().HaveConversion<Xbox360AxisToIntConverter>();

            base.ConfigureConventions(configurationBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProfileDefinition>()
                .ComplexCollection(p => p.Buttons, b => b.ToJson())
                .ComplexCollection(p => p.Triggers, b => b.ToJson())
                .ComplexCollection(p => p.Joysticks, b => b.ToJson());

            base.OnModelCreating(modelBuilder);
        }
    }
}
