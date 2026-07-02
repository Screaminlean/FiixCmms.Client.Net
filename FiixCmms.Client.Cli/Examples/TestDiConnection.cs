using FiixCmms.Client.Extensions;
using FiixCmms.Client.Models;
using Microsoft.Extensions.DependencyInjection;

namespace FiixCmms.Client.Cli.Examples;

/// <summary>
/// Tests the new DI / IHttpClientFactory path introduced in the config-lifecycle branch.
/// Uses AddFiixClient() to register a FiixCmmsClient via IServiceCollection, then resolves
/// it from the container and exercises a live API call — verifying the factory constructor
/// and options-based configuration end-to-end.
/// </summary>
public static class TestDiConnection
{
    public static async Task RunAsync(FiixCmmsSettings settings)
    {
        Console.WriteLine(@"
╔════════════════════════════════════════════════════════════════╗
║   Test 2: DI / IHttpClientFactory Path (AddFiixClient)        ║
╚════════════════════════════════════════════════════════════════╝
");
        Console.WriteLine("Building DI container via AddFiixClient()...");

        // ── Wire up the container exactly as a real ASP.NET Core app would ──
        var services = new ServiceCollection();

        services.AddFiixClient(options =>
        {
            options.AppKey    = settings.AppKey;
            options.AccessKey = settings.AccessKey;
            options.SecretKey = settings.SecretKey;
            options.BaseUri   = settings.BaseUri;
            options.Timeout   = TimeSpan.FromSeconds(30);
        });

        await using var provider = services.BuildServiceProvider();

        Console.WriteLine("✅ Container built — resolving FiixCmmsClient from DI...");

        var client = provider.GetRequiredService<FiixCmmsClient>();

        Console.WriteLine($"✅ FiixCmmsClient resolved — BaseUri: {client.BaseUri}");
        Console.WriteLine("\n🔄 Sending live API request via IHttpClientFactory transport...");

        try
        {
            var request = client.PrepareFind<Asset>();
            request.Fields = "id, strName";
            request.Limit = 1;

            var response = await client.FindAsync(request);

            if (response.Error != null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n❌ API returned an error");
                Console.WriteLine($"  Code    : {response.Error.Code}");
                Console.WriteLine($"  Leg     : {response.Error.Leg}");
                Console.WriteLine($"  Message : {response.Error.Message ?? "(null)"}");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✅ DI path test PASSED — live API call succeeded");
            Console.ResetColor();
            Console.WriteLine($"   Total assets in system : {response.TotalObjects}");
            if (response.Objects?.Count > 0)
            {
                Console.WriteLine($"   Sample asset           : ID={response.Objects[0].Id}, Name={response.Objects[0].StrName}");
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n❌ Exception during DI path test: {ex.Message}");
            Console.ResetColor();
        }
    }
}
