using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.WantedQuest;
internal sealed partial class WantedWarrantService
{
    internal const int MaximumProfiles = 1000, MaximumBytes = 512 * 1024;
    internal const int InvocationReserveBytes = 32 * 1024, SnapshotGrowthReserveBytes = 64 * 1024;
    internal const string ClockPolicyId = "new-utc-unix-seconds-int32-v1";
    internal static bool Metadata(string? value, int limit) => value is { Length: > 0 } && value.Length <= limit && !value.Any(char.IsControl);
    private static bool TokenValid(string? value) => value is { Length: 64 } && value.All(char.IsAsciiHexDigit);
    internal static bool Pending(StoredWantedWarrantReceipt? r) => r is not null && r.Phase is not ("Finished" or "Interrupted");
    internal static void Validate(OnlineState state)
    {
        if (state.WantedWarrants is null || state.WantedWarrants.Count > MaximumProfiles) throw new InvalidDataException("wanted_warrant_store_schema");
        foreach (var (id, p) in state.WantedWarrants)
        {
            if (p is null || p.CharacterId != id || !state.Characters.ContainsKey(id) ||
                !state.Gameplay.Actors.TryGetValue(id, out var actor) || p.CharacterGeneration != actor.Generation ||
                !state.WantedLifecycles.TryGetValue(id, out var lifecycle) || p.ProfileGeneration != lifecycle.ProfileGeneration ||
                p.Revision is < 1 or > WantedLifecycleService.MaximumRevision) throw new InvalidDataException("wanted_warrant_owner_schema");
            if (p.Vip is { } v && (v.ObservationVersion != 1 || v.ObservationRevision is < 1 or > WantedLifecycleService.MaximumRevision ||
                v.ClockPolicyId != ClockPolicyId || v.ProvenanceKind is not ("trusted-existing-state" or "new-test-fixture") ||
                !Metadata(v.ProvenanceDescription, 512) || v.ObservedAtUtc.Offset != TimeSpan.Zero || v.ObservedAtUtc == default))
                throw new InvalidDataException("wanted_warrant_vip_schema");
            if (p.Receipt is not { } r) { if (p.Revision != 1) throw new InvalidDataException("wanted_warrant_empty_receipt"); continue; }
            if (!TokenValid(r.OperationId) || !TokenValid(r.SourceIdentity) ||
                r.AcceptedOpcode is not (WantedWarrantOp.Use or WantedWarrantOp.Choose or WantedWarrantOp.Close) ||
                r.AcceptedRevision < 1 || r.ResultRevision != p.Revision || r.AcceptedRevision != p.Revision - 1 ||
                r.LifecycleRevision < 1 || r.LifecycleRevision > lifecycle.Revision || r.ActorRevision < 1 || r.ActorRevision > actor.Revision ||
                r.ObservationRevision != (p.Vip?.ObservationRevision ?? 0) || r.ItemIndex < 0 ||
                (r.AcceptedOpcode != WantedWarrantOp.Close && r.ItemIndex < 1) ||
                (r.AcceptedOpcode == WantedWarrantOp.Choose ? !TokenValid(r.Session) || !TokenValid(r.Option) || r.DialogueRevision < 1 : r.Session != "" || r.Option != "" || r.DialogueRevision != 0) ||
                r.Phase is not ("Reserved" or "NewWorldPending" or "NewWorldApplied" or "FightPending" or "FightApplied" or "Finished" or "Interrupted") ||
                (r.ScriptSucceeded && r.Phase != "Finished") || r.FightApplied && !r.NewWorldApplied ||
                (r.NewWorldApplied && r.AcceptedOpcode != WantedWarrantOp.Choose) ||
                r.Code is null || r.Code.Length > 96 || r.Code.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '_') ||
                r.Events is null || r.Events.Count > 8 || r.Events.Sum(x => x.Text?.Length ?? 0) > 4096)
                throw new InvalidDataException("wanted_warrant_receipt_schema");
            if (r.Map != 0 && (!WantedLifecycleWorlds.Source.Contains(r.Map) || r.BaseX <= 0 || r.BaseY <= 0 ||
                (long)r.BaseX + 3 != r.DestinationX || (long)r.BaseY + 3 != r.DestinationY || !TokenValid(r.RegionRegistrationId) || r.RegionHandle < 1))
                throw new InvalidDataException("wanted_warrant_destination_schema");
            if (r.NewWorldApplied && r.Map == 0) throw new InvalidDataException("wanted_warrant_effect_destination");
            long sequence = 1;
            foreach (var e in r.Events)
                if (e is null || e.Sequence != sequence++ || e.Kind is not ("Say" or "Talk" or "NewWorld" or "SetFightState") ||
                    e.Text is null || e.Text.Length > 2048 || e.TaskId != 0) throw new InvalidDataException("wanted_warrant_event_schema");
        }
        if (JsonSerializer.SerializeToUtf8Bytes(state.WantedWarrants, BusinessStore.Json).Length > MaximumBytes)
            throw new InvalidDataException("wanted_warrant_store_budget");
    }
    private void Checkpoint(string phase)
    {
        if (_checkpointing) throw new InvalidOperationException("wanted_warrant_reentry");
        _dirty = true; _checkpointing = true;
        try { BeforePhaseForTest?.Invoke(phase); Validate(_state); if (!_npc.Checkpoint()) throw new IOException("wanted_warrant_save_failed"); _dirty = false; }
        catch { _persistenceFailed = true; throw; }
        finally { _checkpointing = false; }
    }
    internal bool Checkpoint()
    {
        lock (_gate)
        {
            Guard(); if (!_dirty) return true;
            try { Checkpoint("Checkpoint"); return true; }
            catch (Exception ex) when (Expected(ex)) { return false; }
        }
    }
    private static bool Expected(Exception ex) => ex is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException;
    private string Admission(StoredWantedWarrantState? previous)
    {
        if (_dirty || !_npc.IsSaved || !_lifecycle.IsSaved) return "wanted_warrant_save_failed";
        if (previous?.Revision >= WantedLifecycleService.MaximumRevision) return "wanted_warrant_revision_exhausted";
        if (previous is null && _state.WantedWarrants.Count >= MaximumProfiles) return "wanted_warrant_profile_budget";
        int retired = previous?.Receipt is null ? 0 : JsonSerializer.SerializeToUtf8Bytes(previous.Receipt, BusinessStore.Json).Length;
        if ((long)JsonSerializer.SerializeToUtf8Bytes(_state.WantedWarrants, BusinessStore.Json).Length - retired + InvocationReserveBytes > MaximumBytes)
            return "wanted_warrant_store_budget";
        if (!OnlineSnapshotCapacity.CanAdmit(_state, SnapshotGrowthReserveBytes, retired)) return "online_snapshot_budget";
        if (!OnlineSnapshotCapacity.CanAdmitActor(_state, 1024)) return "actor_data_budget_exceeded";
        return "";
    }
}
