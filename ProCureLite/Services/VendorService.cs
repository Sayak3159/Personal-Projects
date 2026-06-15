using ProCureLite.Helpers;
using ProCureLite.Models.Request;
using ProCureLite.Models.Response;
using ProCureLite.Repositories.Interfaces;
using ProCureLite.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;

namespace ProCureLite.Services
{
    public class VendorService : IVendorService
    {
        private readonly IVendorRepository _vendorRepository;
        private readonly JwtHelper _jwtHelper;

        public VendorService(IVendorRepository vendorRepository, JwtHelper jwtHelper)
        {
            _vendorRepository = vendorRepository;
            _jwtHelper = jwtHelper;
        }

        public async Task<ApiResponse<VendorRegisterResponse>> RegisterVendorAsync(VendorRegisterRequest request)
        {
            var result = await _vendorRepository.RegisterVendorAsync(request);

            if (result.VendorId == 0)
                return ApiResponse<VendorRegisterResponse>.Fail(result.Message);

            return ApiResponse<VendorRegisterResponse>.Ok(result, result.Message);
        }

        public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var result = await _vendorRepository.LoginAsync(request);

            if (result == null || result.Result == "ERROR")
                return ApiResponse<LoginResponse>.Fail(
                    result?.Message ?? "Invalid credentials.");

            var token = _jwtHelper.GenerateToken(
                (int)result.UserId,
                (string)result.Email,
                (string)result.Role);

            return ApiResponse<LoginResponse>.Ok(new LoginResponse
            {
                Token = token,
                Role = result.Role,
                UserId = (int)result.UserId,
                Email = result.Email
            }, "Login successful.");
        }
    }
}