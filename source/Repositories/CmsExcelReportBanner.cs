using Aspose.Cells;
using System;
using System.Drawing;
using System.IO;

namespace Repositories
{
    /// <summary>
    /// Header Excel dùng chung: logo trái, tên báo cáo giữa, ngày giờ xuất bên dưới.
    /// Tên báo cáo căn giữa vùng cột mở file (không căn giữa cả sheet rộng).
    /// </summary>
    public static class CmsExcelReportBanner
    {
        public const int BannerRowCount = 4;
        private const int VisibleTitleLastCol = 7;

        /// <summary>
        /// Ghi banner 4 dòng đầu. Trả về chỉ số dòng 0-based của hàng tiêu đề cột.
        /// </summary>
        public static int Write(Worksheet ws, string logoPath, string reportTitle, DateTime exportedAt, int columnCount)
        {
            if (ws == null) throw new ArgumentNullException(nameof(ws));
            if (columnCount < 3) columnCount = 3;

            var cells = ws.Cells;
            cells.SetRowHeight(0, 30);
            cells.SetRowHeight(1, 24);
            cells.SetRowHeight(2, 20);
            cells.SetRowHeight(3, 8);

            var bannerFill = Color.FromArgb(244, 248, 243);
            var lineGreen = Color.FromArgb(27, 94, 32);
            for (int r = 0; r < BannerRowCount; r++)
            {
                for (int c = 0; c < columnCount; c++)
                {
                    var cell = cells[r, c];
                    var fill = cell.GetStyle();
                    fill.ForegroundColor = bannerFill;
                    fill.BackgroundColor = bannerFill;
                    fill.Pattern = BackgroundType.Solid;
                    fill.VerticalAlignment = TextAlignmentType.Center;
                    if (r == 2)
                    {
                        fill.Borders[BorderType.BottomBorder].LineStyle = CellBorderType.Medium;
                        fill.Borders[BorderType.BottomBorder].Color = lineGreen;
                    }
                    cell.SetStyle(fill);
                }
            }

            int titleFirstCol = 2;
            int titleLastCol = Math.Min(columnCount - 1, VisibleTitleLastCol);
            if (titleLastCol <= titleFirstCol) titleLastCol = columnCount - 1;
            int titleCols = titleLastCol - titleFirstCol + 1;

            ws.Cells.Merge(0, titleFirstCol, 2, titleCols);
            ws.Cells.Merge(2, titleFirstCol, 1, titleCols);

            var titleCell = cells[0, titleFirstCol];
            titleCell.PutValue(string.IsNullOrWhiteSpace(reportTitle) ? "Báo cáo" : reportTitle.Trim());
            var titleStyle = titleCell.GetStyle();
            titleStyle.Font.IsBold = true;
            titleStyle.Font.Size = 18;
            titleStyle.Font.Color = lineGreen;
            titleStyle.ForegroundColor = bannerFill;
            titleStyle.BackgroundColor = bannerFill;
            titleStyle.Pattern = BackgroundType.Solid;
            titleStyle.HorizontalAlignment = TextAlignmentType.Center;
            titleStyle.VerticalAlignment = TextAlignmentType.Center;
            titleCell.SetStyle(titleStyle);

            var dateCell = cells[2, titleFirstCol];
            dateCell.PutValue("Ngày xuất: " + exportedAt.ToString("dd/MM/yyyy HH:mm"));
            var dateStyle = dateCell.GetStyle();
            dateStyle.Font.Size = 11;
            dateStyle.Font.Color = Color.FromArgb(52, 64, 84);
            dateStyle.ForegroundColor = bannerFill;
            dateStyle.BackgroundColor = bannerFill;
            dateStyle.Pattern = BackgroundType.Solid;
            dateStyle.HorizontalAlignment = TextAlignmentType.Center;
            dateStyle.VerticalAlignment = TextAlignmentType.Center;
            dateStyle.Borders[BorderType.BottomBorder].LineStyle = CellBorderType.Medium;
            dateStyle.Borders[BorderType.BottomBorder].Color = lineGreen;
            dateCell.SetStyle(dateStyle);

            if (!TryAddEmbeddedLogo(ws))
            {
                var resolvedLogo = ResolveLogoPath(logoPath);
                if (!string.IsNullOrEmpty(resolvedLogo) && File.Exists(resolvedLogo))
                    PlaceLogo(ws, ws.Pictures.Add(0, 0, resolvedLogo));
            }

            ws.PageSetup.PrintTitleRows = "$1:$5";
            return BannerRowCount;
        }

        public static string ResolveLogoPath(string logoPath)
        {
            if (string.IsNullOrWhiteSpace(logoPath)) return null;
            if (File.Exists(logoPath) && !logoPath.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
                return logoPath;

            var dir = Path.GetDirectoryName(logoPath);
            if (string.IsNullOrEmpty(dir)) return File.Exists(logoPath) ? logoPath : null;

            var excelPng = Path.Combine(dir, "logo-excel.png");
            if (File.Exists(excelPng)) return excelPng;

            var png = Path.ChangeExtension(logoPath, ".png");
            if (File.Exists(png) && !png.EndsWith("Logo.png", StringComparison.OrdinalIgnoreCase))
                return png;

            return File.Exists(logoPath) ? logoPath : null;
        }

        private static bool TryAddEmbeddedLogo(Worksheet ws)
        {
            try
            {
                var bytes = CmsExcelLogoData.PngBytes;
                if (bytes == null || bytes.Length == 0) return false;
                using (var stream = new MemoryStream(bytes))
                {
                    PlaceLogo(ws, ws.Pictures.Add(0, 0, stream));
                }
                return ws.Pictures.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        private static void PlaceLogo(Worksheet ws, int picIndex)
        {
            var pic = ws.Pictures[picIndex];
            pic.Width = 168;
            pic.Height = 54;
            pic.Left = 8;
            pic.Top = 6;
        }
    }
}
