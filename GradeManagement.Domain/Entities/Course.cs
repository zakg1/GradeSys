namespace GradeManagement.Domain.Entities
{
    public class Course
    {
        public string CourseId { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string InstructorId { get; set; } = null!;

        public ICollection<GradeEntry> GradeEntries { get; set; } = new List<GradeEntry>();
    }
}
