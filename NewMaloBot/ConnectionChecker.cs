using DSharpPlus;

namespace NewMaloBot;

internal static class ConnectionChecker
{
    public static async Task RunAsync(DiscordClient client, TimeSpan maxDowntime, TimeSpan checkInterval)
    {
        long lastConnected = Environment.TickCount64;
        using PeriodicTimer timer = new(checkInterval);

        while (await timer.WaitForNextTickAsync())
        {
            if (client.AllShardsConnected)
            {
                lastConnected = Environment.TickCount64;
                continue;
            }

            TimeSpan downtime = TimeSpan.FromMilliseconds(Environment.TickCount64 - lastConnected);

            if (downtime >= maxDowntime)
            {
                Environment.Exit(1);
            }
        }
    }
}