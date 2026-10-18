namespace Jianxia2.BusinessHost;

// NEW diagnostic projection over the existing live-peer admission comparisons.
// It never allocates, retires or replaces a player, and contains no account IDs.
public readonly record struct MobileSelectionOccupant(bool SameCharacter, bool SameAccount, bool BlocksExactTakeover);

public static class MobileSelectionAdmission
{
    public const string Unsupported = "mobile_bootstrap_character_unsupported";
    public const string AccountOccupied = "mobile_account_already_in_world";
    public const string CapacityReached = "mobile_world_capacity";

    public static string? Rejection(bool twoPlayers, IEnumerable<MobileSelectionOccupant> occupants)
    {
        int others = 0;
        foreach (var occupant in occupants)
        {
            if (!twoPlayers)
            {
                if (occupant.BlocksExactTakeover)
                    return occupant.SameCharacter ? Unsupported :
                        occupant.SameAccount ? AccountOccupied : CapacityReached;
                continue;
            }
            // Preserve the original per-peer order and exact-owner exception.
            if (occupant.SameCharacter)
            {
                if (occupant.BlocksExactTakeover) return Unsupported;
                continue;
            }
            if (occupant.SameAccount) return AccountOccupied;
            others++;
        }
        return others < 2 ? null : CapacityReached;
    }
}
