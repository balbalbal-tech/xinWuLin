using System.Globalization;
using System.Text;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// NEW read-only context from the accepted physical test snapshot, never final actor stats or equip permission.
internal static class CombatTestEquipmentComparisonText
{
    internal static string Build(CombatTestState? state,CombatTestItemSnapshot selected,Func<CombatTestItemSnapshot,string> displayName)
    {
        if(!CombatTestItemGate.ValidInventory(state)||!state!.Items.Contains(selected)||selected.Genre!=0||
            selected.BagCell<0||selected.EquipmentSlot!=0||selected.AllowedEquipmentSlot is <1 or >5)return "";
        var current=state.Items.SingleOrDefault(i=>i.EquipmentSlot==selected.AllowedEquipmentSlot);
        if(current is not null&&(current.InstanceId==selected.InstanceId||current.Genre!=0))return "";
        string Describe(CombatTestItemSnapshot item)=>$"{NameSummary(displayName(item))}\nGS {item.Genre}/{item.Detail}/{item.Particular} · 实例 {item.InstanceId}/{item.Generation}\n需要等级 {item.RequiredLevel} · 负重 {item.Weight}\n{SourceSummary(item)}";
        return "NEW 同槽装备对照（只读快照）\n所选："+Describe(selected)+
            (current is null?$"\n当前已接纳快照未含槽 {selected.AllowedEquipmentSlot} 的装备。":$"\n槽 {selected.AllowedEquipmentSlot} 当前："+Describe(current))+
            "\n不计算攻防，不代表装备许可。";
    }
    // Reuse the exact tuple/name/catalog/slot verification used by item details.
    // Missing source values are not zero and must never become an upgrade delta.
    private static string SourceSummary(CombatTestItemSnapshot item)
    {
        string text=CombatTestSourceEquipmentStats.Describe(item);
        return text.Length==0?"原表基础属性：未核验，不推算。":text.TrimEnd('\r','\n');
    }
    private static string NameSummary(string name)
    {
        var prefix=new StringBuilder();int scalars=0;bool summarized=false;
        foreach(var rune in name.EnumerateRunes())
        {
            if(scalars++==128){summarized=true;break;}
            if(Rune.IsControl(rune)||Rune.IsWhiteSpace(rune))
            {prefix.Append(' ');summarized|=rune.Value!=' ';}
            else prefix.Append(rune.ToString());
        }
        var output=new StringBuilder();var elements=StringInfo.GetTextElementEnumerator(prefix.ToString());int count=0;
        while(elements.MoveNext())
        {
            if(count++==64){summarized=true;break;}
            output.Append(elements.GetTextElement());
        }
        string text=output.ToString();if(string.IsNullOrWhiteSpace(text))text="（名称为空白）";
        return text+(summarized?"…（名称摘要）":"");
    }
}
