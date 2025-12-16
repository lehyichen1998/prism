using System.Text.Json.Serialization;

namespace Blueberry.Prism.Api.Application.Dtos;

public class PaginatedResponseDto<T>
{
    [JsonPropertyName("data")]
    public IEnumerable<T> data { get; set; } = Enumerable.Empty<T>();

    [JsonPropertyName("total")]
    public int total { get; set; }
}
