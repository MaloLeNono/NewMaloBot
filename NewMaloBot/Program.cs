using DSharpPlus;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.SlashCommands;
using DSharpPlus.Entities;
using Microsoft.Extensions.DependencyInjection;
using NewMaloBot.Commands;
using NewMaloBot.Handlers;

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
                typeof(Miscellaneous)
                // typeof(Debug) will readd once it contains commands 
            ]);
        });

        builder.ConfigureEventHandlers(b => b
            .AddEventHandlers<ReactionHandler>(ServiceLifetime.Singleton)
            .AddEventHandlers<MessageHandler>(ServiceLifetime.Singleton)
            .AddEventHandlers<StatusHandler>(ServiceLifetime.Singleton)
        );
        
        DiscordClient client = builder.Build();

        await client.ConnectAsync();
        await Task.Delay(-1);
    }
}