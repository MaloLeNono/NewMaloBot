using System.Text.RegularExpressions;
using DSharpPlus;
using DSharpPlus.Entities;
using DSharpPlus.EventArgs;
using NewMaloBot.Models;

namespace NewMaloBot.Handlers;

public class MessageHandler : IEventHandler<MessageCreatedEventArgs>
{
    private static readonly string[] ThankYouVariations =
    [
        "thanks", "thank you", "thank u", "thankyou", "thanku",
        "thanks a lot", "thanks so much", "thank you so much",
        "many thanks", "much appreciated", "appreciate it", "appreciate you", "cheers",
        "ty", "tysm", "tyvm", "thx", "thnx", "thnks", "thks",
        "thank", "thankies", "thankss", "thanksss", "tyty",
        "thamk", "thamks", "thamk you", "thnak", "thnaks", "thnak you",
        "tahnks", "tahnk you", "thakns", "thansk", "thankd", "thnk you", "thabks", "thabk you",
        "merci", "mrc", "gracias", "obrigado", "obrigada"
    ];

    private static readonly Regex ThankYouRegex = new(
        @"\b(" + string.Join("|", ThankYouVariations.Select(Regex.Escape)) + @"|t+y+|thx+|than+k+s*)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled
    );
    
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

        if (!ThankYouRegex.IsMatch(eventArgs.Message.Content))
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

