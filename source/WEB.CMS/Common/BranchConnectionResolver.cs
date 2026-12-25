using Microsoft.Extensions.Configuration;

namespace WEB.CMS.Common
{
    /// <summary>
    /// Chọn connection SQL theo location_type (n8n TTS / upload-audio).
    /// LocationType của chi nhánh CMS này lấy từ appsettings
    /// <c>RegistrationConsumer:LocationType</c> (không hardcode) → luôn map về ConnectionString chính.
    /// Các chi nhánh khác: 0/1 Hà Nam, 2 Long An, 3 Bình Định, 4 Bình Dương (+ ConnectionStringN).
    /// </summary>
    public static class BranchConnectionResolver
    {
        public const string LocationTypeConfigKey = "RegistrationConsumer:LocationType";

        /// <summary>Đọc LocationType chi nhánh hiện tại từ appsettings.</summary>
        public static int ResolveLocationType(IConfiguration configuration)
        {
            if (int.TryParse(configuration[LocationTypeConfigKey], out var loc) && loc > 0)
                return loc;

            throw new InvalidOperationException(
                $"Thiếu hoặc sai {LocationTypeConfigKey} trong appsettings (vd. Biên Hòa = 5).");
        }

        public static string GetConnectionString(IConfiguration configuration, int locationType)
        {
            var sql = configuration.GetSection("DataBaseConfig:SqlServer");
            var thisLocation = ResolveLocationType(configuration);

            // Chi nhánh CMS đang chạy → luôn dùng ConnectionString chính
            if (locationType == thisLocation)
            {
                var primary = FirstConnection(sql, "ConnectionString");
                if (string.IsNullOrWhiteSpace(primary))
                    throw new InvalidOperationException("ConnectionString chưa cấu hình cho chi nhánh hiện tại.");
                return primary;
            }

            string? conn = locationType switch
            {
                0 or 1 => FirstConnection(sql, "ConnectionString1"),
                2 => FirstConnection(sql, "ConnectionString2", "ConnectionString_longan"),
                3 => FirstConnection(sql, "ConnectionString3", "ConnectionString_binhdinh"),
                4 => FirstConnection(sql, "ConnectionString4", "ConnectionString_binhduong"),
                _ => FirstConnection(sql, $"ConnectionString{locationType}")
            };

            if (string.IsNullOrWhiteSpace(conn))
                throw new InvalidOperationException($"ConnectionString chưa cấu hình cho location_type={locationType}.");

            return conn;
        }

        /// <summary>Danh sách location đã biết + LocationType appsettings (để tìm booking lệch chi nhánh).</summary>
        public static IReadOnlyList<int> KnownLocationTypes(IConfiguration configuration)
        {
            var set = new SortedSet<int> { 1, 2, 3, 4, 5 };
            try { set.Add(ResolveLocationType(configuration)); } catch { }
            return set.ToList();
        }

        private static string? FirstConnection(IConfigurationSection sql, params string[] keys)
        {
            foreach (var key in keys)
            {
                var value = sql[key];
                if (!string.IsNullOrWhiteSpace(value))
                    return value;
            }
            return null;
        }
    }
}
