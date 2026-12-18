using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;
using DSharpPlus.Commands;
using DSharpPlus.Entities;
using NewMaloBot.Helpers;
using NewMaloBot.Models;
using NewMaloBot.Services;

namespace NewMaloBot.Commands;

[Command("Misc")]
public partial class Miscellaneous(UwuifiedUsersService uwuifiedUsers)
{
    [Command("morse")]
    [Description("Translate to morse code")]
    public static async ValueTask Morse(CommandContext ctx, [Description("Message to translate")] string message)
    {
        string result = MorseTranslator.Translate(message);

        if (string.IsNullOrWhiteSpace(result))
        {
            await ctx.RespondAsync(EphemeralMessageHelper.Create("Your message contained no translatable characters."));
            return;
        }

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
    [Description("Uwuifies you")]
    public async ValueTask UwuifyUser(CommandContext ctx)
    {
        if (!uwuifiedUsers.Add(ctx.User.Id))
        {
            await ctx.RespondAsync(EphemeralMessageHelper.Create("You are already uwuified."));
            return;
        }
        
        await ctx.RespondAsync(EphemeralMessageHelper.Create("You have been uwuified."));
    }
    
    [Command("deuwuify")]
    [Description("Makes the bot stop humiliating someone")]
    public async ValueTask DeuwuifyUser(CommandContext ctx)
    {
        if (!uwuifiedUsers.Remove(ctx.User.Id))
        {
            await ctx.RespondAsync(EphemeralMessageHelper.Create("You are not uwuified."));
            return;
        }
        
        await ctx.RespondAsync(EphemeralMessageHelper.Create("You have been deuwuified."));
    }

    [Command("ismalo")]
    [Description("Check if this word or sentence is malo's name")]
    public static async ValueTask IsMalo(CommandContext ctx, [Description("Word or sentence to check")] string message)
    {
        bool isMatch = MaloNameRegex.IsMatch(message);
        
        string response = isMatch
            ? $"Yes, {message} is Malo's name!"
            : $"No, {message} is NOT Malo's name :rage:";

        if (response.Length > 2000)
        {
            if (isMatch)
            {
                await ctx.RespondAsync( "That is Malo's name but if I were to say that name along with what I'd usually say then the message wouldn't send because it would be too long");
            }
            else
            {
                await ctx.RespondAsync( "That is NOT Malo's name and the name you said was way too long so I had to say this message instead because you wanted to send a long ass message");
            }

            return;
        }
        
        await ctx.RespondAsync($"No, {response} is NOT Malo's name :rage:");
    }

    [GeneratedRegex(@"^[Mm]\w*(?: \w+)*\z")]
    private static partial Regex MaloNameRegex { get; }
}