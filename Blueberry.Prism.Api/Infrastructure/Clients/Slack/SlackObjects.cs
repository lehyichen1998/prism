using System.Text.Json;
using System.Text.Json.Serialization;

namespace Blueberry.Prism.Api.Infrastructure.Clients.Slack;

public class BlockMessage
{
    public Block[]? Blocks { get; set; }
}

public partial class Block
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("text")]
    public TextClass? Text { get; set; }

    [JsonPropertyName("elements")]
    public Element[]? Elements { get; set; }
}

public partial class Element
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("image_url")]
    public Uri? ImageUrl { get; set; }

    [JsonPropertyName("alt_text")]
    public string? AltText { get; set; }

    [JsonPropertyName("text")]
    [JsonConverter(typeof(TextClassOrStringConverter))]
    public object? Text { get; set; }

    [JsonPropertyName("value")]
    public string? Value { get; set; }

    [JsonPropertyName("action_id")]
    public string? ActionId { get; set; }

    [JsonPropertyName("style")]
    public string? Style { get; set; }

    [JsonPropertyName("confirm")]
    public ElementConfirm? Confirm { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }
}

public partial class ElementConfirm
{
    [JsonPropertyName("title")]
    public ConfirmDenyClass? Title { get; set; }

    [JsonPropertyName("text")]
    public ConfirmDenyClass? Text { get; set; }

    [JsonPropertyName("confirm")]
    public ConfirmDenyClass? Confirm { get; set; }

    [JsonPropertyName("deny")]
    public ConfirmDenyClass? Deny { get; set; }
}

public partial class ConfirmDenyClass
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }
}

public partial class TextClass
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("emoji")]
    public bool? Emoji { get; set; }
}

public class TextClassOrStringConverter : JsonConverter<object>
{
    public override object Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            // If the value is a string, return it directly
            return reader.GetString()!;
        }
        else if (reader.TokenType == JsonTokenType.StartObject)
        {
            // If it's an object, deserialize it as TextClass
            return JsonSerializer.Deserialize<TextClass>(ref reader, options)!;
        }

        throw new JsonException("Unexpected token type");
    }

    public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
    {
        if (value is string stringValue)
        {
            writer.WriteStringValue(stringValue);
        }
        else if (value is TextClass textClassValue)
        {
            JsonSerializer.Serialize(writer, textClassValue, options);
        }
        else
        {
            throw new JsonException("Unexpected value type");
        }
    }
}
