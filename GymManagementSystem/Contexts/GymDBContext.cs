using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Contexts
{
    public class GymDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=GymDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDBContext).Assembly);
        }


        public DbSet<Traineer> Traineers { get; set; }

        public DbSet<Member> Members { get; set; }

        public DbSet<Plan>  Plans { get; set; }
        public DbSet<Sessions> Sessions { get; set; }

        public DbSet<Memberships> Memberships { get; set; }

        
    }
}
