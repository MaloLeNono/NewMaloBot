using DSharpPlus;
using DSharpPlus.Entities;
using DSharpPlus.EventArgs;
using DSharpPlus.Exceptions;
using NewMaloBot.Models;

namespace NewMaloBot.Handlers;

public class JollyBoardHandler :  IEventHandler<MessageReactionAddedEventArgs>, IEventHandler<MessageReactionRemovedEventArgs>
{
    private const ulong JollyCatId = 1572035337083949126;
    private const int JollyBoardThreshold = 3;
    private const ulong JollyBoardChannelId = 1579344805580898334;

    private static readonly SemaphoreSlim Lock = new(1, 1);

    public async Task HandleEventAsync(DiscordClient sender, MessageReactionAddedEventArgs eventArgs)
    {
        if (eventArgs.Emoji.Id != JollyCatId)
        {
            return;
        }

        if (eventArgs.Channel.Id == JollyBoardChannelId)
        {
            return;
        }

        await Lock.WaitAsync();
        try
        {
            DiscordMessage message = await eventArgs.Channel.GetMessageAsync(eventArgs.Message.Id, skipCache: true);

            DiscordReaction? jollyCat = message.Reactions.FirstOrDefault(m => m.Emoji.Id == JollyCatId);
            int jollyCatCount = jollyCat?.Count ?? 0;

            if (jollyCatCount < JollyBoardThreshold)
            {
                return;
            }

            var boardData = JollyBoardData.Load();

            DiscordChannel boardChannel = await eventArgs.Guild!.GetChannelAsync(JollyBoardChannelId);
            DiscordEmbed embed = BuildEmbed(sender, message, jollyCatCount);

            if (!boardData.JollyBoardEntries.TryGetValue(message.Id, out ulong existing))
            {
                DiscordMessage botMessage = await boardChannel.SendMessageAsync(embed);
                boardData.JollyBoardEntries.Add(message.Id, botMessage.Id);
            }
            else
            {
                DiscordMessage botMessage = await boardChannel.GetMessageAsync(existing);
                await botMessage.ModifyAsync(embed);
            }

            boardData.Save();
        }
        finally
        {
            Lock.Release();
        }
    }

    public async Task HandleEventAsync(DiscordClient sender, MessageReactionRemovedEventArgs eventArgs)
    {
        if (eventArgs.Emoji.Id != JollyCatId)
        {
            return;
        }

        if (eventArgs.Channel.Id == JollyBoardChannelId)
        {
            return;
        }

        await Lock.WaitAsync();
        try
        {
            var boardData = JollyBoardData.Load();

            if (!boardData.JollyBoardEntries.TryGetValue(eventArgs.Message.Id, out ulong existing))
            {
                return;
            }

            DiscordMessage message = await eventArgs.Channel.GetMessageAsync(eventArgs.Message.Id, skipCache: true);

            DiscordReaction? jollyCat = message.Reactions.FirstOrDefault(m => m.Emoji.Id == JollyCatId);
            int jollyCatCount = jollyCat?.Count ?? 0;

            DiscordChannel boardChannel = await eventArgs.Guild!.GetChannelAsync(JollyBoardChannelId);

            try
            {
                DiscordMessage botMessage = await boardChannel.GetMessageAsync(existing);

                if (jollyCatCount < JollyBoardThreshold)
                {
                    await botMessage.DeleteAsync();
                }
                else
                {
                    await botMessage.ModifyAsync(BuildEmbed(sender, message, jollyCatCount));
                }
            }
            catch (NotFoundException)
            {
                // post already deleted smh
            }

            if (jollyCatCount < JollyBoardThreshold)
            {
                boardData.JollyBoardEntries.Remove(eventArgs.Message.Id);
            }

            boardData.Save();
        }
        finally
        {
            Lock.Release();
        }
    }

    private static DiscordEmbed BuildEmbed(DiscordClient client, DiscordMessage message, int jollyCatCount)
    {
        var author = new DiscordEmbedBuilder.EmbedAuthor
        {
            Name = message.Author!.GlobalName ?? message.Author.Username,
            IconUrl = message.Author.AvatarUrl
        };

        string jollyCat = DiscordEmoji.FromGuildEmote(client, JollyCatId).ToString();

        var embedBuilder = new DiscordEmbedBuilder
        {
            Color = DiscordColor.Gold,
            Author = author,
            Description = $"{jollyCat} **{jollyCatCount}**\n\n{message.Content}",
            Title = "Jump to message",
            Url = message.JumpLink.ToString()
        };

        DiscordAttachment? image = message.Attachments.FirstOrDefault(a => a.MediaType?.StartsWith("image/") == true);

        if (image?.Url is not null)
        {
            embedBuilder.WithImageUrl(image.Url);
        }

        return embedBuilder.Build();
    }
}
