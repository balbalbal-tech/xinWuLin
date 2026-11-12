namespace Jianxia2.Client.Business;

// NEW presentation-only preference; optional session identity preserves only
// the six skill-ID positions across temporary HUD/creation resets.
// The accepted learned/profile list is supplied by the existing business gate.
// This never grants a skill, changes cooldowns, sends a packet or saves a file.
internal sealed record MobileCombatShortcutSkill(int Id, string Name, string Icon);
internal sealed class MobileCombatShortcutBook
{
    internal static IReadOnlyList<MobileCombatShortcutSkill> Skills { get; } = Array.AsReadOnly(new[]
    {
        new MobileCombatShortcutSkill(35,"罗汉拳","UI_Skill:luo_han_quan"),
        new MobileCombatShortcutSkill(36,"迦叶腿","UI_Skill:jia_ye_tui"),
        new MobileCombatShortcutSkill(46,"伏虎气功","UI_Skill:fu_hu_qi_gong"),
        new MobileCombatShortcutSkill(39,"文殊出云腿","UI_Skill:wen_shu_chu_yun_tui"),
        new MobileCombatShortcutSkill(38,"韦陀拳","UI_Skill:wei_tuo_quan"),
        new MobileCombatShortcutSkill(41,"大须弥掌","UI_Skill:da_xu_mi_zhang")
    });
    private object? _owner;
    private object? _sessionConnection;
    private long _sessionConnectionGeneration, _sessionAuthenticationGeneration;
    private uint _sessionCharacter;
    internal void BeginSession(object connection, long connectionGeneration, long authenticationGeneration, uint character)
    {
        ArgumentNullException.ThrowIfNull(connection);
        if (character == 0) throw new ArgumentOutOfRangeException(nameof(character));
        if (ReferenceEquals(connection, _sessionConnection) && connectionGeneration == _sessionConnectionGeneration &&
            authenticationGeneration == _sessionAuthenticationGeneration && character == _sessionCharacter) return;
        Clear();
        _sessionConnection = connection; _sessionConnectionGeneration = connectionGeneration;
        _sessionAuthenticationGeneration = authenticationGeneration; _sessionCharacter = character;
    }
    // Suspend ownership/learned truth and invalidate callbacks, retaining only the permutation.
    internal void Suspend()
    { _owner = null; Ready = false; _learned.Clear(); Epoch++; }

    private int[] _slots = Skills.Select(s => s.Id).ToArray();
    private HashSet<int> _learned = [];
    internal long Epoch { get; private set; }
    internal bool Ready { get; private set; }
    internal IReadOnlyList<int> Slots => Array.AsReadOnly(_slots);
    internal bool Current(object owner, long epoch) => Ready && ReferenceEquals(_owner, owner) && Epoch == epoch;
    internal bool Learned(int id) => Ready && _learned.Contains(id);
    internal int SlotOf(int id) => Array.IndexOf(_slots, id);
    internal int? Resolve(int slot) => Ready && slot >= 0 && slot < _slots.Length && _learned.Contains(_slots[slot]) ? _slots[slot] : null;
    internal void Observe(object owner, IReadOnlyList<int>? learned)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (!ReferenceEquals(owner, _owner))
        {
            if (_sessionConnection is null) Clear(); else Suspend();
            _owner = owner;
        }
        bool valid = learned is { Count: > 0 and <= 6 } && learned.Distinct().Count() == learned.Count &&
            learned.All(id => Skills.Any(s => s.Id == id));
        var next = valid ? learned!.ToHashSet() : [];
        if (Ready != valid || !_learned.SetEquals(next)) Epoch++;
        Ready = valid; _learned = next;
    }
    internal bool Swap(object owner, long epoch, int skill, int destination)
    {
        if (!Current(owner, epoch) || !_learned.Contains(skill) || destination < 0 || destination >= _slots.Length) return false;
        int source = SlotOf(skill);
        if (source == destination) return false;
        (_slots[source], _slots[destination]) = (_slots[destination], _slots[source]);
        Epoch++; return true;
    }
    internal void Clear()
    {
        Suspend(); _slots = Skills.Select(s => s.Id).ToArray();
        _sessionConnection = null; _sessionConnectionGeneration = _sessionAuthenticationGeneration = 0; _sessionCharacter = 0;
    }
}
