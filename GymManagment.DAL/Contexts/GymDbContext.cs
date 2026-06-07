using GYM_MVC01.FluentConfigurations;
using GYM_MVC01.Models;
using Microsoft.EntityFrameworkCore;
namespace GYM_MVC01.Contexts
{
    public class GymDbContext : DbContext 
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .; Database = GymG01Db;Trusted_Connection = true;TrustServerCertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Plan>(new PlanConfigurations());
        }
        public DbSet<Plan> Plans { get; set; }
    }
}
