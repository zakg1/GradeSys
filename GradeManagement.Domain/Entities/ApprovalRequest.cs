namespace GradeManagement.Domain.Entities
{
    public class ApprovalRequest
    {
        public string RequestId { get; set; } = null!;
        public string RequesterId { get; set; } = null!;
        public string ApproverId { get; set; } = null!;
        public string Status { get; set; } = "PENDING"; // PENDING / APPROVED / REJECTED
        public string Signature { get; set; } = null!;
    }
}
