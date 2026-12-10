using System.ComponentModel;
using System.Runtime;
using System.Text;
using DSharpPlus.Commands;
using DSharpPlus.Entities;
using NewMaloBot.Helpers;
using NewMaloBot.Models;

namespace NewMaloBot.Commands;

[Command("Misc")]
public static class Miscellaneous
{
    private static readonly Dictionary<char, string> MorseTable = new()
    {
        { 'a', ".-" },
        { 'b', "-..." },
        { 'c', "-.-." },
        { 'd', "-.." },
        { 'e', "." },
        { 'f', "..-." },
        { 'g', "--." },
        { 'h', "...." },
        { 'i', ".." },
        { 'j', ".---" },
        { 'k', "-.-" },
        { 'l', ".-.." },
        { 'm', "--" },
        { 'n', "-." },
        { 'o', "---" },
        { 'p', ".--." },
        { 'q', "--.-" },
        { 'r', ".-." },
        { 's', "..." },
        { 't', "-" },
        { 'u', "..-" },
        { 'v', "...-" },
        { 'w', ".--" },
        { 'x', "-..-" },
        { 'y', "-.--" },
        { 'z', "--.." },
        { '0', "-----" },
        { '1', ".----" },
        { '2', "..---" },
        { '3', "...--" },
        { '4', "....-" },
        { '5', "....." },
        { '6', "-...." },
        { '7', "--..." },
        { '8', "---.." },
        { '9', "----." },
    };
    
    [Command("morse")]
    [Description("Translate to morse code")]
    public static async ValueTask Morse(CommandContext ctx, [Description("Message to translate")] string message)
    {
        StringBuilder outputBuilder = new();

        foreach (var letter in message.ToLowerInvariant())
        {
            if (letter == ' ')
            {
                if (outputBuilder.Length > 0 && outputBuilder[^1] != '/')
                    outputBuilder.Append("/ ");
            }
            else if (MorseTable.TryGetValue(letter, out string? morse))
            {
                outputBuilder.Append(morse).Append(' ');
            }
        }
        
        string result = outputBuilder.ToString().TrimEnd(' ', '/');

        await ctx.RespondAsync("```"  + result  + "```");
    }

    [Command("fih")]
    [Description("View the thank you fih leaderboard")]
    public static async ValueTask FihLeaderboard(CommandContext ctx)
    {
        var thankYouFihData = ThankYouFihData.Load();

        if (thankYouFihData.ThankYouFihMap.Count == 0)
        {
            await ctx.RespondAsync(EphemeralMessageHelper.Create("No one's been thanked yet. Look at what the world has become."));
            return;
        }

        var sortedLeaderboard = thankYouFihData.ThankYouFihMap.OrderByDescending(k => k.Value);

        StringBuilder embedDescriptionBuilder = new();

        foreach ((ulong userId, uint fihCount) in sortedLeaderboard.Take(10))
        {
            embedDescriptionBuilder.Append($"<@{userId}>: {fihCount}\n");
        }

        var embedBuilder = new DiscordEmbedBuilder
        {
            Title = "Fih Leaderboard :fish:",
            Description = embedDescriptionBuilder.ToString(),
            Color = DiscordColor.Cyan
        };

        await ctx.RespondAsync(embedBuilder.Build());
    }

    [Command("uwuify")]
    [Description("Makes the bot humiliate someone")]
    public static async ValueTask UwuifyUser(CommandContext ctx, [Description("The victim")] DiscordMember member)
    {
        var data = UwuifiedUsersData.Load();
        data.UserIds.Add(member.Id);
        data.Save();
        
        await ctx.RespondAsync(EphemeralMessageHelper.Create("Uwuified user."));
    }
    
    [Command("deuwuify")]
    [Description("Makes the bot stop humiliating someone")]
    public static async ValueTask DeuwuifyUser(CommandContext ctx, [Description("The excused victim")] DiscordMember member)
    {
        var data = UwuifiedUsersData.Load();

        if (!data.UserIds.Remove(member.Id))
        {
            await ctx.RespondAsync(EphemeralMessageHelper.Create("This member is not uwuified."));
            return;
        }
        
        data.Save();
        
        await ctx.RespondAsync(EphemeralMessageHelper.Create("Deuwuified user."));
    }
}