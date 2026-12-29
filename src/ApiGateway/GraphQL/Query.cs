using EduLookup.Contracts.Students;
using Proto = EduLookup.Contracts.Courses;

namespace ApiGateway.GraphQL;

public class Query
{
    public async Task<IEnumerable<Student>> GetStudentsAsync(
        StudentGrpc.StudentGrpcClient client, CancellationToken ct)
    {
        var reply = await client.ListStudentsAsync(new ListStudentsRequest(), cancellationToken: ct);
        return reply.Students.Select(s => s.ToModel());
    }

    public async Task<Student?> GetStudentAsync(
        int id, StudentGrpc.StudentGrpcClient client, CancellationToken ct)
    {
        var reply = await client.GetStudentAsync(new GetStudentRequest { Id = id }, cancellationToken: ct);
        return reply.ToModel();
    }

    public async Task<IEnumerable<Course>> GetCoursesAsync(
        string? semester, Proto.CourseGrpc.CourseGrpcClient client, CancellationToken ct)
    {
        var request = new Proto.ListCoursesRequest();
        if (semester is not null) request.Semester = semester;

        var reply = await client.ListCoursesAsync(request, cancellationToken: ct);
        return reply.Courses.Select(c => c.ToModel());
    }

    public async Task<IEnumerable<Enrollment>> GetEnrollmentsAsync(
        int? studentId, int? courseId, string? semester, EnrollmentStatus? status,
        Proto.CourseGrpc.CourseGrpcClient client, CancellationToken ct)
    {
        var request = new Proto.ListEnrollmentsRequest();
        if (studentId is not null) request.StudentIds.Add(studentId.Value);
        if (courseId is not null) request.CourseId = courseId.Value;
        if (semester is not null) request.Semester = semester;
        if (status is not null) request.Status = (Proto.EnrollmentStatus)(int)status.Value;

        var reply = await client.ListEnrollmentsAsync(request, cancellationToken: ct);
        return reply.Enrollments.Select(e => e.ToModel());
    }
}
