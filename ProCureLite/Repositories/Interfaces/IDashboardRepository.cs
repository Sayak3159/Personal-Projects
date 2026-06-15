namespace ProCureLite.Repositories.Interfaces
{
    public interface IDashboardRepository
    {
        Task<dynamic> GetDashboardSummaryAsync();
    }
}