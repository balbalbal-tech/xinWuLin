using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.HeartbeatMaintenance;

/// <summary>Allocation-only conditional 5afb1a..5b4482 planner. Whole-plan profile preflight
/// and stable repeated getters are NEW host safety adaptations, not native rollback.
/// Does not execute/authorize an action, mutate a held root, or complete the outer tail.</summary>
public static class FiniteMaintenance
{
    public static IReadOnlyList<int> RequiredZeroAttributes { get; } = Array.AsReadOnly(new[] {
        3,4,5,6,7,8,9,0xa,0xb,0xc,0xd,0x3d,0x40,0x41,0x62,0x63,0x64,0x65,
        0x89,0x8d,0x8e,0x8f,0xbd,0xc6,0xc7,0xe8,0xed,0xf0,0xf1,0xf2,
        0x10a,0x10b,0x112,0x117,0x118,0x159,0x15b,0x162,0x188,0x189,0x18d,0x1da });
    public static MaintenancePreparation Prepare(WalkInitialState root,MaintenanceObservations observations,int frame)
    {
        ArgumentNullException.ThrowIfNull(root); ArgumentNullException.ThrowIfNull(observations);
        try { return new(new Builder(root,observations,frame).Build(),null); }
        catch (Unsupported e) { return new(null,new(e.PC,e.Message,e.Kind)); }
    }
    private sealed class Unsupported(uint pc,string message,UnsupportedKind kind=UnsupportedKind.Profile):Exception(message)
    { internal uint PC=>pc; internal UnsupportedKind Kind=>kind; }
    private static void Need(bool condition,uint pc,string reason)
    { if(!condition) throw new Unsupported(pc,reason); }
    private static T KnownValue<T>(Known<T> value,uint pc,string name)
    { if(!value.IsKnown) throw new Unsupported(pc,"Unknown "+name,UnsupportedKind.MissingKnownValue); return value.Value; }
    private sealed class Builder
    {
        readonly WalkInitialState root; readonly MaintenanceObservations o; readonly int frame;
        readonly Dictionary<int,int> a; readonly List<MaintenanceEffect> effects=[]; readonly List<MaintenanceTrace> trace=[];
        int flags,counter; ushort word; bool player;
        internal Builder(WalkInitialState root,MaintenanceObservations observations,int frame)
        { this.root=root; o=observations; this.frame=frame; a=new(root.Attributes); }
        int A(int index,uint pc) { if(!a.TryGetValue(index,out int value)) throw new Unsupported(pc,$"Unknown A[{index:x}]",UnsupportedKind.MissingKnownValue); Trace(pc,"read.attribute",index,value); return value; }
        void Trace(uint pc,string op,int? index=null,long? value=null)=>trace.Add(new(pc,op,index,value));
        int F(uint pc) { Trace(pc,"call.frame.4d4a8a",null,frame); return frame; }
        int R(int index) { if(!a.TryGetValue(index,out int value)) throw new Unsupported(0x5afb1a,$"Unknown A[{index:x}]",UnsupportedKind.MissingKnownValue); return value; }
        void Zero<T>(Known<T> x,T zero,string name) where T:IEquatable<T> => Need(KnownValue(x,0x5afb1a,name).Equals(zero),0x5afb1a,"Off-profile "+name);
        void Preflight()
        {
            Need(o.RootLifetime is not null && o.Revision>=0 && !string.IsNullOrWhiteSpace(o.Provenance),0x5afb1a,"Missing owner snapshot provenance");
            flags=KnownValue(root.Flags1448,0x5afb1a,"flags1448"); // NEW finite profile admits movement1000000 and stored talk-target20000; both are inert in this closure.
            // Getter5b07a6 tests4000; getter5b3f7f tests8; direct5b14ff only clears80000.
            Need((flags&~(0x1000000|0x20000))==0,0x5afb1a,"Profile permits only current movement1000000 and stored talk-target20000 in flags1448");
            player=(KnownValue(root.Flags138,0x5afb1a,"flags138")&0x200)!=0;
            Zero(o.Field138C,(short)0,"138c"); Zero(o.FieldD2,(byte)0,"d2"); Zero(o.FieldF24,0,"f24");
            _=KnownValue(o.Field14D0,0x5afb1a,"14d0");
            Zero(o.Target12B8,0,"12b8"); Zero(o.Target12BC,0,"12bc"); Zero(o.Target12C0,0,"12c0");
            counter=KnownValue(o.Counter18D4,0x5afb1a,"18d4"); word=KnownValue(o.Word18B4,0x5afb1a,"18b4");
            foreach(int i in RequiredZeroAttributes) Need(R(i)==0,0x5afb1a,$"Off-profile A[{i:x}]");
            // A8=2 is the original forced-walk-stop bit. All three maintenance
            // A8 gates short circuit exactly as zero; keep the actual bit set.
            Need(R(0xa8) is 0 or 2,0x5afb1a,"Profile permits only A8 zero or forced-stop bit2");
            Need(R(2)>=1 && R(2)<=R(1),0x5afb1a,"HP not bounded living");
            Need(R(0xf)>=0 && R(0xf)<=R(0xe),0x5afb1a,"MP not bounded");
            Need(R(0x11)>=0 && R(0x11)<=R(0x10),0x5afb1a,"Third resource not bounded");
            ValidateCollections();
            if(player) {
                var p=o.Player; Need(p is not null,0x5ffb94,"Player observations missing");
                int i=KnownValue(p!.Index13C,0x5ffb94,"player index"), count=KnownValue(p.PoolCount,0x4d4f3c,"player pool count");
                Need(i>=0 && i<count && p.ExpectedPlayerLifetime is not null && ReferenceEquals(p.ExpectedPlayerLifetime,p.PoolSlotPlayerLifetime),0x4d4f3c,"Player pool slot does not resolve live expected player");
                Zero(p.Field6008,0,"player6008"); Zero(p.Field6010,0,"player6010");
            }
            if(frame%180==0) { int r=KnownValue(o.GlobalR12EF08,0x5b15e3,"global R"); Need(unchecked(600*r)!=0,0x5b15e3,"Wrapped 600*R divisor is zero"); }
        }
        void ValidateCollections()
        {
            ulong address=KnownValue(o.RootAddress,0x5afb1a,"root address");
            Need(address!=0 && address<=ulong.MaxValue-0xca0,0x5afb1a,"Invalid root header address range");
            var c=o.Collections; Need(c is not null && ReferenceEquals(c.RootLifetime,o.RootLifetime) && c.ObservedRevision==o.Revision && !string.IsNullOrWhiteSpace(c.Provenance),0x5afb1a,"Collection lifetime/revision/provenance mismatch");
            var ring=c!.RingA50; Need(ring is not null,0x5d7f3c,"Unknown ring header");
            Need(KnownValue(ring!.Next,0x5d7f3c,"ring next")==address+0xa50 && KnownValue(ring.Previous,0x5d7f3c,"ring previous")==address+0xa50,0x5d7f3c,"Ring is not initialized empty");
            Vector(c.VectorA78); Vector(c.VectorA90); Vector(c.VectorAA8);
            List(c.ListC58,address+0xc58); List(c.ListC88,address+0xc88);
            var t=c.TreeAC0; Need(t is not null,0x6170d0,"Unknown effect tree");
            Need(KnownValue(t!.Color,0x6170d0,"tree color")==0 && KnownValue(t.Root,0x6170d0,"tree root")==0 && KnownValue(t.Left,0x6170d0,"tree left")==address+0xac8 && KnownValue(t.Right,0x6170d0,"tree right")==address+0xac8 && KnownValue(t.Count,0x6170d0,"tree count")==0,0x6170d0,"Tree is not initialized empty");
        }
        static void Vector(VectorHeader? v) {
            Need(v is not null,0x5d7ccc,"Unknown vector header");
            ulong b=KnownValue(v!.Begin,0x5d7ccc,"vector begin"), e=KnownValue(v.End,0x5d7ccc,"vector end"), c=KnownValue(v.Capacity,0x5d7ccc,"vector capacity");
            Need(b==e && c>=e && (b!=0 || c==0),0x5d7ccc,"Vector is not valid empty");
        }
        static void List(ListHeader? l,ulong address) {
            Need(l is not null,0x4f23a8,"Unknown effect list");
            Need(KnownValue(l!.HeadNext,0x4f23a8,"head.next")==address+0x18 && KnownValue(l.HeadPrevious,0x4f23a8,"head.prev")==0 && KnownValue(l.TailNext,0x4f23a8,"tail.next")==0 && KnownValue(l.TailPrevious,0x4f23a8,"tail.prev")==address,0x4f23a8,"List is not initialized two-sentinel empty");
        }
        void Resolve(uint pc) {
            Trace(pc,"call.5ffb94"); Trace(0x4b9eee,"read.flags138",null,root.Flags138.Value);
            if(player) { Trace(0x5ffb94,"read.13c",null,o.Player!.Index13C.Value); Trace(0x4d4f3c,"read.player-pool.count",null,o.Player.PoolCount.Value); Trace(0x4d4f3c,"read.player-pool.slot"); }
        }
        void StoreAttr(int index,int value,bool add,uint pc) {
            Trace(pc,"call.60abe0",index,value); int old=a[index]; int result=add?unchecked(old+value):value;
            if(add && ((old>0 && value>0 && result<=0)||(old<0 && value<0 && result>=0)))
                result=old>0?int.MaxValue:int.MinValue;
            effects.Add(new(pc,MaintenanceTarget.Attribute,index,old,result,value,add?1:0)); a[index]=result;
            Trace(pc,"writer60abe0.logical-store",index,result);
            if(index==2) { A(0x188,0x60abe0); A(0x189,0x60abe0); A(0x117,0x60abe0); A(0x118,0x60abe0); }
        }
        void EmptyEffects() {
            Trace(0x5afb52,"call.60cfde"); Trace(0x60cfff,"local.helper.pointer.zero"); Trace(0x60d00e,"local.vector.construct.null");
            foreach(int offset in new[]{0xc58,0xc88}) { Trace(0x4f230c,"read.list.head.next",offset); Trace(0x4f230c,"read.list.tail.next",offset+0x18); }
            Trace(0x60d852,"local.vector.size",null,0); Trace(0x60d875,"read.tree.left",0xad8); Trace(0x60d891,"address.tree.header",0xac8); Trace(0x60d928,"compare.tree.iterators.equal"); Trace(0x60d963,"local.vector.destroy.no-free");
        }
        void VectorGetter(int offset) { Trace(0x5d7ccc,"call.vector.empty",offset); Trace(0x4f5d14,"read.vector.end",offset+8); Trace(0x4f5d46,"read.vector.begin",offset); Trace(0x4f9650,"local.iterator.copy"); Trace(0x4f966c,"compare.iterators.equal"); }
        internal MaintenancePlan Build()
        {
            Preflight();
            if((F(0x5afb1a)&7)==0) EmptyEffects();
            Trace(0x4d483a,"read.138c",null,o.Field138C.Value); Trace(0x5d7f3c,"read.ring.next",0xa50);
            if(A(0xf,0x5aff68)<=1) VectorGetter(0xa78);
            if(A(0x11,0x5b00bf)<=1) VectorGetter(0xa90);
            Trace(0x5d8074,"read.pair.end",0xab0); Trace(0x5d8074,"read.pair.begin",0xaa8); Trace(0x5d8074,"local.pair.count",null,0);
            Resolve(0x5b03cb); if(player) Trace(0x5b03cb,"read.d2",null,o.FieldD2.Value);
            if(F(0x5b0445)%9==0) Nine();
            int t=unchecked(18*(100-A(0x3d,0x5b1df5)))/100;
            if(t==0 || F(0x5b1df5)%t==0) Eighteen(t);
            if(F(0x5b3f31)%36==0) {
                Trace(0x4d48e2,"read.flags1448.mask8",null,flags);
                if(F(0x5b3f31)%108==0) StoreAttr(0x11,1,true,0x5b400c);
                int current=A(0x11,0x5b4087), max=A(0x10,0x5b4087);
                if(current>max) StoreAttr(0x11,max,false,0x5b4087);
                else if(A(0x11,0x5b4087)<0) StoreAttr(0x11,1,false,0x5b4087);
            }
            A(0x40,0x5b3f31); A(0x41,0x5b4482);
            Trace(0x5b4482,"maintenance.return");
            return new(o,frame,effects,trace,a,flags,counter,word);
        }
        void Nine() {
            int max=A(1,0x5b0479), rate=A(0x8d,0x5b0479), bas=A(0xb,0x5b0479);
            int hp=max>200000?unchecked((max/10000)*rate+bas):unchecked(unchecked(max*rate)/10000+bas);
            if(rate>0 && hp==0) hp=1; StoreAttr(2,hp,true,0x5b05c5);
            Regen(0xe,0x8e,0xc,0xf,0x5b06a1); Regen(0x10,0x8f,0xd,0x11,0x5b077d);
            Trace(0x5b077d,"read.14d0",null,o.Field14D0.Value);
            if(o.Field14D0.Value!=0) { Trace(0x4d48e2,"read.flags1448.mask4000",null,flags); Trace(0x5b0bb0,"read.f24",null,o.FieldF24.Value); }
            if(F(0x5b0bb0)%18==0) {
                int mode=A(0xa8,0x5b0bfa)>>6; // source SAR, not unsigned shift
                Trace(0x5b0c02,"compare.a8.signed-shift6.eq2",0xa8,mode);
                Need(mode!=2,0x5b0c15,"A8 coordinate/query/command18 business unsupported");
            }
            int targetMask=A(0xa8,0x5b0ccb)&0x20;
            Trace(0x5b0cd0,"mask.a8.target-list20",0xa8,targetMask);
            Need(targetMask==0,0x5b0cd5,"A8 target-list/skill business unsupported");
            if(F(0x5b0fe1)%180==0) OneEighty();
            foreach(var (slot,limit) in new[]{(2,1),(0xf,0xe),(0x11,0x10)}) { int value=A(slot,0x5b1bb5), cap=A(limit,0x5b1bb5); if(value>cap) StoreAttr(slot,cap,false,0x5b1bb5); }
            foreach(int slot in new[]{2,0xf,0x11}) if(A(slot,0x5b1bb5)<0) StoreAttr(slot,1,false,0x5b1bb5);
        }
        void Regen(int maxIndex,int rateIndex,int baseIndex,int slot,uint pc) {
            int max=A(maxIndex,pc),rate=A(rateIndex,pc),bas=A(baseIndex,pc); int amount=unchecked(unchecked(max*rate)/10000+bas);
            if(rate>0 && amount==0) amount=1; StoreAttr(slot,amount,true,pc);
        }
        void OneEighty() {
            Trace(0x5e1db8,"call.child1240.empty-target-scan");
            foreach(int offset in new[]{0x12b8,0x12bc,0x12c0}) Trace(0x5e1db8,"read.target",offset,0);
            Trace(0x4b9eee,"read.flags138",null,root.Flags138.Value);
            if(player) { Resolve(0x5b0fe1); Trace(0x5188ba,"read.player6008",null,o.Player!.Field6008.Value); Trace(0x5d6df6,"read.player6010",null,o.Player.Field6010.Value); }
            A(0xc6,0x5b1125); int hp=A(0x62,0x5b1125); StoreAttr(2,hp,true,0x5b1125);
            A(0xc6,0x5b1125); A(0x64,0x5b1125); int mp=A(0x63,0x5b1288); StoreAttr(0xf,mp,true,0x5b1288); A(0xc7,0x5b1288); A(0x65,0x5b1288);
            if(player && A(0xf,0x5b1288)>0) A(0xe8,0x5b1288);
            foreach(int slot in new[]{3,4}) { Trace(0x5cdd8a,"call.decay",slot,50); A(slot,0x5cdd8a); StoreAttr(slot,0,false,slot==3?0x5cde0au:0x5cdedeu); A(slot,0x5cdd8a); Trace(0x5cdd8a,"compare.div12000.bucket.equal",slot,0); }
            Trace(0x5b14ff,"read.18d4",null,counter);
            if(counter==0) { Trace(0x5b14ff,"read.flags1448",null,flags); int next=flags&~0x80000; effects.Add(new(0x5b14ff,MaintenanceTarget.Flags1448,0,flags,next)); flags=next; Trace(0x5b14ff,"write.flags1448",null,flags); }
            Trace(0x5b151c,"read.18d4",null,counter); int before=counter; counter=unchecked(counter-1); effects.Add(new(0x5b151c,MaintenanceTarget.Counter18D4,0,before,counter)); Trace(0x5b151c,"write.18d4",null,counter);
            A(0xbd,0x5b15b8); effects.Add(new(0x5b15b8,MaintenanceTarget.Word18B4,0,word,0)); word=0; Trace(0x5b15b8,"write.18b4",null,0);
            int f=F(0x5b15e3), r=o.GlobalR12EF08.Value; Trace(0x5b15e3,"read.globalR",null,r); int divisor=unchecked(600*r); Trace(0x5b15e3,"signed.remainder",null,f%divisor);
            if(f%divisor==0 && player) foreach(int slot in new[]{0xed,0xf0,0xf1,0xf2}) A(slot,0x5b15e3);
        }
        void Eighteen(int t) {
            A(0x1da,0x5b1df5); A(5,0x5b1df5); A(0x10a,0x5b1df5); A(6,0x5b1df5);
            int hpMask=A(0xa8,0x5b2153)&0x20;
            Trace(0x5b2158,"mask.a8.extra-hp20",0xa8,hpMask);
            Need(hpMask==0,0x5b215d,"A8 extra HP calculation unsupported");
            A(0x162,0x5b1df5); A(0x18d,0x5b1df5);
            if(t==0 || F(0x5b1df5)%unchecked(3*t)==0) { A(0x159,0x5b1df5); A(2,0x5b1df5); }
            foreach(int slot in new[]{7,8,0xe,0x10b,0x112,9,0xa}) A(slot,0x5b1df5);
            A(0x89,0x5b3ad2); A(0x15b,0x5b3ad2);
        }
    }
}
