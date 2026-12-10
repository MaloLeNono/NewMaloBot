using DSharpPlus;
using DSharpPlus.Entities;
using DSharpPlus.EventArgs;
using NewMaloBot.Helpers;
using NewMaloBot.Models;

namespace NewMaloBot.Handlers;

public class FihHandler : IEventHandler<MessageCreatedEventArgs>
{
    private static readonly Lock FihLock = new();
    
    public async Task HandleEventAsync(DiscordClient sender, MessageCreatedEventArgs eventArgs)
    {
        if (eventArgs.Message.MessageType != DiscordMessageType.Reply)
        {
            return;
        }

        DiscordUser? repliedUser = eventArgs.Message.ReferencedMessage?.Author;

        if (repliedUser is null)
        {
            return;
        }

        if (repliedUser.Id == eventArgs.Author.Id || repliedUser.IsBot || eventArgs.Author.IsBot)
        {
            return;
        }

        if (!ThankYouDetector.ContainsThankYou(eventArgs.Message.Content))
        {
            return;
        }

        lock (FihLock)
        {
            var thankYouFihs = ThankYouFihData.Load();

            thankYouFihs.ThankYouFihMap[repliedUser.Id] = thankYouFihs.ThankYouFihMap.GetValueOrDefault(repliedUser.Id) + 1;

            thankYouFihs.Save();
        }

        await eventArgs.Channel.SendMessageAsync($"**{repliedUser.GlobalName}** received a thank you fih :fish:");
    }
}

