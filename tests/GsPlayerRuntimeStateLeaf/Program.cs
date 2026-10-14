using Jianxia2.Server.GS.InplaceAttributeCallers;
using Jianxia2.Server.GS.PlayerRuntimeStateLeaf;
static class Program
{
    static int passed,failed;
    const ulong P=0x100000,G=0x300000,Pool=0x600000,Table=0x700000,N=0x800000,G1=0x900000,G2=0xb00000;
    const ulong Got=Recovered_PlayerRuntimeStateLeaf.GlobalVariableGot;
    static void Test(string name,Action action){try{action();passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine("FAIL "+name+": "+e);}}
    static void Eq<T>(T a,T b){if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"expected {b}, got {a}");}
    static T Throws<T>(Action action) where T:Exception{try{action();}catch(T e){return e;}throw new Exception("expected "+typeof(T).Name);}
    static Load R32(ulong address,int value)=>new(32,address,unchecked((uint)value));
    static Load R64(ulong address,ulong value)=>new(64,address,value);
    static Load R16(ulong address,short value)=>new(16,address,unchecked((ushort)value));
    static Script S(params Load[] items)=>new(items);
    static Script ScalarTrace(int basis=7,int scale=11,short level=12,uint flags=0,ulong resolved=N)
        =>S(R32(P+0x178,1),R32(P+0x178,2),R64(Got,G),R64(G+0x12a9e8,Pool),R32(Pool+8,3),R64(Pool,Table),R64(Table+16,resolved),new(32,resolved+0x1448,flags),R64(Got,G1),R32(G1+0x126f54,basis),R64(Got,G2),R32(G2+0x126f58,scale),R16(resolved+0xd6,level));
    static int Main()
    {
        Test("mandatory exact-width provider rejects null",()=>Throws<ArgumentNullException>(()=>new Recovered_PlayerRuntimeStateLeaf(null!)));
        Test("pool negative index returns0 before any read including invalid pool",()=>{foreach(int i in new[]{-1,int.MinValue}){var m=S();Eq(m.Leaf.PoolPointer4bb42e(ulong.MaxValue,i),0UL);m.Done();}});
        Test("pool signed negative count rejects without table read",()=>{var m=S(R32(Pool+8,-1));Eq(m.Leaf.PoolPointer4bb42e(Pool,0),0UL);m.Done();});
        Test("pool count0 excludes slot0",()=>{var m=S(R32(Pool+8,0));Eq(m.Leaf.PoolPointer4bb42e(Pool,0),0UL);m.Done();});
        Test("pool index equal count is excluded",()=>{var m=S(R32(Pool+8,7));Eq(m.Leaf.PoolPointer4bb42e(Pool,7),0UL);m.Done();});
        Test("pool index greater than count is excluded",()=>{var m=S(R32(Pool+8,7));Eq(m.Leaf.PoolPointer4bb42e(Pool,8),0UL);m.Done();});
        Test("pool maximum signed count still excludes equal maximum index",()=>{var m=S(R32(Pool+8,int.MaxValue));Eq(m.Leaf.PoolPointer4bb42e(Pool,int.MaxValue),0UL);m.Done();});
        Test("pool slot0 is a real eligible entry",()=>{var m=S(R32(Pool+8,1),R64(Pool,Table),R64(Table,N));Eq(m.Leaf.PoolPointer4bb42e(Pool,0),N);m.Done();});
        Test("pool positive index uses8 byte stride without membership checks",()=>{var m=S(R32(Pool+8,9),R64(Pool,Table),R64(Table+7*8,N));Eq(m.Leaf.PoolPointer4bb42e(Pool,7),N);m.Done();});
        Test("pool actual null entry returns0",()=>{var m=S(R32(Pool+8,2),R64(Pool,Table),R64(Table+8,0));Eq(m.Leaf.PoolPointer4bb42e(Pool,1),0UL);m.Done();});
        Test("pool zero identity adds no null guard before required count read",()=>{var m=S(R32(8,0));Eq(m.Leaf.PoolPointer4bb42e(0,0),0UL);m.Done();});
        Test("zero table adds no null guard before actual pointer read",()=>{var m=S(R32(Pool+8,1),R64(Pool,0),R64(0,N));Eq(m.Leaf.PoolPointer4bb42e(Pool,0),N);m.Done();});
        Test("missing pool count fails rather than returning null",()=>{var m=S(new Load(32,Pool+8,0,true));Throws<Missing>(()=>m.Leaf.PoolPointer4bb42e(Pool,0));m.Done();});
        Test("missing pool table fails after successful count",()=>{var m=S(R32(Pool+8,1),new Load(64,Pool,0,true));Throws<Missing>(()=>m.Leaf.PoolPointer4bb42e(Pool,0));m.Done();});
        Test("missing table entry fails after count and table pointer",()=>{var m=S(R32(Pool+8,2),R64(Pool,Table),new Load(64,Table+8,0,true));Throws<Missing>(()=>m.Leaf.PoolPointer4bb42e(Pool,1));m.Done();});
        Test("checked pool address overflow precedes unreadable count",()=>{var m=S();Throws<OverflowException>(()=>m.Leaf.PoolPointer4bb42e(ulong.MaxValue,0));m.Done();});
        Test("checked table slot overflow retains prior count table reads",()=>{var m=S(R32(Pool+8,2),R64(Pool,ulong.MaxValue-3));Throws<OverflowException>(()=>m.Leaf.PoolPointer4bb42e(Pool,1));m.Done();});
        Test("flag mask helper returns canonical0 and1",()=>{var a=S(R32(N+0x1448,0x88));Eq(a.Leaf.HasMask4d48e2(N,8),1);a.Done();var b=S(R32(N+0x1448,0x80));Eq(b.Leaf.HasMask4d48e2(N,8),0);b.Done();});
        Test("zero mask still performs flags DWORD read",()=>{var m=S(R32(N+0x1448,-1));Eq(m.Leaf.HasMask4d48e2(N,0),0);m.Done();});
        Test("high bit flag mask has unsigned bitwise identity",()=>{var m=S(R32(N+0x1448,int.MinValue));Eq(m.Leaf.HasMask4d48e2(N,0x80000000),1);m.Done();});
        Test("missing flags remain failure for zero mask",()=>{var m=S(new Load(32,N+0x1448,0,true));Throws<Missing>(()=>m.Leaf.HasMask4d48e2(N,0));m.Done();});
        Test("flag address overflow is explicit NEW refusal",()=>{var m=S();Throws<OverflowException>(()=>m.Leaf.HasMask4d48e2(ulong.MaxValue,8));m.Done();});
        Test("resolver initial nonpositive index performs only one read",()=>{foreach(int i in new[]{0,-1,int.MinValue}){var m=S(R32(P+0x178,i));Eq(m.Leaf.ResolveNpc4e3452(P),0UL);m.Done();}});
        Test("resolver second negative index still reads global and pool pointer",()=>{var m=S(R32(P+0x178,7),R32(P+0x178,-1),R64(Got,G),R64(G+0x12a9e8,Pool));Eq(m.Leaf.ResolveNpc4e3452(P),0UL);m.Done();});
        Test("resolver second zero index resolves slot0",()=>{var m=S(R32(P+0x178,7),R32(P+0x178,0),R64(Got,G),R64(G+0x12a9e8,Pool),R32(Pool+8,1),R64(Pool,Table),R64(Table,N));Eq(m.Leaf.ResolveNpc4e3452(P),N);m.Done();});
        Test("resolver uses fresh second positive index instead of first",()=>{var m=S(R32(P+0x178,1),R32(P+0x178,3),R64(Got,G),R64(G+0x12a9e8,Pool),R32(Pool+8,4),R64(Pool,Table),R64(Table+24,N));Eq(m.Leaf.ResolveNpc4e3452(P),N);m.Done();});
        Test("negative second index cannot hide unavailable global",()=>{var m=S(R32(P+0x178,7),R32(P+0x178,-1),new Load(64,Got,0,true));Throws<Missing>(()=>m.Leaf.ResolveNpc4e3452(P));m.Done();});
        Test("negative second index cannot hide unavailable pool pointer",()=>{var m=S(R32(P+0x178,7),R32(P+0x178,-1),R64(Got,G),new Load(64,G+0x12a9e8,0,true));Throws<Missing>(()=>m.Leaf.ResolveNpc4e3452(P));m.Done();});
        Test("second index read failure prevents all globals",()=>{var m=S(R32(P+0x178,1),new Load(32,P+0x178,0,true));Throws<Missing>(()=>m.Leaf.ResolveNpc4e3452(P));m.Done();});
        Test("first index read failure is not a guard zero result",()=>{var m=S(new Load(32,P+0x178,0,true));Throws<Missing>(()=>m.Leaf.ResolveNpc4e3452(P));m.Done();});
        Test("resolver null global is still used for exact pool field read",()=>{var m=S(R32(P+0x178,1),R32(P+0x178,-1),R64(Got,0),R64(0x12a9e8,Pool));Eq(m.Leaf.ResolveNpc4e3452(P),0UL);m.Done();});
        Test("resolver checked global offset overflow retains both index loads",()=>{var m=S(R32(P+0x178,1),R32(P+0x178,-1),R64(Got,ulong.MaxValue));Throws<OverflowException>(()=>m.Leaf.ResolveNpc4e3452(P));m.Done();});
        Test("resolver checked Player offset overflow is early refusal",()=>{var m=S();Throws<OverflowException>(()=>m.Leaf.ResolveNpc4e3452(ulong.MaxValue));m.Done();});
        Test("scalar absent NPC skips flags coefficients and level",()=>{var m=S(R32(P+0x178,0));Eq(m.Leaf.Scalar4e4864(P),0);m.Done();});
        Test("scalar real null table entry skips all later reads",()=>{var m=S(R32(P+0x178,1),R32(P+0x178,1),R64(Got,G),R64(G+0x12a9e8,Pool),R32(Pool+8,2),R64(Pool,Table),R64(Table+8,0));Eq(m.Leaf.Scalar4e4864(P),0);m.Done();});
        Test("scalar mask0x8 skips both coefficients and level",()=>{var m=ScalarTrace(flags:8);m.Truncate(8);Eq(m.Leaf.Scalar4e4864(P),0);m.Done();});
        Test("scalar unrelated bit0x100 does not act as mask0x8",()=>{var m=ScalarTrace(flags:0x100);Eq(m.Leaf.Scalar4e4864(P),29);m.Done();});
        Test("scalar exact trace retains two fresh coefficient globals and WORD level",()=>{var m=ScalarTrace();Eq(m.Leaf.Scalar4e4864(P),29);m.Done();});
        Test("scalar uses newly resolved NPC not any visit saved NPC",()=>{var m=ScalarTrace(10,3,20,resolved:N+0x20000);Eq(m.Leaf.Scalar4e4864(P),22);m.Done();});
        Test("scalar retains resolved NPC without a third Player index read",()=>{var m=ScalarTrace(1,2,30);Eq(m.Leaf.Scalar4e4864(P),13);m.Done();});
        Test("scalar negative small levels truncate toward zero",()=>{foreach(short n in new short[]{-4,-3,-2,-1,0,1,2,3,4}){var m=ScalarTrace(7,91,n);Eq(m.Leaf.Scalar4e4864(P),7);m.Done();}});
        Test("scalar negative division boundaries preserve signed16",()=>{foreach(short n in new short[]{short.MinValue,-32767,-11,-10,-9,-6,-5,5,6,9,10,short.MaxValue}){var m=ScalarTrace(0,1,n);Eq(m.Leaf.Scalar4e4864(P),n/5);m.Done();}});
        Test("scalar multiplication and addition wrap32 without clamp",()=>{foreach(var x in new (int b,int s,short n)[]{(int.MaxValue,1,5),(int.MinValue,-1,5),(0,int.MaxValue,10),(int.MaxValue,int.MinValue,-10),(int.MinValue,int.MaxValue,short.MinValue)}){var m=ScalarTrace(x.b,x.s,x.n);Eq(m.Leaf.Scalar4e4864(P),unchecked((int)((long)x.b+(long)(x.n/5)*x.s)));m.Done();}});
        Test("computed scalar zero still reaches every required coefficient and level read",()=>{var m=ScalarTrace(0,0,0);Eq(m.Leaf.Scalar4e4864(P),0);m.Done();});
        Test("base read failure prevents scale global and level",()=>{var m=ScalarTrace();m.FailAt(9);m.Truncate(10);Throws<Missing>(()=>m.Leaf.Scalar4e4864(P));m.Done();});
        Test("scale global failure occurs after captured base",()=>{var m=ScalarTrace();m.FailAt(10);m.Truncate(11);Throws<Missing>(()=>m.Leaf.Scalar4e4864(P));m.Done();});
        Test("scale field failure prevents exact WORD level read",()=>{var m=ScalarTrace();m.FailAt(11);m.Truncate(12);Throws<Missing>(()=>m.Leaf.Scalar4e4864(P));m.Done();});
        Test("missing level WORD fails after both coefficient observations",()=>{var m=ScalarTrace();m.FailAt(12);Throws<Missing>(()=>m.Leaf.Scalar4e4864(P));m.Done();});
        Test("full signed16 quotient domain equals decoded arithmetic identity",()=>{
            var m=new Fixed();var leaf=new Recovered_PlayerRuntimeStateLeaf(m);m.Basis=0;m.Scale=1;
            for(int n=short.MinValue;n<=short.MaxValue;n++){m.Level=(short)n;Eq(leaf.Scalar4e4864(P),DecodedQuotient((short)n));}
            Eq(m.LevelReads,65536);Eq(m.Read8Calls,0);
        });
        Test("full signed16 domain with wrap coefficients matches wide independent arithmetic",()=>{
            var m=new Fixed{Basis=int.MaxValue,Scale=int.MinValue+7};var leaf=new Recovered_PlayerRuntimeStateLeaf(m);
            for(int n=short.MinValue;n<=short.MaxValue;n++){m.Level=(short)n;int q=DecodedQuotient((short)n);int expected=unchecked((int)((long)int.MaxValue+(long)q*(int.MinValue+7)));Eq(leaf.Scalar4e4864(P),expected);}
            Eq(m.LevelReads,65536);
        });
        Test("pool maximum valid index uses full64 slot address arithmetic",()=>{var m=S(R32(Pool+8,int.MaxValue),R64(Pool,Table),R64(Table+(ulong)(int.MaxValue-1)*8,N));Eq(m.Leaf.PoolPointer4bb42e(Pool,int.MaxValue-1),N);m.Done();});
        Test("scalar missing flags fails before coefficient globals",()=>{var m=ScalarTrace();m.FailAt(7);m.Truncate(8);Throws<Missing>(()=>m.Leaf.Scalar4e4864(P));m.Done();});
        Test("scalar base global failure follows resolver and flags",()=>{var m=ScalarTrace();m.FailAt(8);m.Truncate(9);Throws<Missing>(()=>m.Leaf.Scalar4e4864(P));m.Done();});
        Test("checked coefficient address overflow retains the exact reached prefix",()=>{var m=ScalarTrace();m.ValueAt(10,ulong.MaxValue);m.Truncate(11);Throws<OverflowException>(()=>m.Leaf.Scalar4e4864(P));m.Done();});
        Console.WriteLine($"RESULT {passed} passed, {failed} failed");return failed==0?0:1;
    }
    static int DecodedQuotient(short n)
    {uint product=unchecked((uint)(n*0x6667));short high=unchecked((short)(product>>16));int q=high>>1;return unchecked((short)(q-(n>>15)));}
    readonly record struct Load(int Width,ulong Address,ulong Value,bool Fail=false);
    sealed class Missing:Exception{}
    // Script advances only its observation transcript; it does not mutate any
    // checker, source storage, borrowed span or runtime object. No reentry occurs.
    sealed class Script:IRecovered_CheckerRawMemory
    {
        List<Load> reads;int next;public Recovered_PlayerRuntimeStateLeaf Leaf;
        public Script(IEnumerable<Load> items){reads=items.ToList();Leaf=new(this);}
        ulong Read(int width,ulong address){if(next>=reads.Count)throw new Exception($"unexpected Read{width}@{address:x}");var item=reads[next++];Eq(width,item.Width);Eq(address,item.Address);if(item.Fail)throw new Missing();return item.Value;}
        public byte Read8(ulong address)=>checked((byte)Read(8,address));
        public ushort Read16(ulong address)=>checked((ushort)Read(16,address));
        public uint Read32(ulong address)=>checked((uint)Read(32,address));
        public ulong Read64(ulong address)=>Read(64,address);
        public void Done()=>Eq(next,reads.Count);
        public void Truncate(int count)=>reads=reads.Take(count).ToList();
        public void FailAt(int index)=>reads[index]=reads[index] with {Fail=true};
        public void ValueAt(int index,ulong value)=>reads[index]=reads[index] with {Value=value};
    }
    sealed class Fixed:IRecovered_CheckerRawMemory
    {
        public int Basis,Scale,LevelReads,Read8Calls;public short Level;
        public byte Read8(ulong a){Read8Calls++;throw new Missing();}
        public ushort Read16(ulong a){Eq(a,N+0xd6);LevelReads++;return unchecked((ushort)Level);}
        public uint Read32(ulong a)=>a switch {P+0x178=>1,Pool+8=>2,N+0x1448=>0,G+0x126f54=>unchecked((uint)Basis),G+0x126f58=>unchecked((uint)Scale),_=>throw new Missing()};
        public ulong Read64(ulong a)=>a switch {Got=>G,G+0x12a9e8=>Pool,Pool=>Table,Table+8=>N,_=>throw new Missing()};
    }
}
