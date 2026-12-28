using System.Text.Json.Serialization;

namespace OpenTicker.Exceptions
{
    [JsonSerializable(typeof(ExceptionDetailClassForSerialization))]
    internal partial class OpenTickerInternalJsonContext : JsonSerializerContext { }
}
