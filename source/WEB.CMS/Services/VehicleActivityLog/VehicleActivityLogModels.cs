using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WEB.CMS.Services.VehicleActivityLog
{
    public class VehicleActivityAudioFact
    {
        public bool Ok { get; set; }
        public string Text { get; set; }
    }

    public class VehicleActivityActor
    {
        public int? UserId { get; set; }
        public string UserName { get; set; }
        public string DisplayName { get; set; }
        public string ClientIp { get; set; }
        public string UserAgent { get; set; }
    }

    /// <summary>Document append-only Mongo — nhật ký theo biển số.</summary>
    public class VehicleActivityLogDoc
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string EventId { get; set; }
        public DateTime OccurredAt { get; set; }
        public string Site { get; set; } = "BINH_DUONG";

        public string Plate { get; set; }
        public string PlateNormalized { get; set; }
        public int? VehicleInspectionId { get; set; }
        public int? QueueNumber { get; set; }
        public DateTime? RegisteredAt { get; set; }

        public string Action { get; set; }
        public string Source { get; set; }
        public string Button { get; set; }
        public string Module { get; set; }

        /// <summary>ok | bad | warn | (empty)</summary>
        public string Tone { get; set; }

        // Lớp người dùng (tiếng Việt)
        public string TitleVi { get; set; }
        public string BodyVi { get; set; }
        public string WhatVi { get; set; }
        public string WhoVi { get; set; }
        public string WhereVi { get; set; }
        public string ButtonVi { get; set; }
        public string ChangeLabelVi { get; set; }
        public string ChangeFrom { get; set; }
        public string ChangeTo { get; set; }
        public List<VehicleActivityAudioFact> AudioFactsVi { get; set; }

        public VehicleActivityActor Actor { get; set; }
        public BsonDocument Before { get; set; }
        public BsonDocument After { get; set; }
        public BsonDocument Audio { get; set; }
        public BsonDocument Meta { get; set; }
        public int SchemaVersion { get; set; } = 1;
    }

    public class VehicleActivityWriteRequest
    {
        public string Plate { get; set; }
        public int? VehicleInspectionId { get; set; }
        public int? QueueNumber { get; set; }
        public DateTime? RegisteredAt { get; set; }
        /// <summary>Nếu null → DateTime.Now</summary>
        public DateTime? OccurredAt { get; set; }

        public string Action { get; set; }
        public string Source { get; set; }
        public string Button { get; set; }
        public string Module { get; set; }
        public string Tone { get; set; }

        public string TitleVi { get; set; }
        public string BodyVi { get; set; }
        public string WhatVi { get; set; }
        public string WhoVi { get; set; }
        public string WhereVi { get; set; }
        public string ButtonVi { get; set; }
        public string ChangeLabelVi { get; set; }
        public string ChangeFrom { get; set; }
        public string ChangeTo { get; set; }
        public List<VehicleActivityAudioFact> AudioFactsVi { get; set; }

        public VehicleActivityActor Actor { get; set; }
        public object Before { get; set; }
        public object After { get; set; }
        public object Audio { get; set; }
        public object Meta { get; set; }
    }

    public class VehicleActivitySearchRequest
    {
        public string Plate { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string Category { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        /// <summary>
        /// true = nhật ký 1 biển (lightbox, khớp chuẩn hóa đầy đủ).
        /// false = listing xe theo khoảng ngày; Plate dùng tìm xấp xỉ (contains).
        /// </summary>
        public bool Detail { get; set; }
    }

    /// <summary>Một biển số xuất hiện trong khoảng ngày (khi search không nhập biển).</summary>
    public class VehicleActivityPlateSummary
    {
        public string Plate { get; set; }
        public string PlateNormalized { get; set; }
        public DateTime? LastOccurredAt { get; set; }
        public DateTime? RegisteredAt { get; set; }
        public int? QueueNumber { get; set; }
        public int? VehicleInspectionId { get; set; }
        public long EventCount { get; set; }
        public string LastTitleVi { get; set; }
        public string LastWhoVi { get; set; }
    }

    public class VehicleActivitySearchResult
    {
        /// <summary>timeline = có biển số; vehicles = chỉ khoảng ngày (danh sách xe).</summary>
        public string Mode { get; set; } = "timeline";
        public string Plate { get; set; }
        public string PlateNormalized { get; set; }
        public DateTime? RegisteredAt { get; set; }
        public int? QueueNumber { get; set; }
        public int? VehicleInspectionId { get; set; }
        public string LastWhoVi { get; set; }
        public string LastTitleVi { get; set; }
        public DateTime? LastOccurredAt { get; set; }
        public string ScaleAudioSummaryVi { get; set; }
        public string TroughAudioSummaryVi { get; set; }
        public bool ScaleOk { get; set; }
        public bool TroughOk { get; set; }
        public long Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public string ErrorVi { get; set; }
        public List<VehicleActivityLogDoc> Items { get; set; } = new();
        public List<VehicleActivityPlateSummary> Vehicles { get; set; } = new();
    }
}
