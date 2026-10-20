namespace Jianxia2.Shared;

// Optional extension of this project's existing NEW 2961 JSON envelope, not a
// claim that these fields exist in the original GS wire protocol.
public sealed record MobileWuxiangState
{
    public string PolicyId{get;init;}=MobileWuxiangContract.PolicyId;
    public string SourceLuaSha256{get;init;}=MobileWuxiangContract.SourceLuaSha256;
    public int SourceSkillId{get;init;}=MobileWuxiangContract.GsSkillId;
    public int DisplaySkillId{get;init;}=MobileWuxiangContract.UnitySpellId;
    public int Level{get;init;}=1;
    public int ManaCost{get;init;}=MobileWuxiangContract.ManaCost;
    public bool Granted{get;init;}
    public bool Available{get;init;}
    public long Revision{get;init;}
    public long LastAcceptedMs{get;init;}
    public long ReadyAtMs{get;init;}
    public long ActiveUntilMs{get;init;}
    public int RemainingPool{get;init;}
    public uint PendingSerial{get;init;}
    public ulong PendingInstance{get;init;}
    public string Status{get;init;}="";
    public static bool Valid(MobileWuxiangState s)=>s.PolicyId==MobileWuxiangContract.PolicyId&&
        s.SourceLuaSha256==MobileWuxiangContract.SourceLuaSha256&&s.SourceSkillId==53&&s.DisplaySkillId==11057&&
        s.Level==1&&s.ManaCost==100&&s.Revision>=0&&s.LastAcceptedMs>=0&&s.ReadyAtMs>=0&&s.ActiveUntilMs>=0&&
        (s.Revision==0?s.LastAcceptedMs==0&&s.ReadyAtMs==0&&s.ActiveUntilMs==0&&s.PendingSerial==0:
            s.ReadyAtMs-s.LastAcceptedMs==MobileWuxiangContract.CooldownMs)&&
        (s.ActiveUntilMs==0||s.ActiveUntilMs-s.LastAcceptedMs==MobileWuxiangContract.CastMs+MobileWuxiangContract.DurationMs)&&
        s.RemainingPool is >=0 and <=1030&&(s.ActiveUntilMs==0)==(s.RemainingPool==0)&&
        (s.PendingSerial==0||s.ActiveUntilMs==0&&s.Status=="busy")&&
        (s.PendingSerial==0)==(s.PendingInstance==0)&&s.Available==(s.Status=="ready")&&
        s.Status is "save_pending" or "dead" or "busy" or "weapon_required" or "source_unavailable" or "cooldown" or
            "moving" or "mana_insufficient" or "ready" or "capacity_exhausted";
}
