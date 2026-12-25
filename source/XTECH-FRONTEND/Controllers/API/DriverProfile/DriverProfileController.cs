using Microsoft.AspNetCore.Mvc;
using XTECH_FRONTEND.Model;
using XTECH_FRONTEND.Services.DriverProfile;

namespace XTECH_FRONTEND.Controllers.API.DriverProfile
{
    [ApiController]
    [Route("api/driver-profile")]
    public class DriverProfileController : ControllerBase
    {
        public const string CookieName = "fe_driver_session";
        private readonly IDriverProfileService _profiles;

        public DriverProfileController(IDriverProfileService profiles)
        {
            _profiles = profiles;
        }

        [HttpGet("session")]
        public async Task<ActionResult<DriverProfileResponse>> Session()
        {
            var token = Request.Cookies[CookieName];
            var profile = string.IsNullOrWhiteSpace(token) ? null : await _profiles.GetBySessionAsync(token);
            if (profile == null)
            {
                return Ok(new DriverProfileResponse { Success = false, Message = "Chưa đăng nhập" });
            }

            return Ok(new DriverProfileResponse { Success = true, Exists = true, Profile = profile });
        }

        [HttpGet("exists")]
        public async Task<ActionResult<DriverProfileResponse>> Exists([FromQuery] string plateNumber)
        {
            var exists = await _profiles.ExistsAsync(plateNumber ?? string.Empty);
            return Ok(new DriverProfileResponse { Success = true, Exists = exists });
        }

        [HttpPost("login")]
        public async Task<ActionResult<DriverProfileResponse>> Login([FromBody] DriverLoginRequest request)
        {
            var (ok, token, profile) = await _profiles.LoginAsync(request?.PlateNumber ?? "", request?.PhoneNumber ?? "");
            if (!ok || profile == null)
            {
                return Ok(new DriverProfileResponse
                {
                    Success = false,
                    Message = "Biển số hoặc số điện thoại không đúng."
                });
            }

            WriteCookie(token);
            return Ok(new DriverProfileResponse { Success = true, Exists = true, Profile = profile, Message = "Đăng nhập thành công." });
        }

        [HttpPost("save")]
        public async Task<ActionResult<DriverProfileResponse>> Save([FromBody] DriverProfileSaveRequest request)
        {
            var exists = await _profiles.ExistsAsync(request?.PlateNumber ?? "");
            var (ok, message, token, profile) = await _profiles.SaveAsync(request ?? new DriverProfileSaveRequest(), createIfMissing: !exists);
            if (!ok || profile == null || string.IsNullOrWhiteSpace(token))
            {
                return Ok(new DriverProfileResponse { Success = false, Exists = exists, Message = message });
            }

            WriteCookie(token);
            return Ok(new DriverProfileResponse { Success = true, Exists = true, Profile = profile, Message = message });
        }

        [HttpPost("logout")]
        public async Task<ActionResult<DriverProfileResponse>> Logout()
        {
            var token = Request.Cookies[CookieName];
            if (!string.IsNullOrWhiteSpace(token))
                await _profiles.LogoutAsync(token);

            Response.Cookies.Delete(CookieName, new CookieOptions { Path = "/" });
            return Ok(new DriverProfileResponse { Success = true, Message = "Đã đăng xuất." });
        }

        private void WriteCookie(string token)
        {
            Response.Cookies.Append(CookieName, token, new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.Now.AddDays(DriverProfileService.SessionDays),
                Path = "/",
                IsEssential = true
            });
        }
    }
}
