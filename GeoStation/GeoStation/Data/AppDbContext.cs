using GeoStation.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace GeoStation.Data {
    public class AppDbContext : DbContext {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {

        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity => {
                entity.HasIndex(u => u.Email).IsUnique();
                entity.HasIndex(u => u.GoogleSubjectId).IsUnique();
            });
        }
    }
}
