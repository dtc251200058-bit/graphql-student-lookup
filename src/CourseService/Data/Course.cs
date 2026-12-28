namespace CourseService.Data;

public class Course
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public int Credits { get; set; }
    public required string Semester { get; set; }
}
