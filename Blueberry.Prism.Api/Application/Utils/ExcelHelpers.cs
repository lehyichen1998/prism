using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace Blueberry.Prism.Api.Application.Utils;

public static class ExcelConstants
{
    public const string AMOUNT_FORMAT = "_($* #,##0.00;_($* -#,##0.00;_($* \"-\"??_);_(@_)";
}

public static class ExcelHelpers
{
    public static void ApplyCellStyle(ExcelRange cell, ExcelStyle style)
    {
        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
        cell.Style.Font.Color.SetColor(1, style.FontColor.R, style.FontColor.G, style.FontColor.B);
        cell.Style.Fill.BackgroundColor.SetColor(
            1,
            style.BackgroundColor.R,
            style.BackgroundColor.G,
            style.BackgroundColor.B
        );
        cell.Style.Font.Bold = style.IsBold;
        cell.Style.HorizontalAlignment = style.HorizontalAlignment;
        if (style.BottomBorderStyle is not null)
        {
            cell.Style.Border.Bottom.Style = style.BottomBorderStyle.Value;
        }
    }

    public static void WriteCell(ExcelWorksheet worksheet, int row, int column, object? value)
    {
        if (value is null)
        {
            return;
        }

        var cell = worksheet.Cells[row, column];

        cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.General;
        cell.Value = value;

        if (value is decimal)
        {
            cell.Style.Numberformat.Format = ExcelConstants.AMOUNT_FORMAT;
        }
    }
}

public record ExcelStyle
{
    public (byte R, byte G, byte B) FontColor { get; set; }
    public (byte R, byte G, byte B) BackgroundColor { get; set; }
    public bool IsBold { get; set; }
    public ExcelHorizontalAlignment HorizontalAlignment { get; set; } =
        ExcelHorizontalAlignment.Center;
    public ExcelBorderStyle? BottomBorderStyle { get; set; }
}
