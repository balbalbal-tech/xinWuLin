using Jianxia2.Shared;

namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW local capability revocation, never a grant outcome or inventory authority.
internal static class MobileIronSpearContactLifetime
{
    internal static bool HasCurrentContact(MobileIronSpearState? state, string? token, long now) =>
        state is { ContactToken.Length: > 0 } && token == state.ContactToken && state.ContactExpiresUnixMs > now;

    internal static MobileIronSpearState? Expire(MobileIronSpearState? state, bool requestPending, long now)
    {
        // An already submitted request owns its receipt until existing owner or
        // deadline handling settles it. An expired old lease is not a failed grant.
        if (requestPending || state is not { ContactToken.Length: > 0 } || state.ContactExpiresUnixMs > now) return state;
        // Preserve every confirmed ownership, inventory identity and revision.
        // Only contact-bound actions are revoked, once; no renewal or resend.
        return state with { ContactToken = "", ContactExpiresUnixMs = 0, CanClaim = false,
            Supplies = state.Supplies is null ? null : Array.AsReadOnly(state.Supplies
                .Select(row => row.CanClaim ? row with { CanClaim = false } : row).ToArray()) };
    }
}
