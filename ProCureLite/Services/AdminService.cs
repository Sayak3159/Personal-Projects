using ProCureLite.Models.Request;
using ProCureLite.Models.Response;
using ProCureLite.Repositories.Interfaces;
using ProCureLite.Services.Interfaces;

namespace ProCureLite.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepository;

        public AdminService(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public async Task<ApiResponse<IEnumerable<VendorListResponse>>> GetAllVendorsAsync(string? status)
        {
            var result = await _adminRepository.GetAllVendorsAsync(status);
            return ApiResponse<IEnumerable<VendorListResponse>>.Ok(result);
        }

        public async Task<ApiResponse<dynamic>> UpdateVendorStatusAsync(UpdateVendorStatusRequest request)
        {
            var result = await _adminRepository.UpdateVendorStatusAsync(request);
            if (result?.Result == "ERROR")
                return ApiResponse<dynamic>.Fail(result.Message);
            return ApiResponse<dynamic>.Ok(result, "Vendor status updated successfully.");
        }

        public async Task<ApiResponse<IEnumerable<UserListResponse>>> GetAllUsersAsync()
        {
            var result = await _adminRepository.GetAllUsersAsync();
            return ApiResponse<IEnumerable<UserListResponse>>.Ok(result);
        }

        public async Task<ApiResponse<dynamic>> CreateFinanceUserAsync(CreateFinanceUserRequest request)
        {
            var result = await _adminRepository.CreateFinanceUserAsync(request);
            if (result?.Result == "ERROR")
                return ApiResponse<dynamic>.Fail(result.Message);
            return ApiResponse<dynamic>.Ok(result, "Finance user created successfully.");
        }

        public async Task<ApiResponse<dynamic>> DeactivateUserAsync(DeactivateUserRequest request)
        {
            var result = await _adminRepository.DeactivateUserAsync(request);
            if (result?.Result == "ERROR")
                return ApiResponse<dynamic>.Fail(result.Message);
            return ApiResponse<dynamic>.Ok(result, "User deactivated successfully.");
        }

        public async Task<ApiResponse<IEnumerable<AuditLogResponse>>> GetAuditLogsAsync(GetAuditLogsRequest request)
        {
            var result = await _adminRepository.GetAuditLogsAsync(request);
            return ApiResponse<IEnumerable<AuditLogResponse>>.Ok(result);
        }
    }
}