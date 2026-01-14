using PRN222.Domain.Entity;

public class Course
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int DepartmentId { get; set; }
    public int SemesterId { get; set; }
    public bool IsActive { get; set; }

    public Semester Semester { get; set; } = null!;
    public ICollection<StudentGroup> StudentGroups { get; set; } = new List<StudentGroup>();
    public ICollection<Council> Councils { get; set; } = new List<Council>();

    // THÊM DÒNG NÀY
    public ICollection<Topic> Topics { get; set; } = new List<Topic>();
}
