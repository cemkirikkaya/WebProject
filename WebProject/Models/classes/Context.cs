using Microsoft.EntityFrameworkCore;

namespace WebProject.Models.classes
{
    public class Context : DbContext
    {
        public DbSet<Yetenekler> Yeteneklers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=Skill;Username=postgres;Password=password");
        }
    }
}
