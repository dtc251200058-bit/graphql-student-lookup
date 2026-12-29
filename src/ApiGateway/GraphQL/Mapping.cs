using EduLookup.Contracts.Students;
using Proto = EduLookup.Contracts.Courses;

namespace ApiGateway.GraphQL;

// Chuyển message gRPC thành kiểu dữ liệu GraphQL.
public static class Mapping
{
    public static Student ToModel(this StudentReply s) =>
        new(s.Id, s.Code, s.FullName, s.Email, s.ClassName);

    public static Course ToModel(this Proto.CourseReply c) =>
        new(c.Id, c.Code, c.Name, c.Credits, c.Semester);

    public static Enrollment ToModel(this Proto.EnrollmentReply e) =>
        new(e.Id, e.StudentId, e.CourseId, e.Semester, (EnrollmentStatus)(int)e.Status);
}
