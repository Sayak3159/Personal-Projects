using ProCureLite.Models.Request;
using ProCureLite.Models.Response;

namespace ProCureLite.Services.Interfaces
{
    public interface IInvoiceService
    {
        Task<ApiResponse<SubmitInvoiceResponse>> SubmitInvoiceAsync(SubmitInvoiceRequest request);
        Task<ApiResponse<ReviewInvoiceResponse>> ReviewInvoiceAsync(ReviewInvoiceRequest request);

        Task<ApiResponse<IEnumerable<dynamic>>> GetVendorInvoicesAsync(int vendorId);
    }
}