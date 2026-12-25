using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using XTECH_FRONTEND.Model;

namespace XTECH_FRONTEND.Services.DriverProfile
{
    public class DriverProfileService : IDriverProfileService
    {
        public const int SessionDays = 30;
        private readonly string? _connectionString;
        private readonly ILogger<DriverProfileService> _logger;

        public DriverProfileService(IConfiguration configuration, ILogger<DriverProfileService> logger)
        {
            _connectionString = configuration["DataBaseConfig:SqlServer:ConnectionString"];
            _logger = logger;
        }

        public static string NormalizePlate(string? plate)
        {
            if (string.IsNullOrWhiteSpace(plate)) return string.Empty;
            var chars = plate.Trim().ToUpperInvariant().Where(ch => char.IsLetterOrDigit(ch) || ch == '/').ToArray();
            return new string(chars);
        }

        public static string NormalizePhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return string.Empty;
            return new string(phone.Where(char.IsDigit).ToArray());
        }

        public async Task<bool> ExistsAsync(string plateNumber)
        {
            var plate = NormalizePlate(plateNumber);
            if (plate.Length == 0 || string.IsNullOrWhiteSpace(_connectionString)) return false;

            try
            {
                await using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                await using var cmd = new SqlCommand("SELECT TOP 1 1 FROM dbo.FeDriverProfile WHERE PlateNumber = @Plate", connection);
                cmd.Parameters.AddWithValue("@Plate", plate);
                var value = await cmd.ExecuteScalarAsync();
                return value != null && value != DBNull.Value;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Kiểm tra hồ sơ tài xế lỗi");
                return false;
            }
        }

        public async Task<DriverProfileDto?> GetBySessionAsync(string sessionToken)
        {
            if (string.IsNullOrWhiteSpace(sessionToken) || string.IsNullOrWhiteSpace(_connectionString)) return null;
            var hash = HashToken(sessionToken);

            try
            {
                await using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                await using var cmd = new SqlCommand(@"
SELECT TOP 1 PlateNumber, PhoneNumber, CustomerNames, DriverName, Note
FROM dbo.FeDriverProfile
WHERE SessionTokenHash = @Hash AND SessionExpiresAt > GETDATE()", connection);
                cmd.Parameters.AddWithValue("@Hash", hash);
                await using var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync()) return null;
                return ReadProfile(reader);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Đọc session tài xế lỗi");
                return null;
            }
        }

        public async Task<(bool Ok, string Token, DriverProfileDto? Profile)> LoginAsync(string plateNumber, string phoneNumber)
        {
            var plate = NormalizePlate(plateNumber);
            var phone = NormalizePhone(phoneNumber);
            if (plate.Length == 0 || phone.Length == 0 || string.IsNullOrWhiteSpace(_connectionString))
                return (false, string.Empty, null);

            try
            {
                await using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                await using var cmd = new SqlCommand(@"
SELECT TOP 1 PlateNumber, PhoneNumber, CustomerNames, DriverName, Note
FROM dbo.FeDriverProfile
WHERE PlateNumber = @Plate AND PhoneNumber = @Phone", connection);
                cmd.Parameters.AddWithValue("@Plate", plate);
                cmd.Parameters.AddWithValue("@Phone", phone);
                await using var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync()) return (false, string.Empty, null);
                var profile = ReadProfile(reader);
                await reader.CloseAsync();

                var token = NewToken();
                await SaveSessionAsync(connection, plate, token);
                return (true, token, profile);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Đăng nhập hồ sơ tài xế lỗi");
                return (false, string.Empty, null);
            }
        }

        public async Task<(bool Ok, string Message, string? Token, DriverProfileDto? Profile)> SaveAsync(DriverProfileSaveRequest request, bool createIfMissing)
        {
            var plate = NormalizePlate(request.PlateNumber);
            var phone = NormalizePhone(request.PhoneNumber);
            var names = (request.Name ?? string.Empty).Trim();
            if (plate.Length == 0 || phone.Length == 0 || names.Length == 0)
                return (false, "Thiếu biển số, số điện thoại hoặc mã khách hàng.", null, null);
            if (string.IsNullOrWhiteSpace(_connectionString))
                return (false, "Chưa cấu hình SQL Server.", null, null);

            var driverName = (request.GPLX ?? string.Empty).Trim();
            var note = (request.Camp ?? string.Empty).Trim();

            try
            {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string? existingPhone = null;
            await using (var find = new SqlCommand("SELECT TOP 1 PhoneNumber FROM dbo.FeDriverProfile WHERE PlateNumber = @Plate", connection))
            {
                find.Parameters.AddWithValue("@Plate", plate);
                var value = await find.ExecuteScalarAsync();
                if (value != null && value != DBNull.Value) existingPhone = Convert.ToString(value);
            }

            if (existingPhone == null)
            {
                if (!createIfMissing)
                    return (false, "Biển số chưa được lưu.", null, null);

                await using var insert = new SqlCommand(@"
INSERT INTO dbo.FeDriverProfile (PlateNumber, PhoneNumber, CustomerNames, DriverName, Note)
VALUES (@Plate, @Phone, @Names, @Driver, @Note)", connection);
                insert.Parameters.AddWithValue("@Plate", plate);
                insert.Parameters.AddWithValue("@Phone", phone);
                insert.Parameters.AddWithValue("@Names", names);
                insert.Parameters.AddWithValue("@Driver", string.IsNullOrEmpty(driverName) ? DBNull.Value : driverName);
                insert.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(note) ? DBNull.Value : note);
                await insert.ExecuteNonQueryAsync();
            }
            else if (!string.Equals(NormalizePhone(existingPhone), phone, StringComparison.Ordinal))
            {
                return (false, "Biển số đã được lưu với số điện thoại khác.", null, null);
            }
            else
            {
                await using var update = new SqlCommand(@"
UPDATE dbo.FeDriverProfile
SET CustomerNames = @Names, DriverName = @Driver, Note = @Note, UpdatedAt = GETDATE()
WHERE PlateNumber = @Plate AND PhoneNumber = @Phone", connection);
                update.Parameters.AddWithValue("@Plate", plate);
                update.Parameters.AddWithValue("@Phone", phone);
                update.Parameters.AddWithValue("@Names", names);
                update.Parameters.AddWithValue("@Driver", string.IsNullOrEmpty(driverName) ? DBNull.Value : driverName);
                update.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(note) ? DBNull.Value : note);
                await update.ExecuteNonQueryAsync();
            }

            var token = NewToken();
            await SaveSessionAsync(connection, plate, token);
            return (true, "Đã lưu thông tin tài xế.", token, new DriverProfileDto
            {
                PlateNumber = plate,
                PhoneNumber = phone,
                CustomerNames = names,
                DriverName = driverName,
                Note = note
            });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Lưu hồ sơ tài xế lỗi");
                return (false, "Chưa lưu được thông tin tài xế.", null, null);
            }
        }

        public async Task LogoutAsync(string sessionToken)
        {
            if (string.IsNullOrWhiteSpace(sessionToken) || string.IsNullOrWhiteSpace(_connectionString)) return;
            try
            {
                await using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();
                await using var cmd = new SqlCommand(@"
UPDATE dbo.FeDriverProfile
SET SessionTokenHash = NULL, SessionExpiresAt = NULL, UpdatedAt = GETDATE()
WHERE SessionTokenHash = @Hash", connection);
                cmd.Parameters.AddWithValue("@Hash", HashToken(sessionToken));
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Đăng xuất hồ sơ tài xế lỗi");
            }
        }

        private static async Task SaveSessionAsync(SqlConnection connection, string plate, string token)
        {
            await using var cmd = new SqlCommand(@"
UPDATE dbo.FeDriverProfile
SET SessionTokenHash = @Hash,
    SessionExpiresAt = DATEADD(DAY, @Days, GETDATE()),
    LastLoginAt = GETDATE(),
    UpdatedAt = GETDATE()
WHERE PlateNumber = @Plate", connection);
            cmd.Parameters.AddWithValue("@Hash", HashToken(token));
            cmd.Parameters.AddWithValue("@Days", SessionDays);
            cmd.Parameters.AddWithValue("@Plate", plate);
            await cmd.ExecuteNonQueryAsync();
        }

        private static DriverProfileDto ReadProfile(SqlDataReader reader)
        {
            return new DriverProfileDto
            {
                PlateNumber = reader["PlateNumber"]?.ToString() ?? "",
                PhoneNumber = reader["PhoneNumber"]?.ToString() ?? "",
                CustomerNames = reader["CustomerNames"]?.ToString() ?? "",
                DriverName = reader["DriverName"] == DBNull.Value ? "" : reader["DriverName"]?.ToString() ?? "",
                Note = reader["Note"] == DBNull.Value ? "" : reader["Note"]?.ToString() ?? ""
            };
        }

        private static string NewToken()
        {
            return Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        }

        private static string HashToken(string token)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(bytes);
        }
    }
}
