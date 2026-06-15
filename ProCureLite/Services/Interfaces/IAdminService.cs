using ProCureLite.Models.Request;
using ProCureLite.Models.Response;

namespace ProCureLite.Services.Interfaces
{
    public interface IAdminService
    {
        Task<ApiResponse<IEnumerable<VendorListResponse>>> GetAllVendorsAsync(string? status);
        Task<ApiResponse<dynamic>> UpdateVendorStatusAsync(UpdateVendorStatusRequest request);
        Task<ApiResponse<IEnumerable<UserListResponse>>> GetAllUsersAsync();
        Task<ApiResponse<dynamic>> CreateFinanceUserAsync(CreateFinanceUserRequest request);
        Task<ApiResponse<dynamic>> DeactivateUserAsync(DeactivateUserRequest request);
        Task<ApiResponse<IEnumerable<AuditLogResponse>>> GetAuditLogsAsync(GetAuditLogsRequest request);
    }
}