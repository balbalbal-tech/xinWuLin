using System.Collections.ObjectModel;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW presentation-only admission. The caller binds a CURRENT, admitted movement
// owner; a reply must carry its captured request context, never today's context.
internal sealed record CombatTestViewBinding(long AuthenticationEpoch, long ViewEpoch, uint CharacterId,
    int CharacterGeneration, string MovementSession, string MapEpoch, int GsMap, int ClientMap);

// An intention to select an already observed server entity. This is not a cast,
// ownership grant, damage request, or a mutable copy of an authoritative target.
internal sealed record CombatTestTargetRef(uint CharacterId, int CharacterGeneration, string MovementSession,
    string MapEpoch, string CombatEpoch, long EntityId, int TargetGeneration, long TargetRevision,
    long AuthenticationEpoch, long ViewEpoch);

internal sealed record CombatTestMonsterPresentation(long EntityId, int Generation, long Revision,
    string TemplateKey, string SourceKey, string Name, string ModelResource, Vec3 Position,
    int Level, int Hp, int MaxHp, string Lifecycle)
{
    internal string ModelPath => "res://assets/characters/" + ModelResource + ".gltf";
    internal bool Alive => Lifecycle == "alive";
    // The actual wire has no heading/movement. Do not invent a server value.
    internal float? HeadingDegrees => null;
    internal bool? Moving => null;
}

internal sealed record CombatTestMonsterFrame(CombatTestViewBinding Binding, string CombatEpoch,
    long StateRevision, long ActorRevision, long PlayerRevision, long LastEventId,
    string RulesSha256, string SourceCatalogSha256, IReadOnlyList<CombatTestMonsterPresentation> Monsters)
{
    internal string? DeploymentId { get; init; }
}

internal sealed class CombatTestMonsterProjection
{
    internal const string CombatPolicy = "new-source-monster-single-impact-five-models-v2";
    internal const int GsMap = 105, ClientMap = 10008;
    private CombatTestViewBinding? _binding;
    internal CombatTestMonsterFrame? Frame { get; private set; }
    internal CombatTestTargetRef? Selected { get; private set; }
    internal string Diagnostic { get; private set; } = "inactive";

    // These bindings follow the published server's VisualResource mapping. They
    // select original visual files only; they never spawn gameplay or provide HP.
    internal static string? ModelForTemplate(string? template) => template switch
    {
        "小白兔" => "monster_10025", "小灰兔" => "monster_10026", "小黑兔" => "monster_10027",
        "无赖" => "monster_10019", "小野猪" => "monster_10023", _ => null
    };
    private static bool Text(string? value, int maximum) => value is { Length: > 0 } &&
        value.Length <= maximum && !value.Any(char.IsControl);
    private static bool Hex(string? value, int length) => value is not null && value.Length == length && value.All(char.IsAsciiHexDigit);
    internal static bool ValidBinding(CombatTestViewBinding? value) => value is not null &&
        value.AuthenticationEpoch > 0 && value.ViewEpoch > 0 && value.CharacterId > 0 && value.CharacterGeneration > 0 &&
        Text(value.MovementSession, 128) && Text(value.MapEpoch, 128) && value.GsMap == GsMap && value.ClientMap == ClientMap;

    internal bool Bind(CombatTestViewBinding binding)
    {
        // Binding is a local scene-lifecycle operation, never a network reply.
        // Leaving this test map must retire the old frame, even on invalid input.
        if (!ValidBinding(binding)) { Retire(); return Reject("invalid_view_binding"); }
        if (_binding == binding) return true;
        Retire(); _binding = binding; Diagnostic = "awaiting_server_snapshot"; return true;
    }
    internal void Retire()
    { _binding = null; Frame = null; Selected = null; Diagnostic = "inactive"; }
    private bool Reject(string code) { Diagnostic = code; return false; }

    internal bool TryApply(CombatTestViewBinding capturedBinding, CombatTestState? state)
    {
        if (_binding is null || capturedBinding != _binding) return Reject("retired_or_mismatched_view_binding");
        if (state is not { Enabled: true, Combat: { } combat } || state.PolicyId != CombatTestContract.Policy ||
            state.CharacterId != _binding.CharacterId || state.Generation != _binding.CharacterGeneration ||
            state.Map != GsMap || combat.GsMap != GsMap || combat.ClientMap != ClientMap || combat.PolicyId != CombatPolicy ||
            state.Revision < 0 || state.ActorRevision < 1 || state.PlayerRevision < 1 || combat.LastEventId < 0 ||
            !Hex(combat.Epoch, 32) || !Hex(combat.RulesSha256, 64) || !Hex(combat.SourceCatalogSha256, 64) ||
            !CombatTestDeployment.Known(combat.DeploymentId)||combat.Monsters is null ||
            combat.Monsters.Count != CombatTestDeployment.Count(combat.DeploymentId)) return Reject("invalid_server_projection_header");
        var ids = new HashSet<long>(); var sources = new HashSet<string>(StringComparer.Ordinal);
        var rows = new List<CombatTestMonsterPresentation>(CombatTestDeployment.Count(combat.DeploymentId));
        foreach (var m in combat.Monsters)
        {
            if (m is null || !CombatTestDeployment.TryBinding(combat.DeploymentId,m.EntityId,out var template,out var source,out var expectedModel)||
                m.TemplateKey!=template||m.SourceKey!=source||!ids.Add(m.EntityId) || m.Generation < 1 || m.Revision < 1 ||
                !Text(m.SourceKey, 64) || !sources.Add(m.SourceKey) || !Text(m.Name, 256) || !m.Position.IsFinite ||
                m.Position.Y != 0 || m.Level < 1 || m.MaxHp < 1 || m.Hp < 0 || m.Hp > m.MaxHp ||
                (m.Hp > 0 ? m.Lifecycle != "alive" : m.Lifecycle != "dead") ||
                ModelForTemplate(m.TemplateKey) is not { } model || m.ModelResource != model || model!=expectedModel)
                return Reject("invalid_server_monster_projection");
            rows.Add(new(m.EntityId, m.Generation, m.Revision, m.TemplateKey, m.SourceKey, m.Name,
                m.ModelResource, m.Position, m.Level, m.Hp, m.MaxHp, m.Lifecycle));
        }
        rows.Sort((a, b) => a.EntityId.CompareTo(b.EntityId));
        if(!CombatTestDeployment.IsField(combat.DeploymentId)&&
            rows.Select(m=>m.Generation).Distinct().Count()!=1)return Reject("mixed_spawn_generation");
        var next = new CombatTestMonsterFrame(_binding, combat.Epoch, state.Revision, state.ActorRevision,
            state.PlayerRevision, combat.LastEventId, combat.RulesSha256, combat.SourceCatalogSha256,
            new ReadOnlyCollection<CombatTestMonsterPresentation>(rows)){DeploymentId=combat.DeploymentId};
        if (Frame is { } old)
        {
            // Travel establishes a fresh movement/map/view binding before a new
            // combat epoch is admitted. A different epoch cannot hijack this view.
            if (next.CombatEpoch != old.CombatEpoch) return Reject("combat_epoch_requires_new_view_binding");
            if (next.RulesSha256 != old.RulesSha256 || next.SourceCatalogSha256 != old.SourceCatalogSha256)
                return Reject("combat_source_changed_within_view_binding");
            if (next.StateRevision < old.StateRevision || next.ActorRevision < old.ActorRevision ||
                next.PlayerRevision < old.PlayerRevision || next.LastEventId < old.LastEventId)
                return Reject("server_revision_regression");
            if(next.DeploymentId!=old.DeploymentId)
            {
                bool upgrade = old.DeploymentId is null && next.DeploymentId==CombatTestDeployment.HumanoidSeven ||
                    (old.DeploymentId is null or CombatTestDeployment.HumanoidSeven) && next.DeploymentId==CombatTestDeployment.HumanoidField ||
                    (old.DeploymentId is null or CombatTestDeployment.HumanoidSeven or CombatTestDeployment.HumanoidField) && next.DeploymentId==CombatTestDeployment.HumanoidDense;
                // A deployment upgrade is an explicit whole-map spawn, never a
                // timer respawn or a read-only interpretation of an old save.
                // v5 may also be an explicit durable server-owned population upgrade.
                if(!upgrade || next.StateRevision<=old.StateRevision ||
                    rows.Select(m=>m.Generation).Distinct().Count()!=1 ||
                    rows[0].Generation<=old.Monsters.Max(m=>m.Generation))
                    return Reject("deployment_requires_explicit_new_spawn");
            }
            var byId=rows.ToDictionary(m=>m.EntityId);
            foreach(var before in old.Monsters)
            {
                if(!byId.TryGetValue(before.EntityId,out var after))return Reject("target_missing_after_deployment");
                // Server reset increments Generation and deliberately restarts
                // target Revision at 1. Revisions are monotonic within a life.
                if (after.EntityId != before.EntityId || after.Generation < before.Generation ||
                    after.Generation == before.Generation && (after.Revision < before.Revision ||
                    after.Revision == before.Revision && after != before)) return Reject("target_revision_regression_or_conflict");
            }
            // Actor/player revisions can advance independently through movement.
            // Equal test revision constrains only this test world's own data.
            if (next.StateRevision == old.StateRevision &&
                (!next.Monsters.SequenceEqual(old.Monsters) || next.LastEventId != old.LastEventId))
                return Reject("same_state_revision_conflict");
        }
        Frame = next;
        if (Selected is { } selected)
        {
            var target = rows.FirstOrDefault(m => m.EntityId == selected.EntityId && m.Generation == selected.TargetGeneration && m.Alive);
            Selected = target is null ? null : Reference(next, target);
        }
        Diagnostic = "ready"; return true;
    }

    internal CombatTestTargetRef? Target(long entityId)
    {
        if (Frame is not { } frame || frame.Binding != _binding) return null;
        var target = frame.Monsters.FirstOrDefault(m => m.EntityId == entityId && m.Alive);
        return target is null ? null : Reference(frame, target);
    }
    internal bool Select(CombatTestViewBinding capturedBinding, CombatTestTargetRef? target)
    {
        if (_binding is null || capturedBinding != _binding || Frame is null) return Reject("selection_view_retired");
        if (target is null) { Selected = null; return true; }
        if (Target(target.EntityId) != target) return Reject("selection_target_stale_or_dead");
        Selected = target; return true;
    }
    private static CombatTestTargetRef Reference(CombatTestMonsterFrame frame, CombatTestMonsterPresentation target) =>
        new(frame.Binding.CharacterId, frame.Binding.CharacterGeneration, frame.Binding.MovementSession,
            frame.Binding.MapEpoch, frame.CombatEpoch, target.EntityId, target.Generation, target.Revision,
            frame.Binding.AuthenticationEpoch, frame.Binding.ViewEpoch);
}
