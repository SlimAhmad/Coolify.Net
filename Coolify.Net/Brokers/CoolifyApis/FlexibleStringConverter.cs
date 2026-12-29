// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json;
using System.Text.Json.Serialization;

namespace Coolify.Net.Brokers.CoolifyApis
{
    /// <summary>
    /// Reads text that Coolify sometimes sends as a number, or as a list such as custom_network_aliases, which it
    /// takes back as comma separated text. Writes plain text.
    /// </summary>
    internal class FlexibleStringConverter : JsonConverter<string>
    {
        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using JsonDocument document = JsonDocument.ParseValue(ref reader);

            return document.RootElement.ValueKind is JsonValueKind.Array
                ? string.Join(",", document.RootElement.EnumerateArray())
                : document.RootElement.ToString();
        }

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value);
    }
}
