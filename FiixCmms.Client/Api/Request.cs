using System.Text.Json.Serialization;

namespace FiixCmms.Client.Api;

/// <summary>
/// Base class for all API requests.
/// </summary>
public abstract class Request
{
    /// <summary>
    /// Polymorphic type discriminator required by the Fiix API JSON parser.
    /// Must match the simple class name of the request (e.g. "FindRequest").
    /// </summary>
    [JsonPropertyName("_maCn")]
    public string? MaCn { get; set; }

    public long RequestId { get; set; }
    public ClientVersion? ClientVersion { get; set; }
    public long RequestSentUnixTime { get; set; }
}

/// <summary>
/// Structured client version object required by the Fiix API.
/// The server rejects requests with a plain string version or version below minimum.
/// </summary>
public class ClientVersion
{
    public int Major { get; set; }
    public int Minor { get; set; }
    public int Patch { get; set; }
}
