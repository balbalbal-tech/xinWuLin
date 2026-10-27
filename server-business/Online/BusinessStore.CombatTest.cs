using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.CombatTest;
namespace Jianxia2.BusinessHost;
internal sealed partial class BusinessStore
{
    internal Action<OnlineState>? ValidateCombatTestExtra { get; set; }
    // Startup-only opt-in. Never labels a populated ordinary save as a test save.
    internal void EnableCombatTestWorld(bool enabled, long now, string? approachRulesSha256 = null)
    {
        if (!enabled) return;
        if (approachRulesSha256 is not null && !Adventure.AdventureInitialPolicy.HashValid(approachRulesSha256))
            throw new InvalidDataException("combat_test_approach_identity");
        if (State.CombatTestWorld is not null)
        {
            if (State.CombatTestWorld.ApproachRulesSha256 != approachRulesSha256)
                throw new InvalidDataException("combat_test_approach_fresh_history_required");
            if(_travelMaps is null)throw new InvalidDataException("combat_test_navigation_profile_required");
            _travelMaps.RequireCombatNavigationGeometry(State.CombatTestWorld.NavigationGeometryIdentity);
            CombatTestService.Validate(State); return;
        }
        if (State.Characters.Count != 0 || State.AdventurePlayers.Count != 0 || State.Gameplay.Actors.Count != 0)
            throw new InvalidDataException("combat_test_empty_save_required");
        var next = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(State, Json), Json)!;
        next.CombatTestWorld = new() { WorldId = Guid.NewGuid().ToString("N"), CreatedUnixMs = now, ApproachRulesSha256 = approachRulesSha256, NavigationGeometryIdentity = _travelMaps?.CombatNavigationGeometryIdentity??throw new InvalidDataException("combat_test_navigation_profile_required") };
        Write(next); State.CombatTestWorld = next.CombatTestWorld;
    }
    internal void CommitCombatTest(OnlineState proposal, Action publish, Action validateContext)
    {
        string before = PreparedWholeTransition.Fingerprint(State);
        try
        {
            WritePreparedWholeTransition(proposal, before, validateContext);
            publish();
            CompletePreparedWholePublication();
        }
        catch
        {
            // Definite pre-replace failures discard the private proposal. An
            // ambiguous/committed write stays globally fail-closed until reload.
            if (!WholeTransitionReplacementAttempted && !WholeTransitionUnpublished)
                CompletePreparedWholePublication();
            else LatchWholeTransitionRecoveryRequired();
            throw;
        }
    }
}
