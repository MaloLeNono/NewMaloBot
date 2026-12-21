using DSharpPlus;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using Microsoft.Extensions.DependencyInjection;
using NewMaloBot.Commands;
using NewMaloBot.Handlers;
using NewMaloBot.Services;

namespace NewMaloBot;

internal static class Program
{
    private static async Task Main()
    {
        string? token = Environment.GetEnvironmentVariable("MALOBOT_TOKEN");

        if (token is null)
        {
            Console.WriteLine("Check your environment variables for MALOBOT_TOKEN");
            return;
        }

        var builder = DiscordClientBuilder.CreateDefault(token, DiscordIntents.All | SlashCommandProcessor.RequiredIntents | DiscordIntents.MessageContents);

        builder.UseCommands ((_, extension) =>
        {
            extension.AddCommands([
                typeof(Games),
                typeof(Miscellaneous),
                typeof(Message)
                // typeof(Debug) will readd once it contains commands 
            ]);
        });

        builder.ConfigureEventHandlers(b => b
            .AddEventHandlers<JollyBoardHandler>(ServiceLifetime.Singleton)
            .AddEventHandlers<FihHandler>(ServiceLifetime.Singleton)
            .AddEventHandlers<StatusHandler>(ServiceLifetime.Singleton)
            .AddEventHandlers<UwuifyHandler>(ServiceLifetime.Singleton)
            .AddEventHandlers<WelcomeHandler>(ServiceLifetime.Singleton)
        );

        builder.ConfigureServices(services =>
        {
            services.AddSingleton<UwuifiedUsersService>();
        });
        
        DiscordClient client = builder.Build();

        await client.ConnectAsync();
        await ConnectionChecker.RunAsync(client, TimeSpan.FromMinutes(2), TimeSpan.FromSeconds(2));
    }
}