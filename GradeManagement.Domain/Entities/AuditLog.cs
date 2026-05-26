namespace GradeManagement.Domain.Entities
{
    public class AuditLog
    {
        public string LogId { get; set; } = null!;
        public string EntityType { get; set; } = null!;
        public string EntityId { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string Actor { get; set; } = null!;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Details { get; set; } = null!;
    }
}
