using Microsoft.Azure.Functions.Worker;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Builder.BotFramework;
using Microsoft.Bot.Connector.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Rachael.AzureFunction;
using Rachael.AzureFunction.Adapters;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile(
            Path.Combine(context.HostingEnvironment.ContentRootPath,
                         "appsettings.json"),
            optional: true,
            reloadOnChange: false);

        config.AddEnvironmentVariables();
    })
    .ConfigureServices((context, services) =>
    {
        var config = context.Configuration;

        // Move your existing Startup.cs registrations here.
        services
        .AddSingleton<ICredentialProvider, ConfigurationCredentialProvider>()
        .AddSingleton<IStorage, MemoryStorage>(
            (sp) => new MemoryStorage())
        .AddSingleton<UserState>()
        .AddSingleton<ConversationState>()
        .AddSingleton<BotFrameworkAdapter, AdapterWithErrorHandler>()
        .AddTransient<OAuthAuthenticationHeaderHandler>()
        .AddTransient<IOAuthDetailsFactory>((sp) => new OAuthDetailsFactory());
        
        services
        .AddHttpClient(
            "Twitter", c => 
            {
                c.BaseAddress = new Uri("https://api.twitter.com/");
            })
        .AddHttpMessageHandler<OAuthAuthenticationHeaderHandler>();
        
        services
        .AddHttpClient(
            "BotFramework", c => 
            {
                c.BaseAddress = new Uri("https://directline.botframework.com/");
            });

        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
    })
    .Build();

host.Run();