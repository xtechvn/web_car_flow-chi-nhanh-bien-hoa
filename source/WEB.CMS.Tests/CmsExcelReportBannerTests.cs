using Aspose.Cells;
using Repositories;

namespace WEB.CMS.Tests;

public class CmsExcelReportBannerTests
{
    [Fact]
    public void Write_inserts_embedded_logo_without_logo_file()
    {
        var wb = new Workbook();
        var ws = wb.Worksheets[0];

        int headerRow0 = CmsExcelReportBanner.Write(
            ws,
            logoPath: Path.Combine(Path.GetTempPath(), "missing-logo-excel.png"),
            reportTitle: "Báo cáo đo lường thời gian sản xuất",
            exportedAt: new DateTime(2026, 12, 22, 22, 59, 0),
            columnCount: 22);

        Assert.Equal(CmsExcelReportBanner.BannerRowCount, headerRow0);
        Assert.True(ws.Pictures.Count >= 1);
        Assert.Equal("Báo cáo đo lường thời gian sản xuất", ws.Cells[0, 2].StringValue);
        Assert.Contains("22/12/2026 22:59", ws.Cells[2, 2].StringValue);
    }
}
