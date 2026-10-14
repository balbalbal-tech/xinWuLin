using System.Buffers.Binary;
using Jianxia2.Server.GS.CheckerComposition;
using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.PlayerCheckerTail;
using Jianxia2.Server.GS.PlayerLifetime;
using Jianxia2.Server.GS.PlayerScriptBridge;
using Jianxia2.Server.GS.PlayerLocalQueueConsumer;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerPreCheckerSegments;
using Jianxia2.Server.GS.PlayerPreCheckerNotifications;
using Jianxia2.Server.GS.PlayerPreCheckerBusinessLeaves;
using Jianxia2.Server.GS.PlayerCallbackBinding;
using Jianxia2.Server.GS.PlayerTaskSetter;
using Jianxia2.Server.GS.PlayerTaskStateBinding;
using Jianxia2.Server.GS.RelationVectorBinding;
using Jianxia2.Server.GS.Slot7RelationCaller;

// Explicit synthetic observation fixture, never a production provider. A byte is
// unknown until initialized. Scripted reads model distinct source observations.
sealed class Fixture : IExternal_PlayerSegmentStorage, IExternal_PlayerBindingMemory, IExternal_PlayerScriptBridgeCalls, IExternal_PlayerCounterTextCalls,
    IExternal_PlayerSegmentDate, IExternal_PlayerRemainingLifetime,
    IExternal_PlayerTaskMissions, IExternal_PlayerTaskEvents, IExternal_PlayerTaskDiagnostics,
    IExternal_PlayerTaskNativeSender, IExternal_PlayerLocalQueueBoundaries,
    IExternal_PlayerCheckerCall, IExternal_CheckerRoutingBoundaries
{
    public const ulong P=0x100000,G=0x200000,Pool=0x400000,Table=0x500000,N=0x600000,N2=0x700000,
        Event=0x900000,Config=0xa00000,Tm=0xb00000,GF=0xc00000,Chat=0xd00000;
    public const ulong GGot=0x1e8e4c8,FGot=0x1e8c9e8;
    readonly Dictionary<ulong,byte> bytes=new();
    readonly Dictionary<(ulong,int),Queue<ulong>> scripts=new();
    public readonly List<string> Trace=new();
    public readonly List<(string Name,int Key,int Old,int Requested)> TaskEvents=new();
    public readonly List<NativeSend> Sent=new();
    public readonly Recovered_PlayerPreCheckerNotifications Notifications;
    public readonly New_PlayerScriptBridgeComposition Composition;
    public readonly Recovered_PlayerScriptBridge Bridge;
    public readonly New_PlayerBusinessMemory BusinessMemory;
    public readonly Recovered_PlayerPreCheckerBusinessLeaves Leaves;
    // All returned observations below are deliberately synthetic. They establish
    // call-flow behavior only; no resource loader, Lua entry or cache is supplied.
    public const ulong Lua=0x1200000,Manager=0x1210000,FreshManager=0x1220000,
        CachedScript=0x1230000,LoadedScript=0x1240000,Vtable=0x1250000,
        VirtualTarget=0x1260000,LastId=0x1270000,ScriptPath=0x1280000,Function=0x1290000,Effect=0x12a0000;
    public const uint InitialLastId=0x13579bdf;
    public ulong? LookupObservation=CachedScript,LoadObservation=LoadedScript;
    public int? ValidationObservation=1,DispatchObservation=17;
    public bool InvalidDiagnosticProvided=true,ZeroDiagnosticProvided=true;
    public readonly List<(ulong Manager,uint Hash)> Lookups=new();
    public readonly List<(ulong Manager,ulong Path)> Loads=new();
    public readonly List<(ulong Target,ulong Script)> Validations=new();
    public readonly List<(ulong GF,ulong Player,uint Hash,ulong Function,int R8,int R9)> Dispatches=new();
    public readonly List<(int Level,ulong Format,ulong Path,ulong Function)> InvalidDiagnostics=new();
    public readonly List<(int Level,ulong Format,uint Hash,ulong Path,ulong Function)> ZeroDiagnostics=new();
    public Action<ulong,int>? OnRead;
    public (ulong Address,int Width)? ThrowReadAt;
    public ulong? ThrowWrite32At;
    public readonly List<ulong> MeasuredStrings=new();
    public readonly List<(int Index,ulong RSI,ulong RDX,uint Length)> TextCalls=new();
    public ulong LengthResult=3;
    public ulong? ThrowWrite64At;
    public readonly Recovered_PlayerTaskStorage Task;
    public readonly Recovered_PlayerTaskConfiguration Configuration;
    public readonly New_PlayerSegmentMemory Memory;
    public readonly Recovered_PlayerPreCheckerSegments Runner;
    public readonly New_PlayerLifetime Life;
    public readonly Recovered_CheckerComposition Checker;
    public readonly byte[] CheckerBytes=new byte[448];
    public readonly Recovered_DualSentinelList Local=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
    public readonly Recovered_DualSentinelList Saves=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
    public readonly Recovered_DualSentinelList Exchange=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
    public readonly Recovered_DualSentinelList Quit=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
    public readonly Recovered_KNode EventNode=Recovered_KNode.Recovered_ConstructAt4b9cc6();
    public readonly Recovered_KNode SaveNode=Recovered_KNode.Recovered_ConstructAt4b9cc6();
    public Action<string>? OnCall;
    public string? ThrowOn;
    public int DateValue=0; public int CheckerCalls, MissionReads, DiagnosticCalls, SenderCalls;
    public bool MissionSlotsExplicitlyEmpty=false;
    public CheckerTickOutcome? LastChecker;
    public uint Rate=18;
    public New_PlayerBoundaryResult RemainingResult=New_PlayerBoundaryResult.Unavailable;
    public Fixture(int budget=10,ulong hashBudget=4096)
    {
        Task=Recovered_PlayerTaskStorage.Recovered_ConstructAt7e6104(P+0x68f8);
        Configuration=Recovered_PlayerTaskConfiguration.Recovered_ConstructAt7e6d76(Config,new TestTable());
        Configuration.Recovered_LoadAt7e6da4();
        BusinessMemory=new(Task,Configuration,this);Memory=BusinessMemory.SegmentMemory;
        var objects=new New_PlayerQueueObjects(new Dictionary<ulong,Recovered_KNode>{{Event,EventNode},{P+0x5fa0,SaveNode}},
            new Dictionary<ulong,Recovered_DualSentinelList>{{P+0x5f70,Local},{G+0x130a38,Saves},{G+0x130ac0,Exchange},{G+0x130af0,Quit}});
        var payloads=new New_PlayerEventPayloads(objects,new Dictionary<ulong,Recovered_KNode>{{Event,EventNode}});
        Notifications=new(Memory,this);
        Composition=new(BusinessMemory,this,hashBudget,this,this,this,this,this,this,this,this,objects,payloads,budget);
        Bridge=Composition.Bridge;Leaves=new(BusinessMemory,new New_PlayerScriptCallAdapter(Bridge),this);
        Runner=Composition.Segments;
        Put64(P+0xa0,0);Put64(P+0xa8,0);Set(0x3a0,602);Put64(0x1e8d1c0,0xe00000);
        Put64(GGot,G);Put64(FGot,GF);Put64(0x1e8bc38,Chat);Write32(Chat,0);
        Set(0x178,1);Set(0x2fc,7);Set(0xc,2);Set(0x8720c,0);Set(0x87208,0);
        Write8(P+0xbc,0);Write8(P+0x144,0);Set(0xb0,0);Set(0x6830,0);Set(0x6838,0x11223344u);Set(0x683c,0x55667788u);Set(0x6840,0x99aabbccu);
        Set(0x300,4);Set(0x8717c,999);Set(0x5fc8,0);Set(0x87128,0);Put64(P+0x87130,P);
        Set(0x92a98,0);Set(0x92a90,0);
        Write32(G+0x1c,1);Write32(G+0x24,100);Write32(G+0x172ce0,0);
        Write32(G+0x126f64,10000);Write32(G+0x126f68,2);Write32(G+0x126f54,10);Write32(G+0x126f58,3);
        Put64(G+0x12a9e8,Pool);Put64(G+0x12a9e0,0x888000);Put64(G+0x12a9f8,0x889000);Put64(G+0x130b20,0x888800);
        Put64(Pool,Table);Write32(Pool+8,3);Put64(Table,N);Put64(Table+8,N);Put64(Table+16,N2);
        Put16(N+0xd6,60);Put16(N2+0xd6,10);Write32(N+0x1448,0);Write32(N2+0x1448,0);
        Write32(Tm+0xc,14);Write32(Tm+0x10,9);Write32(Tm+0x14,126);
        Checker=new(CheckerBytes,1,new New_RelationArena(0,1,Array.Empty<byte>()),Memory,this,
            new Recovered_RecordStore(Array.Empty<(byte[],int)>(),0,Array.Empty<ulong?>(),new Dictionary<ulong,Recovered_RelationRecord>()),
            new Recovered_RelationState(),n=>throw new Exception("unexpected pending"));
        Checker.FullReset(P);BinaryPrimitives.WriteInt32LittleEndian(CheckerBytes.AsSpan(0xa0),8);
        Life=new(P,Memory,this,Runner);Life.ApplyConstructorStore4d964d();
        Put64(Recovered_PlayerScriptBridge.LuaScriptGot,Lua);Put64(Lua,Manager);
        Put64(Recovered_PlayerScriptBridge.LastScriptIdGot,LastId);Write32(LastId,InitialLastId);Write32(LastId+4,0xaabbccdd);
        Put64(LoadedScript,Vtable);Put64(Vtable+0x20,VirtualTarget);Write32(Effect,0);
        PutAscii(ScriptPath,"A/B");PutAscii(Function,"SyntheticEntry");
        // Exact ASCII/NUL literal observations copied from sealed study
        // player-script-bridge-study/LITERAL_STRINGS.json. These bytes do not
        // supply or execute either script resource or its dependency graph.
        PutAscii(0x1363ca2,"UpdateTime");PutAscii(0x1363cad,@"\script\item\standin_doll.lua");
        PutAscii(0x1363ccb,"UpdateLove");PutAscii(0x1363c7c,@"\script\global\mate.lua");
        PutAscii(0x135de3f,"(null)");
        PutAscii(0x135dfb0,"****tagGLOBAL_FUNCTIONS::ExecuteScript3:[%s][%s] no src object****");
        PutAscii(0x135dff8,"****tagGLOBAL_FUNCTIONS::ExecuteScript3:Cannot find script[%u][%s][%s]****");
        Trace.Clear();
    }
    public int Slot=>BinaryPrimitives.ReadInt32LittleEndian(CheckerBytes.AsSpan(0xa0));
    public void Set(ulong offset,int value)=>Write32(P+offset,unchecked((uint)value));
    public void Set(ulong offset,uint value)=>Write32(P+offset,value);
    public void SetTask(int key,int value)=>Memory.Write32(P+0x68f8+checked((ulong)key*4),unchecked((uint)value));
    public int GetTask(int key)=>unchecked((int)Memory.Read32(P+0x68f8+checked((ulong)key*4)));
    public void Access(int key,int value)=>Memory.Write32(Config+checked((ulong)key*8),unchecked((uint)value));
    public void Script(ulong a,int width,params ulong[] values)=>scripts[(a,width)]=new(values);
    public void Forget(ulong address,int width){for(int i=0;i<width;i++)bytes.Remove(checked(address+(ulong)i));}
    ulong Read(ulong a,int width)
    {
        Trace.Add($"r{width}:{a:x}");
        if(ThrowReadAt==(a,width))throw new FixtureFailure("read");
        OnRead?.Invoke(a,width);
        if(scripts.TryGetValue((a,width),out var q)&&q.Count!=0)return q.Dequeue();
        ulong v=0;for(int i=0;i<width;i++)v|=(ulong)(bytes.TryGetValue(checked(a+(ulong)i),out var b)?b:throw new InvalidOperationException($"unknown byte {a+(ulong)i:x}"))<<(8*i);
        return v;
    }
    public byte Read8(ulong a)=>checked((byte)Read(a,1));
    public ushort Read16(ulong a)=>checked((ushort)Read(a,2));
    public uint Read32(ulong a)=>checked((uint)Read(a,4));
    public ulong Read64(ulong a)=>Read(a,8);
    void Put(ulong a,ulong value,int width){for(int i=0;i<width;i++)bytes[checked(a+(ulong)i)]=unchecked((byte)(value>>(8*i)));}
    public void Write8(ulong a,byte value){Trace.Add($"w1:{a:x}:{value:x}");Put(a,value,1);}
    public void Write32(ulong a,uint value){Trace.Add($"w4:{a:x}:{value:x}");if(ThrowWrite32At==a)throw new FixtureFailure("Write32");Put(a,value,4);}
    public void Put16(ulong a,ushort value)=>Put(a,value,2);
    public void Put64(ulong a,ulong value)=>Put(a,value,8);
    public void Write64(ulong a,ulong value){Trace.Add($"w8:{a:x}:{value:x}");if(ThrowWrite64At==a)throw new FixtureFailure("Write64");Put(a,value,8);}
    public void PutBytes(ulong address,ReadOnlySpan<byte> value,bool terminate=true)
    {for(int i=0;i<value.Length;i++)Put(checked(address+(ulong)i),value[i],1);if(terminate)Put(checked(address+(ulong)value.Length),0,1);}
    public void PutAscii(ulong address,string value)
    {if(value.Any(c=>c>127))throw new ArgumentException("fixture ASCII only");PutBytes(address,System.Text.Encoding.ASCII.GetBytes(value));}
    public uint Peek32(ulong address)
    {uint result=0;for(int i=0;i<4;i++)result|=(uint)bytes[checked(address+(ulong)i)]<<(8*i);return result;}
    public ulong Peek64(ulong address)
    {ulong result=0;for(int i=0;i<8;i++)result|=(ulong)bytes[checked(address+(ulong)i)]<<(8*i);return result;}
    public ulong LookupF68302(ulong manager,uint hash)
    {Lookups.Add((manager,hash));Call("lookup");return LookupObservation??throw new FixtureFailure("unprovided lookup");}
    public ulong LoadF68186(ulong manager,ulong path)
    {Loads.Add((manager,path));Call("load");return LoadObservation??throw new FixtureFailure("unprovided load");}
    public int ValidateVirtual20(ulong target,ulong script)
    {Validations.Add((target,script));Call("validate");return ValidationObservation??throw new FixtureFailure("unprovided validation");}
    public int Dispatch4b1dae(ulong gf,ulong player,uint hash,ulong function,int r8,int r9)
    {Dispatches.Add((gf,player,hash,function,r8,r9));Call($"dispatch:{r8}");return DispatchObservation??throw new FixtureFailure("unprovided dispatch");}
    public void InvalidArgumentsF6029c(int level,ulong format,ulong path,ulong function)
    {InvalidDiagnostics.Add((level,format,path,function));Call("invalid");if(!InvalidDiagnosticProvided)throw new FixtureFailure("unprovided invalid diagnostic");}
    public void DispatchZeroF6029c(int level,ulong format,uint hash,ulong path,ulong function)
    {ZeroDiagnostics.Add((level,format,hash,path,function));Call("zero");if(!ZeroDiagnosticProvided)throw new FixtureFailure("unprovided zero diagnostic");}
    public ulong Strlen44b3d8(ulong a){MeasuredStrings.Add(a);Call("strlen");return LengthResult;}
    public void Call703d6c(int index,ulong rsi,ulong rdx,uint length){TextCalls.Add((index,rsi,rdx,length));Call("text");}
    public void Call(string name){Trace.Add(name);if(ThrowOn==name)throw new FixtureFailure(name);OnCall?.Invoke(name);}
    public ulong Localtime44b868(long t){Call($"localtime:{t}");return Tm;}
    public int Snprintf44b588(Span<byte> b,int n,ulong format,int y,int m,int d)
    {
        if(n!=9||b.Length!=9||format!=0x136351dUL||b.ToArray().Any(x=>x!=0))throw new Exception("date buffer/format");
        Call($"snprintf:{y}:{m}:{d}");for(int i=0;i<9;i++)b[i]=checked((byte)(i+1));return -17;
    }
    public int Atoi44b298(ReadOnlySpan<byte> b){if(!b.SequenceEqual(new byte[]{1,2,3,4,5,6,7,8,9}))throw new Exception("same date buffer");Call("atoi");return DateValue;}
    public int Map74401a(ulong m,int k,int s){MissionReads++;Call($"mission:{s}");if(!MissionSlotsExplicitlyEmpty)throw new FixtureFailure("unprovided mission mapping");if(m!=P+0x3a8+0x68||k!=0||s<0||s>35)throw new Exception();return 0;}
    public ulong Resolve4f3e80(ulong p,int i)=>throw new FixtureFailure("unprovided mission pool");
    public void DispatchD85c6a(ulong c,int code,int k,int now,int old)=>throw new FixtureFailure("unprovided mission callback");
    public ulong GetCenterD6d65a(){Call("center");return 0x123000;}
    public void DispatchD6d774(ulong c,ulong owner,string format,string name,int key,int old,int requested)
    {TaskEvents.Add((name,key,old,requested));Call($"task-event:{key:x}:{requested}");}
    public void LogF6029c(int level,string message){DiagnosticCalls++;Call("mismatch-log");}
    public void Diagnostic8d5b38(int kind,string message){DiagnosticCalls++;Call("mismatch-diagnostic");}
    public void Invoke(ulong sender,int recipient,ReadOnlySpan<byte> packet){SenderCalls++;Sent.Add(new(sender,recipient,packet.ToArray()));Call($"send:{packet[0]:x2}");if(sender==0)throw new FixtureFailure("unavailable second sender zero");}
    public Recovered_DualSentinelList ResolveLocalQueue5f70(ulong a){if(a!=P+0x5f70)throw new Exception();Call("local-first");return Local;}
    public int PrepareRemovePlayer4cbb50(ulong t,int i){if(t!=G+0x28||i!=2)throw new Exception();Call("remove");return 0;}
    public void SetNpcFlag5a9398(ulong n,uint m,int e){if(m!=0x200||e!=1)throw new Exception();Call("npc-flag");Write32(n+0x1448,Read32(n+0x1448)|m);}
    public void SetPlayerFlag4dcea8(ulong p,uint m,int e){if(p!=P||m!=0x10||e!=1)throw new Exception();Call("player-flag");Set(0x8720c,Read32(P+0x8720c)|m);}
    public void ApplyPlayer4e3538(ulong p,int v){if(p!=P||v!=1)throw new Exception();Call("apply-player");}
    public void LogDataEventTimeoutF6029c(int l,ulong f,ulong e,ulong q,int t)=>Call("timeout-log");
    public ulong ResolvePlayer4d4f3c(ulong pool,int i){Call("resolve-player");return P;}
    public ulong ResolveNpc4bb42e(ulong pool,int i){Call("resolve-npc");return new Jianxia2.Server.GS.PlayerRuntimeStateLeaf.Recovered_PlayerRuntimeStateLeaf(Memory).PoolPointer4bb42e(pool,i);}
    public void LogF6029c(int l,ulong f,ulong p,ulong n)=>Call("save-linked-log");
    public void Enqueue(int tag){Write32(Event+0x24,unchecked((uint)tag));Local.Recovered_AppendAt4d4810(EventNode);}
    public New_PlayerBoundaryResult SpecialExit(New_PlayerVisitContext c){Call("special");return RemainingResult;}
    public New_PlayerBoundaryResult OfflineExit(New_PlayerVisitContext c){Call("offline");return RemainingResult;}
    public New_PlayerBoundaryResult OfflineLivePrelude(ulong p){Call("offline-prelude");return RemainingResult;}
    public uint ReadTargetFrameRate(){Call("target-rate");return Rate;}
    public void CallChecker52f74e(ulong member){if(member!=P+0x5cf0)throw new Exception();CheckerCalls++;Call("checker");LastChecker=Checker.RunOnce();}
    public int DirectSender130b20(ulong id,int link,ReadOnlySpan<byte> p,int n)=>throw new FixtureFailure("unprovided checker sender");
    public void Aoi64844a(ulong id,ulong npc,Span<byte> p,int n,int budget)=>throw new FixtureFailure("unprovided AOI");
    public New_PlayerVisitContext Context(long t=1,bool bound=true)
    {
        var capture=new Capture(bound);var life=new New_PlayerLifetime(P,Memory,this,capture);life.ApplyConstructorStore4d964d();life.Visit(t);Trace.Clear();return capture.Value!;
    }
    // Contexts are obtained through real Lifetime construction and NPC binding.
    // This test-only boundary halts immediately; it never claims gameplay coverage.
    sealed class Capture(bool bound):INew_PlayerBoundaries
    {
        public New_PlayerVisitContext? Value;
        public New_PlayerBoundaryResult Execute(New_PlayerSegment s,New_PlayerVisitContext c)
        {if(s==New_PlayerSegment.Prefix4dc0c2To4dc257&&bound)return New_PlayerBoundaryResult.ReachedEnd;Value=c;return New_PlayerBoundaryResult.Unavailable;}
        public ulong? ResolveNpc4bb42eFromGlobalPool(int i)=>N;
        public New_PlayerBoundaryResult ExecuteOfflineLivePrelude(ulong p)=>throw new Exception();
        public uint ReadGlobalFrame()=>throw new Exception();public uint ReadTargetFrameRate()=>throw new Exception();
    }
    sealed class TestTable:IExternal_PlayerTaskTableFactory,IExternal_PlayerTaskTable
    {
        static readonly int[] Keys={0x339,0x33a,0xa25,0xa26,20};
        public IExternal_PlayerTaskTable OpenF5a0d4(string p,int a,int b)=>this;
        public int GetHeight()=>Keys.Length+2;
        public int GetNamedInteger(int row,string name,int def,ref int value,int flag){value=name=="TaskId"?Keys[row-3]:0;return 1;}
        public void Release(){}
    }
}
sealed class FixtureFailure(string message):Exception(message);
sealed record NativeSend(ulong Sender,int Recipient,byte[] Packet);
