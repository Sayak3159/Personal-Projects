namespace ProCureLite.Models.Response
{
    public class SubmitInvoiceResponse
    {
        public string Result { get; set; } = string.Empty;
        public int? InvoiceId { get; set; }
        public int? StagingInvoiceId { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class ReviewInvoiceResponse
    {
        public int InvoiceId { get; set; }
        public string NewStatus { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}