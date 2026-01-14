namespace PRN222.Domain.Entity
{
    public class Semester
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime RegistrationDeadline { get; set; }
        public DateTime SlotDeadline { get; set; }
        public DateTime GradingDeadline { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
