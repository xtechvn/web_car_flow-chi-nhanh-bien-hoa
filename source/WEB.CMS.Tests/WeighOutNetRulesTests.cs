using Entities.ViewModels.Car;
using Repositories.Repositories;
using Utilities;
using Utilities.Contants;

namespace WEB.CMS.Tests;

public class WeighOutNetRulesTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(2, false)]
    [InlineData(3, false)]
    [InlineData(0, false)]
    public void Kind_out_is_the_only_single_value_kind(byte kind, bool expected)
    {
        Assert.Equal(expected, WeighOutNetRules.IsSingleValueKind(kind));
    }

    [Theory]
    [InlineData(1, 0, false)]
    [InlineData(1, 1, true)]
    [InlineData(1, 3, true)]
    [InlineData(2, 1, false)]
    [InlineData(3, 2, false)]
    public void Kind_out_updates_existing_line_instead_of_inserting(byte kind, int existing, bool expected)
    {
        Assert.Equal(expected, WeighOutNetRules.ShouldUpdateExistingOutLine(kind, existing));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(2)]
    [InlineData(0)]
    [InlineData(1)]
    public void Status_change_keeps_the_user_weight(int? newStatus)
    {
        Assert.Equal(5000m, WeighOutNetRules.WeightAfterStatusChange(5000m, newStatus));
        Assert.Null(WeighOutNetRules.WeightAfterStatusChange(null, newStatus));
    }

    [Fact]
    public void Blank_then_da_can_ra_repeatedly_does_not_change_net_out()
    {
        decimal? stored = 5000m;
        for (var i = 0; i < 6; i++)
        {
            stored = WeighOutNetRules.WeightAfterStatusChange(stored, (int)VehicleWeighingStatus.Blank);
            Assert.Equal(5000m, stored);
            stored = WeighOutNetRules.WeightAfterStatusChange(stored, (int)VehicleWeighingStatus.DA_Can_Ra);
            Assert.Equal(5000m, stored);
        }
    }

    [Fact]
    public void Canonical_null_or_empty_is_null()
    {
        Assert.Null(WeighOutNetRules.CanonicalOutKg(null!));
        Assert.Null(WeighOutNetRules.CanonicalOutKg(Array.Empty<decimal>()));
        Assert.Null(WeighOutNetRules.CanonicalOutKg(new[] { 0m, 0m }));
    }

    public static IEnumerable<object[]> CanonicalCases()
    {
        yield return new object[] { new[] { 5000m }, 5000m };
        yield return new object[] { new[] { 5000m, 5000m }, 5000m };
        yield return new object[] { new[] { 5000m, 5000m, 10000m }, 5000m };
        yield return new object[] { new[] { 5000m, 5000m, 10000m, 20000m }, 5000m };
        // 5000 rồi 10000 mà không có dòng lặp 5000: coi là user sửa, không phải cộng dồn.
        yield return new object[] { new[] { 5000m, 10000m }, 10000m };
        yield return new object[] { new[] { 5000m, 5200m }, 5200m };
        yield return new object[] { new[] { 5000m, 5200m, 10200m }, 5200m };
        yield return new object[] { new[] { 0m, 5000m, 5000m }, 5000m };
        yield return new object[] { new[] { 4800m, 4800m, 9600m, 5100m }, 5100m };
    }

    [Theory]
    [MemberData(nameof(CanonicalCases))]
    public void Canonical_ignores_reinserted_duplicates_and_keeps_user_correction(decimal[] raw, decimal expected)
    {
        Assert.Equal(expected, WeighOutNetRules.CanonicalOutKg(raw));
    }

    [Fact]
    public void Canonical_falls_back_to_parent_only_when_lines_have_no_positive_kg()
    {
        Assert.Equal(5950m, WeighOutNetRules.CanonicalOutKg(Array.Empty<decimal>(), 5950m));
        Assert.Equal(5950m, WeighOutNetRules.CanonicalOutKg(new[] { 0m }, 5950m));
        Assert.Equal(5000m, WeighOutNetRules.CanonicalOutKg(new[] { 5000m, 5000m, 10000m }, 10000m));
        Assert.Null(WeighOutNetRules.CanonicalOutKg(Array.Empty<decimal>(), 0m));
        Assert.Null(WeighOutNetRules.CanonicalOutKg(null!, null));
    }

    [Fact]
    public void Repeated_false_inserts_of_displayed_sum_still_resolve_to_original_kg()
    {
        // UI mất line id, blur insert lại đúng số đang hiện, parent = SUM các dòng.
        var lines = new List<decimal> { 5000m };
        for (var i = 0; i < 4; i++)
        {
            var displayed = lines.Sum();
            lines.Add(displayed);
        }

        Assert.Equal(new[] { 5000m, 5000m, 10000m, 20000m, 40000m }, lines);
        Assert.Equal(5000m, WeighOutNetRules.CanonicalOutKg(lines));
    }

    [Fact]
    public void Vehicle_tare_and_net_out_use_canonical_kg_not_sum_of_duplicate_lines()
    {
        var vehicle = VehicleWithOutLines(5000m, 5000m, 10000m);
        vehicle.VehicleWeightOut = 20000m;
        vehicle.ObdList = new List<VehicleInspectionObdModel>
        {
            new() { Delivery = 1, NetWeight = 4200m, TotalWeight = 4500m }
        };

        Assert.Equal(5000m, vehicle.WeighOutNetKg);
        Assert.Equal(800m, vehicle.ActualTare);
        Assert.Equal(5000m, vehicle.WeighOutKeeperLine.Weight);
        Assert.Equal(2, vehicle.WeighOutKeeperLine.Id);
    }

    [Fact]
    public void Vehicle_without_kind1_lines_falls_back_to_vehicle_weight_out()
    {
        var vehicle = new CartoFactoryModel { VehicleWeightOut = 5950m };
        Assert.Equal(5950m, vehicle.WeighOutNetKg);
        Assert.Null(vehicle.WeighOutKeeperLine);
    }

    [Fact]
    public void User_correction_on_later_kind1_line_becomes_net_out()
    {
        var vehicle = VehicleWithOutLines(5000m, 5200m);
        vehicle.VehicleWeightOut = 10200m;

        Assert.Equal(5200m, vehicle.WeighOutNetKg);
        Assert.Equal(2, vehicle.WeighOutKeeperLine.Id);
        Assert.Equal(5200m, vehicle.WeighOutKeeperLine.Weight);
    }

    [Fact]
    public void Report_row_does_not_sum_duplicate_kind1_lines()
    {
        var item = VehicleWithOutLines(5000m, 5000m, 10000m);
        item.VehicleWeightOut = 20000m;
        item.VehicleWeighingStatus = (int)VehicleWeighingStatus.DA_Can_Ra;
        item.ObdList = new List<VehicleInspectionObdModel>
        {
            new() { Delivery = 83163174, NetWeight = 4200m, TotalWeight = 4500m, ShipToPartyName = "Đại lý A" }
        };

        var row = VehicleInspectionRepository.MapReportRow(item, 1);
        Assert.Equal(5000m, row.NetWeightOutKg);
    }

    [Fact]
    public void Report_row_still_uses_parent_weight_when_no_multi_lines()
    {
        var item = new CartoFactoryModel
        {
            Id = 9,
            VehicleWeightOut = 5950m,
            VehicleWeighingStatus = (int)VehicleWeighingStatus.DA_Can_Ra
        };

        var row = VehicleInspectionRepository.MapReportRow(item, 1);
        Assert.Equal(5950m, row.NetWeightOutKg);
    }

    [Fact]
    public void Insert_script_upserts_kind1_and_does_not_sum_parent_weight()
    {
        var sql = File.ReadAllText(FindSourceFile("Scripts", "vehicle_multi_weight.sql"));
        Assert.Contains("Kind 1 = Net cân đầu ra", sql);
        Assert.Contains("IF @WeightKind = 1 AND EXISTS", sql);
        Assert.Contains("SET VehicleWeightOut = ISNULL(@Weight, 0)", sql);
        Assert.DoesNotContain("VehicleWeightOut = @ParentSum", sql);
        Assert.Contains("SET @ParentSum = ISNULL(@Weight, 0)", sql);
        Assert.Contains("VehicleWeightOut = ISNULL(@Weight, 0)", sql);
    }

    [Fact]
    public void Repair_script_collapses_duplicate_kind1_with_the_same_canonical_rule()
    {
        var sql = File.ReadAllText(FindSourceFile("Scripts", "bien_hoa", "07_repair_weigh_out_kind1.sql"));
        Assert.Contains("WeightKind = 1", sql);
        Assert.Contains("@Kg = @Canonical OR @Kg = @RawSum", sql);
        Assert.Contains("DELETE m", sql);
        Assert.Contains("VehicleWeightOut = c.CanonicalKg", sql);
    }

    [Fact]
    public void List_vehicles_js_renders_canonical_kind1_and_compares_numeric_kg_on_blur()
    {
        var multi = File.ReadAllText(FindSourceFile("WEB.CMS", "wwwroot", "modules", "multi-weight.js"));
        var list = File.ReadAllText(FindSourceFile("WEB.CMS", "wwwroot", "modules", "listVehicles.js"));

        Assert.Contains("canonicalOutKg: function", multi);
        Assert.Contains("singleOutLines: function", multi);
        Assert.Contains("weight === originalWeight", multi);
        Assert.Contains("_multiWeight.canonicalOutKg(item)", list);
        Assert.Contains("_multiWeight.singleOutLines(item, weightOut)", list);
        Assert.DoesNotContain("outLines = [{ id: 0, weight: weightOut }]", list);
    }

    private static CartoFactoryModel VehicleWithOutLines(params decimal[] weights)
    {
        var vehicle = new CartoFactoryModel { Id = 11, MultiWeightList = new List<VehicleMultiWeightModel>() };
        for (var i = 0; i < weights.Length; i++)
        {
            vehicle.MultiWeightList.Add(new VehicleMultiWeightModel
            {
                Id = i + 1,
                VehicleInspectionId = 11,
                WeightKind = VehicleMultiWeightModel.KindOut,
                LineNo = i + 1,
                Weight = weights[i]
            });
        }
        return vehicle;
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
