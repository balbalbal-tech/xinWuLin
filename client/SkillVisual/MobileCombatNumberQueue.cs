using System.Globalization;
namespace Jianxia2.Client.SkillVisual;

// Original BattleTip text/style/motion, with a bounded NEW Godot queue adapter.
// Inputs are already-admitted176 receipts, never HP deltas or local settlements.
internal sealed record MobileCombatNumberStyle(string Text, bool Miss, bool Incoming = false)
{
    internal int FontSize => Miss ? 43 : 48;
    // NGUI multiplies UILabel tint by embedded color: red*FF1300=FF0000, black*1A1A1A=000000.
    internal string Color => Incoming ? "ff0000" : Miss ? "000000" : "ffffff";
    internal string Outline => Miss ? "ffffff" : "000000";
    internal const int OutlineSize = 2;
    internal const double Lifetime = .5;
    internal double RiseDuration => Miss || Incoming ? .1 : .25;
    internal float Rise(double age) => (float)Math.Clamp(age / RiseDuration, 0, 1) * 100;
    internal static MobileCombatNumberStyle? From176(int result, long damage, bool incoming = false) => damage < 0 ? null : result switch
    {
        1 => new("闪避", true, incoming),
        2 => new(damage.ToString(CultureInfo.InvariantCulture), false, incoming),
        _ => null
    };
}
internal sealed class MobileCombatNumberQueue
{
    internal const int Maximum = 32;
    internal sealed class Entry(object target, MobileCombatNumberStyle style, Func<bool> current, int stream)
    {
        internal object Target { get; } = target;
        internal MobileCombatNumberStyle Style { get; } = style;
        internal Func<bool> Current { get; } = current;
        internal int Stream { get; } = stream;
        internal double Age { get; set; }
        internal float X { get; set; }
        internal float Y { get; set; }
        internal bool Scheduled { get; set; }
        internal bool Visible => Scheduled && Age >= 0 && Age < MobileCombatNumberStyle.Lifetime;
    }
    private sealed class Cursor { internal object? Owner, Scope; internal long Sequence; }
    private readonly Cursor[] _cursors = [new(), new()];
    private readonly List<Entry> _entries = [];
    private double _batchAge;
    private bool _incomingLeft;
    internal IReadOnlyList<Entry> Entries => _entries;
    internal bool Observe(int stream, object owner, object scope, long sequence, object target,
        int attackResult, long damage, Func<bool> current, bool incoming = false)
    {
        if (stream is < 0 or > 1 || sequence <= 0) return false;
        var cursor = _cursors[stream];
        if (!ReferenceEquals(cursor.Owner, owner) || !ReferenceEquals(cursor.Scope, scope))
        {
            _entries.RemoveAll(e => e.Stream == stream);
            cursor.Owner = owner; cursor.Scope = scope; cursor.Sequence = 0;
        }
        if (sequence <= cursor.Sequence) return false;
        cursor.Sequence = sequence; // Consume even if assets/current identity are unavailable.
        Prune();
        var style = MobileCombatNumberStyle.From176(attackResult, damage, incoming);
        if (style is null || !current() || _entries.Count >= Maximum) return false;
        _entries.Add(new(target, style, current, stream)); return true;
    }
    internal void Advance(double seconds)
    {
        if (!double.IsFinite(seconds) || seconds < 0) { Clear(); return; }
        foreach (var entry in _entries) if (entry.Scheduled) entry.Age += seconds;
        Prune(); _batchAge += seconds;
        if (_batchAge < .1) return;
        _batchAge %= .1;
        // BattleTipForm batches each type per target every .1s, alternating ±30,
        // stacking 30px and delaying successive entries by .1s. Never merge values.
        var indices = new Dictionary<(object, bool, bool), int>();
        foreach (var entry in _entries.Where(e => !e.Scheduled))
        {
            var key = (entry.Target, entry.Style.Miss, entry.Style.Incoming);
            indices.TryGetValue(key, out int index); indices[key] = index + 1;
            // Source BeAttack alternates globally across batches; other types restart per target.
            if (entry.Style.Incoming && !entry.Style.Miss)
            { entry.X = _incomingLeft ? -30 : 30; _incomingLeft = !_incomingLeft; }
            else entry.X = index % 2 == 0 ? -30 : 30;
            entry.Y = index * 30;
            entry.Age = -(index + 1) * .1; entry.Scheduled = true;
        }
    }
    private void Prune() => _entries.RemoveAll(e => !e.Current() || e.Scheduled && e.Age >= MobileCombatNumberStyle.Lifetime);
    internal void Clear() { _entries.Clear(); _batchAge = 0; _incomingLeft = false; }
}
