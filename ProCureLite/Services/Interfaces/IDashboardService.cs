using ProCureLite.Models.Response;

namespace ProCureLite.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<ApiResponse<dynamic>> GetDashboardSummaryAsync();
    }
}