using System.Text.Json;
using Blueberry.Prism.Data.Enums;

namespace Blueberry.Prism.Data.Entities;

public class AuditLog
{
    public Guid Id { get; set; }
    public string? UserName { get; set; }
    public AuditActionType ActionType { get; set; }
    public string? TargetType { get; set; }
    public JsonDocument? ActionLog { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
