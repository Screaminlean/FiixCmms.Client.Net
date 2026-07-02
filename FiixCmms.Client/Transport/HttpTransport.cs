using FiixCmms.Client.Interfaces;
using Microsoft.Extensions.Http;

namespace FiixCmms.Client.Transport;

/// <summary>
/// HTTP transport implementation using HttpClient for sending requests to the Fiix CMMS API.
/// </summary>
public class HttpTransport : ITransport
{
    /// <summary>
    /// The named client key used when registering via <c>AddFiixClient()</c>.
    /// </summary>
    internal const string HttpClientName = "FiixCmmsClient";

    private readonly HttpClient _httpClient;
    private const int StatusCodeOk = 200;
    private const int StatusCodeTooManyRequests = 429;

    /// <summary>
    /// Initializes a new instance of <see cref="HttpTransport"/> with an internally managed
    /// <see cref="HttpClient"/>. Suitable for quick usage; prefer the factory or DI overloads
    /// in production to avoid socket exhaustion.
    /// </summary>
    public HttpTransport()
    {
        _httpClient = new HttpClient();
    }

    /// <summary>
    /// Initializes a new instance of <see cref="HttpTransport"/> with a caller-supplied
    /// <see cref="HttpClient"/>. Use this when managing the client's lifetime externally
    /// (e.g. via <c>IHttpClientFactory</c>).
    /// </summary>
    /// <param name="httpClient">The <see cref="HttpClient"/> instance to use.</param>
    public HttpTransport(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    /// <summary>
    /// Initializes a new instance of <see cref="HttpTransport"/> using an
    /// <see cref="IHttpClientFactory"/> to create the underlying <see cref="HttpClient"/>.
    /// This is the recommended constructor when using Microsoft DI — it prevents socket
    /// exhaustion by letting the factory control connection pooling and lifetime.
    /// </summary>
    /// <param name="factory">The factory used to create the named <see cref="HttpClient"/>.</param>
    public HttpTransport(IHttpClientFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _httpClient = factory.CreateClient(HttpClientName);
    }

    /// <inheritdoc/>
    public async Task<string> SendAsync(
        string uri,
        IDictionary<string, string> headers,
        string requestBody,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, uri)
        {
            Content = new StringContent(requestBody, System.Text.Encoding.UTF8, "text/plain")
        };

        foreach (var header in headers)
        {
            if (header.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }
            request.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        var response = await _httpClient.SendAsync(request, cancellationToken);
        var statusCode = (int)response.StatusCode;

        if (statusCode != StatusCodeOk && statusCode != StatusCodeTooManyRequests)
        {
            throw new HttpRequestException($"HttpClient returned status code {statusCode}");
        }

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        return responseBody;
    }
}
