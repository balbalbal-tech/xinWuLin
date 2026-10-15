using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    private IExternal_CompanionStopPrefix? metricActualStopSource;
    internal NewMobileMetricHeartbeatResult ContinueHeldMetricWithActualStop(AcceptedCoreFrame frame,
        FiniteHeartbeatObservations observations,Action<int,NewMobileMetricSnapshot>? onEstablished,IExternal_CompanionStopPrefix actualSource)
    {
        lock(state.Gate)
        {
            RefuseReentry();if(metricActualStopSource is not null)throw new InvalidOperationException("Stop source already bound.");
            metricActualStopSource=actualSource;
            try{return ContinueHeldMobileMetricHeartbeatAndApply(frame,observations,onEstablished);}
            finally{metricActualStopSource=null;}
        }
    }
    private void ApplyMetricSourceStop(Action<string> mark)
    {
        AssertFiniteCommitOwner();
        var source=metricActualStopSource??throw new NotSupportedException("Actual Player companion stop provider required.");
        var outcome=Recovered_CompanionStopPrefix.ReadAt5b628a(source);
        mark("SourceCompanionPrefix:"+outcome);
        if(outcome==Recovered_CompanionStopPrefixOutcome.NeedsActiveCompanion)
            throw new NotSupportedException("Actual active-companion64140A/queue-or-clear business required.");
        state.Data=state.Data with{Counter18B0=Known<int>.Of(0)};mark("SourceStop18B0");
        state.Data=state.Data with{Idle18C4=Known<int>.Of(0)};mark("SourceStop18C4");
        var memory=new HeldActionZeroMemory(this);
        var action=new Recovered_NpcActionZero(memory,new MetricStopBusiness(this,source));
        var completed=action.InstallAt5aaec6(HeldActionZeroMemory.Address);
        if(!action.TryConsumeCompletion(completed,HeldActionZeroMemory.Address))
            throw new InvalidOperationException("Action0 did not complete; NEW route cannot commit.");
        mark("SourceStopAction0Completed");
    }
    private sealed class MetricStopBusiness(FiniteWalkAuthority authority,IExternal_CompanionStopPrefix source):IExternal_NpcActionZeroBusiness
    {
        public int CheckAction27_5cf304(ulong npc,int zero)=>throw new NotSupportedException("Action27 predicate required.");
        public void LeaveAction27_5cec5c(ulong npc,int a,int b,int c,int d,int e,int one)=>throw new NotSupportedException("Action27 leave business required.");
        public void SetAttribute60abe0(ulong attributes,int index,uint value,int mode)
        {
            authority.AssertFiniteCommitOwner();
            if(attributes!=HeldActionZeroMemory.Address+0x1c0||index!=0xc2||mode!=0)
                throw new InvalidOperationException("C2 mode0 setter scope exceeded.");
            //60ACEE precedes owner lookup and all Player business; retain on failure.
            var current=new Dictionary<int,int>(authority.state.Data.Attributes){[0xc2]=unchecked((int)value)};
            authority.state.Data=authority.state.Data with{Attributes=new System.Collections.ObjectModel.ReadOnlyDictionary<int,int>(current)};
            if(!authority.heldRoot!.NewMobileAttributeOwnerIsSelf)throw new NotSupportedException("Actual attribute owner unknown.");
            if((source.ReadNpc32(0x138)&0x200)==0)return;
            ulong player=source.ResolvePlayer4d4f3c(unchecked((int)source.ReadNpc32(0x13c)));
            if(player==0)return;
            uint bit=unchecked((uint)authority.state.Data.Attributes[0xc2])&1;
            uint flags=(source.ReadPlayer32(player,0x8721c)&2)!=0?1u:0u;
            if(flags==bit)return; //4E4995: actual equal-state shortcut, no publication
            throw new NotSupportedException("Actual Player flag2 mutation/publication650160 required after C2 write.");
        }
    }
}
