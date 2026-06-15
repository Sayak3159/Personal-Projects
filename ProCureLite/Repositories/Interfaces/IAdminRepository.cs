using ProCureLite.Models.Request;
using ProCureLite.Models.Response;

namespace ProCureLite.Repositories.Interfaces
{
    public interface IAdminRepository
    {
        Task<IEnumerable<VendorListResponse>> GetAllVendorsAsync(string? status);
        Task<dynamic> UpdateVendorStatusAsync(UpdateVendorStatusRequest request);
        Task<IEnumerable<UserListResponse>> GetAllUsersAsync();
        Task<dynamic> CreateFinanceUserAsync(CreateFinanceUserRequest request);
        Task<dynamic> DeactivateUserAsync(DeactivateUserRequest request);
        Task<IEnumerable<AuditLogResponse>> GetAuditLogsAsync(GetAuditLogsRequest request);
    }
}