using Dapper;
using ProCureLite.Data;
using ProCureLite.Models.Request;
using ProCureLite.Models.Response;
using ProCureLite.Repositories.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace ProCureLite.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly DbConnectionFactory _db;

        public AdminRepository(DbConnectionFactory db)
        {
            _db = db;
        }

        public async Task<IEnumerable<VendorListResponse>> GetAllVendorsAsync(string? status)
        {
            using var connection = _db.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Status", status);

            return await connection.QueryAsync<VendorListResponse>(
                "sp_GetAllVendors",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<dynamic> UpdateVendorStatusAsync(UpdateVendorStatusRequest request)
        {
            using var connection = _db.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@VendorId", request.VendorId);
            parameters.Add("@Status", request.Status);
            parameters.Add("@RejectionReason", request.RejectionReason);
            parameters.Add("@ChangedBy", request.ChangedBy);

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "sp_UpdateVendorStatus",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<UserListResponse>> GetAllUsersAsync()
        {
            using var connection = _db.CreateConnection();

            return await connection.QueryAsync<UserListResponse>(
                "sp_GetAllUsers",
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<dynamic> CreateFinanceUserAsync(CreateFinanceUserRequest request)
        {
            using var connection = _db.CreateConnection();

            var passwordHash = HashPassword(request.Password);

            var parameters = new DynamicParameters();
            parameters.Add("@Email", request.Email);
            parameters.Add("@PasswordHash", passwordHash);

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "sp_CreateFinanceUser",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<dynamic> DeactivateUserAsync(DeactivateUserRequest request)
        {
            using var connection = _db.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@ChangedBy", request.ChangedBy);

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "sp_DeactivateUser",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<AuditLogResponse>> GetAuditLogsAsync(GetAuditLogsRequest request)
        {
            using var connection = _db.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@FromDate", request.FromDate);
            parameters.Add("@ToDate", request.ToDate);
            parameters.Add("@Action", request.Action);
            parameters.Add("@TableName", request.TableName);

            return await connection.QueryAsync<AuditLogResponse>(
                "sp_GetAuditLogs",
                parameters,
                commandType: System.Data.CommandType.StoredProcedure);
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