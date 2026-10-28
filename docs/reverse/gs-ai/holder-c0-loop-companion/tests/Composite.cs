using System.Buffers.Binary;
using GsAiStaticRecovery.HolderC0;
using Init=GsAiStaticRecovery.HolderInitialization;
using Own=GsAiStaticRecovery.Ownership;
using Core=GsAiStaticRecovery.Compiled;

// Entire file is TEST-ONLY backing/adapters. No real actor, registry or allocation.
sealed class TestWorld(Script s)
{
    public const int Base=0xef8;
    public readonly byte[] Bytes=Enumerable.Repeat((byte)0xa5,0x1100).ToArray();
    public readonly Dictionary<int,object?> Pointers=new();
    readonly Dictionary<int,WordWindow> windows=new();
    readonly Dictionary<object,ulong> tokens=new(ReferenceEqualityComparer.Instance);
    ulong nextToken=0x1000;
    public WordWindow Window(int at){if(!windows.TryGetValue(at,out var x)){x=new WordWindow(this,s,at);windows.Add(at,x);}return x;}
    public uint U32(int at)=>BinaryPrimitives.ReadUInt32LittleEndian(Bytes.AsSpan(at,4));
    public ulong U64(int at)=>BinaryPrimitives.ReadUInt64LittleEndian(Bytes.AsSpan(at,8));
    public void W32(int at,uint v)=>BinaryPrimitives.WriteUInt32LittleEndian(Bytes.AsSpan(at,4),v);
    public void W64(int at,ulong v)=>BinaryPrimitives.WriteUInt64LittleEndian(Bytes.AsSpan(at,8),v);
    public object? Pointer(int at)=>Pointers[at]; // missing backing never defaults
    public void Pointer(int at,object? value)
    {
        ulong bits=0;
        if(value is not null&&!tokens.TryGetValue(value,out bits)){bits=nextToken;nextToken+=8;tokens.Add(value,bits);}
        Pointers[at]=value;W64(at,bits); // unique stable TEST token, not a process address
    }
    public void C0(ulong current,ulong finish)
    {
        int c=Base+0xc0;W64(c+0x10,current);W64(c+0x20,1504);W64(c+0x28,0x2000);
        W64(c+0x30,finish);W64(c+0x38,1000);W64(c+0x48,0x2000);
    }
}
sealed class WordWindow(TestWorld w,Script s,int at):IC0Image,IName
{
    public string Name=>$"M@{at:x}";
    public IC0Image AddressAt(long o)=>s.Observe<IC0Image>($"{Name}.LEA({o:x})",w.Window(checked(at+(int)o)));
    public ulong ReadU64(int o)=>s.Observe($"{Name}.R64({o:x})",w.U64(at+o));
    public void WriteU64(int o,ulong v){s.Call($"{Name}.W64({o:x},{v})");w.W64(at+o,v);}
}
sealed class TestActor(TestWorld w,Script s,string name):Core.IActorImage,Init.IInitializationOwnerImage,IName
{
    public string Name=>name;
    public int ReadI32(int o)=>s.Observe($"{name}.R32({o:x})",unchecked((int)w.U32(o)));
    public short ReadI16(int o)=>s.Observe($"{name}.R16({o:x})",BinaryPrimitives.ReadInt16LittleEndian(w.Bytes.AsSpan(o,2)));
    public uint ReadU32(int o)=>s.Observe($"{name}.RU32({o:x})",w.U32(o));
    public void WriteI32(int o,int v){s.Call($"{name}.W32({o:x},{v})");w.W32(o,unchecked((uint)v));}
    public void WriteU32(int o,uint v){s.Call($"{name}.WU32({o:x},{v})");w.W32(o,v);}
    public void WriteU8(int o,byte v){s.Call($"{name}.W8({o:x},{v})");w.Bytes[o]=v;}
}
sealed class FillAddress(TestWorld w,int offset):Init.IInitializationAddress,IName
{public TestWorld World=>w;public int Offset=>offset;public string Name=>$"H+{offset:x}";}
sealed class HolderView(TestWorld w,Script s):Init.IInitializationHolder,Own.IOwnershipHolder,Core.IHolderImage,IC0Image,IName
{
    public string Name=>"H";
    public void WriteI32(int o,int v){s.Call($"Init.W32({o:x},{v})");w.W32(TestWorld.Base+o,unchecked((uint)v));}
    public void WriteU8(int o,byte v){s.Call($"Init.W8({o:x},{v})");w.Bytes[TestWorld.Base+o]=v;}
    public void WriteNullPointer(int o){s.Call($"Init.Null64({o:x})");w.Pointer(TestWorld.Base+o,null);}
    public void WriteOwnerB8(Init.IInitializationOwnerImage? owner){s.Call("Init.Owner("+Script.Name(owner)+")");w.Pointer(TestWorld.Base+0xb8,owner);}
    Init.IInitializationAddress Init.IInitializationHolder.AddressAt(long o)=>s.Call<Init.IInitializationAddress>($"Init.LEA({o:x})");
    public Own.IOwnershipStrategy? ReadCurrentA8()=>s.Observe("Own.ReadA8",(Own.IOwnershipStrategy?)w.Pointer(TestWorld.Base+0xa8));
    public Own.IOwnershipStrategy? ReadBaselineB0()=>s.Observe("Own.ReadB0",(Own.IOwnershipStrategy?)w.Pointer(TestWorld.Base+0xb0));
    public void WriteCurrentA8(Own.IOwnershipStrategy? value){s.Call("Own.WriteA8("+Script.Name(value)+")");w.Pointer(TestWorld.Base+0xa8,value);}
    public void WriteBaselineB0(Own.IOwnershipStrategy? value){s.Call("Own.WriteB0("+Script.Name(value)+")");w.Pointer(TestWorld.Base+0xb0,value);}
    public uint ReadU32(int o)=>s.Observe($"Schedule.R32({o:x})",w.U32(TestWorld.Base+o));
    public void WriteU32(int o,uint v){s.Call($"Schedule.W32({o:x},{v})");w.W32(TestWorld.Base+o,v);}
    object? Core.IHolderImage.ReadCurrentA8()=>s.Observe("Schedule.A8",w.Pointer(TestWorld.Base+0xa8));
    public Core.IActorImage? ReadOwnerB8()=>s.Observe("Schedule.B8",(Core.IActorImage?)w.Pointer(TestWorld.Base+0xb8));
    IC0Image IC0Image.AddressAt(long o)=>s.Observe<IC0Image>($"H.C0.LEA({o:x})",w.Window(checked(TestWorld.Base+(int)o)));
    public ulong ReadU64(int o)=>s.Observe($"H.C0.R64({o:x})",w.U64(TestWorld.Base+o));
    public void WriteU64(int o,ulong v){s.Call($"H.C0.W64({o:x},{v})");w.W64(TestWorld.Base+o,v);}
}
sealed class InitializationBridge(Script s):Init.IInitializationNative,IC0Native
{
    public void Memset44B268(Init.IInitializationAddress destination,int value,ulong count)
    {
        s.Call($"Memset({Script.Name(destination)},{value},{count})");var a=(FillAddress)destination;
        a.World.Bytes.AsSpan(TestWorld.Base+a.Offset,checked((int)count)).Fill(unchecked((byte)value));
    }
    public void Unknown591C22(Init.IInitializationHolder holder)
    {s.Call("Init.Call591C22(H)");HolderC0Core.Repeat591C22((IC0Image)holder,this);}
    public void Unknown59278C(IC0Image c)=>s.Call("Aux("+Script.Name(c)+")");
}
sealed class Strategy(Script s,string name):Own.IOwnershipStrategy,IName
{public string Name=>name;public Own.IOwnershipVTable? ReadVtable00()=>s.Call<Own.IOwnershipVTable?>(name+".Vtable");}
sealed class StrategyTable(Script s,string name):Own.IOwnershipVTable,IName
{public string Name=>name;public Own.IOwnershipCallback? ReadSlot30()=>s.Call<Own.IOwnershipCallback?>(name+".Slot30");}
sealed class StrategyCallback(Script s,string name):Own.IOwnershipCallback,IName
{public string Name=>name;public void Invoke(Own.IOwnershipStrategy? receiver)=>s.Call(name+".Invoke("+Script.Name(receiver)+")");}

static class CompositeTests
{
    static void Measure(Script s,TestWorld w,ulong current,ulong finish)
    {
        var c=w.Window(TestWorld.Base+0xc0);var second=w.Window(TestWorld.Base+0xd0);var first=w.Window(TestWorld.Base+0xf0);
        s.E("H.C0.LEA(c0)",c);s.E(c.Name+".LEA(10)",second);s.E(c.Name+".LEA(30)",first);
        s.E(first.Name+".R64(18)",0x2000UL);s.E(second.Name+".R64(18)",0x2000UL);
        s.E(first.Name+".R64(0)",finish);s.E(first.Name+".R64(8)",1000UL);s.E(second.Name+".R64(10)",1504UL);s.E(second.Name+".R64(0)",current);
    }
    static void Prefix(Script s,TestWorld w)
    {
        foreach(int o in new[]{0,4,8,0xc,0x10})s.E($"Init.W32({o:x},0)");s.E("Init.W32(14,-1)");
        foreach(int o in new[]{0x18,0x1c,0x2c,0x20,0x24,0x28,0x6c,0x68})s.E($"Init.W32({o:x},0)");s.E("Init.W8(30,0)");
        void Fill(int o,int v,int n){s.E($"Init.LEA({o:x})",new FillAddress(w,o));s.E($"Memset(H+{o:x},{v},{n})");}
        Fill(0x34,-1,16);Fill(0x54,0,16);s.E("Init.Null64(a8)");s.E("Init.Null64(b0)");s.E("Init.W32(64,0)");s.E("Init.W32(70,0)");
        Fill(0x74,0,28);s.E("Init.W8(8a,100)");Fill(0x90,0,20);s.E("Init.Call591C22(H)");
    }
    static void LocalLoop(Script s,TestWorld w,int n)
    {
        var c=w.Window(TestWorld.Base+0xc0);ulong finish=1000UL+(ulong)n*12;
        for(int i=0;i<=n;i++)
        {
            ulong cur=1000UL+(ulong)i*12;Measure(s,w,cur,finish);
            if(i<n){s.E("H.C0.LEA(c0)",c);s.E(c.Name+".R64(10)",cur);s.E(c.Name+".R64(20)",1504UL);s.E(c.Name+".R64(10)",cur);s.E(c.Name+".R64(10)",cur);s.E(c.Name+".W64(10,"+(cur+12)+")");}
        }
    }
    static void OldCallback(Script s,Strategy current)
    {
        var table=new StrategyTable(s,current.Name+"T");var callback=new StrategyCallback(s,current.Name+"Fn");
        s.E("Own.ReadA8",current);s.E("Own.ReadA8",current);s.E(current.Name+".Vtable",table);s.E(table.Name+".Slot30",callback);s.E("Own.ReadA8",current);s.E(callback.Name+".Invoke("+current.Name+")");
    }
    public static void Run(Suite suite)
    {
        foreach(string kind in new[]{"empty","three-local-steps","exact-interval-not-due","unsigned-wrap-due","null-current-stamps","null-owner-stamps","dispatch-changes-current-then-restore","same-current-still-callback"})
        {
            var s=new Script();var w=new TestWorld(s);var h=new HolderView(w,s);var actor=new TestActor(w,s,"A");var oldActor=new TestActor(w,s,"OldA");
            var first=new Strategy(s,"S1");var second=new Strategy(s,"S2");w.Pointer(TestWorld.Base+0xa8,second);w.Pointer(TestWorld.Base+0xb0,second);w.Pointer(TestWorld.Base+0xb8,oldActor);
            int n=kind=="three-local-steps"?3:0;w.C0(1000,1000UL+(ulong)n*12);Init.IInitializationOwnerImage? owner=kind=="null-owner-stamps"?null:actor;
            Prefix(s,w);LocalLoop(s,w,n);s.E("Init.Owner("+Script.Name(owner)+")");
            Init.HolderInitializationCore.Initialize58B040(h,owner,new InitializationBridge(s));
            suite.Same(w.Pointer(TestWorld.Base+0xb8),owner,"init final owner identity");suite.Eq(w.U64(TestWorld.Base+0xd0),1000UL+(ulong)n*12,"C0 cursor from real fixture storage");
            // Concrete shared backing: actor F60/F64 are holder68/6C, not copies.
            s.E("A.R32(f60)",0);s.E("A.R32(f64)",0);suite.Eq(actor.ReadI32(0xf60),0,"actor/holder alias F60");suite.Eq(actor.ReadI32(0xf64),0,"actor/holder alias F64");
            bool hasCurrent=kind!="null-current-stamps";
            if(hasCurrent){s.E("Own.ReadA8",null);s.E("Own.WriteA8(S1)");s.E("Own.WriteB0(S1)");Own.OwnershipCore.SetCurrent58B1BC(h,first,1);}
            if(kind=="same-current-still-callback"){OldCallback(s,first);s.E("Own.WriteA8(S1)");Own.OwnershipCore.SetCurrent58B1BC(h,first,0);}
            uint stamp=kind=="unsigned-wrap-due"?uint.MaxValue-2:0u;
            uint interval=kind=="exact-interval-not-due"?5u:kind=="unsigned-wrap-due"?4u:0u;
            uint firstClock=kind=="exact-interval-not-due"?5u:kind=="unsigned-wrap-due"?2u:1u;
            uint secondClock=kind=="unsigned-wrap-due"?3u:2u;
            // Explicit test configuration/backing input, NOT recovered initializer writes.
            w.W32(TestWorld.Base,stamp);w.W32(TestWorld.Base+0x1c,interval);
            s.E("Clock",firstClock);s.E("Schedule.R32(0)",stamp);s.E("Schedule.R32(1c)",interval);
            bool due=kind!="exact-interval-not-due";
            if(due)
            {
                s.E("Schedule.A8",hasCurrent?first:null);
                if(hasCurrent)s.E("Schedule.B8",owner);
                if(hasCurrent&&owner is not null)
                {
                    s.E("Schedule.A8",first);s.E("Schedule.B8",owner);s.E("Schedule.A8",first);
                    s.E("Dispatch(S1,S1,A)",73,kind=="dispatch-changes-current-then-restore"?()=>Own.OwnershipCore.SetCurrent58B1BC(h,second,0):null);
                    if(kind=="dispatch-changes-current-then-restore"){OldCallback(s,first);s.E("Own.WriteA8(S2)");}
                }
                s.E("Clock",secondClock);s.E($"Schedule.W32(0,{secondClock})");
            }
            int result=new Core.ActiveAttack2Core(new ComposedCoreNative(s)).Schedule58B392(h);
            suite.Eq(result,due?1:0,"schedule result");suite.Eq(w.U32(TestWorld.Base),due?secondClock:stamp,"post-callback fresh frame stamp");
            if(kind=="dispatch-changes-current-then-restore")
            {
                suite.Same(w.Pointer(TestWorld.Base+0xa8),second,"dispatch switched current while old receiver captured");suite.Same(w.Pointer(TestWorld.Base+0xb0),first,"baseline retained");
                s.E("Own.ReadB0",first);OldCallback(s,second);s.E("Own.WriteA8(S1)");Own.OwnershipCore.RestoreBaseline58B2A4(h);suite.Same(w.Pointer(TestWorld.Base+0xa8),first,"restored baseline");
            }
            suite.Done("composed-"+kind,"composition",s,result,"test-only-shared-backing-required-dispatch-not-original-Tick-execution");
        }
        // Auxiliary mutation supplies finite convergence; a throwing variant shows
        // owner binding cannot run before the C0 loop finishes normally.
        foreach(bool stop in new[]{false,true})
        {
            var s=new Script();var w=new TestWorld(s);var h=new HolderView(w,s);var actor=new TestActor(w,s,"A");var oldActor=new TestActor(w,s,"OldA");
            w.Pointer(TestWorld.Base+0xa8,null);w.Pointer(TestWorld.Base+0xb0,null);w.Pointer(TestWorld.Base+0xb8,oldActor);w.C0(1492,1504);
            Prefix(s,w);Measure(s,w,1492,1504);var c=w.Window(TestWorld.Base+0xc0);s.E("H.C0.LEA(c0)",c);s.E(c.Name+".R64(10)",1492UL);s.E(c.Name+".R64(20)",1504UL);
            s.E("Aux("+c.Name+")",effect:()=>{suite.Same(w.Pointer(TestWorld.Base+0xb8),oldActor,"old owner remains during auxiliary");if(stop)throw new InjectedStop();w.C0(1504,1504);});
            if(!stop){Measure(s,w,1504,1504);s.E("Init.Owner(A)");}
            string? error=null;try{Init.HolderInitializationCore.Initialize58B040(h,actor,new InitializationBridge(s));}catch(InjectedStop){error=nameof(InjectedStop);}
            suite.Eq(error,stop?nameof(InjectedStop):null,"managed stop only");suite.Same(w.Pointer(TestWorld.Base+0xb8),stop?oldActor:actor,"owner after normal loop only");
            suite.Done("composed-aux-stop"+stop,"composition",s,null,stop?"outside-normal-return-managed-stop-not-native-fault":"test-required-aux-effect-not-recovered-native-body",error);
        }
    }
}
