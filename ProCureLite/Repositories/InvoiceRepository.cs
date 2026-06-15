using Dapper;
using ProCureLite.Data;
using ProCureLite.Models.Request;
using ProCureLite.Models.Response;
using ProCureLite.Repositories.Interfaces;

namespace ProCureLite.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly DbConnectionFactory _db;

        public InvoiceRepository(DbConnectionFactory db)
        {
            _db = db;
        }


        public async Task<SubmitInvoiceResponse> SubmitInvoiceAsync(SubmitInvoiceRequest request)
        {
            using var connection = _db.CreateConnection();

            var lineItemsJson = System.Text.Json.JsonSerializer.Serialize(request.LineItems);

            var parameters = new DynamicParameters();
           

            parameters.Add("@VendorId", request.VendorId);
            parameters.Add("@InvoiceNo", request.InvoiceNo);
            parameters.Add("@InvoiceDate", request.InvoiceDate);
            parameters.Add("@Amount", request.Amount);
            parameters.Add("@LineItemsJson", lineItemsJson);
            parameters.Add("@ChangedBy", request.ChangedBy);  // ← add this

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "sp_SubmitInvoice",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);

            return new SubmitInvoiceResponse
            {
                Result = result?.Result ?? "ERROR",
                InvoiceId = result?.InvoiceId,
                StagingInvoiceId = result?.StagingInvoiceId,
                Message = result?.Message ?? "Something went wrong."
            };
        }

        public async Task<IEnumerable<dynamic>> GetVendorInvoicesAsync(int vendorId)
        {
            using var connection = _db.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@VendorId", vendorId);

            return await connection.QueryAsync<dynamic>(
                "sp_GetVendorInvoices",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<ReviewInvoiceResponse> ReviewInvoiceAsync(ReviewInvoiceRequest request)
        {
            using var connection = _db.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@InvoiceId", request.InvoiceId);
            parameters.Add("@Action", request.Action);
            parameters.Add("@ReviewedBy", request.ReviewedBy);
            parameters.Add("@RejectionReason", request.RejectionReason);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "sp_ReviewInvoice",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);

            return new ReviewInvoiceResponse
            {
                InvoiceId = request.InvoiceId,
                NewStatus = result?.NewStatus ?? "",
                Message = result?.Message ?? "Something went wrong."
            };
        }
    }
}