using DSharpPlus;
using DSharpPlus.Entities;
using DSharpPlus.EventArgs;
using NewMaloBot.Helpers;
using NewMaloBot.Services;

namespace NewMaloBot.Handlers;

public class UwuifyHandler(UwuifiedUsersService uwuifiedUsers) : IEventHandler<MessageCreatedEventArgs>
{
    public async Task HandleEventAsync(DiscordClient sender, MessageCreatedEventArgs eventArgs)
    {
        if (eventArgs.Author.IsBot)
        {
            return;
        }
        
        if (!uwuifiedUsers.Contains(eventArgs.Author.Id))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(eventArgs.Message.Content)) return;

        var messageBuilder = new DiscordMessageBuilder()
            .WithContent(Uwuifier.Uwuify(eventArgs.Message.Content))
            .WithAllowedMentions(Mentions.None);

        await eventArgs.Message.RespondAsync(messageBuilder);
    }
}
