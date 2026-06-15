using ProCureLite.Models.Request;
using ProCureLite.Models.Response;

namespace ProCureLite.Repositories.Interfaces
{
    public interface IVendorRepository
    {
        Task<VendorRegisterResponse> RegisterVendorAsync(VendorRegisterRequest request);
        Task<dynamic> LoginAsync(LoginRequest request);
    }
}