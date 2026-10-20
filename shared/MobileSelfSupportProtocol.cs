namespace Jianxia2.Shared;

// NEW finite self-support adaptation, not recovered GS26 arithmetic or learning.
// Reuses original 187/188/193/194/195/197. It never manufactures an NPC target.
public static class MobileSelfSupportContract
{
    public const string PolicyId="NEW-mobile-self-jinzhong26-v1";
    public const string SourceCommit="10997606fbcb870f23762487239e6a5fa9f7db72";
    public const string SourceRowSha256="fb2feb1ac4b157b6e158def243c285b39bb1c3160cee599f812a72f22f5168e5";
    public const int SourceSkillId=26,DisplaySkillId=11043,Level=1,ManaCost=1;
    public const int DurationMs=10000,CooldownMs=60000,StopMs=1900,ReductionPercent=20,MaximumCasts=256;
    public const uint CastMs=1533;
    // Source GS mask40 includes single blade and staff. Only actual source1001
    // single-blade equipment is currently exposed by this finite adapter.
    public const uint WeaponType=1001;
    public const string Differences="NEW金钟罩L1直接试用授权；仅真实单刀1001；消耗1MP；10秒内源结算后伤害减20%向下取整；60秒冷却；1900ms动作窗口；中途移动/死亡/切图/断线取消不退款；不宣称原版数值、学习、原生状态槽或资源完整复现。";
    public static bool WeaponAllowed(MobileTumoWeaponState? w)=>w is{Known:true,Approved:true,BagSlot:-1,Type:WeaponType};
    public static int Reduce(int sourceDamage)=>sourceDamage<0?throw new ArgumentOutOfRangeException(nameof(sourceDamage)):
        checked(sourceDamage-checked(sourceDamage*ReductionPercent)/100);
    public static bool Valid(MobileSelfSupportState? s)=>s is not null&&s.PolicyId==PolicyId&&s.SourceRowSha256==SourceRowSha256&&
        s.SourceSkillId==SourceSkillId&&s.DisplaySkillId==DisplaySkillId&&s.Level==1&&s.ManaCost==ManaCost&&s.Revision>=0&&
        s.LastAcceptedMs>=0&&s.ReadyAtMs>=0&&s.ActiveUntilMs>=0&&(s.PendingSerial==0)==(s.PendingInstance==0);
}
public sealed record MobileSelfSupportState
{
    public string PolicyId{get;init;}=MobileSelfSupportContract.PolicyId;
    public string SourceRowSha256{get;init;}=MobileSelfSupportContract.SourceRowSha256;
    public int SourceSkillId{get;init;}=MobileSelfSupportContract.SourceSkillId;
    public int DisplaySkillId{get;init;}=MobileSelfSupportContract.DisplaySkillId;
    public int Level{get;init;}=1;
    public int ManaCost{get;init;}=1;
    public bool Granted{get;init;}
    public bool Available{get;init;}
    public long Revision{get;init;}
    public long LastAcceptedMs{get;init;}
    public long ReadyAtMs{get;init;}
    public long ActiveUntilMs{get;init;}
    public uint PendingSerial{get;init;}
    public ulong PendingInstance{get;init;}
    public string Status{get;init;}="";
}
