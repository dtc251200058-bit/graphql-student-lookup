using GreenDonut;
using EduLookup.Contracts.Students;
using Proto = EduLookup.Contracts.Courses;

namespace ApiGateway.GraphQL;

// DataLoader gom nhiều ID thành một lần gọi gRPC, tránh lỗi N+1.
public class StudentByIdDataLoader(
    StudentGrpc.StudentGrpcClient client,
    ILogger<StudentByIdDataLoader> logger,
    IBatchScheduler scheduler,
    DataLoaderOptions options)
    : BatchDataLoader<int, Student>(scheduler, options)
{
    protected override async Task<IReadOnlyDictionary<int, Student>> LoadBatchAsync(
        IReadOnlyList<int> keys, CancellationToken ct)
    {
        logger.LogInformation("gRPC GetStudentsByIds: {Ids}", string.Join(",", keys));
        var request = new GetStudentsByIdsRequest();
        request.Ids.AddRange(keys);

        var reply = await client.GetStudentsByIdsAsync(request, cancellationToken: ct);
        return reply.Students.ToDictionary(s => s.Id, s => s.ToModel());
    }
}

public class CourseByIdDataLoader(
    Proto.CourseGrpc.CourseGrpcClient client,
    ILogger<CourseByIdDataLoader> logger,
    IBatchScheduler scheduler,
    DataLoaderOptions options)
    : BatchDataLoader<int, Course>(scheduler, options)
{
    protected override async Task<IReadOnlyDictionary<int, Course>> LoadBatchAsync(
        IReadOnlyList<int> keys, CancellationToken ct)
    {
        logger.LogInformation("gRPC GetCoursesByIds: {Ids}", string.Join(",", keys));
        var request = new Proto.GetCoursesByIdsRequest();
        request.Ids.AddRange(keys);

        var reply = await client.GetCoursesByIdsAsync(request, cancellationToken: ct);
        return reply.Courses.ToDictionary(c => c.Id, c => c.ToModel());
    }
}

public class EnrollmentsByStudentDataLoader(
    Proto.CourseGrpc.CourseGrpcClient client,
    ILogger<EnrollmentsByStudentDataLoader> logger,
    IBatchScheduler scheduler,
    DataLoaderOptions options)
    : GroupedDataLoader<int, Enrollment>(scheduler, options)
{
    protected override async Task<ILookup<int, Enrollment>> LoadGroupedBatchAsync(
        IReadOnlyList<int> keys, CancellationToken ct)
    {
        logger.LogInformation("gRPC ListEnrollments cho sinh viên: {Ids}", string.Join(",", keys));
        var request = new Proto.ListEnrollmentsRequest();
        request.StudentIds.AddRange(keys);

        var reply = await client.ListEnrollmentsAsync(request, cancellationToken: ct);
        return reply.Enrollments.Select(e => e.ToModel()).ToLookup(e => e.StudentId);
    }
}
