using System.ComponentModel.DataAnnotations;

namespace PRN222.ViewModels
{
    public class CreateSemesterViewModel
    {
        [Required]
        public string Name { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime RegistrationDeadline { get; set; }
        public DateTime SlotDeadline { get; set; }
        public DateTime GradingDeadline { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCourseViewModel
    {
        [Required]
        public string Code { get; set; } = null!;
        [Required]
        public string Name { get; set; } = null!;
        public int DepartmentId { get; set; }
        public int SemesterId { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCouncilViewModel
    {
        [Required]
        public string Name { get; set; } = null!;
        public int CourseId { get; set; }
        public int DepartmentId { get; set; }
        public int MaxSlots { get; set; }
        public int SemesterId { get; set; }
    }

    public class AddCouncilMemberViewModel
    {
        public int CouncilId { get; set; }
        public int UserId { get; set; }
        public string Role { get; set; } = null!; // Chairman, Secretary, Member
    }
}
