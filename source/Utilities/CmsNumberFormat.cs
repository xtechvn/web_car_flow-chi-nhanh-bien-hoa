using System;
using System.Globalization;

namespace Utilities
{
    /// <summary>
    /// Format số kg hiển thị: luôn dấu phẩy nghìn (15,000), không phụ thuộc culture máy chủ.
    /// </summary>
    public static class CmsNumberFormat
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static string Kg(decimal value)
        {
            var n = (long)Math.Round(value, 0, MidpointRounding.AwayFromZero);
            return n.ToString("#,##0", Inv);
        }

        public static string Kg(decimal? value)
            => value.HasValue ? Kg(value.Value) : string.Empty;

        public static string Kg(double value)
            => Kg((decimal)value);

        public static string Kg(int value)
            => value.ToString("#,##0", Inv);

        public static string Kg(long value)
            => value.ToString("#,##0", Inv);

        public static string KgOrZero(decimal? value)
            => Kg(value ?? 0m);

        /// <summary>Số thập phân cố định (báo cáo tấn) — phẩy nghìn, chấm thập phân: 1,234.56</summary>
        public static string Dec(decimal value, int decimals = 2)
            => Math.Round(value, decimals, MidpointRounding.AwayFromZero)
                .ToString("N" + decimals, CultureInfo.GetCultureInfo("en-US"));

        public static string Dec(decimal? value, int decimals = 2)
            => value.HasValue ? Dec(value.Value, decimals) : "0";
    }
}
