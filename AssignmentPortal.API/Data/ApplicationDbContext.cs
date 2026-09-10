using Microsoft.EntityFrameworkCore;
using AssignmentPortal.API.Models;

namespace AssignmentPortal.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<AssignmentSubmission> AssignmentSubmissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Database table names
            modelBuilder.Entity<Teacher>()
                .ToTable("Teacher");

            modelBuilder.Entity<Student>()
                .ToTable("Student");

            modelBuilder.Entity<Assignment>()
                .ToTable("Assignment");

            modelBuilder.Entity<AssignmentSubmission>()
                .ToTable("AssignmentSubmission");

            // Decimal precision
            modelBuilder.Entity<Assignment>()
                .Property(x => x.TotalMarks)
                .HasPrecision(10, 2);

            modelBuilder.Entity<AssignmentSubmission>()
                .Property(x => x.Marks)
                .HasPrecision(10, 2);
        }
    }
}