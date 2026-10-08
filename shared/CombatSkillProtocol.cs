namespace Jianxia2.Shared;

// NEW host protocol. The current contact is an explicitly isolated QA authority,
// not the source teacher's unavailable NPC/world placement or original GS wire.
public static class CombatSkillOp
{
    public const ushort StateRequest=2080,State=2081,LearnOrUpgrade=2082,Remove=2083,
        Suspend=2084,Resume=2085,Reply=2086,Changed=2087;
}
public sealed record CombatSkillRequest:Versioned
{
    public int SkillId{get;init;}=1228;
    public long ExpectedRevision{get;init;}
}
public sealed record CombatLearnedSkill(
    [property:System.Text.Json.Serialization.JsonRequired]int Id,
    [property:System.Text.Json.Serialization.JsonRequired]int BaseLevel,
    [property:System.Text.Json.Serialization.JsonRequired]int EffectiveLevel);
public sealed record CombatLearningQuote(int NextLevel,int RequiredPlayerLevel,long ExperienceCost,long CashCost,
    int DisplayReputation,bool ReputationEnforced,bool CanLearn,string Code);
public sealed record CombatSkillState:Versioned
{
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public long Revision{get;init;}
    public long PlayerRevision{get;init;}
    public bool Enabled{get;init;}
    public bool IsolatedQaProfile{get;init;}
    public string ContactAuthority{get;init;}="";
    public string Provenance{get;init;}="";
    public bool Saved{get;init;}
    public string Code{get;init;}="";
    public int SharedFrame{get;init;}
    // Diagnostic output is populated ONLY for an explicitly isolated QA owner.
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public uint GlobalRandomSeed{get;init;}
    public int Hp{get;init;}
    public int MaxHp{get;init;}
    public long Experience{get;init;}
    public long? Cash{get;init;}
    public int Sect{get;init;}
    public int Route{get;init;}
    public int PlayerLevel{get;init;}
    public IReadOnlyList<CombatLearnedSkill> Learned{get;init;}=[];
    public bool PassiveActive{get;init;}
    public bool EffectsEnabled{get;init;}
    public int PointContribution{get;init;}
    public int PercentContribution{get;init;}
    public int LastHealFrame{get;init;}
    public int LastHealBefore{get;init;}
    public int LastHealAfter{get;init;}
    public CombatLearningQuote? Quote{get;init;}
}
public sealed record CombatSkillEffect(string Kind,long Before,long After,string Detail);
public sealed record CombatSkillReply:Versioned
{
    public ushort RequestOpcode{get;init;}
    public bool Accepted{get;init;}
    public bool Saved{get;init;}
    public string Code{get;init;}="";
    public CombatSkillState? State{get;init;}
    public IReadOnlyList<CombatSkillEffect> Effects{get;init;}=[];
}
