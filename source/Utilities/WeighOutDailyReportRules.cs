using System;
using System.Globalization;
using System.Linq;

namespace Utilities
{
    /// <summary>
    /// Quy tắc báo cáo kết quả cân xe xuất hàng theo ngày.
    /// Cửa sổ ngày: từ TIME_RESET ngày trước đến trước TIME_RESET ngày báo cáo.
    /// </summary>
    public static class WeighOutDailyReportRules
    {
        public static readonly TimeSpan DefaultTimeReset = new TimeSpan(17, 55, 0);
        public const int DefaultPageSize = 50;
        public const int CompletedWeighOutStatus = 0; // VehicleWeighingStatus.DA_Can_Ra

        public static int NormalizePageSize(int pageSize)
            => pageSize == 100 ? 100 : DefaultPageSize;

        public static int NormalizePageIndex(int pageIndex)
            => pageIndex < 1 ? 1 : pageIndex;

        public static TimeSpan ParseTimeReset(DateTime? updateTime)
        {
            if (!updateTime.HasValue) return DefaultTimeReset;
            return new TimeSpan(updateTime.Value.Hour, updateTime.Value.Minute, 0);
        }

        /// <summary>
        /// FromDate/ToDate là ngày báo cáo (calendar). Inclusive theo ngày nghiệp vụ.
        /// Start = (FromDate − 1) + TIME_RESET; End exclusive = ToDate + TIME_RESET.
        /// </summary>
        public static (DateTime StartInclusive, DateTime EndExclusive) ResolveWindow(
            DateTime fromDate, DateTime toDate, TimeSpan timeReset)
        {
            var from = fromDate.Date;
            var to = toDate.Date;
            if (to < from)
            {
                var tmp = from;
                from = to;
                to = tmp;
            }
            return (from.AddDays(-1).Add(timeReset), to.Add(timeReset));
        }

        public static bool IsInRegisterWindow(DateTime? registerDateOnline, DateTime startInclusive, DateTime endExclusive)
            => registerDateOnline.HasValue
               && registerDateOnline.Value >= startInclusive
               && registerDateOnline.Value < endExclusive;

        public static bool IsCompletedB6(int? vehicleWeighingStatus)
            => vehicleWeighingStatus.HasValue && vehicleWeighingStatus.Value == CompletedWeighOutStatus;

        public static string FormatDayMonth(DateTime? value)
            => value.HasValue
                ? value.Value.ToString("dd-MMM", CultureInfo.InvariantCulture)
                : "";

        public static string FormatHourMinute(DateTime? value)
            => value.HasValue ? value.Value.ToString("HH:mm", CultureInfo.InvariantCulture) : "";

        public static string NormalizePlate(string plate)
        {
            if (string.IsNullOrWhiteSpace(plate)) return "";
            return new string(plate.Trim().ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());
        }

        public static bool PlateMatches(string vehicleNumber, string keyword)
        {
            var key = NormalizePlate(keyword);
            if (string.IsNullOrEmpty(key)) return true;
            return NormalizePlate(vehicleNumber).Contains(key);
        }

        public static int PageCount(int totalRows, int pageSize)
        {
            pageSize = NormalizePageSize(pageSize);
            if (totalRows <= 0) return 1;
            return (int)Math.Ceiling(totalRows / (double)pageSize);
        }
    }
}
