using ProCureLite.Models.Response;
using ProCureLite.Repositories.Interfaces;
using ProCureLite.Services.Interfaces;

namespace ProCureLite.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<ApiResponse<dynamic>> GetDashboardSummaryAsync()
        {
            var result = await _dashboardRepository.GetDashboardSummaryAsync();
            return ApiResponse<dynamic>.Ok(result);
        }
    }
}