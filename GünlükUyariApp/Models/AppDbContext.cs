using Microsoft.EntityFrameworkCore;

namespace GünlükUyariApp.Models
{
    public class AppDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DENIZ;database=GunlukUyariApp;integrated Security=True;TrustServerCertificate=True");
        }
            public DbSet<Ders> Dersler { get; set; }
            public DbSet<Fikir> Fikirler { get; set; }
    }
    
}
