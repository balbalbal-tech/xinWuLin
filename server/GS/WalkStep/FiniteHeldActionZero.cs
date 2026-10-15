using System.Buffers.Binary;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    private HeldActionZeroCompletion? heldActionZeroCompletion;
    public sealed class HeldActionZeroCompletion
    {
        internal readonly Recovered_NpcFreshConstruction Root;
        internal readonly WalkInitialState Data;
        internal readonly long Revision,QueueVersion,WorldRevision;
        internal readonly object? Spatial;
        internal readonly ulong MetricWorldRevision;
        internal readonly Recovered_NpcActionZero Issuer;
        internal readonly Recovered_NpcActionZero.Completion Leaf;
        internal HeldActionZeroCompletion(Recovered_NpcFreshConstruction root,WalkInitialState data,long revision,long queueVersion,
            long worldRevision,object? spatial,ulong metricWorldRevision,Recovered_NpcActionZero issuer,Recovered_NpcActionZero.Completion leaf)
        {Root=root;Data=data;Revision=revision;QueueVersion=queueVersion;WorldRevision=worldRevision;Spatial=spatial;MetricWorldRevision=metricWorldRevision;Issuer=issuer;Leaf=leaf;}
    }
    /// NEW live-authority bridge to the finite5AAEC6 leaf. Native non-metric held
    /// binding only. This does not reach/execute immediate13 or companion work.
    public HeldActionZeroCompletion InstallHeldActionZeroAt5aaec6(Recovered_NpcFreshConstruction expectedRoot,long expectedRevision)
    {
        lock(state.Gate)
        {
            Enter();
            try
            {
                heldActionZeroCompletion=null;
                if(heldRoot is null||!ReferenceEquals(heldRoot,expectedRoot)||!registrationLive||heldDisposed||revision!=expectedRevision)
                    throw new InvalidOperationException("Exact current live held-root/revision required.");
                if(metric is not null)throw new NotSupportedException("Metric route/action agreement requires a separate proved stop adapter.");
                state.AssertOwner(owner);
                if(revision==long.MaxValue)throw new OverflowException("Action revision exhausted.");
                pending=null;revision++; // reserve mutation epoch, including failed prefixes
                var memory=new HeldActionZeroMemory(this);
                var leaf=new Recovered_NpcActionZero(memory,memory);
                var completion=leaf.InstallAt5aaec6(HeldActionZeroMemory.Address);
                if(completion is null)throw new InvalidOperationException("Unbound action27 provider cannot return normally.");
                heldActionZeroCompletion=new(heldRoot,state.Data,revision,state.Queue.MutationVersion,world.Revision,metricSpatial,metricWorldRevision,leaf,completion);
                return heldActionZeroCompletion;
            }
            finally{busy=false;}
        }
    }
    /// No metric/native mutation. Only the originating exact-current authority can
    /// consume. Any state replacement, epoch/world/queue change or retirement
    /// invalidates; stale receipts never become valid again after an ABA change.
    public bool TryConsumeHeldActionZeroCompletion(HeldActionZeroCompletion? completion,Recovered_NpcFreshConstruction expectedRoot)
    {
        lock(state.Gate)
        {
            RefuseReentry();
            if(completion is null||!ReferenceEquals(completion,heldActionZeroCompletion))return false;
            bool current=ReferenceEquals(heldRoot,expectedRoot)&&ReferenceEquals(completion.Root,heldRoot)&&registrationLive&&!heldDisposed&&
                metric is null&&ReferenceEquals(state.Data,completion.Data)&&revision==completion.Revision&&
                state.Queue.MutationVersion==completion.QueueVersion&&world.Revision==completion.WorldRevision&&ReferenceEquals(metricSpatial,completion.Spatial)&&metricWorldRevision==completion.MetricWorldRevision;
            if(!current){heldActionZeroCompletion=null;return false;}
            heldActionZeroCompletion=null;
            return completion.Issuer.TryConsumeCompletion(completion.Leaf,HeldActionZeroMemory.Address);
        }
    }
    private sealed class HeldActionZeroMemory(FiniteWalkAuthority authority):IExternal_NpcActionZeroMemory,IExternal_NpcActionZeroBusiness
    {
        // NEW private address facade for the exact bound object, not a claimed
        // native allocation address. The facade cannot escape this invocation.
        internal const ulong Address=0x100000000;
        // Fixed ELF .data.rel.ro 1C225C0..1C225D0, little endian, not fixture data.
        private static readonly byte[] IdlePair=[0x5e,0xc8,0x5b,0,0,0,0,0,0,0,0,0,0,0,0,0];
        private void Check()=>authority.AssertFiniteCommitOwner();
        private static T KnownValue<T>(Known<T> value)=>value.IsKnown?value.Value:throw new NotSupportedException("Unknown current action field.");
        public uint Read32(ulong address)
        {
            Check();var data=authority.state.Data;
            if(address==Address+0x140)return unchecked((uint)KnownValue(data.Action140));
            if(address==Address+0x1c0+0xc2*4)
                return data.Attributes.TryGetValue(0xc2,out int value)?unchecked((uint)value):throw new NotSupportedException("Unknown actual C2 attribute.");
            throw new NotSupportedException("Unmapped action0 DWORD read.");
        }
        public ulong Read64(ulong address)
        {
            Check();return address switch
            {
                0x1c225c0=>BinaryPrimitives.ReadUInt64LittleEndian(IdlePair.AsSpan(0,8)),
                0x1c225c8=>BinaryPrimitives.ReadUInt64LittleEndian(IdlePair.AsSpan(8,8)),
                _=>throw new NotSupportedException("Unmapped action0 QWORD read.")
            };
        }
        public void Write32(ulong address,uint value)
        {
            Check();if(address!=Address+0x140||value!=0)throw new InvalidOperationException("Action0 typed write exceeded.");
            authority.state.Data=authority.state.Data with{Action140=Known<int>.Of(0)};
        }
        public void Write64(ulong address,ulong value)
        {
            Check();
            if(address==Address+0x148)authority.state.Data=authority.state.Data with{Callback148=Known<ulong>.Of(value)};
            else if(address==Address+0x150)authority.state.Data=authority.state.Data with{Callback150=Known<long>.Of(unchecked((long)value))};
            else throw new InvalidOperationException("Action0 typed QWORD write exceeded.");
        }
        public void Write8(ulong address,byte value)
        {
            Check();if(address!=Address+0x158||value!=1)throw new InvalidOperationException("Action0 typed byte write exceeded.");
            authority.state.Data=authority.state.Data with{DispatchFlag158=Known<byte>.Of(1)};
        }
        public int CheckAction27_5cf304(ulong npc,int zero)=>throw new NotSupportedException("Actual action27 business provider unavailable.");
        public void LeaveAction27_5cec5c(ulong npc,int a,int b,int c,int d,int e,int one)=>throw new NotSupportedException("Actual action27 leave provider unavailable.");
        public void SetAttribute60abe0(ulong attributes,int index,uint value,int mode)=>throw new NotSupportedException("Actual C2 setter/Player flag2 provider unavailable after action tuple writes.");
    }
}
