namespace FiixCmms.Client;

/// <summary>
/// Configuration options for <see cref="FiixCmmsClient"/>.
/// </summary>
public class FiixCmmsOptions
{
    /// <summary>
    /// The application key issued by Fiix.
    /// </summary>
    public string AppKey { get; set; } = string.Empty;

    /// <summary>
    /// The access key issued by Fiix.
    /// </summary>
    public string AccessKey { get; set; } = string.Empty;

    /// <summary>
    /// The secret key used for HMAC-SHA256 request signing.
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>
    /// The base URI of the Fiix CMMS API endpoint.
    /// Example: <c>https://api.fiix.io/api/</c>
    /// </summary>
    public string BaseUri { get; set; } = string.Empty;

    /// <summary>
    /// HTTP request timeout. Defaults to 30 seconds.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
}
