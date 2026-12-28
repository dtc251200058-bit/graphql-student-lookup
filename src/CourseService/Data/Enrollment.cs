using EduLookup.Contracts.Courses;

namespace CourseService.Data;

public class Enrollment
{
    public int Id { get; set; }
    // Chỉ lưu mã số, sinh viên do Student Service quản lý.
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public required string Semester { get; set; }
    public EnrollmentStatus Status { get; set; }
}
