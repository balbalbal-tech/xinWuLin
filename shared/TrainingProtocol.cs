namespace Jianxia2.Shared;

// NEW training-only protocol. Never original GS combat opcodes or actor state.
public static class TrainingOp
{
    public const ushort StateRequest=1920,Start=1921,Strike=1922,Reply=1923;
}
public sealed record TrainingCommandRequest:Versioned
{
    public string RoundId{get;init;}="";
    public long Revision{get;init;}
}
public sealed record TrainingFighterProfile(string Label,int MaximumHp,int AttackMinimum,int AttackMaximumExclusive,
    int Hit,int Dodge,int FixedDefense,int PercentDefense,int PenetrationPercent);
public sealed record TrainingProfileView(string Id,string Notice,TrainingFighterProfile Player,TrainingFighterProfile Mirror,
    int MaximumTurns,string Randomness,string TurnOrder);
public sealed record TrainingStrikeView(int Attacker,int AttackValue,int HitChance,int HitDraw,bool Hit,
    int CriticalDraw,bool Critical,int AfterDefense,int Damage,int HpBefore,int HpAfter);
public sealed record TrainingRoundView(string RoundId,long Revision,int Turn,string Status,int PlayerHp,int MirrorHp,
    IReadOnlyList<TrainingStrikeView> LastExchange);
public sealed record TrainingReply:Versioned
{
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public ushort RequestOpcode{get;init;}
    public bool Accepted{get;init;}
    public bool Saved{get;init;}
    public string Code{get;init;}="";
    public TrainingProfileView Profile{get;init;}=null!;
    public TrainingRoundView? Round{get;init;}
}
