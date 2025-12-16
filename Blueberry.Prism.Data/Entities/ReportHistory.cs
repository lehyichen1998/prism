using System.ComponentModel.DataAnnotations.Schema;
using Blueberry.Prism.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Entities;

[PrimaryKey(nameof(Date), nameof(ReportType))]
public class ReportHistory
{
    public DateOnly Date { get; set; }
    public ReportHistoryType ReportType { get; set; } = ReportHistoryType.SwapHistory;

    [Column(TypeName = "jsonb")]
    public Dictionary<string, decimal> History { get; set; } = new();
}
