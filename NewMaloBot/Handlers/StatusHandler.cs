using DSharpPlus;
using DSharpPlus.Entities;
using DSharpPlus.EventArgs;

namespace NewMaloBot.Handlers;

public class StatusHandler : IEventHandler<GuildDownloadCompletedEventArgs>
{
    public async Task HandleEventAsync(DiscordClient sender, GuildDownloadCompletedEventArgs eventArgs)
    {
        DiscordActivity activity = new("New MaloBot", DiscordActivityType.Playing);
        await sender.UpdateStatusAsync(activity);
    }
}