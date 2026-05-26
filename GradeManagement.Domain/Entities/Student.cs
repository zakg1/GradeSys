namespace GradeManagement.Domain.Entities
{
    public class Student
    {
        public string StudentId { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Program { get; set; } = null!;

        public ICollection<GradeEntry> GradeEntries { get; set; } = new List<GradeEntry>();
    }
}
