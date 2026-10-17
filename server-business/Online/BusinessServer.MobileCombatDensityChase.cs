using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool MobileCombatDensityChaseEnabled=>MobileCombatChaseEnabled&&MobileCombatDensityWanderEnabled&&_mobileOptions?.EnableCombatDensityChase==true;
    // Closed three-source domain, deliberately independent of Field Wander.
    private bool MobileCombatChaseTarget(uint uid)=>MobileCombatChaseEnabled&&
        (uid==28732||MobileCombatDensityChaseEnabled&&(uid is 28733 or 28734))&&
        MobileOrdinaryDefinitions.ForMap(8,true,true,true,true,false)
            .Any(d=>d.SpawnId==uid&&d.PrototypeId==1183&&d.ModelId==4058);
    private bool MobileCombatChasePeerAccepted(Peer peer,uint uid)=>MobileCombatChaseTarget(uid)&&peer.CombatChaseAccepted&&
        (!MobileCombatDensityChaseEnabled||peer.CombatDensityChaseAccepted&&peer.CombatDensityWanderAccepted);
    // Host-gated UID ownership complements the existing actor-keyed pending map.
    // Each value is the SAME immutable context, never a second combat authority.
    private readonly Dictionary<uint,MobileRetaliationContext> _mobileChaseNpcOwners=[];
    private void ReleaseMobileRetaliation(uint actor,MobileRetaliationContext context)
    {
        if(_mobileRetaliations.TryGetValue(actor,out var current)&&ReferenceEquals(current,context))_mobileRetaliations.Remove(actor);
        if(context.Chase is not null&&_mobileChaseNpcOwners.TryGetValue(context.AttackerUid,out var held)&&ReferenceEquals(held,context))
            _mobileChaseNpcOwners.Remove(context.AttackerUid);
    }
    internal uint[] InspectMobileCombatChaseTargets()
    {lock(_gate)return new uint[]{28732,28733,28734}.Where(MobileCombatChaseTarget).ToArray();}
    internal (uint NpcUid,uint Character,long CastSequence,object Creation,object NpcRoot,object PlayerRoot)[] InspectMobileCombatChaseOwners()
    {
        lock(_gate)return _mobileChaseNpcOwners.OrderBy(p=>p.Key).Select(p=>(p.Key,p.Value.Lease.Character,p.Value.CastSequence,
            p.Value.AttackerCreation,p.Value.Chase!.NpcRoot,p.Value.Chase.PlayerRoot)).ToArray();
    }
}
