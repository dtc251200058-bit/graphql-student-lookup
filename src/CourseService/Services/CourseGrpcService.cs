using CourseService.Data;
using EduLookup.Contracts.Courses;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

namespace CourseService.Services;

public class CourseGrpcService(CourseDbContext db, ILogger<CourseGrpcService> logger)
    : CourseGrpc.CourseGrpcBase
{
    public override async Task<CourseList> ListCourses(ListCoursesRequest request, ServerCallContext context)
    {
        logger.LogInformation("ListCourses");
        var query = db.Courses.AsNoTracking();
        if (request.HasSemester)
            query = query.Where(c => c.Semester == request.Semester);

        return ToList(await query.OrderBy(c => c.Id).ToListAsync(context.CancellationToken));
    }

    public override async Task<CourseList> GetCoursesByIds(GetCoursesByIdsRequest request, ServerCallContext context)
    {
        var ids = request.Ids.Distinct().ToArray();
        logger.LogInformation("GetCoursesByIds count={Count}", ids.Length);
        var courses = await db.Courses.AsNoTracking()
            .Where(c => ids.Contains(c.Id))
            .OrderBy(c => c.Id)
            .ToListAsync(context.CancellationToken);
        return ToList(courses);
    }

    public override async Task<EnrollmentList> ListEnrollments(ListEnrollmentsRequest request, ServerCallContext context)
    {
        logger.LogInformation("ListEnrollments");
        var query = db.Enrollments.AsNoTracking();

        var studentIds = request.StudentIds.Distinct().ToArray();
        if (studentIds.Length > 0)
            query = query.Where(e => studentIds.Contains(e.StudentId));
        if (request.HasCourseId)
            query = query.Where(e => e.CourseId == request.CourseId);
        if (request.HasSemester)
            query = query.Where(e => e.Semester == request.Semester);
        if (request.HasStatus)
            query = query.Where(e => e.Status == request.Status);

        var list = new EnrollmentList();
        var enrollments = await query.OrderBy(e => e.Id).ToListAsync(context.CancellationToken);
        list.Enrollments.AddRange(enrollments.Select(ToReply));
        return list;
    }

    public override async Task<EnrollmentReply> UpdateEnrollmentStatus(
        UpdateEnrollmentStatusRequest request, ServerCallContext context)
    {
        logger.LogInformation("UpdateEnrollmentStatus id={Id} status={Status}",
            request.EnrollmentId, request.Status);

        if (request.Status == EnrollmentStatus.Unspecified || !Enum.IsDefined(request.Status))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Trạng thái không hợp lệ"));

        var enrollment = await db.Enrollments
            .FirstOrDefaultAsync(e => e.Id == request.EnrollmentId, context.CancellationToken)
            ?? throw new RpcException(new Status(StatusCode.NotFound,
                $"Không tìm thấy đăng ký {request.EnrollmentId}"));

        if (enrollment.Status == EnrollmentStatus.Completed && request.Status != EnrollmentStatus.Completed)
            throw new RpcException(new Status(StatusCode.FailedPrecondition,
                "Học phần đã hoàn thành, không thể đổi trạng thái"));

        enrollment.Status = request.Status;
        await db.SaveChangesAsync(context.CancellationToken);
        return ToReply(enrollment);
    }

    private static CourseList ToList(IEnumerable<Course> courses)
    {
        var list = new CourseList();
        list.Courses.AddRange(courses.Select(c => new CourseReply
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            Credits = c.Credits,
            Semester = c.Semester
        }));
        return list;
    }

    private static EnrollmentReply ToReply(Enrollment e) => new()
    {
        Id = e.Id,
        StudentId = e.StudentId,
        CourseId = e.CourseId,
        Semester = e.Semester,
        Status = e.Status
    };
}
