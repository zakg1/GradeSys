namespace GradeManagement.Domain.Entities
{
    public class GradeLock
    {
        public string LockId { get; set; } = null!;
        public string CourseId { get; set; } = null!;
        public string LockedBy { get; set; } = null!;
        public DateTime LockedAt { get; set; } = DateTime.UtcNow;
        public string LockToken { get; set; } = null!;
        public string? UnlockRequestId { get; set; }
    }
}
