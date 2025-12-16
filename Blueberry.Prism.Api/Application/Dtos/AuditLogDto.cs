using System.Text.Json;

namespace Blueberry.Prism.Api.Application.Dtos;

public class AuditLogDto
{
    public Guid Id { get; set; }
    public string? UserName { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string? TargetType { get; set; }
    public JsonDocument? ActionLog { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
