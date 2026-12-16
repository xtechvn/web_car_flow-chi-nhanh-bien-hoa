using System.Text;
using MongoDB.Bson;
using MongoDB.Driver;
using XTECH_FRONTEND.Model;

namespace XTECH_FRONTEND.Services
{
    /// <summary>
    /// Ghi nhật ký đăng ký FE vào Mongo (cùng DB Monitor CMS đọc).
    /// Không ném lỗi ra ngoài luồng đăng ký.
    /// </summary>
    public class VehicleActivityLogWriter
    {
        public const string DefaultCollection = "VehicleActivityLog_Bien_Hoa";

        private readonly IConfiguration _configuration;
        private readonly IMongoClient _client;
        private readonly ILogger<VehicleActivityLogWriter> _logger;

        public VehicleActivityLogWriter(
            IConfiguration configuration,
            IMongoClient client,
            ILogger<VehicleActivityLogWriter> logger)
        {
            _configuration = configuration;
            _client = client;
            _logger = logger;
        }

        public async Task WriteRegisterFeAsync(RegistrationRecord record, string source = "FE.RegisterCarV2")
        {
            if (record == null || string.IsNullOrWhiteSpace(record.PlateNumber)) return;

            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
                var dbName = _configuration["MongoServer:catalog_log"] ?? "CarLog";
                var colName = _configuration["MongoServer:ActivityLog"] ?? DefaultCollection;
                var db = _client.GetDatabase(dbName);
                var col = db.GetCollection<BsonDocument>(colName);

                var plate = record.PlateNumber.Trim();
                var norm = NormalizePlate(plate);
                var now = record.RegistrationTime == default ? DateTime.Now : record.RegistrationTime;

                var doc = new BsonDocument
                {
                    { "EventId", Guid.NewGuid().ToString("N") },
                    { "OccurredAt", now },
                    { "Site", "BINH_DUONG" },
                    { "Plate", plate },
                    { "PlateNormalized", norm },
                    { "QueueNumber", record.QueueNumber },
                    { "RegisteredAt", now },
                    { "Action", "REGISTER_FE" },
                    { "Source", source },
                    { "Module", "Đăng ký xe" },
                    { "Tone", "ok" },
                    { "TitleVi", "Xe được đăng ký trên app tài xế" },
                    { "BodyVi", $"Tài xế gửi đăng ký biển {plate}. Hệ thống cấp số thứ tự {record.QueueNumber}." },
                    { "WhatVi", "Đăng ký xe mới" },
                    { "WhoVi", "Tài xế (qua app)" },
                    { "WhereVi", "App đăng ký ngoài cổng" },
                    { "ButtonVi", "Nút gửi đăng ký" },
                    { "AudioFactsVi", new BsonArray
                        {
                            new BsonDocument { { "Ok", true }, { "Text", "Chưa tạo loa lúc này — chờ hệ thống nhà máy" } }
                        }
                    },
                    { "Actor", new BsonDocument { { "DisplayName", "Tài xế (Frontend)" } } },
                    { "After", new BsonDocument
                        {
                            { "plate", plate },
                            { "queueNumber", record.QueueNumber },
                            { "phone", record.PhoneNumber ?? "" },
                            { "name", record.Name ?? "" },
                            { "registeredAt", now }
                        }
                    },
                    { "Meta", new BsonDocument
                        {
                            { "mongoCollection", _configuration["MongoServer:Data_Car"] ?? "" },
                            { "camp", record.Camp ?? "" }
                        }
                    },
                    { "SchemaVersion", 1 }
                };

                await col.InsertOneAsync(doc, cancellationToken: cts.Token);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "ActivityLog REGISTER_FE lỗi biển {Plate}", record.PlateNumber);
            }
        }

        private static string NormalizePlate(string plate)
        {
            if (string.IsNullOrWhiteSpace(plate)) return string.Empty;
            var sb = new StringBuilder(plate.Length);
            foreach (var ch in plate)
            {
                if (char.IsLetterOrDigit(ch)) sb.Append(char.ToUpperInvariant(ch));
            }
            return sb.ToString();
        }
    }
}
