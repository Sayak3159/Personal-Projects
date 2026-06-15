using Dapper;
using ProCureLite.Data;
using ProCureLite.Models.Request;
using ProCureLite.Models.Response;
using ProCureLite.Repositories.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace ProCureLite.Repositories
{
    public class VendorRepository : IVendorRepository
    {
        private readonly DbConnectionFactory _db;

        public VendorRepository(DbConnectionFactory db)
        {
            _db = db;
        }

        public async Task<VendorRegisterResponse> RegisterVendorAsync(VendorRegisterRequest request)
        {
            using var connection = _db.CreateConnection();

            var passwordHash = HashPassword(request.Password);

            var parameters = new DynamicParameters();
            parameters.Add("@VendorName", request.VendorName);
            parameters.Add("@Email", request.Email);
            parameters.Add("@Phone", request.Phone);
            parameters.Add("@PasswordHash", passwordHash);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "sp_RegisterVendor",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);

            return new VendorRegisterResponse
            {
                VendorId = result?.VendorId ?? 0,
                UserId = result?.UserId ?? 0,
                Message = result?.Message ?? "Something went wrong."
            };
        }

        public async Task<dynamic> LoginAsync(LoginRequest request)
        {
            using var connection = _db.CreateConnection();

            var passwordHash = HashPassword(request.Password);

            var parameters = new DynamicParameters();
            parameters.Add("@Email", request.Email);
            parameters.Add("@PasswordHash", passwordHash);

            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "sp_Login",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);

            return result;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}