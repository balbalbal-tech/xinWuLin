using Jianxia2.Shared;

namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW client presentation boundary, not task authority or a source gameplay rule.
internal static class MobileStarter261SessionLifetime
{
    // Submit ticks again after its caller constructed an intent from a snapshot.
    // If that tick retires the menu, only an explicit state query may proceed.
    internal static bool HasRequiredSnapshot(ushort opcode, StarterStoryReply? reply) =>
        opcode == StarterStoryOp.StateRequest || reply is not null;

    internal static bool ShouldRetire(StarterStoryReply? reply, bool sourceWorld, bool requestPending, long now)
    {
        // A request sent before expiry still owns its reply. The existing request
        // deadline and owner checks settle it; expiry never infers a failed grant.
        if (requestPending) return false;
        // Every profile's finite menu expires. Preserve the separate existing
        // SourceWorld-only inventory expiry check; absent inventory is not expiry.
        return reply?.Menu is { } menu && menu.ExpiresUnixMs <= now ||
            sourceWorld && reply?.InventoryContext is { } inventory && inventory.ExpiresUnixMs <= now;
    }
}
