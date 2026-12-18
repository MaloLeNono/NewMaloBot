using DSharpPlus;
using DSharpPlus.Entities;
using DSharpPlus.EventArgs;

namespace NewMaloBot.Handlers;

public class WelcomeHandler : IEventHandler<GuildMemberAddedEventArgs>, IEventHandler<GuildMemberRemovedEventArgs>
{
    private const ulong GeneralChannelId = 1571632271298138194;
    
    public async Task HandleEventAsync(DiscordClient sender, GuildMemberAddedEventArgs eventArgs)
    {
        DiscordChannel channel = await eventArgs.Guild.GetChannelAsync(GeneralChannelId);
        
        await channel.SendMessageAsync(GetEmbed($"Welcome, {eventArgs.Member.DisplayName}!",
            DiscordColor.Blue,
            eventArgs.Member.DisplayAvatarUrl));
    }

    public async Task HandleEventAsync(DiscordClient sender, GuildMemberRemovedEventArgs eventArgs)
    {
        DiscordChannel channel = await eventArgs.Guild.GetChannelAsync(GeneralChannelId);
        await channel.SendMessageAsync(GetEmbed($"Goodbye, {eventArgs.Member.DisplayName}!",
            DiscordColor.Red,
            eventArgs.Member.DisplayAvatarUrl));
    }

    private static DiscordEmbed GetEmbed(string title, DiscordColor color, string memberImageUrl)
    {
        return new DiscordEmbedBuilder
        {
            Title = title,
            Color = DiscordColor.Red,
        }.WithThumbnail(memberImageUrl).Build();
    }
}