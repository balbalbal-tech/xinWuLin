using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // All source-overlapping WalkState fields resolve here. Backing bytes left in the
    // construction store are historical once claimed; they cannot shadow current Data.
    private sealed class HeldCurrentBridge : INewHeldCurrentAuthority
    {
        private readonly WalkState state;
        private readonly Func<Known<int>> trigger;
        private readonly Func<Known<int>?>? metricWorldSlot;
        public object Owner { get; }
        public object Gate=>state.Gate;
        public HeldCurrentBridge(FiniteWalkAuthority authority):this(authority.state,authority.owner,()=>authority.triggerCache,()=>authority.ReadMetricSourceWorldSlot()){}
        internal HeldCurrentBridge(WalkState state,object owner,Func<Known<int>> trigger,Func<Known<int>?>? metricWorldSlot=null)
        {this.state=state;Owner=owner;this.trigger=trigger;this.metricWorldSlot=metricWorldSlot;}
        public bool TryRead(int offset,out Recovered_NpcCurrentByte value)
        {
            lock(Gate)
            {
                var s=state.Data;
                value=new(offset,false,null,null,null);
                bool Scalar(int start,int width,bool known,ulong bits,out Recovered_NpcCurrentByte b)
                {
                    b=default;
                    if(offset<start || offset>=start+width)return false;
                    b=new(offset,known,known?unchecked((byte)(bits>>(8*(offset-start)))):null,null,null);return true;
                }
                bool D(int start,Known<int> v,out Recovered_NpcCurrentByte b)=>Scalar(start,4,v.IsKnown,unchecked((uint)v.Value),out b);
                if(Scalar(8,4,s.SourceId.IsKnown,s.SourceId.Value,out value) || D(0x138,s.Flags138,out value) ||
                    D(0x13c,s.OwnerIndex,out value) || D(0x140,s.Action140,out value) ||
                    Scalar(0x148,8,s.Callback148.IsKnown,s.Callback148.Value,out value) ||
                    Scalar(0x150,8,s.Callback150.IsKnown,unchecked((ulong)s.Callback150.Value),out value) ||
                    Scalar(0x158,1,s.DispatchFlag158.IsKnown,s.DispatchFlag158.Value,out value) ||
                    D(0x15c,s.Kind15C,out value) || D(0x1448,s.Flags1448,out value) ||
                    Scalar(0x14cc,2,s.Field14CC.IsKnown,unchecked((ushort)s.Field14CC.Value),out value) ||
                    D(0x18b0,s.Counter18B0,out value) || D(0x18c4,s.Idle18C4,out value) ||
                    D(0x18cc,s.Counter18CC,out value) || D(0xefc,s.FieldEFC,out value) ||
                    D(0x110c,trigger(),out value))return true;
                // Direct scalar span is the evidenced reset memset0x7cc bytes;
                // the remaining gap before child tree+7d0 is not inferred as a scalar.
                if(offset>=0x1c0 && offset<0x1c0+0x7cc)
                {
                    int index=(offset-0x1c0)/4;
                    bool known=s.Attributes.TryGetValue(index,out int n);
                    return Scalar(0x1c0+index*4,4,known,unchecked((uint)n),out value);
                }
                // Metric mode admits only this independently owned scalar.
                // Region/cell/offset knownness remains unchanged.
                if(offset>=0x74&&offset<0x78&&metricWorldSlot?.Invoke() is {} worldSlot)
                    return D(0x74,worldSlot,out value);
                var l=s.Location;
                // Preserve eager, ordered reads from the original tuple-array initializer.
                // Dispatch remains sequential; no current-state value is cached across calls.
                int map=l.Value.Map,region=l.Value.Region,cellX=l.Value.CellX,
                    cellY=l.Value.CellY,offsetX=l.Value.OffsetX,offsetY=l.Value.OffsetY;
                if(Scalar(0x74,4,l.IsKnown,unchecked((uint)map),out value) ||
                    Scalar(0x7c,4,l.IsKnown,unchecked((uint)region),out value) ||
                    Scalar(0x80,4,l.IsKnown,unchecked((uint)cellX),out value) ||
                    Scalar(0x84,4,l.IsKnown,unchecked((uint)cellY),out value) ||
                    Scalar(0x8c,4,l.IsKnown,unchecked((uint)offsetX),out value) ||
                    Scalar(0x90,4,l.IsKnown,unchecked((uint)offsetY),out value))return true;
                if(Scalar(0x94,1,l.IsKnown,unchecked((byte)l.Value.Direction),out value))return true;
                var c=s.Context;
                int word10=c.Value.Word10,word14=c.Value.Word14,word18=c.Value.Word18,word1C=c.Value.Word1C;
                if(Scalar(0x128,4,c.IsKnown,unchecked((uint)word10),out value) ||
                    Scalar(0x12c,4,c.IsKnown,unchecked((uint)word14),out value) ||
                    Scalar(0x130,4,c.IsKnown,unchecked((uint)word18),out value) ||
                    Scalar(0x134,4,c.IsKnown,unchecked((uint)word1C),out value))return true;
                var commandC=s.C;var commandD=s.D;var commandS=s.S;
                if(Command(0x12f0,commandC,offset,out value) ||
                    Command(0x1308,commandD,offset,out value) ||
                    Command(0x1320,commandS,offset,out value))return true;
                // Untouched CLR allocation slots are source-unknown. Complete writes
                // establish words, and pop/clear retain knownness and preserved operands.
                if(offset>=0x144c && offset<0x14c4)
                {
                    int slot=(offset-0x144c)/24;
                    var known=state.Queue.CopySourceKnownSlots();
                    var slots=state.Queue.Recovered_CopyPhysicalSlotsForInspection();
                    var command=known[slot]?Known<Recovered_RawNpcCommand>.Of(slots[slot]):default;
                    return Command(0x144c+slot*24,command,offset,out value);
                }
                if(Scalar(0x14c4,1,true,(ulong)state.Queue.Count,out value) ||
                    Scalar(0x14c5,1,true,(ulong)state.Queue.RawHeadIndex,out value))return true;
                value=default;return false;
            }
        }
        private static bool Command(int start,Known<Recovered_RawNpcCommand> k,int offset,out Recovered_NpcCurrentByte value)
        {
            value=default;if(offset<start || offset>=start+24)return false;
            var c=k.Value;int n=((offset-start)/4) switch {0=>c.KindAt0x00,1=>c.OperandAt0x04,2=>c.OperandAt0x08,3=>c.OperandAt0x0c,4=>c.OperandAt0x10,_=>c.OperandAt0x14};
            value=new(offset,k.IsKnown,k.IsKnown?unchecked((byte)(unchecked((uint)n)>>(8*((offset-start)%4)))):null,null,null);return true;
        }
    }
}
