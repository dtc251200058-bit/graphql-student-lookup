namespace StudentService.Data;

public class Student
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public required string ClassName { get; set; }
}