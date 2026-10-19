namespace Jianxia2.Shared;

// Explicit NEW finite, stationary retaliation and Player life. It does not claim
// original AI search/pursuit, native Player death business, or a source revive rate.
public static class MobileBladeEnemyCombatContract
{
    public const ushort Impact=2966;
    public const string PolicyId="NEW-root28732-stationary-counter-life105-v1";
    public const int PolicyVersion=1;
    public const uint NpcUid=28732,PrototypeId=1183,ModelId=4058;
    public const int MapId=8,MaximumHp=105,ReviveHp=53,IntervalMilliseconds=1000,MaximumAttempts=32,MaximumDurationMilliseconds=40000;
    public const double RangeMetres=3;
    public const string CanonicalRules="NEW-first-committed-positive-root-impact-current-known28732;stationary-no-search-no-chase;1000ms-monotonic-no-catchup;3metres;32attempts-or40seconds;NPC701L2-source-coefficient-NEWattack8-hit95-independent-enemy-rng;"+
        "wholecommit-HP105-healthlease;death-cancels-pending-no-refund;cancel197-before-witness176-85-171;cold-dead-no-aggro-replay;explicit159-method2-revive53-preserve-other-resources;observer-health-percent100-owner-exact105";
    public static bool IsWitnessValid(MobileBladeEnemyImpactWitness? w)=>w is not null&&w.PolicyId==PolicyId&&w.PolicyVersion==PolicyVersion&&
        MobileBladeObserverContract.IsEpoch(w.PublicationId)&&w.RecipientCharacterId>0&&w.RecipientGeneration>0&&
        MobileBladeObserverContract.IsEpoch(w.RecipientMovementSession)&&w.MapId==MapId&&w.NpcUid==NpcUid&&w.PrototypeId==PrototypeId&&w.ModelId==ModelId&&
        MobileBladeObserverContract.IsEpoch(w.WorldEpoch)&&w.NpcCreationGeneration>0&&w.TargetCharacterId>0&&w.TargetCharacterGeneration>0&&w.TargetCreationGeneration>0&&
        w.CounterSequence>0&&w.AttackResult is 1 or 2&&w.Damage>=0&&w.Damage<=MaximumHp&&w.FinalHp>=0&&w.FinalHp<=w.MaximumHp&&
        (w.AttackResult!=1||w.Damage==0)&&w.SkillId==0&&
        (w.OwnerExactHealth?w.RecipientCharacterId==w.TargetCharacterId&&w.MaximumHp==MaximumHp:w.RecipientCharacterId!=w.TargetCharacterId&&w.MaximumHp==100);
}
public sealed record MobileBladeEnemyImpactWitness : Versioned
{
    public string PolicyId{get;init;}="";
    public int PolicyVersion{get;init;}
    public string PublicationId{get;init;}="";
    public uint RecipientCharacterId{get;init;}
    public int RecipientGeneration{get;init;}
    public string RecipientMovementSession{get;init;}="";
    public int MapId{get;init;}
    public uint NpcUid{get;init;}
    public uint PrototypeId{get;init;}
    public uint ModelId{get;init;}
    public string WorldEpoch{get;init;}="";
    public long NpcCreationGeneration{get;init;}
    public uint TargetCharacterId{get;init;}
    public int TargetCharacterGeneration{get;init;}
    public long TargetCreationGeneration{get;init;}
    public long CounterSequence{get;init;}
    public bool OwnerExactHealth{get;init;}
    public int AttackResult{get;init;}
    public long Damage{get;init;}
    public long FinalHp{get;init;}
    public long MaximumHp{get;init;}
    public int SkillId{get;init;}
}
