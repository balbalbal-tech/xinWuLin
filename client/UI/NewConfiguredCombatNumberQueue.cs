using System.Globalization;
namespace Jianxia2.Client.UI;

// Port of jian2Code BattleTip/BattleTipForm. Values must be admitted server damage;
// this queue does not calculate attacks, infer criticals, merge hits, or change HP.
internal sealed record NewConfiguredCombatNumberStyle(string Text, bool Incoming, bool Miss = false, bool Defeated = false)
{
    internal static NewConfiguredCombatNumberStyle Missed() => new("未命中", false, true);
    internal const int FontSize = 48, OutlineSize = 2;
    internal const double Lifetime = .5;
    internal string Color => Incoming ? "ff1300" : "ffffff";
    internal double RiseDuration => Incoming ? .1 : .25;
    internal float Rise(double age) => (float)Math.Clamp(age / RiseDuration, 0, 1) * 100;
    internal static NewConfiguredCombatNumberStyle? Damage(int amount, bool incoming, bool defeated = false) => amount <= 0 ? null :
        new(amount.ToString(CultureInfo.InvariantCulture) + (defeated && !incoming ? " · 击倒" : ""), incoming, false, defeated && !incoming);
}
internal sealed class NewConfiguredCombatNumberQueue
{
    internal const int Maximum = 32;
    internal sealed class Entry(object target, NewConfiguredCombatNumberStyle style, Func<bool> current)
    {
        internal object Target { get; } = target;
        internal NewConfiguredCombatNumberStyle Style { get; } = style;
        internal Func<bool> Current { get; } = current;
        internal double Age { get; set; }
        internal float X { get; set; }
        internal float Y { get; set; }
        internal bool Scheduled { get; set; }
        internal bool Visible => Scheduled && Age >= 0 && Age < NewConfiguredCombatNumberStyle.Lifetime;
    }
    private readonly List<Entry> entries = [];
    private double batchAge;
    private bool incomingLeft;
    internal IReadOnlyList<Entry> Entries => entries;
    internal bool Add(object target, int damage, bool incoming, Func<bool> current, bool confirmedDefeat = false)
    {
        Prune();
        var style = NewConfiguredCombatNumberStyle.Damage(damage, incoming, confirmedDefeat);
        if (style is null || !current() || entries.Count >= Maximum) return false;
        entries.Add(new(target, style, current)); return true;
    }
    internal bool AddMiss(object target, Func<bool> current)
    {
        Prune();
        if (!current() || entries.Count >= Maximum) return false;
        entries.Add(new(target, NewConfiguredCombatNumberStyle.Missed(), current)); return true;
    }
    internal void Advance(double seconds)
    {
        if (!double.IsFinite(seconds) || seconds < 0) { Clear(); return; }
        foreach (var entry in entries) if (entry.Scheduled) entry.Age += seconds;
        Prune(); batchAge += seconds;
        if (batchAge < .1) return;
        batchAge %= .1;
        var indices = new Dictionary<(object, bool), int>();
        foreach (var entry in entries.Where(e => !e.Scheduled))
        {
            var key = (entry.Target, entry.Style.Incoming);
            indices.TryGetValue(key, out int index); indices[key] = index + 1;
            if (entry.Style.Incoming) { entry.X = incomingLeft ? -30 : 30; incomingLeft = !incomingLeft; }
            else entry.X = index % 2 == 0 ? -30 : 30;
            entry.Y = index * 30; entry.Age = -(index + 1) * .1; entry.Scheduled = true;
        }
    }
    private void Prune() => entries.RemoveAll(e => !e.Current() || e.Scheduled && e.Age >= NewConfiguredCombatNumberStyle.Lifetime);
    internal void Clear() { entries.Clear(); batchAge = 0; incomingLeft = false; }
}
