using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// NEW display-only permutation within already occupied, witnessed singleton cells.
// No commands, vacancy witnesses, stacks, equipment or warehouse positions are changed.
internal sealed class OrdinaryBagSortPreview
{
    internal sealed record Row(long Instance,string Name,int Quantity,int From,int To,bool Eligible,string Reason);
    internal OrdinaryStorageState Snapshot {get;}
    internal IReadOnlyList<Row> Rows {get;}
    private readonly OrdinaryStorageItem[] items,depositable;
    private readonly long[] eligible;
    private readonly (uint Character,int Generation,long Actor,long Player,long Move,int EmptyMove,bool Enabled) identity;
    private OrdinaryBagSortPreview(OrdinaryStorageState state,Row[] rows)
    {
        Snapshot=state;Rows=rows;items=state.BagItems.ToArray();depositable=state.Depositable.ToArray();eligible=state.BagMoveEligibleInstances.ToArray();
        identity=(state.CharacterId,state.Generation,state.ActorRevision,state.PlayerRevision,state.BagMoveRevision,state.BagEmptyMoveRevision,state.BagMoveEnabled);
    }
    internal bool Matches(OrdinaryStorageState? state)=>ReferenceEquals(Snapshot,state)&&state is not null&&
        identity==(state.CharacterId,state.Generation,state.ActorRevision,state.PlayerRevision,state.BagMoveRevision,state.BagEmptyMoveRevision,state.BagMoveEnabled)&&
        items.SequenceEqual(state.BagItems)&&depositable.SequenceEqual(state.Depositable)&&eligible.SequenceEqual(state.BagMoveEligibleInstances);
    internal static OrdinaryBagSortPreview? Create(OrdinaryStorageState? state)
    {
        if(state is null||!OrdinaryStorageEnvelope.Valid(state))return null;
        bool enabled=state.BagMoveEnabled&&state.BagMoveRevision<OrdinaryBagMoveRules.MaximumReceipts;
        bool Eligible(OrdinaryStorageItem item)=>enabled&&item.Quantity==1&&item.Generation==1&&
            state.Depositable.Contains(item)&&state.BagMoveEligibleInstances.Contains(item.InstanceId);
        var movable=state.BagItems.Where(Eligible).ToArray();
        var slots=movable.Select(i=>i.Slot).Order().ToArray();
        var sorted=movable.OrderBy(i=>i.Genre).ThenBy(i=>i.Detail).ThenBy(i=>i.Particular)
            .ThenBy(i=>i.Name,StringComparer.Ordinal).ThenBy(i=>i.InstanceId).ToArray();
        var targets=sorted.Select((item,index)=>(item.InstanceId,Slot:slots[index])).ToDictionary(x=>x.InstanceId,x=>x.Slot);
        var rows=state.BagItems.OrderBy(i=>i.Slot).Select(i=>
        {
            bool eligible=targets.TryGetValue(i.InstanceId,out int to);
            string reason=eligible?"上次快照列为可追溯单件":!enabled?"上次快照未开放整理或记录容量已满":
                i.Quantity!=1||i.Generation!=1?"非当前支持的单件":"未列入可追溯整理清单";
            return new Row(i.InstanceId,i.Name,i.Quantity,i.Slot,eligible?to:i.Slot,eligible,reason);
        }).ToArray();
        // The preview is a permutation, not a claim that multiple swaps can execute.
        if(rows.Select(x=>x.To).Distinct().Count()!=rows.Length||
            !rows.Select(x=>x.To).Order().SequenceEqual(state.BagItems.Select(x=>x.Slot).Order()))return null;
        return new(state,rows);
    }
    internal string Describe()
    {
        string Name(string text)=>new string(text.Select(c=>char.IsControl(c)?' ':c).Take(64).ToArray());
        int changes=Rows.Count(r=>r.From!=r.To),fixedCount=Rows.Count(r=>!r.Eligible);
        var lines=new List<string>{"NEW 仓库侧行囊只读排序预览（不是原版自动整理算法）",
            $"角色 {Snapshot.CharacterId} / 代次 {Snapshot.Generation} · 角色修订 {Snapshot.ActorRevision} / 行囊修订 {Snapshot.PlayerRevision}",
            "仅按上次快照在合格物品已占用格内排序；不是实时资格或可执行操作序列。",
            "按类别、细项、品种、名称 Ordinal、实例ID排序；名称不决定资格。",
            $"占用 {Rows.Count}/64 格，空格 {64-Rows.Count} 格保持不变；位置差异 {changes} 件，固定原位 {fixedCount} 件。",
            "不压紧、不拆堆、不合并、不使用见证空格；装备与箱内物品不参与。没有执行按钮。",""};
        if(Rows.Count==0)lines.Add("上次行囊为空，无布局差异。");
        foreach(var row in Rows)lines.Add($"#{row.Instance} {Name(row.Name)} ×{row.Quantity} · 第{row.From+1}格 → 第{row.To+1}格"+
            (row.Eligible?(row.From==row.To?"（保持）":"（仅预览）"):"（固定："+row.Reason+"）"));
        return string.Join("\n",lines);
    }
}
