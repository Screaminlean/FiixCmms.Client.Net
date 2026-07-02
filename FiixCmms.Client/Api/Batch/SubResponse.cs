using System.Text.Json;
using System.Text.Json.Serialization;

namespace FiixCmms.Client.Api.Batch;

/// <summary>
/// A concrete response type used to deserialize individual sub-responses within a <see cref="BatchResponse"/>.
/// Each sub-response mirrors the base <see cref="Response"/> shape plus optional result data.
/// </summary>
public sealed class SubResponse : Response
{
    /// <summary>
    /// The result objects returned by the sub-request (e.g. from a FindRequest).
    /// Each element is a raw JSON token; deserialize to the target model type as needed.
    /// </summary>
    [JsonPropertyName("objects")]
    public JsonElement[]? Objects { get; set; }

    /// <summary>
    /// Total number of matching objects available server-side for this sub-request.
    /// </summary>
    [JsonPropertyName("totalObjects")]
    public int? TotalObjects { get; set; }
}
