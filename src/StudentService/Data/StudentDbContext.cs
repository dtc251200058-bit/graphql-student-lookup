using Microsoft.EntityFrameworkCore;

namespace StudentService.Data;

public class StudentDbContext(DbContextOptions<StudentDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().HasIndex(s => s.Code).IsUnique();

        // Dữ liệu mẫu
        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, Code = "SV001", FullName = "Trần Minh An", Email = "an@example.com", ClassName = "CNTT-K23A" },
            new Student { Id = 2, Code = "SV002", FullName = "Lê Thu Bình", Email = "binh@example.com", ClassName = "CNTT-K23A" },
            new Student { Id = 3, Code = "SV003", FullName = "Phạm Quốc Cường", Email = "cuong@example.com", ClassName = "CNTT-K23B" },
            new Student { Id = 4, Code = "SV004", FullName = "Hoàng Mai Dung", Email = "dung@example.com", ClassName = "CNTT-K23B" },
            new Student { Id = 5, Code = "SV005", FullName = "Vũ Đức Em", Email = "em@example.com", ClassName = "KTPM-K23A" });
    }
}