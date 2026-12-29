using System.ComponentModel;
using DSharpPlus.Commands;
using DSharpPlus.Commands.ArgumentModifiers;
using DSharpPlus.Entities;
using NewMaloBot.Helpers;

namespace NewMaloBot.Commands;

[Command("game")]
public static class Games
{
    private static readonly string[] EightBallAnswers =
    [
        "It is certain",
        "It is decidedly so",
        "Without a doubt",
        "Yes — definitely",
        "You may rely on it",
        "As I see it, yes",
        "Most likely",
        "Outlook good",
        "Yes",
        "Signs point to yes",
        "Reply hazy, try again",
        "Ask again later",
        "Better not tell you now",
        "Cannot predict now",
        "Concentrate and ask again",
        "Don't count on it",
        "My reply is no",
        "My sources say no",
        "Outlook not so good",
        "Very doubtful"
    ];

    [Command("8ball")]
    [Description("Play 8 ball")]
    public static async ValueTask EightBall(CommandContext ctx, [Description("What would you like to ask?"), MinMaxLength(1, 2000)] string question)
    {
        int randomIndex = Random.Shared.Next(EightBallAnswers.Length);
        string answer = EightBallAnswers[randomIndex];
        string description = $"Your question: {question}\nAnswer: {answer}";
        description = description[..Math.Min(description.Length, 2000)];
        
        var embedBuilder = new DiscordEmbedBuilder()
            .WithColor(DiscordColor.Purple)
            .WithTitle("8 ball :8ball:")
            .WithDescription(description);

        await ctx.RespondAsync(embedBuilder.Build());
    }

    [Command("coin")]
    [Description("Flip a coin")]
    public static async ValueTask CoinFlip(CommandContext ctx)
    {
        string coin = Random.Shared.Next(2) == 0
            ? "Heads" 
            : "Tails";
        
        var embedBuilder = new DiscordEmbedBuilder()
            .WithColor(DiscordColor.Gold)
            .WithTitle("Coin flip :coin:")
            .WithDescription($"It's {coin}!");

        await ctx.RespondAsync(embedBuilder.Build());
    }

    [Command("dice")]
    [Description("Rolls a dice")]
    public static async ValueTask DiceRoll(CommandContext ctx, [Description("Dice sides"), MinMaxValue(1, int.MaxValue - 1)] int sides)
    {
        if (sides is < 1 or int.MaxValue)
        {
            await ctx.RespondAsync(EphemeralMessageHelper.Create("Genuinely what are we doing bruh"));
            return;
        }

        int dice = Random.Shared.Next(1, sides + 1);
        
        var embedBuilder = new DiscordEmbedBuilder()
            .WithColor(DiscordColor.HotPink)
            .WithTitle("Dice roll :game_die:")
            .WithDescription($"Dice sides: {sides}\nIt's {dice}!");

        await ctx.RespondAsync(embedBuilder.Build());
    }
}