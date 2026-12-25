using System;
using System.Collections.Generic;

namespace Entities.ViewModels.Car
{
    public class WeighOutDailyReportSearchModel
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string VehicleNumber { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }

    public class WeighOutDailyReportKpi
    {
        public int TotalRegistered { get; set; }
        public int TotalCompleted { get; set; }
        public int TotalObd { get; set; }
        public decimal TotalNetWeightKg { get; set; }
    }

    public class WeighOutDailyReportRow
    {
        public int Stt { get; set; }
        public int VehicleInspectionId { get; set; }
        public string RegisterDayMonth { get; set; }
        public string VehicleNumber { get; set; }
        public string DealerName { get; set; }
        public List<string> ObdDeliveries { get; set; } = new List<string>();
        public string RegisterTime { get; set; }
        public string WeighInTime { get; set; }
        public string WeighOutTime { get; set; }
        public string IntoTroughTime { get; set; }
        public string OutTroughTime { get; set; }
        public decimal? AllowedDiffKg { get; set; }
        public string WeightApproveStatus { get; set; }
        public decimal? PxhNetWeightKg { get; set; }
        public decimal? NetWeightInKg { get; set; }
        public decimal? NetWeightOutKg { get; set; }
        public decimal? TareDiffKg { get; set; }
        public bool CompletedB6 { get; set; }
    }

    public class WeighOutDailyReportResult
    {
        public WeighOutDailyReportKpi Kpi { get; set; } = new WeighOutDailyReportKpi();
        public List<WeighOutDailyReportRow> Rows { get; set; } = new List<WeighOutDailyReportRow>();
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalRows { get; set; }
        public int TotalPages { get; set; }
        public int MaxObdCount { get; set; }
        public string TimeReset { get; set; }
        public DateTime WindowStart { get; set; }
        public DateTime WindowEnd { get; set; }
    }
}
