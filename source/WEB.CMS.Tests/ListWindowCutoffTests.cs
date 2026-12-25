namespace WEB.CMS.Tests;

public class ListWindowCutoffTests
{
    [Fact]
    public void Six_step_list_scripts_keep_current_shift_until_midnight()
    {
        var sql = File.ReadAllText(FindSourceFile("Scripts", "bien_hoa", "08_fix_list_prevdatetime_cutoff.sql"));

        foreach (var sp in new[]
        {
            "SP_GetListVehicleInspection",
            "SP_GetListVehicleProcessingIsLoading",
            "SP_GetListVehicleCallTheScale",
            "SP_GetListVehicleWeighedInput",
            "SP_GetListVehicleCarCallList",
            "SP_GetListVehicleListVehicles"
        })
        {
            Assert.Contains("CREATE OR ALTER PROCEDURE [dbo].[" + sp + "]", sql);
        }

        Assert.Equal(12, Count(sql, "AND RegisterDateOnline <= @RegisterDateOnline"));
        Assert.Equal(6, Count(sql, "ORDER BY RegisterDateOnline DESC"));
        Assert.Equal(5, Count(sql, "AND V.RegisterDateOnline <= @RegisterDateOnline"));
        Assert.DoesNotContain("CAST(RegisterDateOnline AS DATE) = CAST(@RegisterDateOnline AS DATE)", sql);
        Assert.Contains("V.RegisterDateOnline <= @RegisterDateOnline", sql);
        Assert.DoesNotContain("SP_GetListRegisteredVehicle", sql);
    }

    [Theory]
    [InlineData("2026-12-21 16:30:00", "2026-12-21 16:30:42", false)]
    [InlineData("2026-12-21 16:30:00", "2026-12-21 14:58:12", true)]
    [InlineData("2026-12-22 16:30:00", "2026-12-21 16:30:42", true)]
    [InlineData("2026-12-22 16:30:00", "2026-12-21 09:37:33", false)]
    public void Shift_window_includes_registration_only_until_query_cutoff(string cutoffText, string registeredText, bool expected)
    {
        var cutoff = DateTime.Parse(cutoffText);
        var registered = DateTime.Parse(registeredText);
        var windowStart = cutoff.AddDays(-1).AddMinutes(-5);

        var inWindow = registered > windowStart && registered <= cutoff;
        Assert.Equal(expected, inWindow);
    }

    private static int Count(string text, string value)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(value, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += value.Length;
        }
        return count;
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
