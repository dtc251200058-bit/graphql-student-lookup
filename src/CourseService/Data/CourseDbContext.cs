using EduLookup.Contracts.Courses;
using Microsoft.EntityFrameworkCore;

namespace CourseService.Data;

public class CourseDbContext(DbContextOptions<CourseDbContext> options) : DbContext(options)
{
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>().HasIndex(c => c.Code).IsUnique();
        modelBuilder.Entity<Enrollment>()
            .HasIndex(e => new { e.StudentId, e.CourseId, e.Semester }).IsUnique();
        modelBuilder.Entity<Enrollment>()
            .HasOne<Course>().WithMany().HasForeignKey(e => e.CourseId);

        // Dữ liệu mẫu
        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Code = "DIS301", Name = "Phát triển ứng dụng phân tán", Credits = 3, Semester = "2026-1" },
            new Course { Id = 2, Code = "DBS201", Name = "Cơ sở dữ liệu", Credits = 3, Semester = "2026-1" },
            new Course { Id = 3, Code = "NET202", Name = "Mạng máy tính", Credits = 2, Semester = "2026-2" },
            new Course { Id = 4, Code = "WEB302", Name = "Lập trình Web", Credits = 3, Semester = "2026-2" });

        modelBuilder.Entity<Enrollment>().HasData(
            Seed(1, 1, 1, "2026-1", EnrollmentStatus.Enrolled),
            Seed(2, 1, 2, "2026-1", EnrollmentStatus.Completed),
            Seed(3, 2, 1, "2026-1", EnrollmentStatus.Enrolled),
            Seed(4, 2, 3, "2026-2", EnrollmentStatus.Enrolled),
            Seed(5, 3, 2, "2026-1", EnrollmentStatus.Dropped),
            Seed(6, 4, 4, "2026-2", EnrollmentStatus.Enrolled));
    }

    private static Enrollment Seed(int id, int studentId, int courseId, string semester, EnrollmentStatus status) =>
        new() { Id = id, StudentId = studentId, CourseId = courseId, Semester = semester, Status = status };
}
