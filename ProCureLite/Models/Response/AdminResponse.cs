namespace ProCureLite.Models.Response
{
    public class VendorListResponse
    {
        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? RejectionReason { get; set; }
        public int TotalInvoices { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class UserListResponse
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string? VendorName { get; set; }
        public string? VendorStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AuditLogResponse
    {
        public int AuditId { get; set; }
        public string TableName { get; set; } = string.Empty;
        public int RecordId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? OldStatus { get; set; }
        public string? NewStatus { get; set; }
        public string ChangedBy { get; set; } = string.Empty;
        public DateTime ChangedAt { get; set; }
        public string? Remarks { get; set; }
    }
}