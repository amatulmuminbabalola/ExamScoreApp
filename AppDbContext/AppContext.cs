using Microsoft.EntityFrameworkCore;
using ExamScoreApp.Models;

namespace ExamScoreApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.MathScore).HasColumnType("decimal(5,2)");
                entity.Property(e => e.EnglishScore).HasColumnType("decimal(5,2)");
                entity.Property(e => e.PhysicsScore).HasColumnType("decimal(5,2)");
                entity.Property(e => e.ChemistryScore).HasColumnType("decimal(5,2)");
                entity.Property(e => e.BiologyScore).HasColumnType("decimal(5,2)");
                entity.Property(e => e.StoredTotal).HasColumnType("decimal(6,2)");
                entity.Property(e => e.StoredAverage).HasColumnType("decimal(5,2)");
                entity.Property(e => e.StoredGrade).HasMaxLength(2);
            });
        }
    }
}