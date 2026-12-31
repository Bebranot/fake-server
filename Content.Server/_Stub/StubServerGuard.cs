using System.Collections.Concurrent;
using Robust.Shared.Network;
using Robust.Shared.Player;
using Robust.Shared.Timing;

namespace Content.Server._Stub;

/// <summary>
/// Per-session rate limiter and abuse guard for blocked actions on the hub stub server.
/// Drops abusive requests and disconnects clients that flood blocked endpoints.
/// </summary>
public static class StubServerGuard
{
    /// <summary>
    /// Runtime flag for stub hardening guards (kept non-const to avoid unreachable-code warnings on minimal hooks).
    /// </summary>
    public static readonly bool Enabled = true;

    private static readonly TimeSpan Window = TimeSpan.FromSeconds(10);
    private const int LogThreshold = 4;
    private const int DisconnectThreshold = 12;

    private sealed class FloodEntry
    {
        public DateTime WindowStartUtc;
        public int Count;
        public bool Logged;
    }

    private static readonly ConcurrentDictionary<NetUserId, FloodEntry> Entries = new();
    private static readonly ISawmill Sawmill = Logger.GetSawmill("stub.guard");

    /// <summary>
    /// Records a blocked gameplay/chat/vote/command action for the given session.
    /// Disconnects the client if it repeatedly floods blocked endpoints within the sliding window.
    /// Returns true if the client was disconnected.
    /// </summary>
    public static bool RecordBlockedAction(ICommonSession? session, string reason)
    {
        if (session == null)
            return false;

        var now = DateTime.UtcNow;
        var userId = session.UserId;
        var entry = Entries.GetOrAdd(userId, _ => new FloodEntry { WindowStartUtc = now });

        bool shouldLog = false;
        bool shouldDisconnect = false;
        int count;

        lock (entry)
        {
            if (now - entry.WindowStartUtc > Window)
            {
                entry.WindowStartUtc = now;
                entry.Count = 0;
                entry.Logged = false;
            }

            entry.Count++;
            count = entry.Count;

            if (count >= LogThreshold && !entry.Logged)
            {
                entry.Logged = true;
                shouldLog = true;
            }

            if (count >= DisconnectThreshold)
            {
                shouldDisconnect = true;
            }
        }

        if (shouldLog)
        {
            Sawmill.Warning(
                "Blocked repeated {Reason} attempts from {Name} ({UserId}): {Count} in {Window}s",
                reason,
                session.Name,
                userId,
                count,
                Window.TotalSeconds);
        }

        if (shouldDisconnect)
        {
            Entries.TryRemove(userId, out _);
            Sawmill.Warning(
                "Disconnecting {Name} ({UserId}) for flooding blocked action '{Reason}' ({Count} in {Window}s)",
                session.Name,
                userId,
                reason,
                count,
                Window.TotalSeconds);

            if (session.Channel.IsConnected)
                session.Channel.Disconnect("Disconnected due to excessive blocked requests.");

            return true;
        }

        return false;
    }

    /// <summary>
    /// Clears flood-tracking state when a client disconnects to avoid retaining stale entries.
    /// </summary>
    public static void ClearSession(NetUserId userId)
    {
        Entries.TryRemove(userId, out _);
    }
}
