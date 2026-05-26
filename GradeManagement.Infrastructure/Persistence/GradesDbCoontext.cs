using GradeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GradeManagement.Infrastructure.Persistence
{
    public class GradesDbContext : DbContext
    {
        public GradesDbContext(DbContextOptions<GradesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<GradeEntry> GradeEntries => Set<GradeEntry>();
        public DbSet<GradeLock> GradeLocks => Set<GradeLock>();
        public DbSet<ApprovalRequest> ApprovalRequests => Set<ApprovalRequest>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasKey(s => s.StudentId);
            modelBuilder.Entity<Course>().HasKey(c => c.CourseId);
            modelBuilder.Entity<GradeEntry>().HasKey(g => g.EntryId);

            modelBuilder.Entity<GradeEntry>()
                .HasOne(g => g.Student)
                .WithMany(s => s.GradeEntries)
                .HasForeignKey(g => g.StudentId);

            modelBuilder.Entity<GradeEntry>()
                .HasOne(g => g.Course)
                .WithMany(c => c.GradeEntries)
                .HasForeignKey(g => g.CourseId);
        }
    }
}
