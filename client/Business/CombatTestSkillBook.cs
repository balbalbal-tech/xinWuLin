namespace Jianxia2.Client.Business;

// Presentation contract only. Callers construct this from validated server state.
// Static client catalogues never grant learned status or executable authority.
public sealed record CombatTestSkillView(int SkillId, string Name, int Faction, int Route,
    int Level, int MaximumLevel, bool Supported, string UnavailableCode, string WeaponRequirement,
    int SourceClientSkillId = 0, bool Passive = false, int MaximumExecutableLevel = 1, int WeaponRequirementMask = -1, string ExecutionKind = "test-proxy-single-impact", string VisualCoverage = "unbound");
public sealed record CombatTestSkillBookSnapshot(uint CharacterId, int Generation, long Revision,
    string MovementSession, bool Saved, int Faction, IReadOnlyList<CombatTestSkillView> Skills, int Route = 0, bool CareerIdentityKnown = false);
public sealed record CombatTestSkillGate(int SkillId, bool CanCast, string Reason,
    long RemainingMs = 0, long DurationMs = 0);
public sealed record CombatTestSkillBinding(int SkillId, int Level);

/// <summary>Owner-bound local shortcuts and fail-closed display gates. NEW binding
/// persistence is session-only. No learned skill, cooldown, cost or game event is created.</summary>
public sealed class CombatTestSkillBook
{
    public const int SlotCount = 9, PageSize = 24;
    internal static bool IsSourcePrimary(int id,string kind)=>kind=="new-level60-source-type1-primary"&&id is 35 or 36 or 38 or 39 or 41 or 46;
    internal static bool IsSingleImpact(int id,string kind)=>kind=="test-proxy-single-impact"||IsSourcePrimary(id,kind);
    internal static bool SupportsExecution(int id,string kind)=>IsSingleImpact(id,kind)||id==2439&&kind=="test-proxy-circle-pulse";
    internal static bool SupportsLevel(int id,string kind,int level)=>SupportsExecution(id,kind)&&(!IsSourcePrimary(id,kind)||level==1);
    // Actual controller conversion, shared with shortcut/default-attack admission.
    // A server capability is still necessary; these helpers grant no learned status.
    internal static CombatTestSkillView FromSnapshot(Jianxia2.Shared.CombatTestSkillSnapshot skill,string weaponRequirement)=>new(skill.SkillId,skill.Name,
        skill.Faction,skill.Route,skill.Level,skill.MaxLevel,skill.Executable&&SupportsLevel(skill.SkillId,skill.ExecutionKind,skill.Level),
        skill.Executable&&!SupportsLevel(skill.SkillId,skill.ExecutionKind,skill.Level)?"execution_contract_unknown:"+skill.ExecutionKind:skill.UnavailableCode,
        weaponRequirement,skill.SourceClientSkillId??0,skill.Type==3,Math.Max(1,skill.Level),skill.WeaponRequirement,skill.ExecutionKind,skill.VisualCoverage);
    private readonly CombatTestSkillBinding?[] _bindings = new CombatTestSkillBinding?[SlotCount];
    private readonly Dictionary<int, CombatTestSkillView> _skills = [];
    private readonly Dictionary<int, CombatTestSkillGate> _gates = [];
    private long _gateSequence = -1, _observedAt;
    private bool _pending;
    public CombatTestSkillBookSnapshot? Snapshot { get; private set; }
    public long Epoch { get; private set; }
    public long BindingRevision { get; private set; }
    public int SelectedSkillId { get; private set; }
    public int SelectedLevel { get; private set; }
    public int FactionFilter { get; private set; }
    public bool SupportedOnly { get; private set; }
    public int Page { get; private set; }
    public bool Pending => _pending;
    public bool Ready => Snapshot is { Saved: true };
    public IReadOnlyList<CombatTestSkillBinding?> Bindings => Array.AsReadOnly(_bindings);
    public IReadOnlyList<CombatTestSkillView> Filtered => _skills.Values
        .Where(s => (FactionFilter == 0 || s.Faction == FactionFilter) && (!SupportedOnly || s.Supported))
        .OrderBy(s => s.Faction).ThenBy(s => s.Route).ThenBy(s => s.SkillId).ToArray();
    public int PageCount => Math.Max(1, (Filtered.Count + PageSize - 1) / PageSize);
    public IReadOnlyList<CombatTestSkillView> PageSkills => Filtered.Skip(Page * PageSize).Take(PageSize).ToArray();
    public CombatTestSkillView? Skill(int id) => _skills.GetValueOrDefault(id);
    public bool Observe(CombatTestSkillBookSnapshot state)
    {
        if (state.CharacterId == 0 || state.Generation <= 0 || state.Revision < 0 || string.IsNullOrWhiteSpace(state.MovementSession) ||
            state.Skills is null || state.Skills.Count > 4096 || state.Skills.Any(s => s.SkillId <= 0 || string.IsNullOrWhiteSpace(s.Name) ||
                s.Level <= 0 || s.MaximumLevel < s.Level || s.Level > 255 || s.MaximumExecutableLevel < 1 || s.MaximumExecutableLevel > s.Level) ||
            state.Skills.Select(s => s.SkillId).Distinct().Count() != state.Skills.Count) return false;
        bool sameOwner = Snapshot is {} old && old.CharacterId == state.CharacterId && old.Generation == state.Generation && old.MovementSession == state.MovementSession;
        if (sameOwner && state.Revision < Snapshot!.Revision) return false;
        if (sameOwner && state.Revision == Snapshot!.Revision && !Snapshot.Skills.SequenceEqual(state.Skills)) return false;
        if (!sameOwner) { Clear(); }
        Snapshot = state with { Skills = state.Skills.ToArray() }; _skills.Clear();
        foreach (var skill in state.Skills) _skills.Add(skill.SkillId, skill);
        // Even a repeated ownership snapshot cannot re-arm an intent. Its caller
        // must provide a strictly newer gate sample after a request/rejection.
        _gates.Clear(); Epoch++;
        for (int i = 0; i < _bindings.Length; i++)
            if (_bindings[i] is {} b && (!_skills.TryGetValue(b.SkillId, out var s) || s.Passive || b.Level > s.Level)) _bindings[i] = null;
        if (!_skills.ContainsKey(SelectedSkillId)) { SelectedSkillId = 0; SelectedLevel = 0; }
        if (FactionFilter != 0 && !_skills.Values.Any(s => s.Faction == FactionFilter)) FactionFilter = 0;
        Page = Math.Clamp(Page, 0, PageCount - 1); return true;
    }
    public bool UpdateGates(long snapshotRevision, long gateSequence, IReadOnlyList<CombatTestSkillGate> gates, long nowMs, bool intentResolved = false)
    {
        if (!Ready || snapshotRevision != Snapshot!.Revision || gateSequence <= _gateSequence || nowMs < _observedAt ||
            gates is null || gates.Count > _skills.Count || gates.Any(g => !_skills.ContainsKey(g.SkillId) || g.RemainingMs < 0 || g.DurationMs < g.RemainingMs ||
                g.RemainingMs > 86400000 || (!g.CanCast && string.IsNullOrWhiteSpace(g.Reason))) || gates.Select(g => g.SkillId).Distinct().Count() != gates.Count) return false;
        _gateSequence = gateSequence; _observedAt = nowMs; if (intentResolved) _pending = false; _gates.Clear();
        foreach (var g in gates) _gates[g.SkillId] = g; return true;
    }
    public void Suspend() { _gates.Clear(); Epoch++; }
    public void Clear()
    {
        Snapshot = null; _skills.Clear(); _gates.Clear(); Array.Clear(_bindings);
        _gateSequence = -1; _observedAt = 0; _pending = false; SelectedSkillId = SelectedLevel = FactionFilter = Page = 0; SupportedOnly = false; Epoch++;
    }
    public void SetFilter(int faction, bool supportedOnly)
    { FactionFilter = Math.Max(0, faction); SupportedOnly = supportedOnly; Page = 0; }
    public void CycleFaction(int direction)
    {
        var factions = new[] { 0 }.Concat(_skills.Values.Select(s => s.Faction).Where(f => f > 0).Distinct().Order()).ToArray();
        int index = Array.IndexOf(factions, FactionFilter); SetFilter(factions[(Math.Max(0, index) + direction % factions.Length + factions.Length) % factions.Length], SupportedOnly);
    }
    public void ChangePage(int direction) => Page = Math.Clamp(Page + direction, 0, PageCount - 1);
    public bool Select(int id, int level = 0)
    {
        if (!_skills.TryGetValue(id, out var s) || level < 0 || level > s.Level) return false;
        SelectedSkillId = id; SelectedLevel = level == 0 ? s.Level : level; return true;
    }
    public bool Bind(int slot)
    {
        if (!Ready || slot < 0 || slot >= SlotCount || !_skills.TryGetValue(SelectedSkillId, out var s) || s.Passive || SelectedLevel <= 0 || SelectedLevel > s.Level) return false;
        // Duplicate shortcuts are legal in the source. Their cooldown/intent gate
        // stays shared by skill ID, so a second shortcut cannot bypass pending.
        long revision=checked(BindingRevision+1);
        _bindings[slot] = new(s.SkillId, SelectedLevel); BindingRevision=revision; return true;
    }
    // NEW session-local slot operation, not an unlearn/equipment/network mutation.
    public bool Unbind(int slot,long expectedEpoch,CombatTestSkillBinding expected)
    {
        if(!Ready || Epoch!=expectedEpoch || slot<0 || slot>=SlotCount || expected is null ||
            !ReferenceEquals(_bindings[slot],expected))return false;
        long revision=checked(BindingRevision+1);
        _bindings[slot]=null;BindingRevision=revision;return true;
    }
    // Session-only reordering. An in-flight cast keeps its original immutable binding.
    public bool Transfer(int from,int to,long expectedEpoch,long expectedRevision,
        CombatTestSkillBinding expectedFrom,CombatTestSkillBinding? expectedTo)
    {
        if(!Ready||Epoch!=expectedEpoch||BindingRevision!=expectedRevision||from==to||
            from<0||from>=SlotCount||to<0||to>=SlotCount||expectedFrom is null||
            !ReferenceEquals(_bindings[from],expectedFrom)||!ReferenceEquals(_bindings[to],expectedTo))return false;
        long revision=checked(BindingRevision+1);
        _bindings[to]=expectedFrom;_bindings[from]=expectedTo;BindingRevision=revision;return true;
    }
    public CombatTestSkillGate Gate(int id, int level, long nowMs)
    {
        if (!Ready) return new(id, false, "等待服务器已学技能同步");
        if (!_skills.TryGetValue(id, out var s)) return new(id, false, "服务器未学习此技能");
        if (s.Passive) return new(id, false, "被动技能，不能主动施放");
        if (!s.Supported) return new(id, false, "仅已学习，施放尚未实现：" + s.UnavailableCode);
        if (!SupportsExecution(s.SkillId,s.ExecutionKind)) return new(id, false, "执行规则未确认：" + s.ExecutionKind);
        if(IsSourcePrimary(s.SkillId,s.ExecutionKind)&&level!=1)return new(id,false,"六族源主伤害当前仅技能1级");
        if (level < 1 || level > s.MaximumExecutableLevel) return new(id, false, $"执行器当前开放1至{s.MaximumExecutableLevel}级，所选{level}级未实现");
        if (_pending) return new(id, false, "等待服务器确认；不会重复施放");
        if (!_gates.TryGetValue(id, out var gate)) return new(id, false, "等待当前武器、目标与战斗状态同步");
        long remaining = Math.Max(0, gate.RemainingMs - Math.Max(0, nowMs - _observedAt));
        if (remaining > 0) return gate with { CanCast = false, RemainingMs = remaining, Reason = $"冷却 {Math.Ceiling(remaining / 100d) / 10:0.0}秒" };
        // Reaching zero does not reverse a server CanCast=false rejection.
        return gate with { RemainingMs = 0 };
    }
    public bool TryCast(int slot, long nowMs, out CombatTestSkillBinding? binding)
    {
        binding = null;
        if (slot < 0 || slot >= SlotCount || _bindings[slot] is not {} b || !Gate(b.SkillId, b.Level, nowMs).CanCast) return false;
        _pending = true; binding = b; return true;
    }
}
