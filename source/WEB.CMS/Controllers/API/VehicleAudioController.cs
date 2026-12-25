using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Utilities;
using Utilities.Contants;
using WEB.CMS.Common;
using WEB.CMS.Services.VehicleActivityLog;

namespace WEB.CMS.Controllers.API
{
    /// <summary>
    /// Endpoint nhận file audio từ n8n (sau TTS) — lưu local CMS.
    /// n8n gọi URL trong field link_receiver_audio của message queue.
    /// audio_type: 1 = gọi cân (AudioPath), 2 = gọi máng (AudioPathMang).
    /// </summary>
    [ApiController]
    [AllowAnonymous]
    [Route("api/vehicleaudio")]
    public class VehicleAudioController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly VehicleActivityLogService _activityLog;

        public VehicleAudioController(
            IWebHostEnvironment env,
            IConfiguration configuration,
            VehicleActivityLogService activityLog = null)
        {
            _env = env;
            _configuration = configuration;
            _activityLog = activityLog;
        }

        /// <summary>
        /// form-data: booking_id, file, audio_type (1 scale / 2 trough; mặc định 1),
        /// location_type (form/query hoặc RegistrationConsumer:LocationType trong appsettings).
        /// </summary>
        [HttpPost("upload-audio")]
        public async Task<IActionResult> UploadAudio(
            [FromForm] int booking_id,
            [FromForm] IFormFile file,
            [FromForm] int? audio_type = null)
        {
            if (file == null || file.Length == 0)
            {
                LogAudioUpload(booking_id, audio_type is 2 ? VehicleAudioTypes.Trough : VehicleAudioTypes.Scale,
                    null, false, "File không hợp lệ / rỗng");
                return BadRequest(new { status = 1, msg = "File không hợp lệ." });
            }

            int resolvedType = audio_type is 2 ? VehicleAudioTypes.Trough : VehicleAudioTypes.Scale;
            string typeName = resolvedType == VehicleAudioTypes.Trough ? "trough" : "scale";

            try
            {
                // Ưu tiên form/query; không có thì RegistrationConsumer:LocationType (appsettings).
                int locationType = ResolveLocationType();
                var connectionString = BranchConnectionResolver.GetConnectionString(_configuration, locationType);
                await using var db = new EntityDataContext(connectionString);

                var booking = await db.VehicleInspections
                    .AsNoTracking()
                    .Where(x => x.Id == booking_id)
                    .Select(x => new { x.Id, x.VehicleNumber, x.RecordNumber })
                    .FirstOrDefaultAsync();

                if (booking == null)
                {
                    var foundIn = await FindBookingOnOtherLocations(booking_id, locationType);
                    var hint = foundIn.Count == 0
                        ? "Không tìm thấy booking."
                        : $"Booking {booking_id} không có trên {LocationName(locationType)}. Có trên: {string.Join(", ", foundIn)}.";
                    return NotFound(new
                    {
                        status = 1,
                        msg = hint,
                        booking_id,
                        audio_type = resolvedType,
                        audio_type_name = typeName,
                        location_type = locationType,
                        found_in = foundIn
                    });
                }

                var vehicleNumber = new string(
                    (booking.VehicleNumber ?? "unknown")
                    .Where(char.IsLetterOrDigit)
                    .ToArray())
                    .ToLowerInvariant();

                int recordNumber = booking.RecordNumber ?? 1;
                string suffix = resolvedType == VehicleAudioTypes.Trough ? "_mang" : "";
                string customFileName = $"audio{booking_id}_{vehicleNumber}_{recordNumber}{suffix}";

                var webRoot = _env.WebRootPath
                    ?? Path.Combine(_env.ContentRootPath, "wwwroot");
                var publicBase = ResolvePublicBaseUrl();

                string? audioUrl = await UpLoadHelper.SaveAudioLocalAsync(
                    file,
                    webRoot,
                    publicBase,
                    customFileName);

                if (string.IsNullOrEmpty(audioUrl))
                {
                    LogAudioUpload(booking_id, resolvedType, booking.VehicleNumber, false, "Upload audio thất bại");
                    return StatusCode(500, new { status = 1, msg = "Upload audio thất bại.", audio_type = resolvedType, audio_type_name = typeName });
                }

                if (resolvedType == VehicleAudioTypes.Trough)
                {
                    await db.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE dbo.VehicleInspection SET AudioPathMang = {audioUrl} WHERE Id = {booking_id}");
                }
                else
                {
                    await db.Database.ExecuteSqlInterpolatedAsync(
                        $"UPDATE dbo.VehicleInspection SET AudioPath = {audioUrl} WHERE Id = {booking_id}");
                }

                db.VehicleAudios.Add(new VehicleAudio
                {
                    PlateNumber = booking.VehicleNumber ?? vehicleNumber,
                    AudioPath = audioUrl,
                    CreatedAt = DateTime.Now
                });

                await db.SaveChangesAsync();

                LogAudioUpload(booking_id, resolvedType, booking.VehicleNumber, true, null, audioUrl);

                return Ok(new
                {
                    status = 0,
                    url = audioUrl,
                    booking_id,
                    audio_type = resolvedType,
                    audio_type_name = typeName,
                    location_type = locationType,
                    location_name = LocationCode(locationType)
                });
            }
            catch (Exception ex)
            {
                _ = Task.Run(() =>
                    LogHelper.InsertLogTelegram(
                        $"UploadAudio ❌ booking={booking_id}, audio_type={resolvedType}, err={ex.Message}")
                );
                LogAudioUpload(booking_id, resolvedType, null, false, ex.Message);

                return StatusCode(500, new
                {
                    status = 1,
                    msg = "Server error.",
                    detail = ex.Message,
                    audio_type = resolvedType,
                    audio_type_name = typeName
                });
            }
        }

        private void LogAudioUpload(int bookingId, int audioType, string plate, bool ok, string error, string url = null)
        {
            if (_activityLog == null) return;
            var isTrough = audioType == VehicleAudioTypes.Trough;
            var label = isTrough ? "máng" : "cân";
            _activityLog.WriteFireAndForget(new VehicleActivityWriteRequest
            {
                Plate = plate,
                VehicleInspectionId = bookingId > 0 ? bookingId : null,
                Action = "AUDIO_UPLOAD",
                Source = "POST /api/vehicleaudio/upload-audio",
                Module = "Loa gọi xe",
                Tone = ok ? "ok" : "bad",
                TitleVi = ok
                    ? $"Loa gọi vào {label} — tạo xong"
                    : $"Loa gọi vào {label} — bị lỗi",
                BodyVi = ok
                    ? $"Đã có tiếng loa {label}. Có thể phát khi gọi xe."
                    : $"Không lưu được tiếng loa {label}." + (string.IsNullOrWhiteSpace(error) ? "" : $" Lý do: {error}"),
                WhatVi = ok ? $"Tạo xong loa gọi {label}" : $"Tạo loa gọi {label} thất bại",
                WhoVi = "Máy tạo âm thanh",
                WhereVi = "Lưu vào hồ sơ xe",
                ButtonVi = "Không — hệ thống tự chạy",
                AudioFactsVi = new List<VehicleActivityAudioFact>
                {
                    new()
                    {
                        Ok = ok,
                        Text = ok
                            ? $"Loa {label}: thành công"
                            : $"Loa {label}: lỗi — {(error ?? "không lưu được file")}"
                    }
                },
                Actor = new VehicleActivityActor { DisplayName = "Máy tạo âm thanh" },
                After = ok ? new { url, audio_type = audioType } : new { error, audio_type = audioType },
                Audio = new { audio_type = audioType, uploaded = ok, url, error }
            });
        }

        /// <summary>
        /// Danh sách booking chưa có audio gọi cân — n8n gọi khi chuyển URL sang be.cargillbinhduong.vn.
        /// </summary>
        [HttpGet("GetListNoAudio")]
        public async Task<IActionResult> GetListNoAudio()
        {
            try
            {
                int locationType = ResolveLocationType();
                var connectionString = BranchConnectionResolver.GetConnectionString(_configuration, locationType);
                await using var db = new EntityDataContext(connectionString);

                var now = DateTime.Now;
                var todayCutoff = new DateTime(now.Year, now.Month, now.Day, 17, 55, 0);

                DateTime fromDate, toDate;
                if (now >= todayCutoff)
                {
                    fromDate = todayCutoff.AddDays(-1);
                    toDate = todayCutoff;
                }
                else
                {
                    fromDate = todayCutoff.AddDays(-2);
                    toDate = todayCutoff.AddDays(-1);
                }

                var list = await db.VehicleInspections
                    .AsNoTracking()
                    .Where(v =>
                        string.IsNullOrEmpty(v.AudioPath) &&
                        v.RegisterDateOnline >= fromDate &&
                        v.RegisterDateOnline < toDate)
                    .OrderByDescending(v => v.RegisterDateOnline)
                    .Select(v => new
                    {
                        v.Id,
                        v.RecordNumber,
                        v.CustomerName,
                        v.VehicleNumber,
                        v.RegisterDateOnline,
                        v.DriverName,
                        v.PhoneNumber,
                        v.VehicleStatus,
                        v.CreatedDate,
                        v.UpdatedDate
                    })
                    .ToListAsync();

                return Ok(new
                {
                    status = 0,
                    location_type = locationType,
                    location_name = LocationCode(locationType),
                    from = fromDate.ToString("yyyy-MM-dd HH:mm"),
                    to = toDate.ToString("yyyy-MM-dd HH:mm"),
                    count = list.Count,
                    data = list
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = 1, msg = "Lỗi hệ thống: " + ex.Message });
            }
        }

        private static string LocationCode(int locationType) => locationType switch
        {
            0 or 1 => "Ha_Nam",
            2 => "Long_An",
            3 => "Binh_Dinh",
            4 => "Binh_Duong",
            5 => "Bien_Hoa",
            _ => "Ha_Nam"
        };

        private static string LocationName(int locationType) => locationType switch
        {
            0 or 1 => "Hà Nam (location_type=1)",
            2 => "Long An (location_type=2)",
            3 => "Bình Định (location_type=3)",
            4 => "Bình Dương (location_type=4)",
            5 => "Biên Hòa (location_type=5)",
            _ => $"Chi nhánh location_type={locationType}"
        };

        private async Task<List<string>> FindBookingOnOtherLocations(int bookingId, int currentLocationType)
        {
            var found = new List<string>();
            foreach (var loc in BranchConnectionResolver.KnownLocationTypes(_configuration))
            {
                if (loc == currentLocationType) continue;
                try
                {
                    var conn = BranchConnectionResolver.GetConnectionString(_configuration, loc);
                    await using var other = new EntityDataContext(conn);
                    var exists = await other.VehicleInspections.AsNoTracking()
                        .AnyAsync(x => x.Id == bookingId);
                    if (exists) found.Add(LocationName(loc));
                }
                catch { }
            }
            return found;
        }

        /// <summary>
        /// Ưu tiên form/query location_type; không có thì RegistrationConsumer:LocationType (appsettings).
        /// </summary>
        private int ResolveLocationType()
        {
            foreach (var key in new[] { "LocationType", "locationType", "location_type" })
            {
                if (Request.HasFormContentType
                    && Request.Form.TryGetValue(key, out var formVal)
                    && int.TryParse(formVal, out var fromForm)
                    && fromForm > 0)
                    return fromForm;

                if (Request.Query.TryGetValue(key, out var queryVal)
                    && int.TryParse(queryVal, out var fromQuery)
                    && fromQuery > 0)
                    return fromQuery;
            }

            return BranchConnectionResolver.ResolveLocationType(_configuration);
        }

        private string ResolvePublicBaseUrl()
        {
            var configured = _configuration["RegistrationConsumer:PublicBaseUrl"]
                ?? _configuration["AudioUpload:PublicBaseUrl"];
            if (!string.IsNullOrWhiteSpace(configured))
                return configured.TrimEnd('/');

            var receiver = _configuration["RegistrationConsumer:LinkReceiverAudio"];
            if (!string.IsNullOrWhiteSpace(receiver) && Uri.TryCreate(receiver, UriKind.Absolute, out var uri))
                return uri.GetLeftPart(UriPartial.Authority);

            var request = HttpContext?.Request;
            if (request != null)
                return $"{request.Scheme}://{request.Host}";

            return string.Empty;
        }
    }
}