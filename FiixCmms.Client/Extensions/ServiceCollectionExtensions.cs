using FiixCmms.Client.Transport;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FiixCmms.Client.Extensions;

/// <summary>
/// Extension methods for registering Fiix CMMS client services with Microsoft DI.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="FiixCmmsClient"/> and its dependencies with the DI container,
    /// using <see cref="IHttpClientFactory"/> for correct <see cref="System.Net.Http.HttpClient"/>
    /// lifecycle management (prevents socket exhaustion).
    /// </summary>
    /// <param name="services">The service collection to add to.</param>
    /// <param name="configure">A delegate to configure <see cref="FiixCmmsOptions"/>.</param>
    /// <returns>The original <paramref name="services"/> for chaining.</returns>
    /// <example>
    /// <code>
    /// // Program.cs / Startup.cs
    /// builder.Services.AddFiixClient(options =>
    /// {
    ///     options.AppKey    = builder.Configuration["Fiix:AppKey"]!;
    ///     options.AccessKey = builder.Configuration["Fiix:AccessKey"]!;
    ///     options.SecretKey = builder.Configuration["Fiix:SecretKey"]!;
    ///     options.BaseUri   = builder.Configuration["Fiix:BaseUri"]!;
    /// });
    ///
    /// // Then inject FiixCmmsClient directly:
    /// public class MyService(FiixCmmsClient client) { ... }
    /// </code>
    /// </example>
    public static IServiceCollection AddFiixClient(
        this IServiceCollection services,
        Action<FiixCmmsOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        services.Configure(configure);

        services.AddHttpClient(HttpTransport.HttpClientName, (sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<FiixCmmsOptions>>().Value;
            if (!string.IsNullOrWhiteSpace(options.BaseUri))
            {
                client.BaseAddress = new Uri(options.BaseUri);
            }
            client.Timeout = options.Timeout;
        });

        services.AddTransient<FiixCmmsClient>(sp =>
        {
            var options  = sp.GetRequiredService<IOptions<FiixCmmsOptions>>().Value;
            var factory  = sp.GetRequiredService<IHttpClientFactory>();
            return new FiixCmmsClient(options, factory);
        });

        return services;
    }
}
