using Dapper;
using ProCureLite.Data;
using ProCureLite.Repositories.Interfaces;

namespace ProCureLite.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly DbConnectionFactory _db;

        public DashboardRepository(DbConnectionFactory db)
        {
            _db = db;
        }

        public async Task<dynamic> GetDashboardSummaryAsync()
        {
            using var connection = _db.CreateConnection();

            var multi = await connection.QueryMultipleAsync(
                "sp_GetDashboardSummary",
                commandType: System.Data.CommandType.StoredProcedure);

            var invoiceSummary = await multi.ReadFirstOrDefaultAsync<dynamic>();
            var vendorSummary = await multi.ReadFirstOrDefaultAsync<dynamic>();
            var recentInvoices = (await multi.ReadAsync<dynamic>()).ToList();
            var stagingSummary = await multi.ReadFirstOrDefaultAsync<dynamic>();

            return new
            {
                InvoiceSummary = invoiceSummary,
                VendorSummary = vendorSummary,
                RecentInvoices = recentInvoices,
                StagingSummary = stagingSummary
            };
        }
    }
}