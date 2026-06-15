namespace ProCureLite.Models.Request
{
    public class UpdateVendorStatusRequest
    {
        public int VendorId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? RejectionReason { get; set; }
        public string ChangedBy { get; set; } = string.Empty;
    }

    public class CreateFinanceUserRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class DeactivateUserRequest
    {
        public int UserId { get; set; }
        public string ChangedBy { get; set; } = string.Empty;
    }

    public class GetAuditLogsRequest
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Action { get; set; }
        public string? TableName { get; set; }
    }
}