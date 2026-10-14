using System.Buffers.Binary;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerTaskSetter;
using Jianxia2.Server.GS.PlayerPreCheckerLeaves;

static class Check
{
    public static void Eq<T>(T expected,T actual)
    {if(!EqualityComparer<T>.Default.Equals(expected,actual))throw new Exception($"expected {expected}, got {actual}");}
    public static void Yes(bool value,string message="assertion failed"){if(!value)throw new Exception(message);}
    public static T Throws<T>(Action action) where T:Exception
    {try{action();}catch(T e){return e;}throw new Exception("expected "+typeof(T).Name);}
    public static void Trace(World w,params string[] expected)=>Eq(string.Join("|",expected),string.Join("|",w.Trace));
}

// Test-only strict byte storage and deterministic synchronous external fixtures.
// Real published task getter/setter is used; this is not a live task/mission host.
sealed class World:IExternal_PlayerCallbackMemory,IExternal_PlayerTaskConfiguration,IExternal_PlayerTaskMissions,
    IExternal_PlayerTaskEvents,IExternal_PlayerTaskDiagnostics,IExternal_PlayerTaskNativeSender
{
    public const ulong P=0x100000,Q=0x200000,Task=P+0x68f8,OtherTask=Q+0x68f8,Owner=0x300000,OtherOwner=0x400000,
        C=0x500000,OtherC=0x500100,G=0x600000,H=0x700000,Config=0x900000,Config2=0xa00000,Pool=0xb00000,Mission=0xc00000;
    public readonly Dictionary<ulong,byte> Bytes=new();
    public readonly List<string> Trace=new();
    public readonly List<(ulong Address,uint Value)> Writes=new();
    public readonly List<(ulong Collection,int Code,int Key,int Current,int Old)> MissionCalls=new();
    public readonly List<(int Level,string Message)> Logs=new();
    public readonly List<(int Kind,string Message)> Diagnostics=new();
    public readonly Dictionary<(ulong,int,int),int> Mappings=new();
    public readonly Dictionary<(ulong,int),ulong> Resolved=new();
    public readonly List<ulong> ConfigResults=new(){Config,Config};
    public Queue<int>? KeyTape;
    public int ConfigReads,ManagerReads;
    public Action<string>? Before,After;
    public string? FailOn;
    public Action? MissionHook,LogHook,DiagnosticHook;
    public readonly Recovered_PlayerPreCheckerLeaves Leaves;
    public World()
    {
        Put64(Recovered_PlayerPreCheckerLeaves.ChatControllerInstanceGot,C);
        Put64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot,G);
        Put64(G+0x12a9f8,Pool); Put64(H+0x12a9f8,Pool);
        Put32(G+0x24,100);Put32(H+0x24,999);Put32(P+0x300,7);Put32(P+0x8717c,0xcccccccc);
        Put32(C,2);Put32(OtherC,4); Put64(Task+Recovered_PlayerTaskSetter.TaskOwnerOffset,0);
        foreach(int key in new[]{0,1,2,3,4,65535}){SeedTask(key,7);SeedConfig(key,0);}
        SeedOwner(Owner,12);SeedOwner(OtherOwner,41);
        Leaves=new(this,this,this,this,this,this);
    }
    public void SeedOwner(ulong owner,int link)
    {Put32(owner+0x2fc,unchecked((uint)link));for(int i=0;i<=35;i++)Mappings[(owner+0x410,0,i)]=0;}
    public void BindOwner(ulong owner)=>Put64(Task+Recovered_PlayerTaskSetter.TaskOwnerOffset,owner);
    public void SeedTask(int key,int value,ulong task=Task)=>Put32(Slot(task,key),unchecked((uint)value));
    public void SeedConfig(int key,int value,ulong config=Config)=>Put32(config+(ulong)key*8,unchecked((uint)value));
    public static ulong Slot(ulong task,int key)=>checked(task+(ulong)key*4);
    public int TaskValue(int key,ulong task=Task)=>unchecked((int)Peek32(Slot(task,key)));
    public static string R32(ulong a)=>$"r32:{a:x}";
    public static string R64(ulong a)=>$"r64:{a:x}";
    public static string W32(ulong a,uint v)=>$"w32:{a:x}:{v:x8}";
    public static string KeyRead=>R32(C);
    public static string OwnerRead=>R64(Task+Recovered_PlayerTaskSetter.TaskOwnerOffset);
    public int Count(string n)=>Trace.Count(x=>x==n);
    public void Note(string n){Trace.Add(n);Before?.Invoke(n);if(FailOn==n)throw new TestFault(n);}
    public void Put32(ulong a,uint v){Span<byte>b=stackalloc byte[4];BinaryPrimitives.WriteUInt32LittleEndian(b,v);Put(a,b);}
    public void Put64(ulong a,ulong v){Span<byte>b=stackalloc byte[8];BinaryPrimitives.WriteUInt64LittleEndian(b,v);Put(a,b);}
    private void Put(ulong a,ReadOnlySpan<byte>b){for(int i=0;i<b.Length;i++)Bytes[checked(a+(ulong)i)]=b[i];}
    private byte[] ReadBytes(ulong a,int count)
    {var b=new byte[count];for(int i=0;i<count;i++)b[i]=Bytes.TryGetValue(checked(a+(ulong)i),out var v)?v:throw new InvalidOperationException($"Unavailable live byte {a+(ulong)i:x}");return b;}
    public uint Peek32(ulong a)=>BinaryPrimitives.ReadUInt32LittleEndian(ReadBytes(a,4));
    public ulong Peek64(ulong a)=>BinaryPrimitives.ReadUInt64LittleEndian(ReadBytes(a,8));
    public void Remove(ulong a,int count){for(int i=0;i<count;i++)Bytes.Remove(a+(ulong)i);}
    public uint Read32(ulong a)
    {string n=R32(a);Note(n);uint v;if(a==C){ManagerReads++;v=KeyTape is not null?unchecked((uint)KeyTape.Dequeue()):Peek32(a);}else v=Peek32(a);After?.Invoke(n);return v;}
    public ulong Read64(ulong a){string n=R64(a);Note(n);ulong v=Peek64(a);After?.Invoke(n);return v;}
    public void Write32(ulong a,uint v){string n=W32(a,v);Note(n);_=ReadBytes(a,4);Put32(a,v);Writes.Add((a,v));After?.Invoke(n);}
    public ulong GetConfiguration7e6cd4(){Note("config");if(ConfigReads>=ConfigResults.Count)throw new InvalidOperationException("Unavailable config");return ConfigResults[ConfigReads++];}
    public int Map74401a(ulong map,int kind,int slot)
    {Note($"map:{map:x}:{kind}:{slot}");return Mappings.TryGetValue((map,kind,slot),out var value)?value:throw new InvalidOperationException("Unavailable mission mapping");}
    public ulong Resolve4f3e80(ulong pool,int index)
    {Note($"resolve:{pool:x}:{index}");return Resolved.TryGetValue((pool,index),out var v)?v:throw new InvalidOperationException("Unavailable mission resolution");}
    public void DispatchD85c6a(ulong collection,int code,int key,int current,int old)
    {Note("mission");MissionCalls.Add((collection,code,key,current,old));MissionHook?.Invoke();}
    public ulong GetCenterD6d65a(){Note("center");throw new Exception("needSync0 must not reach event center");}
    public void DispatchD6d774(ulong center,ulong owner,string format,string name,int key,int old,int requested)
    {Note("event");throw new Exception("needSync0 must not dispatch change event");}
    public void LogF6029c(int level,string message){Note("log");Logs.Add((level,message));LogHook?.Invoke();}
    public void Diagnostic8d5b38(int kind,string message){Note("diagnostic");Diagnostics.Add((kind,message));DiagnosticHook?.Invoke();}
    public void Invoke(ulong capturedSender,int recipient,ReadOnlySpan<byte> packet)
    {Note("send");throw new Exception("needSync0 must not send");}
    public void MissionAt(int slot,int mapped=1,int index=51,ulong mission=Mission,ulong owner=Owner)
    {Mappings[(owner+0x410,0,slot)]=mapped;Put32(owner+0x3a8+0x2a8+(ulong)mapped*20,unchecked((uint)index));Resolved[(Pool,index)]=mission;}
    public void Keys(params int[] keys)=>KeyTape=new Queue<int>(keys);
    public void Increment()=>Leaves.IncrementConfiguredTask9e6a6a(C,P);
}
sealed class TestFault:Exception{public TestFault(string message):base(message){}}

static class Program
{
    static int passed,failed;
    static void Test(string name,Action body)
    {try{body();passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine("FAIL "+name+": "+e.Message);}}
    static int Main()
    {
        Test("mandatory references, no permissive defaults",()=>
        {var w=new World();Check.Throws<ArgumentNullException>(()=>new Recovered_PlayerPreCheckerLeaves(null!,w,w,w,w,w));Check.Throws<ArgumentNullException>(()=>new Recovered_PlayerPreCheckerLeaves(w,null!,w,w,w,w));Check.Throws<ArgumentNullException>(()=>new Recovered_PlayerPreCheckerLeaves(w,w,null!,w,w,w));Check.Throws<ArgumentNullException>(()=>new Recovered_PlayerPreCheckerLeaves(w,w,w,null!,w,w));Check.Throws<ArgumentNullException>(()=>new Recovered_PlayerPreCheckerLeaves(w,w,w,w,null!,w));Check.Throws<ArgumentNullException>(()=>new Recovered_PlayerPreCheckerLeaves(w,w,w,w,w,null!));});
        Test("manager getter returns static object address with one GOT read",()=>
        {var w=new World();Check.Eq(World.C,w.Leaves.GetChatController4ba3c7());Check.Trace(w,World.R64(Recovered_PlayerPreCheckerLeaves.ChatControllerInstanceGot));});
        Test("manager getter does not dereference or require object bytes",()=>
        {var w=new World();w.Remove(World.C,8);Check.Eq(World.C,w.Leaves.GetChatController4ba3c7());Check.Eq(0,w.ManagerReads);});
        Test("manager getter returns observed zero rather than adding guard",()=>
        {var w=new World();w.Put64(Recovered_PlayerPreCheckerLeaves.ChatControllerInstanceGot,0);Check.Eq(0UL,w.Leaves.GetChatController4ba3c7());Check.Eq(1,w.Trace.Count);});
        Test("manager getter samples mutable GOT on every separate call",()=>
        {var w=new World();Check.Eq(World.C,w.Leaves.GetChatController4ba3c7());w.Put64(Recovered_PlayerPreCheckerLeaves.ChatControllerInstanceGot,World.OtherC);Check.Eq(World.OtherC,w.Leaves.GetChatController4ba3c7());Check.Eq(2,w.Trace.Count);});
        Test("missing manager GOT fails without synthesized null",()=>
        {var w=new World();w.Remove(Recovered_PlayerPreCheckerLeaves.ChatControllerInstanceGot,8);Check.Throws<InvalidOperationException>(()=>w.Leaves.GetChatController4ba3c7());Check.Eq(0,w.ManagerReads);});
        foreach(var sample in new (uint Now,uint Prior,uint Expected)[]{(9,9,0),(0,1,uint.MaxValue),(0x80000000,1,0x7fffffff),(0,0x80000000,0x80000000),(uint.MaxValue,0,uint.MaxValue),(100,7,93)})
        {var s=sample;Test($"raw subtraction {s.Now:x8}-{s.Prior:x8} preserves low32",()=>
        {var w=new World();w.Put32(World.G+0x24,s.Now);w.Put32(World.P+0x300,s.Prior);w.Leaves.StoreElapsedRawCounter4e22ae(World.P);Check.Eq(s.Expected,w.Peek32(World.P+0x8717c));
          Check.Trace(w,World.R64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot),World.R32(World.G+0x24),World.R32(World.P+0x300),World.W32(World.P+0x8717c,s.Expected));});}
        Test("scalar global identity and counter are captured once before prior read",()=>
        {var w=new World();w.After=n=>{if(n==World.R32(World.G+0x24)){w.Put64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot,World.H);w.Put32(World.G+0x24,500);w.Put32(World.P+0x300,10);}};
          w.Leaves.StoreElapsedRawCounter4e22ae(World.P);Check.Eq(90u,w.Peek32(World.P+0x8717c));Check.Eq(1,w.Count(World.R64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot)));Check.Eq(0,w.Count(World.R32(World.H+0x24)));});
        Test("scalar prior read mutation does not cause resampling",()=>
        {var w=new World();w.After=n=>{if(n==World.R32(World.P+0x300))w.Put32(World.P+0x300,500);};w.Leaves.StoreElapsedRawCounter4e22ae(World.P);Check.Eq(93u,w.Peek32(World.P+0x8717c));});
        Test("scalar uses original Player and ignores task owner",()=>
        {var w=new World();w.BindOwner(World.Q);w.Put32(World.Q+0x300,91);w.Put32(World.Q+0x8717c,123);w.Leaves.StoreElapsedRawCounter4e22ae(World.P);Check.Eq(93u,w.Peek32(World.P+0x8717c));Check.Eq(123u,w.Peek32(World.Q+0x8717c));});
        foreach(var phase in new[]{World.R64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot),World.R32(World.G+0x24),World.R32(World.P+0x300),World.W32(World.P+0x8717c,93)})
        {var p=phase;Test("scalar reached failure prevents store at "+p,()=>
        {var w=new World{FailOn=p};Check.Throws<TestFault>(()=>w.Leaves.StoreElapsedRawCounter4e22ae(World.P));Check.Eq(0xccccccccu,w.Peek32(World.P+0x8717c));Check.Eq(0,w.Writes.Count);});}
        Test("K1 zero reads only manager once",()=>
        {var w=new World();w.Keys(0);w.Increment();Check.Trace(w,World.KeyRead);Check.Eq(0,w.Writes.Count);});
        Test("K1 negative nonzero permits fresh valid K2",()=>
        {var w=new World();w.Keys(-1,2,3);w.Increment();Check.Eq(8,w.TaskValue(3));Check.Eq(3,w.ManagerReads);});
        foreach(int key in new[]{-1,int.MinValue,65536,int.MaxValue})
        {int k=key;Test($"invalid signed K2 {k} uses real getter zero without task reads",()=>
        {var w=new World();w.Keys(1,k);w.Increment();Check.Trace(w,World.KeyRead,World.KeyRead);Check.Eq(0,w.Writes.Count);});}
        Test("K2 zero is valid task0, not another manager guard",()=>
        {var w=new World();w.Keys(1,0,3);w.SeedTask(0,12);w.Increment();Check.Eq(13,w.TaskValue(3));Check.Eq(1,w.Count(World.R32(World.Task)));});
        Test("getter value zero stops before K3",()=>
        {var w=new World();w.Keys(1,2);w.SeedTask(2,0);w.Increment();Check.Trace(w,World.KeyRead,World.KeyRead,World.R32(World.Slot(World.Task,2)));Check.Eq(0,w.Writes.Count);});
        Test("three independent keys use K2 source and K3 destination exact trace",()=>
        {var w=new World();w.Keys(1,2,3);w.SeedTask(1,100);w.SeedTask(2,7);w.SeedTask(3,20);w.Increment();Check.Eq(100,w.TaskValue(1));Check.Eq(7,w.TaskValue(2));Check.Eq(8,w.TaskValue(3));
          Check.Trace(w,World.KeyRead,World.KeyRead,World.R32(World.Slot(World.Task,2)),World.KeyRead,World.R32(World.Slot(World.Task,3)),"config",World.R32(World.Config+3*8),World.W32(World.Slot(World.Task,3),8),World.OwnerRead,World.OwnerRead);});
        Test("live key mutation across reads needs no preloaded key tape",()=>
        {var w=new World();w.Put32(World.C,1);w.After=n=>{if(n==World.KeyRead){if(w.ManagerReads==1)w.Put32(World.C,2);else if(w.ManagerReads==2)w.Put32(World.C,3);}};w.SeedTask(2,17);w.Increment();Check.Eq(18,w.TaskValue(3));Check.Eq(3,w.ManagerReads);});
        Test("getter callback changes K3 and source slot after capture",()=>
        {var w=new World();w.Put32(World.C,2);w.After=n=>{if(n==World.R32(World.Slot(World.Task,2))){w.Put32(World.C,3);w.SeedTask(2,1000);}};w.Increment();Check.Eq(8,w.TaskValue(3));Check.Eq(1000,w.TaskValue(2));});
        Test("manager argument remains saved across unrelated GOT mutation",()=>
        {var w=new World();w.Keys(1,2,3);w.After=n=>{if(n==World.KeyRead)w.Put64(Recovered_PlayerPreCheckerLeaves.ChatControllerInstanceGot,World.OtherC);};w.Increment();Check.Eq(8,w.TaskValue(3));Check.Eq(0,w.Count(World.R32(World.OtherC)));Check.Eq(0,w.Count(World.R64(Recovered_PlayerPreCheckerLeaves.ChatControllerInstanceGot)));});
        Test("K3 zero is valid destination despite K1 nonzero",()=>
        {var w=new World();w.Keys(1,2,0);w.SeedTask(0,91);w.Increment();Check.Eq(8,w.TaskValue(0));Check.Eq(1,w.Count(World.R32(World.Task)));});
        foreach(int key in new[]{-1,int.MinValue,65536,int.MaxValue})
        {int k=key;Test($"invalid signed K3 {k} uses real setter rejection without config",()=>
        {var w=new World();w.Keys(1,2,k);w.Increment();Check.Trace(w,World.KeyRead,World.KeyRead,World.R32(World.Slot(World.Task,2)),World.KeyRead);Check.Eq(0,w.Writes.Count);Check.Eq(0,w.ConfigReads);});}
        foreach(var sample in new (int Value,int Requested)[]{(-1,0),(-2,-1),(int.MaxValue,int.MinValue),(int.MinValue,int.MinValue+1),(1,2)})
        {var s=sample;Test($"nonzero V {s.Value} increments wrapping to {s.Requested}",()=>
        {var w=new World();w.Keys(1,2,3);w.SeedTask(2,s.Value);w.Increment();Check.Eq(s.Requested,w.TaskValue(3));Check.Eq(1,w.Writes.Count);});}
        Test("key65535 boundary is valid for both genuine helpers",()=>
        {var w=new World();w.Keys(1,65535,65535);w.SeedTask(65535,21);w.Increment();Check.Eq(22,w.TaskValue(65535));Check.Eq(1,w.ConfigReads);});
        Test("access0 mismatch uses genuine diagnostics, no store and normal caller continuation",()=>
        {var w=new World();w.Keys(1,2,3);w.SeedConfig(3,9);bool continued=false;w.Increment();continued=true;
          Check.Yes(continued);Check.Eq(7,w.TaskValue(3));Check.Eq(0,w.Writes.Count);Check.Eq(2,w.ConfigReads);Check.Eq(1,w.Logs.Count);Check.Eq(1,w.Diagnostics.Count);
          Check.Eq("KPlayerTask::SetSaveVal(nNo=3 nFlag = 8, bNeedSync=0 nAccessCode=0) config access code=9, mismatch",w.Logs[0].Message);Check.Eq(w.Logs[0].Message,w.Diagnostics[0].Message);});
        Test("access mismatch second configuration observation stays fresh",()=>
        {var w=new World();w.Keys(1,2,3);w.ConfigResults[1]=World.Config2;w.SeedConfig(3,9);w.SeedConfig(3,11,World.Config2);w.Increment();Check.Yes(w.Logs[0].Message.EndsWith("config access code=11, mismatch"));Check.Eq(0,w.Writes.Count);});
        Test("needSync0 still stores equal destination and invokes eligible mission",()=>
        {var w=new World();w.Keys(1,2,3);w.SeedTask(2,7);w.SeedTask(3,8);w.BindOwner(World.Owner);w.MissionAt(0);w.Increment();
          Check.Eq(1,w.Writes.Count);Check.Eq((World.Mission+0x10,0x20001,3,8,8),w.MissionCalls.Single());Check.Eq(36,w.Trace.Count(x=>x.StartsWith("map:")));Check.Eq(0,w.Count("center"));Check.Eq(0,w.Count("send"));});
        Test("mission sees K3 old value rather than captured K2 old value",()=>
        {var w=new World();w.Keys(1,2,3);w.SeedTask(3,91);w.BindOwner(World.Owner);w.MissionAt(0);w.Increment();Check.Eq((World.Mission+0x10,0x20001,3,8,91),w.MissionCalls.Single());});
        Test("needSync0 still performs late owner and signed link eligibility loads",()=>
        {var w=new World();w.Keys(1,2,3);w.BindOwner(World.Owner);w.Increment();Check.Eq(39,w.Count(World.OwnerRead));Check.Eq(1,w.Count(World.R32(World.Owner+0x2fc)));Check.Eq(0,w.Count("send"));});
        Test("saved input P determines both task members despite owner substitution",()=>
        {var w=new World();w.Keys(1,2,3);w.BindOwner(World.Q);w.SeedOwner(World.Q,1);w.SeedTask(3,111,World.OtherTask);w.Increment();Check.Eq(8,w.TaskValue(3));Check.Eq(111,w.TaskValue(3,World.OtherTask));});
        Test("config callback cannot replace captured K3 or requested value",()=>
        {var w=new World();w.Keys(1,2,3);w.Before=n=>{if(n=="config"){w.Put32(World.C,4);w.SeedTask(2,100);w.SeedTask(3,200);}};w.Increment();Check.Eq(8,w.TaskValue(3));Check.Eq(7,w.TaskValue(4));Check.Eq(3,w.ManagerReads);});
        Test("mission mutation stays committed and later slots observe new owner",()=>
        {var w=new World();w.Keys(1,2,3);w.BindOwner(World.Owner);w.MissionAt(0);w.MissionAt(1,2,52,World.Mission+0x100,World.OtherOwner);
          w.MissionHook=()=>{if(w.MissionCalls.Count==1){w.SeedTask(3,123);w.BindOwner(World.OtherOwner);}};w.Increment();Check.Eq(123,w.TaskValue(3));Check.Eq(2,w.MissionCalls.Count);Check.Eq(123,w.MissionCalls[1].Current);Check.Eq(7,w.MissionCalls[1].Old);Check.Eq(1,w.Count(World.R32(World.OtherOwner+0x2fc)));});
        Test("mission exception keeps store and callback prefix, no retry",()=>
        {var w=new World();w.Keys(1,2,3);w.BindOwner(World.Owner);w.MissionAt(0);w.MissionHook=()=>{w.SeedTask(3,99);throw new TestFault("mission callback");};bool continued=false;
          Check.Throws<TestFault>(()=>{w.Increment();continued=true;});Check.Yes(!continued);Check.Eq(99,w.TaskValue(3));Check.Eq(1,w.Writes.Count);Check.Eq(1,w.MissionCalls.Count);Check.Eq(3,w.ManagerReads);Check.Eq(0,w.Count(World.R32(World.Owner+0x2fc)));});
        foreach(string stage in new[]{"getter","K3","old","config","access","write","owner"})
        {string s=stage;Test("wrapper reached failure preserves prefix at "+s,()=>
        {var w=new World();w.Keys(1,2,3);int keyReads=0;w.Before=n=>{if(n==World.KeyRead){keyReads++;if(s=="K3"&&keyReads==3)throw new TestFault(s);}};
          w.FailOn=s switch{"getter"=>World.R32(World.Slot(World.Task,2)),"old"=>World.R32(World.Slot(World.Task,3)),"config"=>"config","access"=>World.R32(World.Config+3*8),"write"=>World.W32(World.Slot(World.Task,3),8),"owner"=>World.OwnerRead,_=>null};
          Check.Throws<TestFault>(()=>w.Increment());Check.Eq(s=="owner"?8:7,w.TaskValue(3));Check.Eq(s=="owner"?1:0,w.Writes.Count);Check.Eq(0,w.Count("mission"));});}
        Test("K1 read failure does not run helpers",()=>
        {var w=new World{FailOn=World.KeyRead};Check.Throws<TestFault>(()=>w.Increment());Check.Trace(w,World.KeyRead);});
        Test("K2 read failure does not form a task read",()=>
        {var w=new World();w.Before=n=>{if(n==World.KeyRead&&w.Count(World.KeyRead)==2)throw new TestFault("K2");};Check.Throws<TestFault>(()=>w.Increment());Check.Trace(w,World.KeyRead,World.KeyRead);});
        Test("mismatch diagnostic exception does not fabricate normal return or rollback log",()=>
        {var w=new World();w.Keys(1,2,3);w.SeedConfig(3,9);w.DiagnosticHook=()=>throw new TestFault("diagnostic");Check.Throws<TestFault>(()=>w.Increment());Check.Eq(1,w.Logs.Count);Check.Eq(1,w.Diagnostics.Count);Check.Eq(0,w.Writes.Count);});
        Test("mismatch log callback failure preserves its external mutation before diagnostic",()=>
        {var w=new World();w.Keys(1,2,3);w.SeedConfig(3,9);w.LogHook=()=>{w.SeedTask(3,123);throw new TestFault("log callback");};Check.Throws<TestFault>(()=>w.Increment());Check.Eq(1,w.Logs.Count);Check.Eq(0,w.Diagnostics.Count);Check.Eq(123,w.TaskValue(3));Check.Eq(0,w.Writes.Count);});
        Test("missing mission provider state fails after raw store",()=>
        {var w=new World();w.Keys(1,2,3);w.BindOwner(World.Owner);w.Mappings.Remove((World.Owner+0x410,0,0));Check.Throws<InvalidOperationException>(()=>w.Increment());Check.Eq(8,w.TaskValue(3));Check.Eq(1,w.Writes.Count);});
        Test("late link read failure remains reached with needSync0",()=>
        {var w=new World();w.Keys(1,2,3);w.BindOwner(World.Owner);w.Remove(World.Owner+0x2fc,4);Check.Throws<InvalidOperationException>(()=>w.Increment());Check.Eq(8,w.TaskValue(3));Check.Eq(0,w.Count("send"));});
        Test("actual getter and setter share one strict backing store",()=>
        {var w=new World();w.Keys(1,2,2);w.SeedTask(2,101);w.Increment();Check.Eq(102,w.TaskValue(2));Check.Eq(2,w.Count(World.R32(World.Slot(World.Task,2))));});
        Test("missing task slot is unavailable, not getter zero",()=>
        {var w=new World();w.Keys(1,2);w.Remove(World.Slot(World.Task,2),4);Check.Throws<InvalidOperationException>(()=>w.Increment());Check.Eq(2,w.ManagerReads);Check.Eq(0,w.Writes.Count);});
        Test("NEW checked task-address formation occurs after K2",()=>
        {var w=new World();w.Keys(1,-1);Check.Throws<OverflowException>(()=>w.Leaves.IncrementConfiguredTask9e6a6a(World.C,ulong.MaxValue));Check.Trace(w,World.KeyRead,World.KeyRead);});
        Test("K1 zero does not prevalidate unreached Player address",()=>
        {var w=new World();w.Keys(0);w.Leaves.IncrementConfiguredTask9e6a6a(World.C,ulong.MaxValue);Check.Trace(w,World.KeyRead);});
        Test("caller queue-prefix mutation is sampled when leaves are subsequently invoked",()=>
        {var w=new World();void QueuePrefix(){w.Trace.Add("caller-queue");w.Put64(Recovered_PlayerPreCheckerLeaves.ChatControllerInstanceGot,World.OtherC);w.Put32(World.OtherC,3);w.SeedTask(3,20);}QueuePrefix();ulong c=w.Leaves.GetChatController4ba3c7();w.Leaves.IncrementConfiguredTask9e6a6a(c,World.P);Check.Eq(21,w.TaskValue(3));Check.Eq("caller-queue",w.Trace[0]);Check.Eq(World.R64(Recovered_PlayerPreCheckerLeaves.ChatControllerInstanceGot),w.Trace[1]);});
        Test("caller conditional-prefix mutation precedes scalar sampling",()=>
        {var w=new World();w.Trace.Add("caller-conditional");w.Put32(World.G+0x24,500);w.Put32(World.P+0x300,23);w.Leaves.StoreElapsedRawCounter4e22ae(World.P);Check.Eq(477u,w.Peek32(World.P+0x8717c));Check.Eq("caller-conditional",w.Trace[0]);});
        Test("normal setter rejection does not block a caller-composed later scalar",()=>
        {var w=new World();w.Keys(1,2,3);w.SeedConfig(3,9);w.Increment();w.Leaves.StoreElapsedRawCounter4e22ae(World.P);Check.Eq(93u,w.Peek32(World.P+0x8717c));Check.Eq(7,w.TaskValue(3));});
        Console.WriteLine($"RESULT {passed} passed, {failed} failed");return failed==0?0:1;
    }
}
