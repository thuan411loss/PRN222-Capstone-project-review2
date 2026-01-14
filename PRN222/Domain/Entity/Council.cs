namespace PRN222.Domain.Entity
{
    public class Council
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int CourseId { get; set; }
        public int DepartmentId { get; set; }
        public int MaxSlots { get; set; }
        public int SemesterId { get; set; }

        public Course Course { get; set; } = null!;
        public Semester Semester { get; set; } = null!;
        public ICollection<CouncilMember> Members { get; set; } = new List<CouncilMember>();
        public ICollection<DefenseSlot> Slots { get; set; } = new List<DefenseSlot>();
    }
}
