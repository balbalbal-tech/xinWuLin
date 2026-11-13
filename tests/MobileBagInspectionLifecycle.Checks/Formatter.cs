using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public static class MobileEquipmentInspectionText
{
    public static string Format(MobileEquipmentInspection? view)
    {
        const string header="NEW只读测试属性（服务器当前投影）\n五基值各10、修正0；并非原版出生属性。";
        if(view is null)return header+"\n当前属性未就绪或已失效。仅支持2级、空手及有原实例记录的铁枪/竹木弓；请停稳后刷新。";
        string Range(MobileEquipmentAttackRange r)=>r.Minimum+"–"+r.Maximum;
        string text=header+"\n当前物攻："+Range(view.Physical)+"\n当前魔攻："+Range(view.Magic);
        text+=view.Weapon is {} w?"\n当前实例："+(w.Type==1006?"铁枪":"竹木弓")+"（GUID "+w.Guid+"）\n武器实例物攻："+Range(w.Physical)+"\n武器实例魔攻："+Range(w.Magic)+"\n实例耐久："+w.Durability:"\n当前武器：空手";
        return text+"\n装备修订："+view.PreviewRevision+"\n罗汉拳使用原魔攻分支；以上范围不是最终伤害。换装后请重新查询。";
    }
}
