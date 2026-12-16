using Microsoft.Data.SqlClient;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text;
using Utilities;
using WEB.CMS.Services;

namespace WEB.CMS.Services.VehicleActivityLog
{
    public class VehicleActivityLogService
    {
        public const string CollectionName = "VehicleActivityLog_Bien_Hoa";

        private readonly IConfiguration _configuration;
        private readonly object _initLock = new();
        private IMongoCollection<VehicleActivityLogDoc> _collection;
        private bool _ready;
        private bool _initAttempted;
        private int _indexesEnsured;

        public VehicleActivityLogService(IConfiguration configuration)
        {
            // Không kết nối Mongo trong ctor — tránh treo trang Monitor khi Mongo chậm/timeout.
            _configuration = configuration;
        }

        private bool EnsureReady()
        {
            if (_ready) return true;
            if (_initAttempted) return false;

            lock (_initLock)
            {
                if (_ready) return true;
                if (_initAttempted) return false;
                _initAttempted = true;

                try
                {
                    var user = _configuration["MongoServer:user"];
                    var pwd = _configuration["MongoServer:pwd"];
                    var host = _configuration["MongoServer:Host"];
                    var port = _configuration["MongoServer:Port"];
                    var dbName = _configuration["MongoServer:catalog_log"] ?? "CarLog";
                    var colName = _configuration["MongoServer:ActivityLog"] ?? CollectionName;

                    if (string.IsNullOrWhiteSpace(host))
                        return false;

                    var url = "mongodb://" + user + ":" + pwd + "@" + host + ":" + port
                              + "/?serverSelectionTimeoutMS=2500&connectTimeoutMS=2500";
                    var settings = MongoClientSettings.FromConnectionString(url);
                    settings.ServerSelectionTimeout = TimeSpan.FromSeconds(2.5);
                    settings.ConnectTimeout = TimeSpan.FromSeconds(2.5);
                    settings.SocketTimeout = TimeSpan.FromSeconds(5);

                    var client = new MongoClient(settings);
                    var db = client.GetDatabase(dbName);
                    _collection = db.GetCollection<VehicleActivityLogDoc>(colName);
                    _ready = true;

                    // Index nền — không chặn request
                    _ = Task.Run(EnsureIndexesSafe);
                    return true;
                }
                catch (Exception ex)
                {
                    _ready = false;
                    LogHelper.InsertLogTelegram("VehicleActivityLogService init: " + ex.Message);
                    return false;
                }
            }
        }

        private void EnsureIndexesSafe()
        {
            try
            {
                if (Interlocked.Exchange(ref _indexesEnsured, 1) == 1) return;
                if (_collection == null) return;

                var indexes = new[]
                {
                    new CreateIndexModel<VehicleActivityLogDoc>(
                        Builders<VehicleActivityLogDoc>.IndexKeys
                            .Ascending(x => x.PlateNormalized)
                            .Descending(x => x.OccurredAt)),
                    new CreateIndexModel<VehicleActivityLogDoc>(
                        Builders<VehicleActivityLogDoc>.IndexKeys.Descending(x => x.OccurredAt)),
                    new CreateIndexModel<VehicleActivityLogDoc>(
                        Builders<VehicleActivityLogDoc>.IndexKeys
                            .Ascending(x => x.VehicleInspectionId)
                            .Descending(x => x.OccurredAt)),
                    new CreateIndexModel<VehicleActivityLogDoc>(
                        Builders<VehicleActivityLogDoc>.IndexKeys
                            .Ascending(x => x.Action)
                            .Descending(x => x.OccurredAt))
                };
                _collection.Indexes.CreateMany(indexes);
            }
            catch
            {
                Interlocked.Exchange(ref _indexesEnsured, 0);
            }
        }

        public static string NormalizePlate(string plate)
        {
            if (string.IsNullOrWhiteSpace(plate)) return string.Empty;
            var sb = new StringBuilder(plate.Length);
            foreach (var ch in plate)
            {
                if (char.IsLetterOrDigit(ch)) sb.Append(char.ToUpperInvariant(ch));
            }
            return sb.ToString();
        }

        public static VehicleActivityActor FromPlateActor(PlateAudioActor actor)
        {
            if (actor == null) return new VehicleActivityActor();
            return new VehicleActivityActor
            {
                UserId = actor.UserId,
                UserName = actor.UserName,
                DisplayName = actor.UserDisplayName,
                ClientIp = actor.ClientIp,
                UserAgent = actor.UserAgent
            };
        }

        public static VehicleActivityActor FromHttp(HttpContext http)
            => FromPlateActor(PlateAudioGuardService.FromHttp(http));

        public static string UiButton(HttpContext http)
        {
            if (http?.Request == null) return null;
            if (http.Request.Headers.TryGetValue("X-UI-Button", out var h) && !string.IsNullOrWhiteSpace(h))
                return h.ToString();
            if (http.Request.HasFormContentType
                && http.Request.Form.TryGetValue("uiButton", out var f)
                && !string.IsNullOrWhiteSpace(f))
                return f.ToString();
            return null;
        }

        public static string MapUpdateStatusModule(int type) => type switch
        {
            1 => "B1 — Xe đến nhà máy",
            2 => "B2 — Đang xử lý / xếp hàng",
            3 => "B3 — Gọi vào cân",
            4 => "B4 — Nhập cân",
            5 => "B5 — Gọi máng",
            6 => "B6 — Danh sách xe",
            _ => "Cập nhật trạng thái xe"
        };

        public static string MapUpdateStatusTitle(int type) => type switch
        {
            1 => "Nhân viên cập nhật xe ở bước đến nhà máy",
            2 => "Nhân viên cập nhật xe ở bước xử lý",
            3 => "Nhân viên cập nhật xe ở bước gọi vào cân",
            4 => "Nhân viên cập nhật xe ở bước nhập cân",
            5 => "Nhân viên cập nhật xe ở bước gọi máng",
            6 => "Nhân viên cập nhật xe ở danh sách xe",
            _ => "Nhân viên cập nhật trạng thái xe"
        };

        public async Task WriteAsync(VehicleActivityWriteRequest req)
        {
            if (!EnsureReady() || req == null) return;
            try
            {
                var plate = (req.Plate ?? "").Trim();
                var norm = NormalizePlate(plate);
                if (string.IsNullOrEmpty(norm) && req.VehicleInspectionId.GetValueOrDefault() <= 0)
                    return;

                var doc = new VehicleActivityLogDoc
                {
                    EventId = Guid.NewGuid().ToString("N"),
                    OccurredAt = req.OccurredAt ?? DateTime.Now,
                    Site = "BINH_DUONG",
                    Plate = plate,
                    PlateNormalized = norm,
                    VehicleInspectionId = req.VehicleInspectionId,
                    QueueNumber = req.QueueNumber,
                    RegisteredAt = req.RegisteredAt,
                    Action = req.Action,
                    Source = req.Source,
                    Button = req.Button,
                    Module = req.Module,
                    Tone = req.Tone ?? "",
                    TitleVi = req.TitleVi,
                    BodyVi = req.BodyVi,
                    WhatVi = req.WhatVi,
                    WhoVi = req.WhoVi,
                    WhereVi = req.WhereVi,
                    ButtonVi = req.ButtonVi,
                    ChangeLabelVi = req.ChangeLabelVi,
                    ChangeFrom = req.ChangeFrom,
                    ChangeTo = req.ChangeTo,
                    AudioFactsVi = req.AudioFactsVi ?? new List<VehicleActivityAudioFact>(),
                    Actor = req.Actor ?? new VehicleActivityActor(),
                    Before = ToBson(req.Before),
                    After = ToBson(req.After),
                    Audio = ToBson(req.Audio),
                    Meta = ToBson(req.Meta),
                    SchemaVersion = 1
                };

                await _collection.InsertOneAsync(doc);
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("VehicleActivityLog.Write: " + ex.Message);
            }
        }

        public void WriteFireAndForget(VehicleActivityWriteRequest req)
        {
            _ = Task.Run(async () =>
            {
                try { await WriteAsync(req); }
                catch { /* already logged */ }
            });
        }

        public const int MaxRangeDays = 31;

        public async Task<VehicleActivitySearchResult> SearchAsync(VehicleActivitySearchRequest req)
        {
            var result = new VehicleActivitySearchResult
            {
                Page = Math.Max(1, req?.Page ?? 1),
                PageSize = Math.Clamp(req?.PageSize ?? 10, 1, 100)
            };

            if (req == null)
                return result;

            var toExclusive = req.To?.Date.AddDays(1) ?? DateTime.Today.AddDays(1);
            var from = req.From?.Date ?? toExclusive.AddDays(-1);
            if (from >= toExclusive)
            {
                result.ErrorVi = "Khoảng ngày không hợp lệ (Từ phải ≤ Đến).";
                return result;
            }

            var spanDays = (toExclusive.Date - from.Date).TotalDays;
            if (spanDays > MaxRangeDays)
            {
                result.ErrorVi = $"Khoảng ngày tối đa {MaxRangeDays} ngày. Hãy thu hẹp bộ lọc.";
                return result;
            }

            var norm = NormalizePlate(req.Plate);

            // Listing (mặc định): khoảng ngày + tìm xấp xỉ biển nếu có nhập
            if (!req.Detail)
                return await SearchVehiclesByRangeAsync(result, from, toExclusive, req.Category, norm);

            if (string.IsNullOrEmpty(norm))
            {
                result.ErrorVi = "Thiếu biển số để xem nhật ký chi tiết.";
                return result;
            }

            result.Mode = "timeline";
            result.Plate = req.Plate?.Trim();
            result.PlateNormalized = norm;

            var mongoOk = EnsureReady();
            if (mongoOk)
            {
                try
                {
                    var filter = Builders<VehicleActivityLogDoc>.Filter.Eq(x => x.PlateNormalized, norm)
                        & Builders<VehicleActivityLogDoc>.Filter.Gte(x => x.OccurredAt, from)
                        & Builders<VehicleActivityLogDoc>.Filter.Lt(x => x.OccurredAt, toExclusive);

                    filter &= CategoryFilter(req.Category);

                    result.Total = await _collection.CountDocumentsAsync(filter);
                    result.TotalPages = (int)Math.Max(1, (long)Math.Ceiling(result.Total / (double)result.PageSize));
                    if (result.Page > result.TotalPages) result.Page = result.TotalPages;

                    result.Items = await _collection.Find(filter)
                        .SortByDescending(x => x.OccurredAt)
                        .Skip((result.Page - 1) * result.PageSize)
                        .Limit(result.PageSize)
                        .ToListAsync();

                    var summaryDocs = await _collection.Find(
                            Builders<VehicleActivityLogDoc>.Filter.Eq(x => x.PlateNormalized, norm)
                            & Builders<VehicleActivityLogDoc>.Filter.Gte(x => x.OccurredAt, from)
                            & Builders<VehicleActivityLogDoc>.Filter.Lt(x => x.OccurredAt, toExclusive))
                        .SortByDescending(x => x.OccurredAt)
                        .Limit(200)
                        .ToListAsync();

                    FillSummary(result, summaryDocs);
                }
                catch (Exception ex)
                {
                    LogHelper.InsertLogTelegram("VehicleActivityLog.Search mongo: " + ex.Message);
                    result.Items = new List<VehicleActivityLogDoc>();
                    result.Total = 0;
                }
            }

            // Fallback: chưa có log Mongo (CMS cũ import / Mongo timeout) → đọc hồ sơ SQL + backfill
            var allowSqlFallback = string.IsNullOrWhiteSpace(req.Category)
                                   || req.Category.Equals("register", StringComparison.OrdinalIgnoreCase);
            if (result.Total == 0 && allowSqlFallback)
            {
                var sqlItems = await LoadFromSqlAsync(norm, from, toExclusive);
                if (sqlItems.Count > 0)
                {
                    result.Total = sqlItems.Count;
                    result.TotalPages = (int)Math.Max(1, Math.Ceiling(sqlItems.Count / (double)result.PageSize));
                    if (result.Page > result.TotalPages) result.Page = result.TotalPages;
                    result.Items = sqlItems
                        .Skip((result.Page - 1) * result.PageSize)
                        .Take(result.PageSize)
                        .ToList();
                    FillSummary(result, sqlItems);
                }
            }

            return result;
        }

        /// <summary>Liệt kê xe trong khoảng ngày; plateQ (đã normalize) lọc xấp xỉ contains.</summary>
        private async Task<VehicleActivitySearchResult> SearchVehiclesByRangeAsync(
            VehicleActivitySearchResult result,
            DateTime from,
            DateTime toExclusive,
            string category,
            string plateQ = null)
        {
            result.Mode = "vehicles";
            result.PageSize = Math.Clamp(result.PageSize, 1, 50);
            if (!string.IsNullOrEmpty(plateQ))
            {
                result.Plate = plateQ;
                result.PlateNormalized = plateQ;
            }

            var mongoOk = EnsureReady();
            if (mongoOk)
            {
                try
                {
                    var filter = Builders<VehicleActivityLogDoc>.Filter.Gte(x => x.OccurredAt, from)
                        & Builders<VehicleActivityLogDoc>.Filter.Lt(x => x.OccurredAt, toExclusive);
                    filter &= CategoryFilter(category);
                    if (!string.IsNullOrEmpty(plateQ))
                    {
                        var rx = new BsonRegularExpression(System.Text.RegularExpressions.Regex.Escape(plateQ), "i");
                        filter &= Builders<VehicleActivityLogDoc>.Filter.Or(
                            Builders<VehicleActivityLogDoc>.Filter.Regex(x => x.PlateNormalized, rx),
                            Builders<VehicleActivityLogDoc>.Filter.Regex(x => x.Plate, rx));
                    }

                    // Group theo biển — lấy lần gần nhất + số sự kiện
                    var grouped = await _collection.Aggregate()
                        .Match(filter)
                        .Group(
                            x => x.PlateNormalized,
                            g => new
                            {
                                PlateNormalized = g.Key,
                                EventCount = g.Count(),
                                LastOccurredAt = g.Max(x => x.OccurredAt)
                            })
                        .SortByDescending(x => x.LastOccurredAt)
                        .ToListAsync();

                    result.Total = grouped.Count;
                    result.TotalPages = (int)Math.Max(1, Math.Ceiling(result.Total / (double)result.PageSize));
                    if (result.Page > result.TotalPages) result.Page = result.TotalPages;

                    var pageKeys = grouped
                        .Skip((result.Page - 1) * result.PageSize)
                        .Take(result.PageSize)
                        .ToList();

                    foreach (var g in pageKeys)
                    {
                        if (string.IsNullOrEmpty(g.PlateNormalized)) continue;

                        var latest = await _collection.Find(
                                Builders<VehicleActivityLogDoc>.Filter.Eq(x => x.PlateNormalized, g.PlateNormalized)
                                & filter)
                            .SortByDescending(x => x.OccurredAt)
                            .Limit(1)
                            .FirstOrDefaultAsync();

                        var reg = await _collection.Find(
                                Builders<VehicleActivityLogDoc>.Filter.Eq(x => x.PlateNormalized, g.PlateNormalized)
                                & filter
                                & Builders<VehicleActivityLogDoc>.Filter.In(x => x.Action,
                                    new[] { "REGISTER_FE", "REGISTER_IMPORT", "REGISTER_RECOVERY" }))
                            .SortBy(x => x.OccurredAt)
                            .Limit(1)
                            .FirstOrDefaultAsync();

                        result.Vehicles.Add(new VehicleActivityPlateSummary
                        {
                            Plate = latest?.Plate ?? g.PlateNormalized,
                            PlateNormalized = g.PlateNormalized,
                            LastOccurredAt = g.LastOccurredAt,
                            EventCount = g.EventCount,
                            LastTitleVi = latest?.TitleVi,
                            LastWhoVi = latest?.WhoVi,
                            RegisteredAt = reg?.RegisteredAt ?? reg?.OccurredAt,
                            QueueNumber = reg?.QueueNumber ?? latest?.QueueNumber,
                            VehicleInspectionId = reg?.VehicleInspectionId ?? latest?.VehicleInspectionId
                        });
                    }

                    if (result.Total > 0)
                        return result;
                }
                catch (Exception ex)
                {
                    LogHelper.InsertLogTelegram("VehicleActivityLog.SearchVehicles mongo: " + ex.Message);
                    result.Vehicles = new List<VehicleActivityPlateSummary>();
                    result.Total = 0;
                }
            }

            // SQL fallback: hồ sơ đăng ký trong khoảng (không lọc biển)
            var allowSqlFallback = string.IsNullOrWhiteSpace(category)
                                   || category.Equals("register", StringComparison.OrdinalIgnoreCase);
            if (result.Total == 0 && allowSqlFallback)
            {
                var sqlVehicles = await LoadVehiclesFromSqlAsync(from, toExclusive, plateQ);
                result.Total = sqlVehicles.Count;
                result.TotalPages = (int)Math.Max(1, Math.Ceiling(sqlVehicles.Count / (double)result.PageSize));
                if (result.Page > result.TotalPages) result.Page = result.TotalPages;
                result.Vehicles = sqlVehicles
                    .Skip((result.Page - 1) * result.PageSize)
                    .Take(result.PageSize)
                    .ToList();
            }

            return result;
        }

        private async Task<List<VehicleActivityPlateSummary>> LoadVehiclesFromSqlAsync(
            DateTime from,
            DateTime toExclusive,
            string plateQ = null)
        {
            var map = new Dictionary<string, VehicleActivityPlateSummary>(StringComparer.OrdinalIgnoreCase);
            var cs = _configuration["DataBaseConfig:SqlServer:ConnectionString"];
            if (string.IsNullOrWhiteSpace(cs)) return map.Values.ToList();

            try
            {
                await using var conn = new SqlConnection(cs);
                await conn.OpenAsync();
                await using var cmd = new SqlCommand(@"
SELECT Id, VehicleNumber, RecordNumber, RegisterDateOnline, DriverName
FROM dbo.VehicleInspection
WHERE RegisterDateOnline >= @From AND RegisterDateOnline < @To
  AND ISNULL(VehicleNumber, '') <> ''
  AND (
        @PlateQ IS NULL OR @PlateQ = ''
        OR UPPER(REPLACE(REPLACE(REPLACE(ISNULL(VehicleNumber,''), '-', ''), ' ', ''), '.', '')) LIKE '%' + @PlateQ + '%'
      )
ORDER BY RegisterDateOnline DESC;", conn);
                cmd.Parameters.AddWithValue("@From", from);
                cmd.Parameters.AddWithValue("@To", toExclusive);
                cmd.Parameters.AddWithValue("@PlateQ", (object)plateQ ?? DBNull.Value);

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var plate = reader["VehicleNumber"]?.ToString() ?? "";
                    var norm = NormalizePlate(plate);
                    if (string.IsNullOrEmpty(norm)) continue;
                    if (!string.IsNullOrEmpty(plateQ)
                        && norm.IndexOf(plateQ, StringComparison.OrdinalIgnoreCase) < 0
                        && plate.IndexOf(plateQ, StringComparison.OrdinalIgnoreCase) < 0)
                        continue;

                    var id = Convert.ToInt32(reader["Id"]);
                    var queue = reader["RecordNumber"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["RecordNumber"]);
                    var regAt = reader["RegisterDateOnline"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["RegisterDateOnline"]);
                    var driver = reader["DriverName"]?.ToString() ?? "";

                    if (!map.TryGetValue(norm, out var row))
                    {
                        row = new VehicleActivityPlateSummary
                        {
                            Plate = plate,
                            PlateNormalized = norm,
                            EventCount = 0,
                            LastOccurredAt = regAt,
                            RegisteredAt = regAt,
                            QueueNumber = queue,
                            VehicleInspectionId = id,
                            LastTitleVi = "Hồ sơ xe trong nhà máy",
                            LastWhoVi = string.IsNullOrWhiteSpace(driver) ? "Hệ thống" : ("Tài xế " + driver)
                        };
                        map[norm] = row;
                    }

                    row.EventCount++;
                    if (regAt.HasValue && (!row.LastOccurredAt.HasValue || regAt > row.LastOccurredAt))
                    {
                        row.LastOccurredAt = regAt;
                        row.Plate = plate;
                        row.QueueNumber = queue;
                        row.VehicleInspectionId = id;
                    }
                    if (regAt.HasValue && (!row.RegisteredAt.HasValue || regAt < row.RegisteredAt))
                        row.RegisteredAt = regAt;
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("VehicleActivityLog.SQL vehicles: " + ex.Message);
            }

            return map.Values
                .OrderByDescending(x => x.LastOccurredAt ?? DateTime.MinValue)
                .ToList();
        }

        private async Task<List<VehicleActivityLogDoc>> LoadFromSqlAsync(string plateNormalized, DateTime from, DateTime to)
        {
            var list = new List<VehicleActivityLogDoc>();
            var cs = _configuration["DataBaseConfig:SqlServer:ConnectionString"];
            if (string.IsNullOrWhiteSpace(cs)) return list;

            try
            {
                await using var conn = new SqlConnection(cs);
                await conn.OpenAsync();
                await using var cmd = new SqlCommand(@"
SELECT Id, VehicleNumber, RecordNumber, RegisterDateOnline, PhoneNumber, DriverName,
       AudioPath, AudioPathMang
FROM dbo.VehicleInspection
WHERE RegisterDateOnline >= @From AND RegisterDateOnline < @To
  AND UPPER(REPLACE(REPLACE(REPLACE(ISNULL(VehicleNumber,''), '-', ''), ' ', ''), '.', '')) = @Plate
ORDER BY RegisterDateOnline DESC;", conn);
                cmd.Parameters.AddWithValue("@From", from);
                cmd.Parameters.AddWithValue("@To", to);
                cmd.Parameters.AddWithValue("@Plate", plateNormalized);

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var id = Convert.ToInt32(reader["Id"]);
                    var plate = reader["VehicleNumber"]?.ToString() ?? plateNormalized;
                    var queue = reader["RecordNumber"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["RecordNumber"]);
                    var regAt = reader["RegisterDateOnline"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["RegisterDateOnline"]);
                    var phone = reader["PhoneNumber"]?.ToString() ?? "";
                    var driver = reader["DriverName"]?.ToString() ?? "";
                    var audio = reader["AudioPath"]?.ToString();
                    var audioMang = reader["AudioPathMang"]?.ToString();
                    var hasScale = !string.IsNullOrWhiteSpace(audio);
                    var hasTrough = !string.IsNullOrWhiteSpace(audioMang);

                    list.Add(new VehicleActivityLogDoc
                    {
                        EventId = "sql-" + id,
                        OccurredAt = regAt,
                        Site = "BINH_DUONG",
                        Plate = plate,
                        PlateNormalized = plateNormalized,
                        VehicleInspectionId = id,
                        QueueNumber = queue,
                        RegisteredAt = regAt,
                        Action = "REGISTER_IMPORT",
                        Source = "SQL.VehicleInspection.fallback",
                        Module = "Đăng ký xe",
                        Tone = "ok",
                        TitleVi = "Hồ sơ xe trong nhà máy",
                        BodyVi = $"Xe biển {plate} đã có trong hệ thống nhà máy"
                                 + (queue.HasValue ? $" · số thứ tự {queue}" : "")
                                 + (string.IsNullOrWhiteSpace(driver) ? "" : $" · tài xế {driver}")
                                 + ".",
                        WhatVi = "Hồ sơ đăng ký (đọc từ nhà máy)",
                        WhoVi = "Hệ thống / app đăng ký",
                        WhereVi = "Hồ sơ VehicleInspection",
                        ButtonVi = "Không — hệ thống tự chạy",
                        AudioFactsVi = new List<VehicleActivityAudioFact>
                        {
                            new() { Ok = hasScale, Text = hasScale ? "Loa cân: đã có file" : "Loa cân: chưa có / chưa về" },
                            new() { Ok = hasTrough, Text = hasTrough ? "Loa máng: đã có file" : "Loa máng: chưa có / chưa về" }
                        },
                        Actor = new VehicleActivityActor { DisplayName = "Hệ thống" },
                        SchemaVersion = 1
                    });
                }
            }
            catch (Exception ex)
            {
                LogHelper.InsertLogTelegram("VehicleActivityLog.SQL fallback: " + ex.Message);
            }

            return list;
        }

        private static FilterDefinition<VehicleActivityLogDoc> CategoryFilter(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return Builders<VehicleActivityLogDoc>.Filter.Empty;

            return category.Trim().ToLowerInvariant() switch
            {
                "register" => Builders<VehicleActivityLogDoc>.Filter.In(x => x.Action,
                    new[] { "REGISTER_FE", "REGISTER_IMPORT", "REGISTER_RECOVERY" }),
                "audio" => Builders<VehicleActivityLogDoc>.Filter.In(x => x.Action,
                    new[] { "AUDIO_QUEUE", "AUDIO_UPLOAD", "AUDIO_REGEN", "AUDIO_ENSURE", "AUDIO_MISMATCH" }),
                "plate" => Builders<VehicleActivityLogDoc>.Filter.Eq(x => x.Action, "PLATE_CHANGE"),
                "status" => Builders<VehicleActivityLogDoc>.Filter.Eq(x => x.Action, "STATUS_CHANGE"),
                "weight" => Builders<VehicleActivityLogDoc>.Filter.Eq(x => x.Action, "WEIGHT_UPDATE"),
                _ => Builders<VehicleActivityLogDoc>.Filter.Empty
            };
        }

        private static void FillSummary(VehicleActivitySearchResult result, List<VehicleActivityLogDoc> docs)
        {
            if (docs == null || docs.Count == 0)
            {
                result.ScaleAudioSummaryVi = "Chưa có thông tin loa cân trong khoảng thời gian này";
                result.TroughAudioSummaryVi = "Chưa có thông tin loa máng trong khoảng thời gian này";
                return;
            }

            var latest = docs[0];
            result.LastOccurredAt = latest.OccurredAt;
            result.LastTitleVi = latest.TitleVi;
            result.LastWhoVi = latest.WhoVi;

            var reg = docs
                .Where(x => x.Action == "REGISTER_FE" || x.Action == "REGISTER_IMPORT" || x.Action == "REGISTER_RECOVERY")
                .OrderBy(x => x.OccurredAt)
                .FirstOrDefault();

            if (reg != null)
            {
                result.RegisteredAt = reg.RegisteredAt ?? reg.OccurredAt;
                result.QueueNumber = reg.QueueNumber;
                result.VehicleInspectionId = reg.VehicleInspectionId ?? result.VehicleInspectionId;
            }

            var withId = docs.FirstOrDefault(x => x.VehicleInspectionId.HasValue);
            if (result.VehicleInspectionId == null && withId != null)
                result.VehicleInspectionId = withId.VehicleInspectionId;
            if (result.QueueNumber == null)
                result.QueueNumber = docs.FirstOrDefault(x => x.QueueNumber.HasValue)?.QueueNumber;
            if (result.RegisteredAt == null)
                result.RegisteredAt = docs.FirstOrDefault(x => x.RegisteredAt.HasValue)?.RegisteredAt;

            bool? scaleOk = null;
            bool? troughOk = null;
            string scaleText = null;
            string troughText = null;

            foreach (var d in docs)
            {
                if (d.AudioFactsVi == null) continue;
                foreach (var f in d.AudioFactsVi)
                {
                    var t = f.Text ?? "";
                    var isScale = t.Contains("cân", StringComparison.OrdinalIgnoreCase)
                                  || t.Contains("scale", StringComparison.OrdinalIgnoreCase);
                    var isTrough = t.Contains("máng", StringComparison.OrdinalIgnoreCase)
                                   || t.Contains("trough", StringComparison.OrdinalIgnoreCase)
                                   || t.Contains("mang", StringComparison.OrdinalIgnoreCase);

                    if (isScale && scaleOk == null)
                    {
                        scaleOk = f.Ok;
                        scaleText = t;
                    }
                    if (isTrough && troughOk == null)
                    {
                        troughOk = f.Ok;
                        troughText = t;
                    }
                }
                if (scaleOk != null && troughOk != null) break;
            }

            if (scaleOk == null || troughOk == null)
            {
                foreach (var d in docs.Where(x => x.Action == "AUDIO_UPLOAD" || x.Action == "AUDIO_REGEN" || x.Action == "AUDIO_QUEUE"))
                {
                    var title = d.TitleVi ?? "";
                    if (scaleOk == null && title.Contains("cân", StringComparison.OrdinalIgnoreCase))
                    {
                        scaleOk = d.Tone == "ok";
                        scaleText = d.BodyVi ?? d.TitleVi;
                    }
                    if (troughOk == null && title.Contains("máng", StringComparison.OrdinalIgnoreCase))
                    {
                        troughOk = d.Tone == "ok";
                        troughText = d.BodyVi ?? d.TitleVi;
                    }
                }
            }

            result.ScaleOk = scaleOk ?? false;
            result.TroughOk = troughOk ?? false;
            result.ScaleAudioSummaryVi = scaleText
                ?? (scaleOk == true ? "Loa gọi vào cân — bình thường" : "Chưa rõ tình trạng loa cân");
            result.TroughAudioSummaryVi = troughText
                ?? (troughOk == true ? "Loa gọi vào máng — bình thường" : "Chưa rõ tình trạng loa máng");
        }

        private static BsonDocument ToBson(object obj)
        {
            if (obj == null) return null;
            if (obj is BsonDocument bd) return bd;
            try { return obj.ToBsonDocument(); }
            catch
            {
                try { return BsonDocument.Parse(obj.ToJson()); }
                catch { return new BsonDocument("value", obj.ToString()); }
            }
        }
    }
}
