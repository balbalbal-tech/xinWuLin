using System.Globalization;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW receipt presentation only. A null quantity is unknown, never inferred to mean exhausted.
public static class MobileTestSupplyFeedback
{
    public static string AlreadyClaimed(MobileTestSupplyKind kind,uint? confirmedMedicineRemaining=null)
    {
        if(kind is MobileTestSupplyKind.IronSpear or MobileTestSupplyKind.BambooBow or MobileTestSupplyKind.WaterFireStick or MobileTestSupplyKind.JudgePen or MobileTestSupplyKind.WillowDualBlade or MobileTestSupplyKind.FlyingFishHand or MobileTestSupplyKind.WillowDart or MobileTestSupplyKind.BlackIronClaw or MobileTestSupplyKind.NoviceDagger)
            return (kind switch{MobileTestSupplyKind.IronSpear=>"铁枪",MobileTestSupplyKind.BambooBow=>"竹木弓",MobileTestSupplyKind.WaterFireStick=>"水火棍",MobileTestSupplyKind.JudgePen=>"判官笔",MobileTestSupplyKind.WillowDualBlade=>"柳叶双刀",MobileTestSupplyKind.FlyingFishHand=>"飞鱼手",MobileTestSupplyKind.WillowDart=>"柳叶刀",MobileTestSupplyKind.BlackIronClaw=>"黑铁爪",_=>"新手匕首"})+"已领，跳过：曾领取1件，本次未新增。";
        string name=kind switch
        {
            MobileTestSupplyKind.HpMedicine=>"HP练习药",
            MobileTestSupplyKind.MpMedicine=>"MP练习药",
            _=>throw new ArgumentOutOfRangeException(nameof(kind))
        };
        string quantity=confirmedMedicineRemaining is <=99
            ?"本次服务器确认剩余"+confirmedMedicineRemaining.Value.ToString(CultureInfo.InvariantCulture)+"个"
            :"当前剩余数量未确认";
        return name+"已领，跳过："+quantity+"，本次未新增（一次性领取，不补发）。";
    }
}
