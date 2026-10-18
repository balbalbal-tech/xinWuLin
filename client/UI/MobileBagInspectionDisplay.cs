using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;

namespace Jianxia2.Client.UI;

// Presentation only: no requests, persistence, projection, random draws or fabricated values.
public sealed class MobileBagInspectionDisplay
{
    private object? _owner;
    private long _revision;
    private bool _requested;
    public bool Waiting { get; private set; }
    public string Text { get; private set; } = Unknown;
    private const string Unknown = "NEW只读测试属性\n尚未取得本次查询的已确认属性。请手动刷新；不会显示旧装备数值。";

    public void Reset()
    { _owner = null; _revision = 0; _requested = Waiting = false; Text = Unknown; }

    public void Requested(object owner, long revision, bool queued)
    {
        Reset(); _owner = owner; _revision = revision; _requested = Waiting = queued;
        Text = queued ? "NEW只读测试属性\n正在读取服务器当前投影…" :
            "NEW只读测试属性\n查询未发出，当前属性未知。请确认连接、存活和装备同步状态后手动刷新。";
    }

    public void Observe(object owner, long revision, bool current, MobileCombatPracticeLoadState state,
        MobileEquipmentInspection? value)
    {
        if (!current || !ReferenceEquals(owner, _owner) || revision != _revision)
        { Reset(); return; }
        if (!_requested) return;
        if (value is not null)
        { Waiting = false; Text = "本次服务器查询结果（不会自动刷新）\n" + MobileEquipmentInspectionText.Format(value); return; }
        if (Waiting && state == MobileCombatPracticeLoadState.Loading) return;
        Waiting = false; Text = Unknown;
    }
}
