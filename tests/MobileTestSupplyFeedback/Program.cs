using Jianxia2.Client.Networking.MobileBootstrap;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
foreach(var kind in new[]{MobileTestSupplyKind.HpMedicine,MobileTestSupplyKind.MpMedicine})
{
    foreach(uint count in new uint[]{99,98,1,0})
    {
        string text=MobileTestSupplyFeedback.AlreadyClaimed(kind,count);
        Check(text.Contains("本次服务器确认剩余"+count+"个")&&text.Contains("本次未新增")&&text.Contains("已领，跳过"),kind+" confirmed quantity "+count);
    }
    foreach(uint? unknown in new uint?[]{null,100,uint.MaxValue})
    {
        string text=MobileTestSupplyFeedback.AlreadyClaimed(kind,unknown);
        Check(text.Contains("当前剩余数量未确认")&&!text.Contains("剩余0个"),kind+" unknown or invalid quantity is never zero: "+unknown);
    }
}
foreach(var kind in new[]{MobileTestSupplyKind.IronSpear,MobileTestSupplyKind.BambooBow,MobileTestSupplyKind.WaterFireStick,MobileTestSupplyKind.JudgePen,MobileTestSupplyKind.WillowDualBlade,MobileTestSupplyKind.FlyingFishHand,MobileTestSupplyKind.WillowDart,MobileTestSupplyKind.BlackIronClaw,MobileTestSupplyKind.NoviceDagger})
{
    string text=MobileTestSupplyFeedback.AlreadyClaimed(kind);
    Check(text.Contains("曾领取1件，本次未新增")&&!text.Contains("药")&&!text.Contains("当前持有")&&!text.Contains("剩余"),kind+" historical grant does not claim current ownership");
    Check(text==MobileTestSupplyFeedback.AlreadyClaimed(kind,99),kind+" cannot inherit medicine quantity");
}
Check(MobileTestSupplyFeedback.AlreadyClaimed(MobileTestSupplyKind.HpMedicine,1).StartsWith("HP练习药")&&MobileTestSupplyFeedback.AlreadyClaimed(MobileTestSupplyKind.MpMedicine,1).StartsWith("MP练习药"),"HP and MP labels remain distinct");
bool rejected=false;try{MobileTestSupplyFeedback.AlreadyClaimed((MobileTestSupplyKind)99);}catch(ArgumentOutOfRangeException){rejected=true;}
Check(rejected,"unknown kind has no invented item label");
Console.WriteLine($"FINALPASS {checks} supply receipt presentation checks; complete production Networking consumer compiled, no grant or TCP replay");
