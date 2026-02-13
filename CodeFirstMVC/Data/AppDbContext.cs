using Microsoft.EntityFrameworkCore;
using CodeFirstMVC.Models;

namespace CodeFirstMVC.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Degree> Degrees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<StudentDegree> StudentDegrees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentDegree>()
                .HasKey(sd => new { sd.StudentId, sd.DegreeId });

            base.OnModelCreating(modelBuilder);
        }
    }
}
