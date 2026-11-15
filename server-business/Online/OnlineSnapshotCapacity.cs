using System.Text.Json;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessScripts;
using Jianxia2.BusinessHost.WantedRecovery;
using Jianxia2.BusinessHost.PlayerGrowth;

namespace Jianxia2.BusinessHost;

// NEW shared admission policy, not rollback of source effects. Every admitted
// operation fits its complete bounded delta while retaining one terminal source
// invocation for every actionable canonical assignment. Only that assignment's
// terminal invocation may spend its reservation; new acceptance reserves it first.
internal static class OnlineSnapshotCapacity
{
    internal const int MaximumBytes = 8 * 1024 * 1024;
    // Eight <=24KiB NPC events, their additional snapshot indentation, one
    // <=512-byte actor growth, party/scalar growth, and a map-entry receipt fit.
    internal const int NpcEntryGrowthBytes = 256 * 1024;
    internal const int WantedEntryGrowthBytes = 64 * 1024;
    internal const int AccountGrowthBytes = 1024;

    internal static bool HasLifecycleReservation(StoredWantedLifecycle profile) =>
        !profile.RecoveryBlocked && (profile.Tasks[1100] == 1 ||
            profile.Timer500 is { State: "running" } || profile.Region600 is { State: "registered" });

    internal static long LifecycleReserveBytes(OnlineState state, int perProfile,
        uint? spendingLifecycle = null, bool addsLifecycleReservation = false)
    {
        long owners = state.WantedLifecycles.Count(p => p.Key != spendingLifecycle && HasLifecycleReservation(p.Value));
        return checked((owners + (addsLifecycleReservation ? 1 : 0)) * perProfile);
    }

    internal static long WarrantReserveBytes(OnlineState state) =>
        checked((long)state.WantedWarrants.Values.Count(p => WantedWarrantService.Pending(p.Receipt)) * WantedWarrantService.SnapshotGrowthReserveBytes);

    internal static long RecoverySourceReserveBytes(OnlineState state, int perProfile, uint? spending = null) =>
        checked((long)state.WantedRecoveries.Values.Count(p => p.CharacterId != spending && WantedRecoveryService.Pending(p.Receipt) &&
            p.Receipt is { CancelRequired: true, CancelOperationId.Length: 0 }) * perProfile);

    internal static long RecoveryReserveBytes(OnlineState state, uint? spending = null) =>
        checked((long)state.WantedRecoveries.Values.Count(p => WantedRecoveryService.Pending(p.Receipt)) * WantedRecoveryPolicy.SnapshotGrowthReserveBytes +
            RecoverySourceReserveBytes(state, WantedLifecycleService.SnapshotGrowthReserveBytes, spending));

    internal static long GrowthReserveBytes(OnlineState state) => checked((long)state.PlayerGrowth.Values.Count(PlayerGrowthService.Pending) * PlayerGrowthService.SnapshotGrowthReserveBytes);

    internal static long ActiveSkillReserveBytes(OnlineState state) =>
        state.AdventurePlayers.Values.Sum(p => (long)(p.NoviceHunting?.Combat?.Targets.Values.Sum(f=>f.FetterCount)??0)*ActiveSkills.ActiveSkillService.WholeEventReserveBytes) +
        state.AdventurePlayers.Values.Sum(p=>(long)(p.OrdinaryPractice?.Rounds.SelectMany(r=>r.SkillTimeline is{} timeline?timeline.Facets.Values:Enumerable.Empty<OrdinaryPractice.StoredPracticeSkillFacet>()).Sum(f=>f.FetterCount)??0)*ActiveSkills.ActiveSkillService.WholeEventReserveBytes) +
        state.ActiveSkills.Values.Sum(s => s.Whole is not null ? ActiveSkills.ActiveSkillService.RemainingWholeReserve(s) :
            s.PendingCastId.Length != 0 || s.Target.FetterCount > 0 ? (long)ActiveSkills.ActiveSkillService.SnapshotReserveBytes : 0);

    internal static long ActiveSkillSegmentProtectedBytes(OnlineState state) =>
        JsonSerializer.SerializeToUtf8Bytes(new{state.ActiveSkillWorld,state.ActiveSkills},BusinessStore.Json).Length + ActiveSkillReserveBytes(state);
    internal static bool CanAdmitActiveSkill(OnlineState state,int growthBytes,int additionalReserve=0) =>
        ActiveSkillSegmentProtectedBytes(state)+growthBytes+additionalReserve<=2*1024*1024;

    internal static long PracticeReserveBytes(OnlineState state)=>checked(state.AdventurePlayers.Values.Sum(p=>
        (long)OrdinaryPractice.OrdinaryPracticePolicy.RemainingCommands(p)*OrdinaryPractice.OrdinaryPracticePolicy.HitReserveBytes));
    // A positive actor.Revision+1 adds at most one decimal character. Each committed hit spends one unit.
    internal static long PracticeActorReserveBytes(OnlineState state)=>state.AdventurePlayers.Values.Sum(p=>(long)OrdinaryPractice.OrdinaryPracticePolicy.RemainingCommands(p));
    // Bounded numeric hit / bounded ASCII close records, including indented JSON.
    // This reserve is not a measurement of the complete root or an admission bypass.
    internal const int RetaliationCommandReserveBytes = 8192;
    internal static long RetaliationReserveBytes(OnlineState state) => checked(state.AdventurePlayers.Values.Sum(p =>
        (long)OrdinaryRetaliation.OrdinaryRetaliationStructure.ReservedCommands(p.Retaliation) * RetaliationCommandReserveBytes));
    // The actor mutation is Revision+1 only, adding at most one decimal character.
    // Independent phase-2 schema allowance; bounded model sizing is checked separately.
    // Begin still measures the complete staged root before reserving remaining events.
    internal const int LethalTrainingCommandReserveBytes = 8192;
    internal static long LethalTrainingReserveBytes(OnlineState state) => checked(state.AdventurePlayers.Values.Sum(p =>
        (long)OrdinaryLethalTraining.OrdinaryLethalTrainingValidation.ReservedCommands(p.LethalTraining) * LethalTrainingCommandReserveBytes));
    // Producer contract: every remaining mutation changes actor Revision only (+1).
    internal static long LethalTrainingActorReserveBytes(OnlineState state) => state.AdventurePlayers.Values.Sum(p =>
        (long)OrdinaryLethalTraining.OrdinaryLethalTrainingValidation.ReservedCommands(p.LethalTraining));

    internal static long RetaliationActorReserveBytes(OnlineState state) => state.AdventurePlayers.Values.Sum(p =>
        (long)OrdinaryRetaliation.OrdinaryRetaliationStructure.ReservedCommands(p.Retaliation));

    internal static int Bytes(OnlineState state) => JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json).Length;

    internal static bool CanAdmit(OnlineState state, int growthBytes, int retiredBytes = 0,
        uint? spendingLifecycle = null, bool addsLifecycleReservation = false)
    {
        if (growthBytes < 0) throw new ArgumentOutOfRangeException(nameof(growthBytes));
        return (long)Bytes(state) - retiredBytes + growthBytes +
            LifecycleReserveBytes(state, WantedLifecycleService.SnapshotGrowthReserveBytes, spendingLifecycle, addsLifecycleReservation) +
            WantedWorldService.SnapshotReserveBytes(state, spendingLifecycle) + WarrantReserveBytes(state) + RecoveryReserveBytes(state, spendingLifecycle) + GrowthReserveBytes(state) + ActiveSkillReserveBytes(state) + PracticeReserveBytes(state) + OrdinarySparring.OrdinarySparringPolicy.ReserveBytes(state) + RetaliationReserveBytes(state) + LethalTrainingReserveBytes(state) + CombatTest.CombatTestService.ReturnReserveBytes(state) + (OrdinaryGrowth.OrdinaryGrowthService.ReserveBytes(state) + OrdinaryCrafting.OrdinaryCraftingService.ReserveBytes(state) + OrdinaryStorage.OrdinaryStoragePolicy.ReserveBytes(state) + FactionTravel.FactionTravelPolicy.ReserveBytes(state)) <= MaximumBytes;
    }

    internal static bool CanAdmitActor(OnlineState state, int growthBytes,
        uint? spendingLifecycle = null, bool addsLifecycleReservation = false) =>
        (long)NpcLearningService.ActorDataBytes(state.Gameplay) + growthBytes + CombatTest.CombatTestService.ReturnActorReserveBytes(state) +
        LifecycleReserveBytes(state, WantedTurnInService.ActorGrowthReserveBytes, spendingLifecycle, addsLifecycleReservation) +
        (long)state.WantedRecoveries.Values.Count(p => WantedRecoveryService.Pending(p.Receipt)) * 1024 + (long)state.PlayerGrowth.Values.Count(PlayerGrowthService.Pending) * 1024 + (OrdinaryGrowth.OrdinaryGrowthService.ReserveBytes(state) + OrdinaryCrafting.OrdinaryCraftingService.ReserveBytes(state) + OrdinaryStorage.OrdinaryStoragePolicy.ReserveBytes(state) + FactionTravel.FactionTravelPolicy.ReserveBytes(state)) / 16 + PracticeActorReserveBytes(state) + OrdinarySparring.OrdinarySparringPolicy.ActorReserveBytes(state) + RetaliationActorReserveBytes(state) + LethalTrainingActorReserveBytes(state) <= NpcLearningService.MaximumActorDataBytes;

    internal static string? NpcAdmission(OnlineState state, string entry)
    {
        // The fixed learning/transfer source entry changes an actor revision at most three times.
        // Its mutations precede Save, so protect the admitted training tail BEFORE entering Lua.
        foreach(var p in state.AdventurePlayers.Values.Where(p=>OrdinaryPractice.OrdinaryPracticePolicy.RemainingCommands(p)>0||OrdinarySparring.OrdinarySparringPolicy.RemainingCommands(p)>0||OrdinaryRetaliation.OrdinaryRetaliationStructure.ReservedCommands(p.Retaliation)>0||OrdinaryLethalTraining.OrdinaryLethalTrainingValidation.ReservedCommands(p.LethalTraining)>0))
        {
            int reserved=OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(p)+FactionTravel.FactionTravelPolicy.ReservedRevisions(p);
            if(state.Gameplay.Actors[p.CharacterId].Revision>long.MaxValue-reserved-3)return "ordinary_practice_revision_reserved";
        }
        if (!CanAdmitActor(state, entry == "wanted-recovery" ? 0 : NpcLearningService.ActorGrowthReserveBytes)) return "actor_data_budget_exceeded";
        return CanAdmit(state, entry == "server-position" ? WantedMapEntryPersistence.MovementSnapshotReserveBytes : entry == "wanted-warrant" ? WantedWarrantService.SnapshotGrowthReserveBytes : entry == "wanted-recovery" ? 0 : NpcEntryGrowthBytes)
            ? null : "online_snapshot_budget";
    }

    // Staged NEW transactions may shrink an already crowded legacy snapshot.
    // They may not worsen the protected capacity deficit or exceed the reader cap.
    internal static bool CanCommitStaged(OnlineState state, long previousProtectedBytes)
    {
        int bytes = Bytes(state);
        long protectedBytes = bytes + LifecycleReserveBytes(state, WantedLifecycleService.SnapshotGrowthReserveBytes) + WantedWorldService.SnapshotReserveBytes(state) + WarrantReserveBytes(state) + RecoveryReserveBytes(state) + GrowthReserveBytes(state) + ActiveSkillReserveBytes(state) + PracticeReserveBytes(state) + OrdinarySparring.OrdinarySparringPolicy.ReserveBytes(state) + RetaliationReserveBytes(state) + LethalTrainingReserveBytes(state) + CombatTest.CombatTestService.ReturnReserveBytes(state) + (OrdinaryGrowth.OrdinaryGrowthService.ReserveBytes(state) + OrdinaryCrafting.OrdinaryCraftingService.ReserveBytes(state) + OrdinaryStorage.OrdinaryStoragePolicy.ReserveBytes(state) + FactionTravel.FactionTravelPolicy.ReserveBytes(state));
        return bytes <= MaximumBytes && (protectedBytes <= MaximumBytes || protectedBytes <= previousProtectedBytes);
    }

    internal static long ProtectedBytes(OnlineState state) => Bytes(state) +
        LifecycleReserveBytes(state, WantedLifecycleService.SnapshotGrowthReserveBytes) + WantedWorldService.SnapshotReserveBytes(state) + WarrantReserveBytes(state) + RecoveryReserveBytes(state) + GrowthReserveBytes(state) + ActiveSkillReserveBytes(state) + PracticeReserveBytes(state) + OrdinarySparring.OrdinarySparringPolicy.ReserveBytes(state) + RetaliationReserveBytes(state) + LethalTrainingReserveBytes(state) + CombatTest.CombatTestService.ReturnReserveBytes(state) + (OrdinaryGrowth.OrdinaryGrowthService.ReserveBytes(state) + OrdinaryCrafting.OrdinaryCraftingService.ReserveBytes(state) + OrdinaryStorage.OrdinaryStoragePolicy.ReserveBytes(state) + FactionTravel.FactionTravelPolicy.ReserveBytes(state));

    internal static void RequireImportRoom(OnlineState state)
    {
        if (!CanAdmit(state, 0)) throw new InvalidDataException("online_snapshot_budget");
        if (!CanAdmitActor(state, 0)) throw new InvalidDataException("actor_data_budget_exceeded");
    }
}
