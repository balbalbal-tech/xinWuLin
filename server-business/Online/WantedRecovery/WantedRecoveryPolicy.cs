namespace Jianxia2.BusinessHost.WantedRecovery;

// Explicit NEW opt-in configuration. No original general revive policy was recovered.
internal static class WantedRecoveryPolicy
{
    internal const string Id = "new-manual-downed-safe-return-v1";
    internal const int SafeMap = 100, SafeX = 1607, SafeY = 2970;
    internal const int MaximumProfiles = 1000, MaximumBytes = 1024 * 1024;
    internal const int AdmissionGrowthBytes = 16 * 1024, SnapshotGrowthReserveBytes = 16 * 1024;
    // Actual Hp=0/downed prevents all owned player/NPC attacks. Pending source/death
    // receipts are separately rejected; the serialized server gate excludes in-flight
    // strikes. Travel.FightState is a mode flag, not evidence that a strike is running.
}
