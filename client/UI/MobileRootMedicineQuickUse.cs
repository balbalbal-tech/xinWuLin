using Jianxia2.Shared;

namespace Jianxia2.Client.UI;

// NEW presentation-only quick use. Inventory and resources remain server-owned.
internal sealed record MobileRootMedicineQuickUseView(MobileRootMedicineItem? Item, long Revision,
    int? Quantity, bool Ready, string Badge, string Reason);

internal static class MobileRootMedicineQuickUse
{
    internal static MobileMedicineExecution? Definition(MobileRootMedicineState? state,MobileRootMedicineItem item)=>state?.ExecutionDefinitions?.SingleOrDefault(d=>
        state.PolicyVersion==3&&state.ExecutionPhase=="configured"?MobileRootMedicineV3Contract.Matches(d,item,state.CharacterId,state.ConfiguredGrant):MobileRootMedicineV2Contract.Matches(d,item));
    internal static bool IsHp(MobileRootMedicineState? state,MobileRootMedicineItem item)=>Definition(state,item) is{} d?d.Effect=="life_percent":MobileRootMedicineContract.IsHp(item.SourceInstanceId);
    internal static MobileRootMedicineQuickUseView Project(MobileRootMedicineState? state, bool ready, bool pending,
        bool failed, bool hpMedicine, long? hp, long? maxHp, long? mp, long? maxMp,
        Func<MobileRootMedicineItem, bool> canUse)
    {
        bool known = MobileRootMedicineV2Contract.AnyState(state);
        var items = known ? state!.Items.Where(i => IsHp(state,i) == hpMedicine)
            .OrderBy(i => i.SourceInstanceId).ToArray() : [];
        var item = items.FirstOrDefault();
        int? quantity = known ? checked((int)items.Sum(i => (long)i.Count)) : null;
        long revision = known ? state!.Revision : 0;
        MobileRootMedicineQuickUseView Block(string badge, string reason) => new(item, revision, quantity, false, badge, reason);
        if (pending) return Block("等待", "请求已提交，等待服务器确认；数量与HP/MP不在本地预扣或恢复。请勿重复点击。");
        if (hp is <= 0) return Block("死亡", "角色已死亡，不能使用药品；药品不能复活。");
        if (failed) return Block("失败", "药品操作未完成。按 I/F4 打开背包查询最新状态；不会自动重试使用。");
        if (!known || !ready || state!.Saved != true) return Block("未同步", "药品状态尚未确认，按 I/F4 打开背包查询。");
        if (!state.Granted) return Block("未领", "尚未领取测试药。按 K 点击一次性领药；不会自动领取。");
        if (quantity == 0 || item is null) return Block("耗尽", "该药品已耗尽；不会自动补发。");
        long? value = hpMedicine ? hp : mp, max = hpMedicine ? maxHp : maxMp;
        if (hp is null || maxHp != 105 || hp > maxHp || value is null || value < 0 || max != (hpMedicine ? 105 : 110) || value > max)
            return Block("未同步", "实际HP/MP尚未同步，不能确认用药资格。");
        if (value == max) return Block("已满", (hpMedicine ? "HP" : "MP") + "已满，不消耗药品。");
        if (!canUse(item)) return Block("忙碌", "请停下并等待当前操作或状态同步结束；不会排队或自动吃药。");
        return new(item, revision, quantity, true, "", "点击一次使用1个；每次重新选择已确认的药栈，以服务器库存与HP/MP结果为准。");
    }
}
