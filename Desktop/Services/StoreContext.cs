using Desktop.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace Desktop.Services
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
    }
}
