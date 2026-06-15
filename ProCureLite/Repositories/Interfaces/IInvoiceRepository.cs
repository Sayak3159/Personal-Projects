using ProCureLite.Models.Request;
using ProCureLite.Models.Response;

namespace ProCureLite.Repositories.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<SubmitInvoiceResponse> SubmitInvoiceAsync(SubmitInvoiceRequest request);
        Task<ReviewInvoiceResponse> ReviewInvoiceAsync(ReviewInvoiceRequest request);
        Task<IEnumerable<dynamic>> GetVendorInvoicesAsync(int vendorId);
    }
}