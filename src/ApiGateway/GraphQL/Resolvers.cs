using HotChocolate;
using HotChocolate.Types;

namespace ApiGateway.GraphQL;

[ExtendObjectType<Student>]
public class StudentResolvers
{
    // Trả về nullable: nếu Course Service lỗi, thông tin sinh viên vẫn hiển thị.
    public async Task<IEnumerable<Enrollment>?> GetEnrollmentsAsync(
        [Parent] Student student,
        string? semester,
        EnrollmentStatus? status,
        EnrollmentsByStudentDataLoader loader,
        CancellationToken ct)
    {
        var enrollments = await loader.LoadAsync(student.Id, ct) ?? [];
        return enrollments.Where(e =>
            (semester is null || e.Semester == semester) &&
            (status is null || e.Status == status));
    }
}

[ExtendObjectType<Enrollment>]
public class EnrollmentResolvers
{
    public Task<Course?> GetCourseAsync(
        [Parent] Enrollment enrollment, CourseByIdDataLoader loader, CancellationToken ct) =>
        loader.LoadAsync(enrollment.CourseId, ct);

    public Task<Student?> GetStudentAsync(
        [Parent] Enrollment enrollment, StudentByIdDataLoader loader, CancellationToken ct) =>
        loader.LoadAsync(enrollment.StudentId, ct);
}
