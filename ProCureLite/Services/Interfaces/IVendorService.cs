using ProCureLite.Models.Request;
using ProCureLite.Models.Response;

namespace ProCureLite.Services.Interfaces
{
    public interface IVendorService
    {
        Task<ApiResponse<VendorRegisterResponse>> RegisterVendorAsync(VendorRegisterRequest request);
        Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);
    }
}