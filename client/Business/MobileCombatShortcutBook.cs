namespace Jianxia2.Client.Business;

// NEW presentation-only preference for the current mobile owner/creation.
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
        if (!ReferenceEquals(owner, _owner)) { Clear(); _owner = owner; }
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
        _owner = null; Ready = false; _learned.Clear(); _slots = Skills.Select(s => s.Id).ToArray(); Epoch++;
    }
}
