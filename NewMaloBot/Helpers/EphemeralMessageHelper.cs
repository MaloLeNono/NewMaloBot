using DSharpPlus.Entities;

namespace NewMaloBot.Helpers;

public static class EphemeralMessageHelper
{
    public static DiscordInteractionResponseBuilder Create(string message)
    {
        return new DiscordInteractionResponseBuilder()
            .WithContent(message)
            .AsEphemeral();
    }
}