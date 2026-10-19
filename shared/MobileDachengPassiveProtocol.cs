namespace Jianxia2.Shared;

// NEW test-world fresh creation grants source30/L1 once. This is a read-only
// confirmation, not original learning/state-slot recovery or a runtime switch.
// Current HP/MP remain authoritative82/85 values and are not part of this grant.
public sealed record MobileDachengPassiveGrant(string PolicyId,int Version,int SourceSkillId,int DisplaySkillId,int Level,
    bool Active,long Revision,int BaseMaxHp,int BaseMaxMp,int BaseAccuracy,int MaxHp,int MaxMp,int Accuracy);
public static class MobileDachengPassiveContract
{
    public const string PolicyId="NEW-source30-L1-fresh-grant-known-baseline-v1";
    public const string SourceSha256="f35875b6ae08f616448a56833a65ab01dd20fac9c15575cc2fc0c97832f2ec7b";
    public const string CanonicalRules="NEW-fresh-once-source30-L1|baseline-hp100-mp100-accuracy100|source-life-percent5-mana-points10-accuracy-points20|result-maxhp105-maxmp110-accuracy120|initial-current-hp100-mp100|pure-owner-create-rev1-select-rev2|no-stack-no-free-heal|existing-hit-cap95|no-native-slot-learning-or-runtime-toggle";
    public static readonly MobileDachengPassiveGrant Grant=new(PolicyId,1,30,11045,1,true,2,100,100,100,105,110,120);
    public static bool IsGrantValid(MobileDachengPassiveGrant? value)=>value==Grant;
}
