using Microsoft.EntityFrameworkCore;
using Backend_project.Model;

namespace Backend_project.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Country> EmployeeMaster { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<City> Cities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Country>(b =>
            {
                b.HasKey(c => c.Id);
                b.Property(c => c.CountryName).IsRequired();
            });

            modelBuilder.Entity<State>(b =>
            {
                b.HasKey(s => s.Id);
                b.Property(s => s.StateName).IsRequired();
                b.HasOne(s => s.Country)
                 .WithMany()
                 .HasForeignKey(s => s.CountryId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<City>(b =>
            {
                b.HasKey(c => c.Id);
                b.Property(c => c.CityName).IsRequired();
                b.HasOne(c => c.State)
                 .WithMany()
                 .HasForeignKey(c => c.StateId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}