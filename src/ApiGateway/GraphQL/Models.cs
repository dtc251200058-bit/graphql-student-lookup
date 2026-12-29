namespace ApiGateway.GraphQL;

public enum EnrollmentStatus
{
    Enrolled = 1,
    Completed = 2,
    Dropped = 3
}

public record Student(int Id, string Code, string FullName, string Email, string ClassName);

public record Course(int Id, string Code, string Name, int Credits, string Semester);

public record Enrollment(int Id, int StudentId, int CourseId, string Semester, EnrollmentStatus Status);
