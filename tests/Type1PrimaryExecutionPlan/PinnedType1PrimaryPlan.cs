// Frozen test-only oracle extracted from pin 0bc20f8dc69ec9a884c7194096eaa58ce5bdfb32. Only class identifiers were renamed; shared snapshot declarations omitted.
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed class PinnedType1PrimaryPlan
{
    internal enum SnapshotKind { Glove, Staff }
    internal enum DefenseKind { SourceInitialWrites, ExistingDaxumiWitness }
    internal int SourceId { get; }
    internal int DisplayId { get; }
    internal string Contract { get; }
    internal SnapshotKind Snapshot { get; }
    internal DefenseKind Defense { get; }
    private readonly Action validateSource;
    private PinnedType1PrimaryPlan(int source, int display, string contract, SnapshotKind snapshot,
        DefenseKind defense, Action validate)
    { SourceId=source; DisplayId=display; Contract=contract; Snapshot=snapshot; Defense=defense; validateSource=validate; }
    private static readonly IReadOnlyDictionary<int,PinnedType1PrimaryPlan> Existing =
        new Dictionary<int,PinnedType1PrimaryPlan>
        {
            [35]=new(35,11069,PinnedType1PrimaryOracle.Contract,SnapshotKind.Glove,DefenseKind.SourceInitialWrites,PinnedType1PrimaryOracle.ValidateSource),
            [36]=new(36,11070,JiayeRootCombatArithmetic.Contract,SnapshotKind.Glove,DefenseKind.SourceInitialWrites,JiayeRootCombatArithmetic.ValidateSource),
            [38]=new(38,11072,WeituoRootCombatArithmetic.Contract,SnapshotKind.Glove,DefenseKind.SourceInitialWrites,WeituoRootCombatArithmetic.ValidateSource),
            [39]=new(39,11073,WenshuRootCombatArithmetic.Contract,SnapshotKind.Glove,DefenseKind.SourceInitialWrites,WenshuRootCombatArithmetic.ValidateSource),
            [41]=new(41,11075,DaxumiRootCombatArithmetic.Contract,SnapshotKind.Glove,DefenseKind.ExistingDaxumiWitness,DaxumiRootCombatArithmetic.ValidateSource),
            [46]=new(46,11046,FuhuRootCombatArithmetic.Contract,SnapshotKind.Staff,DefenseKind.SourceInitialWrites,FuhuRootCombatArithmetic.ValidateSource)
        };
    internal static PinnedType1PrimaryPlan? Find(int source)=>Existing.GetValueOrDefault(source);
    internal static PinnedType1PrimaryPlan Require(int source,int level)
    {
        if(level!=1||Find(source) is not {} plan)throw new NotSupportedException("type1_primary_execution_not_admitted");
        return plan;
    }
    internal void ValidateSource()=>validateSource();
    internal LuohanMagicAttackSnapshot Capture(OnlineState state,uint id)=>Snapshot==SnapshotKind.Staff
        ?PinnedType1PrimaryOracle.CaptureFuhu(state,id):PinnedType1PrimaryOracle.Capture(state,id);
    internal void ValidateSnapshot(OnlineState state,uint id,LuohanMagicAttackSnapshot? snapshot)
    {
        if(Snapshot==SnapshotKind.Staff)PinnedType1PrimaryOracle.ValidateFuhuSnapshot(state,id,snapshot);
        else PinnedType1PrimaryOracle.ValidateSnapshot(state,id,snapshot);
    }
    internal BladeRootCombatTrace Resolve(LuohanMagicAttackSnapshot snapshot,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot? targetDefense=null)
        =>PinnedType1PrimaryOracle.ResolvePlan(this,snapshot,hp,probabilitySeed,externalSeed,health,grant,targetDefense);
}
