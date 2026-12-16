using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Repositories.IRepositories;
using System.Globalization;
using Utilities;
using Utilities.Contants;
using WEB.CMS.Common;
using WEB.CMS.Customize;
using WEB.CMS.Services;

namespace WEB.CMS.Controllers
{
    [CustomAuthorize]
    public class ConfigurationController : Controller
    {
        private const long MaxTroughAudioBytes = 8 * 1024 * 1024; // 8 MB

        private readonly IAllCodeRepository _allCodeRepository;
        private readonly IConfiguration _configuration;
        private readonly RedisConn _redisService;
        private readonly IWebHostEnvironment _env;

        public ConfigurationController(
            IConfiguration configuration,
            IAllCodeRepository allCodeRepository,
            RedisConn redisService,
            IWebHostEnvironment env)
        {
            _configuration = configuration;
            _allCodeRepository = allCodeRepository;
            _redisService = redisService;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var TIME_RESET = await _allCodeRepository.GetListSortByName(AllCodeType.TIME_RESET);
            ViewBag.TIME_RESET = TIME_RESET;
            ViewBag.WEIGHT_RATIO = await _allCodeRepository.EnsureVehicleWeightMaxRatio();
            ViewBag.WEIGHT_RATIO_VALUE = await _allCodeRepository.GetVehicleWeightMaxRatio();
            ViewBag.DATE_FORMAT_ROW = await _allCodeRepository.EnsureDateDisplayFormat();
            ViewBag.DATE_FORMAT = await _allCodeRepository.GetDateDisplayFormat();

            var troughAudio = await _allCodeRepository.GetListSortByName(AllCodeType.TROUGH_AUDIO) ?? new List<AllCode>();
            ViewBag.TROUGH_AUDIO = troughAudio
                .OrderBy(x => x.CodeValue)
                .ToList();
            return View();
        }

        public async Task<IActionResult> SetupDateFormat(int id, string format)
        {
            try
            {
                var pattern = CmsDateDisplay.Normalize(format);
                if (id <= 0)
                {
                    var row = await _allCodeRepository.EnsureDateDisplayFormat();
                    id = row?.Id ?? 0;
                }
                var update = await _allCodeRepository.UpdateDateDisplayFormat(id, pattern);
                if (update > 0)
                {
                    return Ok(new
                    {
                        status = (int)ResponseType.SUCCESS,
                        msg = "Cập nhật format ngày thành công",
                        format = pattern
                    });
                }
                return Ok(new
                {
                    status = (int)ResponseType.FAILED,
                    msg = "Cập nhật thất bại!"
                });
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("SetupDateFormat - ConfigurationController: " + ex);
                return Ok(new
                {
                    status = (int)ResponseType.FAILED,
                    msg = "Cập nhật thất bại!"
                });
            }
        }

        /// <summary>API nhẹ cho Layout / FE lấy format ngày hiện tại.</summary>
        [HttpGet]
        public async Task<IActionResult> GetDateFormat()
        {
            var format = await _allCodeRepository.GetDateDisplayFormat();
            return Ok(new { status = (int)ResponseType.SUCCESS, format });
        }

        public async Task<IActionResult> SetupWeightRatio(int id, string ratio)
        {
            try
            {
                if (!decimal.TryParse(ratio, NumberStyles.Any, CultureInfo.InvariantCulture, out var value)
                    && !decimal.TryParse(ratio, NumberStyles.Any, CultureInfo.GetCultureInfo("vi-VN"), out value))
                {
                    return Ok(new
                    {
                        status = (int)ResponseType.FAILED,
                        msg = "Hệ số không hợp lệ."
                    });
                }
                if (value <= 0 || value > 10)
                {
                    return Ok(new
                    {
                        status = (int)ResponseType.FAILED,
                        msg = "Hệ số phải lớn hơn 0 và không quá 10."
                    });
                }

                if (id <= 0)
                {
                    var row = await _allCodeRepository.EnsureVehicleWeightMaxRatio();
                    id = row?.Id ?? 0;
                }

                var update = await _allCodeRepository.UpdateVehicleWeightMaxRatio(id, value);
                if (update > 0)
                {
                    return Ok(new
                    {
                        status = (int)ResponseType.SUCCESS,
                        msg = "Cập nhật hệ số thành công"
                    });
                }
                return Ok(new
                {
                    status = (int)ResponseType.FAILED,
                    msg = "Cập nhật thất bại!"
                });
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("SetupWeightRatio - ConfigurationController: " + ex);
                return Ok(new
                {
                    status = (int)ResponseType.FAILED,
                    msg = "Cập nhật thất bại!"
                });
            }
        }

        public async Task<IActionResult> Setup(string time, int id)
        {
            try
            {
                var date_time = DateUtil.StringToDateTime(DateTime.Now.ToString("dd/MM/yyyy") + " " + time + ":00");
                if (date_time.Value < DateTime.Now)
                {
                    return Ok(new
                    {
                        status = (int)ResponseType.FAILED,
                        msg = "Không thể cập nhật. Vui lòng chọn thời gian loading lớn hơn thời gian hiện tại."
                    });
                }
                var update = await _allCodeRepository.UpdateResetTime(id, date_time);

                if (update > 0)
                {
                    _redisService.checkTime(date_time);
                    return Ok(new
                    {
                        status = (int)ResponseType.SUCCESS,
                        msg = "cập nhật thành công"
                    });
                }

                return Ok(new
                {
                    status = (int)ResponseType.FAILED,
                    msg = "Cập nhật thất bại!"
                });
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("Setup - ConfigurationController: " + ex);
                return Ok(new
                {
                    status = (int)ResponseType.FAILED,
                    msg = "Cập nhật thất bại!"
                });
            }
        }

        /// <summary>
        /// Upload đè audio máng cố định (so_N.mp3 / hang_xa.mp3) + cập nhật AllCode TROUGH_AUDIO URL.
        /// </summary>
        [HttpPost]
        [RequestSizeLimit(MaxTroughAudioBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxTroughAudioBytes)]
        public async Task<IActionResult> UploadTroughAudio(int codeValue, IFormFile file)
        {
            try
            {
                if (!TryResolveTroughFileName(codeValue, out var fixedFileName, out var label))
                {
                    return Ok(new
                    {
                        status = (int)ResponseType.FAILED,
                        msg = "Số máng không hợp lệ (1–8 hoặc 9 = Hàng xá)."
                    });
                }

                if (file == null || file.Length <= 0)
                {
                    return Ok(new
                    {
                        status = (int)ResponseType.FAILED,
                        msg = "File không hợp lệ."
                    });
                }

                if (file.Length > MaxTroughAudioBytes)
                {
                    return Ok(new
                    {
                        status = (int)ResponseType.FAILED,
                        msg = "File quá lớn (tối đa 8 MB)."
                    });
                }

                var ext = Path.GetExtension(file.FileName ?? string.Empty).ToLowerInvariant();
                if (ext == ".mpga")
                    ext = ".mp3";
                if (ext != ".mp3" && ext != ".wav" && ext != ".m4a" && ext != ".ogg")
                {
                    return Ok(new
                    {
                        status = (int)ResponseType.FAILED,
                        msg = "Chỉ hỗ trợ file mp3, wav, m4a, ogg."
                    });
                }

                // Luôn lưu đuôi .mp3 theo tên cố định (map loa máng).
                if (!fixedFileName.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
                    fixedFileName = Path.GetFileNameWithoutExtension(fixedFileName) + ".mp3";

                var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
                var publicBase = ResolvePublicBaseUrl();

                var baseUrl = await UpLoadHelper.SaveTroughClipOverwriteAsync(
                    file,
                    webRoot,
                    publicBase,
                    fixedFileName);

                if (string.IsNullOrEmpty(baseUrl))
                {
                    return Ok(new
                    {
                        status = (int)ResponseType.FAILED,
                        msg = "Lưu file thất bại."
                    });
                }

                var cacheBustUrl = AppendCacheBust(baseUrl);
                var list = await _allCodeRepository.GetListSortByName(AllCodeType.TROUGH_AUDIO) ?? new List<AllCode>();
                var row = list.FirstOrDefault(x => x.CodeValue == codeValue);

                if (row == null)
                {
                    var insert = new AllCode
                    {
                        Type = AllCodeType.TROUGH_AUDIO,
                        CodeValue = (short)codeValue,
                        Description = cacheBustUrl,
                        OrderNo = (short)codeValue,
                        CreateDate = DateTime.Now,
                        Status = 1,
                        CreatedBy = 0
                    };
                    var inserted = await _allCodeRepository.InsertAllcode(insert);
                    if (inserted <= 0)
                    {
                        return Ok(new
                        {
                            status = (int)ResponseType.FAILED,
                            msg = "Đã lưu file nhưng không ghi được AllCode."
                        });
                    }
                }
                else
                {
                    row.Description = cacheBustUrl;
                    row.OrderNo = (short)codeValue;
                    row.UpdateTime = DateTime.Now;
                    var updated = await _allCodeRepository.Update(row);
                    if (updated <= 0)
                    {
                        return Ok(new
                        {
                            status = (int)ResponseType.FAILED,
                            msg = "Đã lưu file nhưng cập nhật AllCode thất bại."
                        });
                    }
                }

                return Ok(new
                {
                    status = (int)ResponseType.SUCCESS,
                    msg = $"Đã cập nhật audio {label}.",
                    codeValue,
                    fileName = fixedFileName,
                    url = cacheBustUrl,
                    label
                });
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("UploadTroughAudio - ConfigurationController: " + ex);
                return Ok(new
                {
                    status = (int)ResponseType.FAILED,
                    msg = "Upload thất bại: " + ex.Message
                });
            }
        }

        private static bool TryResolveTroughFileName(int codeValue, out string fileName, out string label)
        {
            fileName = string.Empty;
            label = string.Empty;
            if (codeValue >= 1 && codeValue <= 8)
            {
                fileName = $"so_{codeValue}.mp3";
                label = $"Máng {codeValue}";
                return true;
            }
            if (codeValue == 9)
            {
                fileName = "hang_xa.mp3";
                label = "Hàng xá";
                return true;
            }
            return false;
        }

        private static string AppendCacheBust(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return url;
            var q = url.IndexOf('?', StringComparison.Ordinal);
            var bare = q >= 0 ? url[..q] : url;
            return bare + "?v=" + DateTime.UtcNow.Ticks;
        }

        private string ResolvePublicBaseUrl()
        {
            var configured = _configuration["RegistrationConsumer:PublicBaseUrl"]
                ?? _configuration["AudioUpload:PublicBaseUrl"];
            if (!string.IsNullOrWhiteSpace(configured))
                return configured.TrimEnd('/');

            var request = HttpContext?.Request;
            if (request != null)
                return $"{request.Scheme}://{request.Host}";

            return string.Empty;
        }
    }
}
