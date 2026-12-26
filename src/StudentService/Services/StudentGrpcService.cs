using EduLookup.Contracts.Students;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using StudentService.Data;

namespace StudentService.Services;

public class StudentGrpcService(StudentDbContext db, ILogger<StudentGrpcService> logger)
    : StudentGrpc.StudentGrpcBase
{
    public override async Task<StudentReply> GetStudent(GetStudentRequest request, ServerCallContext context)
    {
        logger.LogInformation("GetStudent id={Id}", request.Id);
        if (request.Id <= 0)
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Id phải lớn hơn 0"));

        var student = await db.Students.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.Id, context.CancellationToken);

        return student is null
            ? throw new RpcException(new Status(StatusCode.NotFound, $"Không tìm thấy sinh viên {request.Id}"))
            : ToReply(student);
    }

    public override async Task<StudentList> ListStudents(ListStudentsRequest request, ServerCallContext context)
    {
        logger.LogInformation("ListStudents");
        var students = await db.Students.AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync(context.CancellationToken);
        return ToList(students);
    }

    public override async Task<StudentList> GetStudentsByIds(GetStudentsByIdsRequest request, ServerCallContext context)
    {
        var ids = request.Ids.Distinct().ToArray();
        logger.LogInformation("GetStudentsByIds count={Count}", ids.Length);
        var students = await db.Students.AsNoTracking()
            .Where(s => ids.Contains(s.Id))
            .OrderBy(s => s.Id)
            .ToListAsync(context.CancellationToken);
        return ToList(students);
    }

    private static StudentReply ToReply(Student s) => new()
    {
        Id = s.Id,
        Code = s.Code,
        FullName = s.FullName,
        Email = s.Email,
        ClassName = s.ClassName
    };

    private static StudentList ToList(IEnumerable<Student> students)
    {
        var list = new StudentList();
        list.Students.AddRange(students.Select(ToReply));
        return list;
    }
}