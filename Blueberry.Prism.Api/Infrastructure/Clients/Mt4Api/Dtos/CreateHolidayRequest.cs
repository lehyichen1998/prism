namespace Blueberry.Prism.Api.Infrastructure.Clients.Mt4Api.Dtos;

public record CreateHolidayRequest(
    string Symbol,
    DateOnly Date,
    int StartTime,
    int EndTime,
    string? Description
);
