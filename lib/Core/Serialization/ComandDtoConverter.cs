using System.Text.Json;
using System.Text.Json.Serialization;

namespace vmd.ccg.Core.Serialization;

public class CommandDtoConverter : JsonConverter<CommandDto> {
  public override CommandDto? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
    if (reader.TokenType != JsonTokenType.StartObject) {
      throw new JsonException("Expected start of object");
    }

    string? type = null;
    JsonElement? dataElement = null;

    while (reader.Read()) {
      if (reader.TokenType == JsonTokenType.EndObject) break;

      if (reader.TokenType == JsonTokenType.PropertyName) {
        var propertyName = reader.GetString();
        reader.Read();

        if (propertyName == "Type") {
          type = reader.GetString();
        }
        else if (propertyName == "Data") {
          // capture the raw JsonElement from the Data field
          dataElement = JsonElement.ParseValue(ref reader);
        }
      }
    }

    if (type == null || dataElement == null) {
      throw new JsonException("CommandDto missing Type or Data");
    }

    Type commandType = Type.GetType(type) ?? throw new JsonException($"Could not find command Type {type}");

    object deserializedData = JsonSerializer.Deserialize(
      dataElement.Value.GetRawText(),
      commandType,
      options
    ) ?? throw new JsonException($"Could not deserialize {type} instance");

    return new CommandDto(type, (Match.Commands.ICommand)deserializedData);
  }

  public override void Write(Utf8JsonWriter writer, CommandDto value, JsonSerializerOptions options) {
    // just delegate to the default implementation for write
    JsonSerializer.Serialize(writer, value, options);
  }
}
