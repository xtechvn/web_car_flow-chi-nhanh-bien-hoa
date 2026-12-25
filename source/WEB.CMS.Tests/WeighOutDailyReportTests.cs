using Entities.ViewModels.Car;
using Repositories.Repositories;
using Utilities;

namespace WEB.CMS.Tests;

public class WeighOutDailyReportTests
{
    [Fact]
        public void ResolveWindow_uses_cutoff_previous_day_to_before_cutoff_report_day()
    {
        var reset = new TimeSpan(17, 55, 0);
        var (start, end) = WeighOutDailyReportRules.ResolveWindow(
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 14), reset);

        Assert.Equal(new DateTime(2026, 11, 30, 17, 55, 0), start);
        Assert.Equal(new DateTime(2026, 12, 14, 17, 55, 0), end);
    }

    [Theory]
    [InlineData("2026-11-30 17:54:59", false)]
    [InlineData("2026-11-30 17:55:00", true)]
    [InlineData("2026-12-14 17:54:59", true)]
    [InlineData("2026-12-14 17:55:00", false)]
    public void Register_window_is_half_open(string stamp, bool expected)
    {
        var (start, end) = WeighOutDailyReportRules.ResolveWindow(
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 14), new TimeSpan(17, 55, 0));
        var at = DateTime.Parse(stamp);
        Assert.Equal(expected, WeighOutDailyReportRules.IsInRegisterWindow(at, start, end));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    [InlineData(2, false)]
    [InlineData(null, false)]
    public void Completed_only_when_B6_weigh_out(int? status, bool expected)
    {
        Assert.Equal(expected, WeighOutDailyReportRules.IsCompletedB6(status));
    }

    [Theory]
    [InlineData(50, 50)]
    [InlineData(100, 100)]
    [InlineData(20, 50)]
    [InlineData(0, 50)]
    public void Page_size_only_50_or_100(int input, int expected)
    {
        Assert.Equal(expected, WeighOutDailyReportRules.NormalizePageSize(input));
    }

    [Fact]
    public void Format_day_month_and_hour()
    {
        var dt = new DateTime(2026, 6, 22, 6, 45, 12);
        Assert.Equal("22-Jun", WeighOutDailyReportRules.FormatDayMonth(dt));
        Assert.Equal("06:45", WeighOutDailyReportRules.FormatHourMinute(dt));
        Assert.Equal("", WeighOutDailyReportRules.FormatHourMinute(null));
    }

    [Fact]
    public void Plate_search_ignores_spaces_and_dashes()
    {
        Assert.True(WeighOutDailyReportRules.PlateMatches("60H-01071", "60h01071"));
        Assert.True(WeighOutDailyReportRules.PlateMatches("60H01071", "01071"));
        Assert.False(WeighOutDailyReportRules.PlateMatches("60H01071", "72B"));
        Assert.True(WeighOutDailyReportRules.PlateMatches("60H01071", ""));
    }

    [Fact]
    public void Kpi_counts_all_registered_but_net_weight_only_completed_B6()
    {
        var rows = new List<CartoFactoryModel>
        {
            Vehicle(1, status: null, net: 1000),
            Vehicle(2, status: 0, net: 2725),
            Vehicle(3, status: 0, net: 8500),
            Vehicle(4, status: 2, net: 500)
        };

        var kpi = VehicleInspectionRepository.BuildKpi(rows);
        Assert.Equal(4, kpi.TotalRegistered);
        Assert.Equal(2, kpi.TotalCompleted);
        Assert.Equal(4, kpi.TotalObd);
        Assert.Equal(11225m, kpi.TotalNetWeightKg);
    }

    [Fact]
    public void Kpi_total_obd_counts_attached_deliveries_on_all_filtered_vehicles()
    {
        var withTwo = Vehicle(1, status: null, net: 1000);
        withTwo.ObdList.Add(new VehicleInspectionObdModel { Delivery = 2, NetWeight = 200 });
        var empty = Vehicle(2, status: 0, net: 0);
        empty.ObdList = new List<VehicleInspectionObdModel>();
        var skipped = Vehicle(3, status: 0, net: 500);
        skipped.ObdList.Add(new VehicleInspectionObdModel { Delivery = 0, NetWeight = 10 });

        var kpi = VehicleInspectionRepository.BuildKpi(new[] { withTwo, empty, skipped });
        Assert.Equal(3, kpi.TotalObd);
        Assert.Equal(510m, kpi.TotalNetWeightKg);
    }

    [Fact]
    public void Map_row_uses_first_obd_dealer_all_obds_and_step_times()
    {
        var item = Vehicle(9, status: 0, net: 2725);
        item.RegisterDateOnline = new DateTime(2026, 6, 22, 6, 45, 0);
        item.VehicleWeighingTimeComeIn = new DateTime(2026, 6, 22, 7, 7, 0);
        item.VehicleWeighingTimeComplete = new DateTime(2026, 6, 22, 7, 20, 0);
        item.VehicleWeighingTimeComeOut = new DateTime(2026, 6, 22, 7, 10, 0);
        item.VehicleTroughTimeComeOut = new DateTime(2026, 6, 22, 7, 20, 0);
        item.VehicleWeightIn = 3210;
        item.VehicleWeightOut = 5950;
        item.VehicleNumber = "60H01071";
        item.ObdList = new List<VehicleInspectionObdModel>
        {
            new() { Delivery = 83163174, NetWeight = 2000, TotalWeight = 2010, ShipToPartyName = "Đại lý A" },
            new() { Delivery = 83163175, NetWeight = 725, TotalWeight = 730, ShipToPartyName = "Đại lý B" }
        };

        var row = VehicleInspectionRepository.MapReportRow(item, 1);
        Assert.Equal("22-Jun", row.RegisterDayMonth);
        Assert.Equal("06:45", row.RegisterTime);
        Assert.Equal("07:07", row.WeighInTime);
        Assert.Equal("07:20", row.WeighOutTime);
        Assert.Equal("07:10", row.IntoTroughTime);
        Assert.Equal("07:20", row.OutTroughTime);
        Assert.Equal("Đại lý A", row.DealerName);
        Assert.Equal(new[] { "83163174", "83163175" }, row.ObdDeliveries);
        Assert.Equal(2725m, row.PxhNetWeightKg);
        Assert.Equal(3210m, row.NetWeightInKg);
        Assert.Equal(5950m, row.NetWeightOutKg);
        Assert.True(row.CompletedB6);
    }

    [Fact]
    public void Allowed_diff_follows_B6_thresholds()
    {
        var small = Vehicle(1, 0, 2725);
        Assert.Equal(20m, small.AllowedDiffKg);
        var mid = Vehicle(2, 0, 15000);
        Assert.Equal(30m, mid.AllowedDiffKg);
        var big = Vehicle(3, 0, 28400);
        Assert.Equal(40m, big.AllowedDiffKg);
    }

    [Fact]
    public void Map_row_uses_summed_delivery_obd_for_pxh_and_dealer_after_obd_update()
    {
        // Xe gắn ObdId cũ Net=0; sau import lại Delivery có SUM 3425 như B6.
        var item = Vehicle(86, status: 0, net: 0);
        item.VehicleNumber = "86C08222";
        item.VehicleWeightIn = 3570m;
        item.VehicleWeightOut = 3430m;
        item.ObdList = new List<VehicleInspectionObdModel>
        {
            new()
            {
                Delivery = 83774546,
                NetWeight = 3425m,
                TotalWeight = 3438.6m,
                ShipToPartyName = "HỘ KINH DOANH TÂN DIỆP"
            }
        };

        var row = VehicleInspectionRepository.MapReportRow(item, 1);
        Assert.Equal("HỘ KINH DOANH TÂN DIỆP", row.DealerName);
        Assert.Equal(new[] { "83774546" }, row.ObdDeliveries);
        Assert.Equal(3425m, row.PxhNetWeightKg);
        Assert.Equal(3570m, row.NetWeightInKg);
        Assert.Equal(3430m, row.NetWeightOutKg);
        Assert.Equal(20m, item.AllowedDiffKg);
        Assert.NotNull(item.TareDiffKg);
        Assert.False(string.IsNullOrWhiteSpace(item.WeightApproveStatus));
    }

    [Fact]
    public void Report_obd_sql_resolves_delivery_latest_version_not_single_obdid()
    {
        var src = File.ReadAllText(FindSourceFile("DAL", "VehicleInspectionDAL.cs"));
        Assert.Contains("GetObdByVehicleIdsHistorical", src);
        Assert.Contains("BestVer AS", src);
        Assert.Contains("WeightByDelivery AS", src);
        Assert.Contains("fn_GetObdBusinessDate(GETDATE())", src);
        Assert.Contains("SUM(o.NetWeight)", src);
        Assert.Contains("GetTroughTimeAggByVehicleIds", src);
        Assert.DoesNotContain("LEFT JOIN dbo.ObdConfig o ON o.ObdId = v.ObdId\nWHERE v.VehicleInspectionId IN", src);
    }

    private static CartoFactoryModel Vehicle(int id, int? status, decimal net)
    {
        return new CartoFactoryModel
        {
            Id = id,
            VehicleWeighingStatus = status,
            ObdList = new List<VehicleInspectionObdModel>
            {
                new() { Delivery = 1, NetWeight = net, TotalWeight = net }
            }
        };
    }

    private static string FindSourceFile(params string[] relativeParts)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            var candidate = Path.Combine(new[] { dir.FullName }.Concat(relativeParts).ToArray());
            if (File.Exists(candidate)) return candidate;
            candidate = Path.GetFullPath(Path.Combine(new[] { dir.FullName, "..", "..", "..", ".." }.Concat(relativeParts).ToArray()));
            if (File.Exists(candidate)) return candidate;
            dir = dir.Parent;
        }
        throw new FileNotFoundException(string.Join("/", relativeParts));
    }
}
