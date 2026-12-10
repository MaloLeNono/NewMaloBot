using System.Text.RegularExpressions;
using DSharpPlus;
using DSharpPlus.Entities;
using DSharpPlus.EventArgs;
using NewMaloBot.Models;

namespace NewMaloBot.Handlers;

public partial class UwuifyHandler : IEventHandler<MessageCreatedEventArgs>
{
    public async Task HandleEventAsync(DiscordClient sender, MessageCreatedEventArgs eventArgs)
    {
        if (eventArgs.Author.IsBot)
        {
            return;
        }
        
        var uwuifiedUsersData = UwuifiedUsersData.Load();

        if (!uwuifiedUsersData.UserIds.Contains(eventArgs.Author.Id))
        {
            return;
        }

        string uwuifiedMessage = WordRegex.Replace(eventArgs.Message.Content, m => SkipRegex.IsMatch(m.Value) ? m.Value : Uwuify(m.Value));

        if (uwuifiedMessage.Length > 1997)
        {
            uwuifiedMessage = uwuifiedMessage[..1997];
        }

        uwuifiedMessage += " :3";

        if (string.IsNullOrWhiteSpace(uwuifiedMessage))
        {
            return;
        }

        var messageBuilder = new DiscordMessageBuilder()
            .WithContent(uwuifiedMessage)
            .WithAllowedMentions(Mentions.None);

        await eventArgs.Channel.SendMessageAsync(messageBuilder);
    }

    private static string Uwuify(string word)
    {
        word = Swap(YouRegex, word, "yuw");
        word = Swap(ThisRegex, word, "dis");
        word = Swap(ThatRegex, word, "dat");
        word = Swap(TheRegex, word, "da");
        word = Swap(WhatRegex, word, "wut");
        word = Swap(OveRegex, word, "uv");
        word = Swap(OughRegex, word, "uf");
        word = Swap(LrRegex, word, "w");
        word = word.Replace("!", "~!!");

        return word;
    }

    private static string Swap(Regex regex, string text, string replacement) =>
        regex.Replace(text, m => MatchCase(m.Value, replacement));
    
    private static string MatchCase(string source, string replacement) =>
        source.All(char.IsUpper) && source.Length > 1 ? replacement.ToUpperInvariant()
        : char.IsUpper(source[0]) ? char.ToUpperInvariant(replacement[0]) + replacement[1..]
        : replacement;

    [GeneratedRegex(@"\byou\b", RegexOptions.IgnoreCase, "en-CA")]
    private static partial Regex YouRegex { get; }

    [GeneratedRegex(@"\bthe\b", RegexOptions.IgnoreCase, "en-CA")]
    private static partial Regex TheRegex { get; }

    [GeneratedRegex(@"\bwhat\b", RegexOptions.IgnoreCase, "en-CA")]
    private static partial Regex WhatRegex { get; }
    
    [GeneratedRegex(@"\bthis\b", RegexOptions.IgnoreCase, "en-CA")]
    private static partial Regex ThisRegex { get; }

    [GeneratedRegex(@"\bthat\b", RegexOptions.IgnoreCase, "en-CA")]
    private static partial Regex ThatRegex { get; }

    [GeneratedRegex("(?<!h)ough", RegexOptions.IgnoreCase, "en-CA")]
    private static partial Regex OughRegex { get; }

    [GeneratedRegex("[lr]", RegexOptions.IgnoreCase, "en-CA")]
    private static partial Regex LrRegex { get; }

    [GeneratedRegex("ove(?!r)", RegexOptions.IgnoreCase, "en-CA")]
    private static partial Regex OveRegex { get; }
    
    [GeneratedRegex("(<|https?://)")]
    private static partial Regex SkipRegex { get; }
    
    [GeneratedRegex(@"\S+")]
    private static partial Regex WordRegex { get; }
}
