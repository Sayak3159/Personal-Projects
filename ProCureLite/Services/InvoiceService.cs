using ProCureLite.Models.Request;
using ProCureLite.Models.Response;
using ProCureLite.Repositories.Interfaces;
using ProCureLite.Services.Interfaces;

namespace ProCureLite.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;

        public InvoiceService(IInvoiceRepository invoiceRepository)
        {
            _invoiceRepository = invoiceRepository;
        }

        public async Task<ApiResponse<SubmitInvoiceResponse>> SubmitInvoiceAsync(SubmitInvoiceRequest request)
        {
            var result = await _invoiceRepository.SubmitInvoiceAsync(request);

            if (result.Result == "ERROR")
                return ApiResponse<SubmitInvoiceResponse>.Fail(result.Message);

            if (result.Result == "DUPLICATE")
                return ApiResponse<SubmitInvoiceResponse>.Fail(result.Message);

            return ApiResponse<SubmitInvoiceResponse>.Ok(result, result.Message);
        }
        public async Task<ApiResponse<IEnumerable<dynamic>>> GetVendorInvoicesAsync(int vendorId)
        {
            var result = await _invoiceRepository.GetVendorInvoicesAsync(vendorId);
            return ApiResponse<IEnumerable<dynamic>>.Ok(result);
        }

        public async Task<ApiResponse<ReviewInvoiceResponse>> ReviewInvoiceAsync(ReviewInvoiceRequest request)
        {
            var result = await _invoiceRepository.ReviewInvoiceAsync(request);

            if (string.IsNullOrEmpty(result.NewStatus))
                return ApiResponse<ReviewInvoiceResponse>.Fail(result.Message);

            return ApiResponse<ReviewInvoiceResponse>.Ok(result, result.Message);
        }
    }
}