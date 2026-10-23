using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Host-owned execution capability for six ALREADY admitted L1 primary handlers.
// Not an operation interpreter, registration API, source-table admission or cast permission.
internal sealed class Type1PrimaryExecutionPlan
{
    internal enum SnapshotKind { Glove, Staff }
    internal enum DefenseKind { SourceInitialWrites, ExistingDaxumiWitness }
    internal int SourceId { get; }
    internal int DisplayId { get; }
    internal string Contract { get; }
    internal SnapshotKind Snapshot { get; }
    internal DefenseKind Defense { get; }
    private readonly Action validateSource;
    private Type1PrimaryExecutionPlan(int source, int display, string contract, SnapshotKind snapshot,
        DefenseKind defense, Action validate)
    { SourceId=source; DisplayId=display; Contract=contract; Snapshot=snapshot; Defense=defense; validateSource=validate; }
    private static readonly IReadOnlyDictionary<int,Type1PrimaryExecutionPlan> Existing =
        new Dictionary<int,Type1PrimaryExecutionPlan>
        {
            [35]=new(35,11069,LuohanRootCombatArithmetic.Contract,SnapshotKind.Glove,DefenseKind.SourceInitialWrites,LuohanRootCombatArithmetic.ValidateSource),
            [36]=new(36,11070,JiayeRootCombatArithmetic.Contract,SnapshotKind.Glove,DefenseKind.SourceInitialWrites,JiayeRootCombatArithmetic.ValidateSource),
            [38]=new(38,11072,WeituoRootCombatArithmetic.Contract,SnapshotKind.Glove,DefenseKind.SourceInitialWrites,WeituoRootCombatArithmetic.ValidateSource),
            [39]=new(39,11073,WenshuRootCombatArithmetic.Contract,SnapshotKind.Glove,DefenseKind.SourceInitialWrites,WenshuRootCombatArithmetic.ValidateSource),
            [41]=new(41,11075,DaxumiRootCombatArithmetic.Contract,SnapshotKind.Glove,DefenseKind.ExistingDaxumiWitness,DaxumiRootCombatArithmetic.ValidateSource),
            [46]=new(46,11046,FuhuRootCombatArithmetic.Contract,SnapshotKind.Staff,DefenseKind.SourceInitialWrites,FuhuRootCombatArithmetic.ValidateSource)
        };
    internal static Type1PrimaryExecutionPlan? Find(int source)=>Existing.GetValueOrDefault(source);
    internal static Type1PrimaryExecutionPlan Require(int source,int level)
    {
        if(level!=1||Find(source) is not {} plan)throw new NotSupportedException("type1_primary_execution_not_admitted");
        return plan;
    }
    internal void ValidateSource()=>validateSource();
    internal LuohanMagicAttackSnapshot Capture(OnlineState state,uint id)=>Snapshot==SnapshotKind.Staff
        ?LuohanRootCombatArithmetic.CaptureFuhu(state,id):LuohanRootCombatArithmetic.Capture(state,id);
    internal void ValidateSnapshot(OnlineState state,uint id,LuohanMagicAttackSnapshot? snapshot)
    {
        if(Snapshot==SnapshotKind.Staff)LuohanRootCombatArithmetic.ValidateFuhuSnapshot(state,id,snapshot);
        else LuohanRootCombatArithmetic.ValidateSnapshot(state,id,snapshot);
    }
    internal BladeRootCombatTrace Resolve(LuohanMagicAttackSnapshot snapshot,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot? targetDefense=null)
        =>LuohanRootCombatArithmetic.ResolvePlan(this,snapshot,hp,probabilitySeed,externalSeed,health,grant,targetDefense);
}
