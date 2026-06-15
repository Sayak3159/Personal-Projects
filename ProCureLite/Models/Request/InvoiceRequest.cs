namespace ProCureLite.Models.Request
{
    public class SubmitInvoiceRequest
    {
        public int VendorId { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public decimal Amount { get; set; }
        public object LineItems { get; set; } = new();
        public string ChangedBy { get; set; } = string.Empty;  
    }

    public class ReviewInvoiceRequest
    {
        public int InvoiceId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string ReviewedBy { get; set; } = string.Empty;
        public string? RejectionReason { get; set; }
    }
}