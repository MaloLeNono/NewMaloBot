using DSharpPlus;
using DSharpPlus.Entities;
using DSharpPlus.EventArgs;
using DSharpPlus.Exceptions;
using NewMaloBot.Models;

namespace NewMaloBot.Handlers;

public class ReactionHandler :  IEventHandler<MessageReactionAddedEventArgs>, IEventHandler<MessageReactionRemovedEventArgs>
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

            var entry = new JollyBoardEntry
            {
                JollyCount = jollyCatCount,
                OriginalChannelId = message.ChannelId
            };

            DiscordChannel boardChannel = await eventArgs.Guild!.GetChannelAsync(JollyBoardChannelId);
            DiscordEmbed embed = BuildEmbed(sender, message, jollyCatCount);

            if (!boardData.JollyBoardEntries.TryGetValue(message.Id, out JollyBoardEntry? existing))
            {
                DiscordMessage botMessage = await boardChannel.SendMessageAsync(embed);
                entry.BotMessageId = botMessage.Id;
                boardData.JollyBoardEntries.Add(message.Id, entry);
            }
            else
            {
                DiscordMessage botMessage = await boardChannel.GetMessageAsync(existing.BotMessageId);
                await botMessage.ModifyAsync(embed);
                existing.JollyCount = jollyCatCount;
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

            if (!boardData.JollyBoardEntries.TryGetValue(eventArgs.Message.Id, out JollyBoardEntry? existing))
            {
                return;
            }

            DiscordMessage message = await eventArgs.Channel.GetMessageAsync(eventArgs.Message.Id, skipCache: true);

            DiscordReaction? jollyCat = message.Reactions.FirstOrDefault(m => m.Emoji.Id == JollyCatId);
            int jollyCatCount = jollyCat?.Count ?? 0;

            DiscordChannel boardChannel = await eventArgs.Guild!.GetChannelAsync(JollyBoardChannelId);

            try
            {
                DiscordMessage botMessage = await boardChannel.GetMessageAsync(existing.BotMessageId);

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
            else
            {
                existing.JollyCount = jollyCatCount;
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

        // ToString() gives "<:name:id>", which Discord renders as the emoji
        string jollyCat = DiscordEmoji.FromGuildEmote(client, JollyCatId).ToString();

        // custom emoji don't render in embed titles, so the count goes in the description
        return new DiscordEmbedBuilder
        {
            Color = DiscordColor.Gold,
            Author = author,
            Description = $"{jollyCat} **{jollyCatCount}**\n\n{message.Content}",
            Title = "Jump to message",
            Url = message.JumpLink.ToString()
        }.Build();
    }
}
