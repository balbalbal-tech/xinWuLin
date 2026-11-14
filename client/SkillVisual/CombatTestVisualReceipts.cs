using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

namespace Jianxia2.Client.SkillVisual;

// Values copied from the controller's complete, saved server skill pages. This
// is presentation admission, never an alternative way to learn/cast a skill.
internal sealed record CombatTestLearnedExecutionSkill(int SkillId, int Level,
    int MaximumExecutableLevel, bool Supported, bool Passive, string ExecutionKind,
    int WeaponRequirementMask, int SourceClientSkillId);

internal sealed class CombatTestLearnedExecutionContext
{
    private readonly uint _character;
    private readonly int _generation, _weapon, _learnedCount;
    private readonly string _session, _catalog, _learned;
    private readonly long _revision;
    internal CombatTestLearnedExecutionSkill Skill { get; }
    internal int BeforeHp { get; }
    internal int BeforeMana { get; }
    internal int BeforeStamina { get; }
    internal long BeforeServerTime { get; }
    private CombatTestLearnedExecutionContext(CombatTestState state, string session, CombatTestLearnedExecutionSkill skill)
    { _character=state.CharacterId; _generation=state.Generation; _weapon=state.EquippedWeaponType; _learnedCount=state.LearnedSkillCount;
      _session=session; _catalog=state.SkillCatalogSha256; _learned=state.LearnedSkillsSha256;
      _revision=state.Revision; Skill=skill; BeforeHp=state.Hp; BeforeMana=state.Mana; BeforeStamina=state.Stamina; BeforeServerTime=state.Combat?.ServerTimeMs ?? -1; }

    internal static CombatTestLearnedExecutionContext? Capture(CombatTestState? beforeState,
        string movementSession, IReadOnlyList<CombatTestLearnedExecutionSkill>? completeSkills, int skillId)
    {
        if (beforeState is not { Enabled:true, Map:105, PolicyId:CombatTestContract.Policy } state || state.CharacterId==0 || state.Generation<=0 ||
            state.Revision<0 || string.IsNullOrWhiteSpace(movementSession) ||
            !Hash(state.SkillCatalogSha256) || !Hash(state.LearnedSkillsSha256) ||
            completeSkills is null || completeSkills.Count is <1 or >4096 ||
            completeSkills.Count!=state.LearnedSkillCount ||
            completeSkills.Any(s=>s is null || s.SkillId<=0 || s.Level is <1 or >255) ||
            completeSkills.Select(s=>s.SkillId).Distinct().Count()!=completeSkills.Count) return null;
        var copied=completeSkills.ToArray();
        string canonical=string.Join("\n",copied.OrderBy(s=>s.SkillId).Select(s=>
            s.SkillId.ToString(CultureInfo.InvariantCulture)+":"+s.Level.ToString(CultureInfo.InvariantCulture)));
        if (Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical))).ToLowerInvariant()!=state.LearnedSkillsSha256)
            return null;
        var skill=copied.SingleOrDefault(s=>s.SkillId==skillId);
        if (skill is not { Supported:true, Passive:false } ||
            !(skill.ExecutionKind=="test-proxy-single-impact" || CombatTestVisualReceipts.SourcePrimaryMapping(skill.SkillId,skill.SourceClientSkillId,skill.Level,skill.MaximumExecutableLevel,skill.ExecutionKind) || skill is {SkillId:2439, SourceClientSkillId:11392, ExecutionKind:"test-proxy-circle-pulse"}) ||
            skill.MaximumExecutableLevel<1 || skill.MaximumExecutableLevel>skill.Level ||
            !WeaponMatches(skill.WeaponRequirementMask,state.EquippedWeaponType)) return null;
        if (skill.ExecutionKind=="new-level60-source-type1-primary" && (state.Level!=60 || state.Potential!=0)) return null;
        return new(state,movementSession,skill);
    }
    internal bool Matches(CombatTestViewBinding binding, CombatTestState after, CombatTestActionRequest command) =>
        binding.CharacterId==_character && binding.CharacterGeneration==_generation && binding.MovementSession==_session &&
        after.CharacterId==_character && after.Generation==_generation && after.SkillCatalogSha256==_catalog &&
        after.LearnedSkillsSha256==_learned && after.LearnedSkillCount==_learnedCount && after.EquippedWeaponType==_weapon &&
        command.MovementSession==_session && command.Generation==_generation && command.ExpectedTestRevision==_revision &&
        command.SkillId==Skill.SkillId && command.SkillLevel>=1 && command.SkillLevel<=Skill.MaximumExecutableLevel;
    private static bool Hash(string? value)=>value is {Length:64}&&value.All(char.IsAsciiHexDigit);
    private static bool WeaponMatches(int mask,int type)=> mask==-1 ||
        type is >=0 and <=14 && (mask&(1<<type))!=0 || type==-1 && (mask&(1<<15))!=0;
}

// NEW test-world visual receipt policy. It is deliberately separate from the
// ActiveSkill Whole/Ordinary contracts and never creates a gameplay event.
internal sealed record CombatTestVisualBatch(CombatTestViewBinding Binding, string CombatEpoch,
    string OperationId, int SkillId, int SkillLevel, long TargetId, int TargetGeneration,
    long TargetRevision, string TargetModelPath, IReadOnlyList<CombatTestCombatEvent> Events)
{
    // Explicit identity copied from the validated learned page, never guessed
    // from a UI name, icon family or another skill's available effect.
    internal int SourceClientSkillId { get; init; }
    internal string ExecutionKind { get; init; } = "";
    // Record clones retain origin, but never inherit admission object identity.
    internal bool SourcePrimaryOrigin { get; private set; }
    internal void MarkSourcePrimaryOrigin() => SourcePrimaryOrigin = true;
    internal IReadOnlyList<CombatTestAreaTargetReceipt> AreaTargets { get; init; } = Array.Empty<CombatTestAreaTargetReceipt>();
    internal long FirstEventId => Events[0].EventId;
    internal long LastEventId => Events[^1].EventId;
    internal bool TargetDied => Events.Any(e => e.Kind == "Death");
}

/// <summary>Consumes an already owner-validated, saved response. Only the exact
/// current cast command can yield a visual batch. Reads/replay/recovery establish
/// watermarks without presenting history. Rejected visuals are never retried.</summary>
internal sealed partial class CombatTestVisualReceipts
{
    // Transient presentation admission, NOT the server arithmetic stamp. Only a
    // fully validated Saved current-command receipt below can mint this identity.
    // Weak object identity deliberately rejects `with` copies and hand-built
    // source-kind batches, even when all visible strings happen to match.
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<CombatTestVisualBatch, object> SourceAdmissions = new();
    internal static bool SourcePrimaryMapping(int id, int source, int level, int maximum, string kind) =>
        kind == "new-level60-source-type1-primary" && id is (35 or 36 or 38 or 39 or 41 or 46) && level == 1 && maximum == 1 &&
        source == (id switch { 35 => 11069, 36 => 11070, 38 => 11072, 39 => 11073, 41 => 11075, 46 => 11046, _ => -1 });
    internal static bool AdmittedSingleImpact(CombatTestVisualBatch batch) =>
        batch.ExecutionKind == "test-proxy-single-impact" && !batch.SourcePrimaryOrigin ||
        SourcePrimaryMapping(batch.SkillId,batch.SourceClientSkillId,batch.SkillLevel,1,batch.ExecutionKind) &&
        batch.SourcePrimaryOrigin && SourceAdmissions.TryGetValue(batch,out _);
    private readonly CombatTestMonsterProjection _projection = new();
    private long _watermark;
    internal string Diagnostic { get; private set; } = "inactive";
    internal bool LastSnapshotAccepted { get; private set; }
    internal long Watermark => _watermark;
    internal bool Bind(CombatTestViewBinding binding)
    {
        var previous = _projection.Frame?.Binding;
        if (!_projection.Bind(binding)) { Retire(); return Reject("invalid_visual_view_binding"); }
        if (previous != binding) _watermark = 0;
        Diagnostic = "awaiting_visual_baseline"; return true;
    }
    internal void Retire() { _projection.Retire(); _watermark = 0; LastSnapshotAccepted = false; Diagnostic = "inactive"; }
    internal bool ObserveSnapshot(CombatTestViewBinding captured, CombatTestState state)
    {
        LastSnapshotAccepted = false;
        if (!_projection.TryApply(captured, state)) return Reject(_projection.Diagnostic);
        LastSnapshotAccepted = true;
        _watermark = Math.Max(_watermark, state.Combat!.LastEventId);
        Diagnostic = "snapshot_without_historical_replay"; return true;
    }

    internal bool TryConsume(CombatTestViewBinding captured, CombatTestReply reply,
        CombatTestActionRequest? command, out CombatTestVisualBatch batch)
        => TryConsumeCore(captured,reply,command,null,true,out batch);

    // Production general-skill path: missing/stale learned context fails closed,
    // even for one of the historical three fixture skills.
    internal bool TryConsume(CombatTestViewBinding captured, CombatTestReply reply,
        CombatTestActionRequest? command, CombatTestLearnedExecutionContext? learned, out CombatTestVisualBatch batch)
        => TryConsumeCore(captured,reply,command,learned,false,out batch);

    private bool TryConsumeCore(CombatTestViewBinding captured, CombatTestReply reply,
        CombatTestActionRequest? command, CombatTestLearnedExecutionContext? learned, bool legacyFixture, out CombatTestVisualBatch batch)
    {
        batch = null!;
        LastSnapshotAccepted = false;
        if (!reply.Saved || reply.State is not { } state) return Reject("unsaved_visual_reply");
        var before = _projection.Frame; long previousWatermark = _watermark;
        // Commit the validated snapshot even when its visual receipt is ineligible.
        // A later response/read cannot upgrade a suppressed old cast into animation.
        if (!ObserveSnapshot(captured, state)) return false;
        if (before is null) return Reject("initial_snapshot_without_historical_replay");
        if (!reply.Accepted || reply.WasReplay || reply.RequestOpcode != CombatTestOp.Command ||
            command is not { Action: "cast-skill" } || command.RequestId != reply.RequestId ||
            command.OperationId is not { Length: 32 } || !command.OperationId.All(char.IsAsciiHexDigit))
            return Reject("read_replay_or_unmatched_command_without_visuals");
        if (before.Binding != captured || command.Generation != captured.CharacterGeneration ||
            command.MovementSession != captured.MovementSession || command.CombatEpoch != before.CombatEpoch ||
            command.ExpectedActorRevision < before.ActorRevision || command.ExpectedPlayerRevision < before.PlayerRevision ||
            command.ExpectedTestRevision != before.StateRevision || command.SkillLevel < 1 ||
            (legacyFixture ? command.SkillId is not (35 or 36 or 39) : learned is null || !learned.Matches(captured,state,command)))
            return Reject("visual_command_baseline_mismatch");
        var oldTarget = before.Monsters.SingleOrDefault(m => m.EntityId == command.TargetId);
        var combat = state.Combat!;
        var target = combat.Monsters.SingleOrDefault(m => m.EntityId == command.TargetId);
        if (oldTarget is not { Alive: true } || target is null ||
            oldTarget.Generation != command.TargetGeneration || target.Generation != command.TargetGeneration ||
            oldTarget.Revision != command.ExpectedTargetRevision || target.Revision != oldTarget.Revision + 1 ||
            target.ModelResource != oldTarget.ModelResource || state.Revision <= command.ExpectedTestRevision ||
            state.ActorRevision <= command.ExpectedActorRevision || state.PlayerRevision <= command.ExpectedPlayerRevision)
            return Reject("visual_target_generation_or_revision_mismatch");
        if (combat.Events is null || combat.Events.Count > 128 || combat.Events.Any(e => e is null)) return Reject("visual_event_budget");
        var events = combat.Events.Where(e => e.OperationId == command.OperationId).ToArray();
        if (events.Length is < 3 or > 6 || events[0].EventId <= previousWatermark ||
            events[0].EventId != before.LastEventId + 1 || events[^1].EventId != combat.LastEventId)
            return Reject("historical_partial_or_gapped_visual_operation");
        if (!legacyFixture && learned!.Skill.ExecutionKind=="test-proxy-circle-pulse")
            return TryConsumeArea(captured, state, command, learned, before, events, out batch);
        for (int i = 0; i < events.Length; i++)
        {
            var e = events[i];
            if (e.SkillId != command.SkillId || e.SkillLevel != command.SkillLevel || e.TargetId != target.EntityId ||
                e.TargetGeneration != target.Generation || e.EventId != events[0].EventId + i ||
                e.ServerTimeMs != events[0].ServerTimeMs || e.ServerTimeMs < 0 || e.ServerTimeMs > combat.ServerTimeMs ||
                e.ManaBefore != events[0].ManaBefore || e.ManaAfter != state.Mana || e.ManaBefore < e.ManaAfter ||
                e.Damage < 0 || e.HpBefore < 0 || e.HpAfter < 0 || e.PlayerHpBefore < 0 || e.PlayerHpAfter < 0)
                return Reject("inconsistent_visual_event_identity");
        }
        if (!legacyFixture && learned!.Skill.ExecutionKind=="new-level60-source-type1-primary" &&
            (state.Level!=60 || state.Potential!=0 || command.ExpectedActorRevision!=before.ActorRevision ||
             command.ExpectedPlayerRevision!=before.PlayerRevision || events[0].PlayerHpBefore!=learned.BeforeHp ||
             events[0].ManaBefore!=learned.BeforeMana || learned.BeforeMana-state.Mana!=1 ||
             learned.BeforeStamina-state.Stamina!=1 || events[0].ServerTimeMs<learned.BeforeServerTime))
            return Reject("source_primary_saved_receipt_baseline_mismatch");
        if (!OrderedSingleImpact(events, oldTarget.Hp, target.Hp, state.Hp))
            return Reject("invalid_single_impact_visual_sequence");
        batch = new(captured, combat.Epoch, command.OperationId, command.SkillId, command.SkillLevel,
            target.EntityId, target.Generation, target.Revision, oldTarget.ModelPath,
            new ReadOnlyCollection<CombatTestCombatEvent>(events))
        {
            SourceClientSkillId = legacyFixture ? command.SkillId switch {35=>11069,36=>11070,39=>11073,_=>0} : learned!.Skill.SourceClientSkillId,
            ExecutionKind = legacyFixture ? "test-proxy-single-impact" : learned!.Skill.ExecutionKind
        };
        if (!legacyFixture && SourcePrimaryMapping(batch.SkillId,batch.SourceClientSkillId,
            batch.SkillLevel,learned!.Skill.MaximumExecutableLevel,batch.ExecutionKind))
        { batch.MarkSourcePrimaryOrigin(); SourceAdmissions.Add(batch,new object()); }
        Diagnostic = "current_saved_command_visual_batch"; return true;
    }

    // Cross-check server receipts, never calculate a hit roll or damage formula.
    private static bool OrderedSingleImpact(CombatTestCombatEvent[] e, int beforeHp, int afterHp, int playerHp)
    {
        var cast = e[0]; var result = e[1];
        if (cast.Kind != "Cast" || cast.Damage != 0 || cast.HpBefore != beforeHp || cast.HpAfter != beforeHp ||
            cast.PlayerHpBefore <= 0 || cast.PlayerHpAfter != cast.PlayerHpBefore ||
            result.HpBefore != beforeHp || result.HpAfter != afterHp || result.PlayerHpBefore != cast.PlayerHpBefore ||
            result.PlayerHpAfter != cast.PlayerHpBefore) return false;
        int next = 2;
        if (result.Kind == "Damage")
        {
            if (result.Damage <= 0 || (long)result.HpBefore - result.HpAfter != result.Damage ||
                next >= e.Length || !Stationary(e[next++], "Hurt", afterHp, cast.PlayerHpBefore)) return false;
            if (afterHp == 0 && (next >= e.Length || !Stationary(e[next++], "Death", 0, cast.PlayerHpBefore))) return false;
        }
        else if (result.Kind != "Miss" || result.Damage != 0 || beforeHp != afterHp) return false;
        int finalPlayerHp = cast.PlayerHpBefore;
        if (next < e.Length && e[next].Kind is "Retaliation" or "PlayerDeath")
        {
            var reaction = e[next++];
            if (afterHp <= 0 || reaction.HpBefore != afterHp || reaction.HpAfter != afterHp ||
                reaction.PlayerHpBefore != cast.PlayerHpBefore || reaction.Damage <= 0 ||
                (long)reaction.PlayerHpBefore - reaction.PlayerHpAfter != reaction.Damage ||
                (reaction.PlayerHpAfter == 0 ? reaction.Kind != "PlayerDeath" : reaction.Kind != "Retaliation")) return false;
            finalPlayerHp = reaction.PlayerHpAfter;
        }
        return next == e.Length - 1 && playerHp == finalPlayerHp && Stationary(e[next], "Completed", afterHp, finalPlayerHp);
    }
    private static bool Stationary(CombatTestCombatEvent e, string kind, int hp, int playerHp) =>
        e.Kind == kind && e.Damage == 0 && e.HpBefore == hp && e.HpAfter == hp &&
        e.PlayerHpBefore == playerHp && e.PlayerHpAfter == playerHp;
    private bool Reject(string code) { Diagnostic = code; return false; }
}
