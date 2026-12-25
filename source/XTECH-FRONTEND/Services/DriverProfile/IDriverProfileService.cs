using XTECH_FRONTEND.Model;

namespace XTECH_FRONTEND.Services.DriverProfile
{
    public interface IDriverProfileService
    {
        Task<bool> ExistsAsync(string plateNumber);
        Task<DriverProfileDto?> GetBySessionAsync(string sessionToken);
        Task<(bool Ok, string Token, DriverProfileDto? Profile)> LoginAsync(string plateNumber, string phoneNumber);
        Task<(bool Ok, string Message, string? Token, DriverProfileDto? Profile)> SaveAsync(DriverProfileSaveRequest request, bool createIfMissing);
        Task LogoutAsync(string sessionToken);
    }
}
