using System.Text.Json;
using System.Text.Json.Serialization;
using FiixCmms.Client.Api;

namespace FiixCmms.Client.Format;

/// <summary>
/// Forces runtime-type serialization for <see cref="Request"/> and all derived types.
/// Required because <see cref="Api.Batch.BatchRequest.Requests"/> is typed as
/// <c>List&lt;Request&gt;</c> — without this converter, System.Text.Json would serialize
/// each element using only the declared base-class properties, stripping all subclass
/// fields (className, fields, limit, name, etc.) before sending to the API.
/// </summary>
internal sealed class RuntimeTypeRequestConverter : JsonConverter<Request>
{
    public override Request Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => throw new NotSupportedException("Request objects are never deserialized by the client.");

    public override void Write(Utf8JsonWriter writer, Request value, JsonSerializerOptions options)
    {
        // Serialize using the actual runtime type so all subclass properties are included.
        // We create a new options instance without this converter to avoid infinite recursion.
        JsonSerializer.Serialize(writer, value, value.GetType(), OptionsWithoutSelf(options));
    }

    /// <summary>
    /// Returns a copy of <paramref name="options"/> with this converter removed to prevent
    /// infinite recursion when delegating back to <see cref="JsonSerializer.Serialize"/>.
    /// </summary>
    private static JsonSerializerOptions OptionsWithoutSelf(JsonSerializerOptions source)
    {
        var copy = new JsonSerializerOptions(source);
        var self = copy.Converters.FirstOrDefault(c => c is RuntimeTypeRequestConverter);
        if (self != null)
            copy.Converters.Remove(self);
        return copy;
    }
}
