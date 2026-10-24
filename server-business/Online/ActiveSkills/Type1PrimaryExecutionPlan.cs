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
        new System.Collections.ObjectModel.ReadOnlyDictionary<int,Type1PrimaryExecutionPlan>(
            Type1PrimaryExecutionRegistry.Current.Entries.ToDictionary(e=>e.SourceId,
                e=>new Type1PrimaryExecutionPlan(e.SourceId,e.DisplayId,e.Contract,e.Snapshot,e.Defense,e.ValidateSource)));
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
