using System.Buffers.Binary;
using System.Globalization;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerTaskSetter;

static class Check
{
    public static void Eq<T>(T expected,T actual,string reason="")
    {if(!EqualityComparer<T>.Default.Equals(expected,actual))throw new Exception($"{reason}: expected {expected}, got {actual}");}
    public static void Yes(bool value,string reason="") {if(!value)throw new Exception(reason);}
    public static void Seq<T>(IEnumerable<T> expected,IEnumerable<T> actual,string reason="")
    {if(!expected.SequenceEqual(actual))throw new Exception($"{reason}: expected [{string.Join(",",expected)}], got [{string.Join(",",actual)}]");}
    public static void Throws<T>(Action action,string contains="") where T:Exception
    {try{action();}catch(T e){Yes(e.Message.Contains(contains),$"exception message: {e.Message}");return;}throw new Exception($"Expected {typeof(T).Name}");}
}
// Test-only explicit, strict byte storage and mock source-address bindings. It is
// NOT a live task/mission/config/sender implementation or an admission fixture.
sealed class World:IExternal_PlayerCallbackMemory,IExternal_PlayerTaskConfiguration,
    IExternal_PlayerTaskMissions,IExternal_PlayerTaskEvents,IExternal_PlayerTaskDiagnostics,IExternal_PlayerTaskNativeSender
{
    public const ulong Task=0x100000,Owner=0x300000,Other=0x400000,Global=0x800000,Config=0xc00000,Config2=0xd00000,Pool=0xe00000,Mission=0xf00000,Center=0x1100000,Sender=0x1200000;
    public const int Key=0x339;
    public readonly Dictionary<ulong,byte> Bytes=new();
    public readonly Dictionary<(ulong,int,int),int> Mappings=new();
    public readonly Dictionary<(ulong,int),ulong> Resolved=new();
    public readonly HashSet<ulong> AvailableSenders=new(){Sender};
    public readonly List<string> Trace=new();
    public readonly List<(ulong ChildMap,int Kind,int Slot)> MapCalls=new();
    public readonly List<(ulong Pool,int Index)> ResolveCalls=new();
    public readonly List<(ulong Collection,int Code,int Key,int Current,int Old)> MissionCalls=new();
    public readonly List<(ulong Center,ulong Owner,string Format,string Name,int Key,int Old,int Requested)> EventCalls=new();
    public readonly List<(ulong Sender,int Recipient,byte[] Packet)> Sends=new();
    public readonly List<(int Level,string Message)> Logs=new();
    public readonly List<(int Kind,string Message)> Diagnostics=new();
    public readonly List<ulong> ConfigResults=new(){Config,Config};
    public int ConfigCount;
    public Action<string>? Before;
    public Action? MissionHook,CenterHook,EventHook;
    public string? FailOn;
    public World(int old=7,int allowed=0,ulong? owner=null,int link=12)
    {
        Put32(SlotAddress,unchecked((uint)old));Put64(OwnerAddress,owner??Owner);
        Put64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot,Global);
        Put64(Global+0x12a9f8,Pool);Put64(Global+0x130b20,Sender);
        Put32(Config+(ulong)Key*8,unchecked((uint)allowed));
        SeedOwner(Owner,link);SeedOwner(Other,41);
    }
    public Recovered_PlayerTaskSetter Sut()=>new(this,this,this,this,this,this);
    public static ulong SlotAddress=>Task+(ulong)Key*4;
    public static ulong OwnerAddress=>Task+0x40808;
    public void SeedOwner(ulong owner,int link)
    {Put32(owner+0x2fc,unchecked((uint)link));for(int i=0;i<36;i++)Mappings.Add((owner+0x410,0,i),0);}
    public void Put32(ulong a,uint v){Span<byte>b=stackalloc byte[4];BinaryPrimitives.WriteUInt32LittleEndian(b,v);Put(a,b);}
    public void Put64(ulong a,ulong v){Span<byte>b=stackalloc byte[8];BinaryPrimitives.WriteUInt64LittleEndian(b,v);Put(a,b);}
    private void Put(ulong a,ReadOnlySpan<byte>b){for(int i=0;i<b.Length;i++)Bytes[checked(a+(ulong)i)]=b[i];}
    private byte[] Take(ulong a,int count)
    {var b=new byte[count];for(int i=0;i<count;i++)b[i]=Bytes.TryGetValue(checked(a+(ulong)i),out byte v)?v:throw new InvalidOperationException($"Unavailable live byte {a+(ulong)i:x}");return b;}
    public uint Peek32(ulong a)=>BinaryPrimitives.ReadUInt32LittleEndian(Take(a,4));
    public ulong Peek64(ulong a)=>BinaryPrimitives.ReadUInt64LittleEndian(Take(a,8));
    public void Remove(ulong a,int count){for(int i=0;i<count;i++)Bytes.Remove(a+(ulong)i);}
    public static string R32(ulong a)=>$"r32:{a:x}";
    public static string R64(ulong a)=>$"r64:{a:x}";
    public void Note(string n){Trace.Add(n);Before?.Invoke(n);if(n==FailOn)throw new InvalidOperationException($"Unavailable {n}");}
    public uint Read32(ulong a){Note(R32(a));return Peek32(a);}
    public ulong Read64(ulong a){Note(R64(a));return Peek64(a);}
    public void Write32(ulong a,uint v){Note($"w32:{a:x}:{v:x8}");_ = Take(a,4);Put32(a,v);}
    public ulong GetConfiguration7e6cd4(){Note("config");if(ConfigCount>=ConfigResults.Count)throw new InvalidOperationException("Unavailable config result");return ConfigResults[ConfigCount++];}
    public int Map74401a(ulong mapping,int kind,int slot)
    {Note($"map:{mapping:x}:{kind}:{slot}");MapCalls.Add((mapping,kind,slot));return Mappings.TryGetValue((mapping,kind,slot),out int n)?n:throw new InvalidOperationException("Unavailable mission mapping");}
    public ulong Resolve4f3e80(ulong pool,int index)
    {Note($"resolve:{pool:x}:{index}");ResolveCalls.Add((pool,index));return Resolved.TryGetValue((pool,index),out ulong n)?n:throw new InvalidOperationException("Unavailable mission resolver");}
    public void DispatchD85c6a(ulong collection,int code,int key,int current,int old)
    {Note("mission");MissionCalls.Add((collection,code,key,current,old));MissionHook?.Invoke();}
    public ulong GetCenterD6d65a(){Note("center");CenterHook?.Invoke();return Center;}
    public void DispatchD6d774(ulong center,ulong owner,string format,string name,int key,int old,int requested)
    {Note("event");EventCalls.Add((center,owner,format,name,key,old,requested));EventHook?.Invoke();}
    public void LogF6029c(int level,string message){Note("log");Logs.Add((level,message));}
    public void Diagnostic8d5b38(int kind,string message){Note("diagnostic");Diagnostics.Add((kind,message));}
    public void Invoke(ulong capturedSender,int recipient,ReadOnlySpan<byte> packet)
    {Note("send");if(!AvailableSenders.Contains(capturedSender))throw new InvalidOperationException("Unavailable sender");Sends.Add((capturedSender,recipient,packet.ToArray()));}
    public void MissionAt(int slot,int mapped=1,int index=51,ulong mission=Mission,ulong owner=Owner)
    {Mappings[(owner+0x410,0,slot)]=mapped;Put32(owner+0x3a8+0x2a8+(ulong)mapped*20,unchecked((uint)index));Resolved[(Pool,index)]=mission;}
    public int Set(int requested=9,int sync=1,int access=0)=>Sut().SetSaveVal7e6212(Task,Key,requested,sync,access);
    public void NoExternalEffects(){Check.Eq(0,MissionCalls.Count);Check.Eq(0,EventCalls.Count);Check.Eq(0,Sends.Count);}
}
static class Program
{
    private static int passed,failed;
    private static void Test(string name,Action body)
    {try{body();passed++;Console.WriteLine($"PASS {name}");}catch(Exception e){failed++;Console.WriteLine($"FAIL {name}: {e}");}}
    static int Main()
    {
        Test("mandatory providers reject null",()=>
        {
            var w=new World();
            Check.Throws<ArgumentNullException>(()=>new Recovered_PlayerTaskSetter(null!,w,w,w,w,w));
            Check.Throws<ArgumentNullException>(()=>new Recovered_PlayerTaskSetter(w,null!,w,w,w,w));
            Check.Throws<ArgumentNullException>(()=>new Recovered_PlayerTaskSetter(w,w,null!,w,w,w));
            Check.Throws<ArgumentNullException>(()=>new Recovered_PlayerTaskSetter(w,w,w,null!,w,w));
            Check.Throws<ArgumentNullException>(()=>new Recovered_PlayerTaskSetter(w,w,w,w,null!,w));
            Check.Throws<ArgumentNullException>(()=>new Recovered_PlayerTaskSetter(w,w,w,w,w,null!));
        });
        Test("invalid signed keys touch no state",()=>
        {
            var w=new World();foreach(int key in new[]{int.MinValue,-1,65536,int.MaxValue})
            {Check.Eq(0,w.Sut().SetSaveVal7e6212(ulong.MaxValue,key,3,1,0));Check.Eq(0,w.Sut().GetSaveVal7e61e2(ulong.MaxValue,key));}
            Check.Eq(0,w.Trace.Count);
        });
        Test("getter inclusive bounds stride4 signed fresh",()=>
        {
            var w=new World();w.Put32(World.Task,0x80000000);w.Put32(World.Task+65535UL*4,0xffffffff);
            Check.Eq(int.MinValue,w.Sut().GetSaveVal7e61e2(World.Task,0));
            Check.Eq(-1,w.Sut().GetSaveVal7e61e2(World.Task,65535));
            w.Put32(World.Task,17);Check.Eq(17,w.Sut().GetSaveVal7e61e2(World.Task,0));
            Check.Seq(new[]{World.R32(World.Task),World.R32(World.Task+65535UL*4),World.R32(World.Task)},w.Trace);
        });
        Test("setter inclusive bounds config stride8 and raw signed store",()=>
        {
            foreach(int key in new[]{0,65535})
            {
                var w=new World(owner:0);w.Put32(World.Task+(ulong)key*4,3);w.Put32(World.Config+(ulong)key*8,0xfedcba98);
                Check.Eq(1,w.Sut().SetSaveVal7e6212(World.Task,key,int.MinValue,0,unchecked((int)0xfedcba98)));
                Check.Eq(0x80000000u,w.Peek32(World.Task+(ulong)key*4));
                Check.Seq(new[]{World.R32(World.Task+(ulong)key*4),"config",World.R32(World.Config+(ulong)key*8),$"w32:{World.Task+(ulong)key*4:x}:80000000",World.R64(World.OwnerAddress),World.R64(World.OwnerAddress)},w.Trace);
            }
        });
        Test("old read precedes configuration and is captured once",()=>
        {
            var w=new World();w.MissionAt(0);w.Before=n=>{if(n=="config")w.Put32(World.SlotAddress,123);};
            Check.Eq(1,w.Set());Check.Eq(7,w.MissionCalls.Single().Old);Check.Eq(7,w.EventCalls.Single().Old);
            Check.Eq(World.R32(World.SlotAddress),w.Trace[0]);
        });
        Test("mismatch second fresh configuration diagnostic exact order return0",()=>
        {
            var w=new World(allowed:4);w.ConfigResults[1]=World.Config2;w.Put32(World.Config2+(ulong)World.Key*8,0xfffffff9);
            Check.Eq(0,w.Set(-8,-2,-3));Check.Eq(7u,w.Peek32(World.SlotAddress));
            Check.Seq(new[]{World.R32(World.SlotAddress),"config",World.R32(World.Config+(ulong)World.Key*8),"config",World.R32(World.Config2+(ulong)World.Key*8),"log","diagnostic"},w.Trace);
            string expected="KPlayerTask::SetSaveVal(nNo=825 nFlag = -8, bNeedSync=-2 nAccessCode=-3) config access code=-7, mismatch";
            Check.Eq((3,expected),w.Logs.Single());Check.Eq((1,expected),w.Diagnostics.Single());w.NoExternalEffects();
        });
        Test("mismatch formatter invariant under non-English current culture",()=>
        {
            var prior=CultureInfo.CurrentCulture;try{CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("ar-SA");var w=new World(allowed:1);Check.Eq(0,w.Set(int.MinValue));Check.Yes(w.Logs.Single().Message.Contains("nFlag = -2147483648"));}finally{CultureInfo.CurrentCulture=prior;}
        });
        Test("mismatch logger failure prevents diagnostic and store",()=>
        {var w=new World(allowed:1){FailOn="log"};Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable log");Check.Eq(7u,w.Peek32(World.SlotAddress));Check.Eq(0,w.Diagnostics.Count);w.NoExternalEffects();});
        Test("mismatch diagnostic failure preserves old and prior log",()=>
        {var w=new World(allowed:1){FailOn="diagnostic"};Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable diagnostic");Check.Eq(7u,w.Peek32(World.SlotAddress));Check.Eq(1,w.Logs.Count);w.NoExternalEffects();});
        Test("missing old live storage fails before configuration",()=>
        {var w=new World();w.Remove(World.SlotAddress,4);Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable live byte");Check.Eq(0,w.ConfigCount);});
        Test("missing config provider fails before store",()=>
        {var w=new World(){FailOn="config"};Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable config");Check.Eq(7u,w.Peek32(World.SlotAddress));});
        Test("missing config contents never default access0",()=>
        {var w=new World();w.Remove(World.Config+(ulong)World.Key*8,4);Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable live byte");Check.Eq(7u,w.Peek32(World.SlotAddress));});
        Test("same-value write still stores missions and native sync",()=>
        {
            var w=new World();w.MissionAt(0);Check.Eq(1,w.Set(7));
            Check.Eq(1,w.Trace.Count(n=>n.StartsWith("w32:")));Check.Eq(1,w.MissionCalls.Count);Check.Eq(0,w.EventCalls.Count);Check.Eq(1,w.Sends.Count);
            Check.Eq((World.Mission+0x10,0x20001,World.Key,7,7),w.MissionCalls.Single());
        });
        Test("needSync0 still missions and link guard but no event or send",()=>
        {
            var w=new World();w.MissionAt(0);Check.Eq(1,w.Set(9,0));Check.Eq(1,w.MissionCalls.Count);Check.Eq(0,w.EventCalls.Count);Check.Eq(0,w.Sends.Count);
            Check.Yes(w.Trace.Contains(World.R32(World.Owner+0x2fc)));Check.Yes(!w.Trace.Contains(World.R64(World.Global+0x130b20)));
        });
        Test("all 36 mission slots dispatched in source order",()=>
        {
            var w=new World();for(int i=0;i<36;i++)w.MissionAt(i,i+1,100+i,World.Mission+(ulong)i*0x100);
            Check.Eq(1,w.Set(9,0));Check.Seq(Enumerable.Range(0,36),w.MapCalls.Select(c=>c.Slot));
            Check.Eq(36,w.MissionCalls.Count);for(int i=0;i<36;i++)Check.Eq((World.Mission+(ulong)i*0x100+0x10,0x20001,World.Key,9,7),w.MissionCalls[i]);
        });
        Test("nonpositive mapping skips record and resolver",()=>
        {
            var w=new World();w.Mappings[(World.Owner+0x410,0,0)]=-1;w.Mappings[(World.Owner+0x410,0,1)]=int.MinValue;
            Check.Eq(1,w.Set(9,0));Check.Eq(36,w.MapCalls.Count);Check.Eq(0,w.ResolveCalls.Count);Check.Eq(0,w.MissionCalls.Count);
        });
        Test("mapped record uses20 byte stride and signed positivity",()=>
        {
            foreach(int value in new[]{0,-1,int.MinValue})
            {var w=new World();w.Mappings[(World.Owner+0x410,0,0)]=37;ulong address=World.Owner+0x650+37*20;w.Put32(address,unchecked((uint)value));Check.Eq(0,w.Sut().MissionId76997c(World.Owner+0x3a8,0));Check.Seq(new[]{$"map:{World.Owner+0x410:x}:0:0",World.R32(address)},w.Trace);}
        });
        Test("positive mission record is freshly read twice",()=>
        {
            var w=new World();w.MissionAt(0);ulong address=World.Owner+0x650+20;int reads=0;
            w.Before=n=>{if(n==World.R32(address)&&++reads==2)w.Put32(address,unchecked((uint)-99));};
            Check.Eq(-99,w.Sut().MissionId76997c(World.Owner+0x3a8,0));Check.Eq(2,reads);
        });
        Test("fresh negative mission result skips resolver at top level",()=>
        {
            var w=new World();w.MissionAt(0);ulong address=World.Owner+0x650+20;int reads=0;
            w.Before=n=>{if(n==World.R32(address)&&++reads==2)w.Put32(address,0xffffffff);};
            Check.Eq(1,w.Set(9,0));Check.Eq(0,w.ResolveCalls.Count);Check.Eq(2,reads);
        });
        Test("null resolver skips current read and callback",()=>
        {var w=new World();w.MissionAt(0,mission:0);Check.Eq(1,w.Set(9,0));Check.Eq(1,w.ResolveCalls.Count);Check.Eq(0,w.MissionCalls.Count);Check.Eq(1,w.Trace.Count(n=>n==World.R32(World.SlotAddress)));});
        Test("mission callback mutations feed later current but preserve requested event packet",()=>
        {
            var w=new World();w.MissionAt(0,1,51);w.MissionAt(1,2,52);w.MissionHook=()=>w.Put32(World.SlotAddress,w.MissionCalls.Count==1?33u:77u);
            Check.Eq(1,w.Set(9));Check.Seq(new[]{9,33},w.MissionCalls.Select(c=>c.Current));Check.Yes(w.MissionCalls.All(c=>c.Old==7));
            Check.Eq(77u,w.Peek32(World.SlotAddress));Check.Eq(9,w.EventCalls.Single().Requested);Check.Eq(9,BinaryPrimitives.ReadInt32LittleEndian(w.Sends.Single().Packet.AsSpan(5)));
        });
        Test("resolver mutation precedes current capture",()=>
        {
            var w=new World();w.MissionAt(0);w.Before=n=>{if(n.StartsWith("resolve:"))w.Put32(World.SlotAddress,44);};
            Check.Eq(1,w.Set(9,0));Check.Eq(44,w.MissionCalls.Single().Current);
        });
        Test("current capture precedes checked collection accessor",()=>
        {
            var w=new World();w.MissionAt(0,mission:ulong.MaxValue);Check.Throws<OverflowException>(()=>w.Set(9,0));
            Check.Eq(2,w.Trace.Count(n=>n==World.R32(World.SlotAddress)));Check.Eq(9u,w.Peek32(World.SlotAddress));Check.Eq(0,w.MissionCalls.Count);
        });
        Test("owner reloaded before each slot across mission mutation",()=>
        {
            var w=new World();w.MissionAt(0);w.MissionAt(1,2,52,owner:World.Other);w.MissionHook=()=>w.Put64(World.OwnerAddress,World.Other);
            Check.Eq(1,w.Set(9,0));Check.Eq(World.Owner+0x410,w.MapCalls[0].ChildMap);Check.Yes(w.MapCalls.Skip(1).All(c=>c.ChildMap==World.Other+0x410));Check.Eq(2,w.MissionCalls.Count);
        });
        Test("owner becomes null during loop is not an added skip",()=>
        {
            var w=new World();w.MissionAt(0);w.MissionHook=()=>w.Put64(World.OwnerAddress,0);
            Check.Throws<InvalidOperationException>(()=>w.Set(9,0),"Unavailable mission mapping");Check.Eq((0x410UL,0,1),w.MapCalls.Last());Check.Eq(9u,w.Peek32(World.SlotAddress));
        });
        Test("global pool reread for every positive mission",()=>
        {
            var w=new World();w.MissionAt(0,1,51);w.MissionAt(1,2,52);ulong g2=World.Global+0x200000,p2=World.Pool+0x200000;
            w.Put64(g2+0x12a9f8,p2);w.Resolved[(p2,52)]=World.Mission+0x100;w.MissionHook=()=>w.Put64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot,g2);
            Check.Eq(1,w.Set(9,0));Check.Seq(new[]{World.Pool,p2},w.ResolveCalls.Select(c=>c.Pool));
        });
        Test("missing mission mapper is failure after committed write",()=>
        {var w=new World();w.Mappings.Remove((World.Owner+0x410,0,0));Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable mission mapping");Check.Eq(9u,w.Peek32(World.SlotAddress));w.NoExternalEffects();});
        Test("missing mapped record is failure not empty slot",()=>
        {var w=new World();w.Mappings[(World.Owner+0x410,0,0)]=1;Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable live byte");Check.Eq(9u,w.Peek32(World.SlotAddress));});
        Test("missing mission resolver is failure not null object",()=>
        {var w=new World();w.MissionAt(0);w.Resolved.Clear();Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable mission resolver");Check.Eq(9u,w.Peek32(World.SlotAddress));});
        Test("mission dispatch exception preserves store stops later slots event sender",()=>
        {var w=new World(){FailOn="mission"};w.MissionAt(0);Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable mission");Check.Eq(9u,w.Peek32(World.SlotAddress));Check.Eq(1,w.MapCalls.Count);w.NoExternalEffects();});
        Test("event owner capture before center getter",()=>
        {
            var w=new World();w.CenterHook=()=>w.Put64(World.OwnerAddress,World.Other);Check.Eq(1,w.Set());
            Check.Eq((World.Center,World.Owner,"sddd","event_player_taskvalue_change",World.Key,7,9),w.EventCalls.Single());
            Check.Eq(41,w.Sends.Single().Recipient);int center=w.Trace.IndexOf("center");Check.Eq(World.R64(World.OwnerAddress),w.Trace[center-1]);
        });
        Test("null owner still receives changed event but no mission or send",()=>
        {var w=new World(owner:0);Check.Eq(1,w.Set());Check.Eq(0,w.MapCalls.Count);Check.Eq(0UL,w.EventCalls.Single().Owner);Check.Eq(0,w.Sends.Count);});
        Test("same-value event omitted despite mission storage change",()=>
        {var w=new World();w.MissionAt(0);w.MissionHook=()=>w.Put32(World.SlotAddress,99);Check.Eq(1,w.Set(7));Check.Eq(0,w.EventCalls.Count);Check.Eq(7,BinaryPrimitives.ReadInt32LittleEndian(w.Sends.Single().Packet.AsSpan(5)));});
        Test("needSync negative is nonzero for event and send",()=>
        {var w=new World();Check.Eq(1,w.Set(9,int.MinValue));Check.Eq(1,w.EventCalls.Count);Check.Eq(1,w.Sends.Count);});
        Test("event getter unavailable preserves committed write",()=>
        {var w=new World(){FailOn="center"};Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable center");Check.Eq(9u,w.Peek32(World.SlotAddress));Check.Eq(0,w.EventCalls.Count);Check.Eq(0,w.Sends.Count);});
        Test("event dispatcher unavailable prevents sender",()=>
        {var w=new World(){FailOn="event"};Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable event");Check.Eq(9u,w.Peek32(World.SlotAddress));Check.Eq(0,w.Sends.Count);});
        Test("event mutation changes send guard live owner",()=>
        {var w=new World();w.EventHook=()=>w.Put64(World.OwnerAddress,0);Check.Eq(1,w.Set());Check.Eq(1,w.EventCalls.Count);Check.Eq(0,w.Sends.Count);});
        Test("negative signed link blocks sync but not event",()=>
        {foreach(int link in new[]{-1,int.MinValue}){var w=new World(link:link);Check.Eq(1,w.Set());Check.Eq(1,w.EventCalls.Count);Check.Eq(0,w.Sends.Count);}});
        Test("zero signed link is eligible and native9 bytes are exact",()=>
        {
            var w=new World(link:0);Check.Eq(1,w.Set(unchecked((int)0x89abcdef)));var s=w.Sends.Single();
            Check.Eq(World.Sender,s.Sender);Check.Eq(0,s.Recipient);Check.Seq(new byte[]{0x50,0x39,0x03,0,0,0xef,0xcd,0xab,0x89},s.Packet);
        });
        Test("send guard null and link use distinct owner reads",()=>
        {
            var w=new World();int reads=0;w.Before=n=>{if(n==World.R64(World.OwnerAddress)&&++reads==39){w.Put64(World.OwnerAddress,World.Other);w.Put32(World.Other+0x2fc,0xffffffff);}};
            // same-value: loop entry1 + iterations36 + null guard1 + link owner1
            Check.Eq(1,w.Set(7));Check.Eq(39,reads);Check.Eq(0,w.Sends.Count);Check.Yes(w.Trace.Contains(World.R32(World.Other+0x2fc)));
        });
        Test("needSync0 does not reorder or omit link owner loads",()=>
        {
            var w=new World();w.Remove(World.Owner+0x2fc,4);Check.Throws<InvalidOperationException>(()=>w.Set(9,0),"Unavailable live byte");Check.Eq(9u,w.Peek32(World.SlotAddress));Check.Eq(0,w.EventCalls.Count);
        });
        Test("sender captured before final owner and unguarded signed link",()=>
        {
            var w=new World();w.Before=n=>{if(n==World.R64(World.Global+0x130b20)){w.Put64(World.OwnerAddress,World.Other);w.Put32(World.Other+0x2fc,0xffffffff);}};
            Check.Eq(1,w.Set());Check.Eq(-1,w.Sends.Single().Recipient);
            int i=w.Trace.IndexOf(World.R64(World.Global+0x130b20));Check.Seq(new[]{World.R64(World.Global+0x130b20),World.R64(World.OwnerAddress),World.R32(World.Other+0x2fc),"send"},w.Trace.Skip(i));
        });
        Test("captured sender retained if final recipient read changes global sender",()=>
        {
            var w=new World();int reads=0;w.Before=n=>{if(n==World.R32(World.Owner+0x2fc)&&++reads==2)w.Put64(World.Global+0x130b20,0xdead);};
            Check.Eq(1,w.Set());Check.Eq(World.Sender,w.Sends.Single().Sender);Check.Eq(0xdeadUL,w.Peek64(World.Global+0x130b20));
        });
        Test("sender null final owner fails reached storage not silent skip",()=>
        {
            var w=new World();w.Before=n=>{if(n==World.R64(World.Global+0x130b20))w.Put64(World.OwnerAddress,0);};
            Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable live byte 2fc");Check.Eq(9u,w.Peek32(World.SlotAddress));Check.Eq(1,w.EventCalls.Count);Check.Eq(0,w.Sends.Count);
        });
        Test("unavailable captured native sender propagates after event",()=>
        {var w=new World();w.AvailableSenders.Clear();Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable sender");Check.Eq(9u,w.Peek32(World.SlotAddress));Check.Eq(1,w.EventCalls.Count);Check.Eq(0,w.Sends.Count);});
        Test("null sender pointer is unavailable not no-op success",()=>
        {var w=new World();w.Put64(World.Global+0x130b20,0);Check.Throws<InvalidOperationException>(()=>w.Set(),"Unavailable sender");Check.Eq(9u,w.Peek32(World.SlotAddress));});
        Test("return1 when permitted store reaches no optional effects",()=>
        {var w=new World(owner:0);Check.Eq(1,w.Set(9,0));Check.Eq(9u,w.Peek32(World.SlotAddress));w.NoExternalEffects();});
        Test("task owner field independent of save-queue timer owner",()=>
        {var w=new World(owner:0);w.Put64(World.Task+0x40010,World.Owner);Check.Eq(1,w.Set(9,0));Check.Eq(0,w.MapCalls.Count);Check.Yes(!w.Trace.Contains(World.R64(World.Task+0x40010)));});
        Test("checked invalid address does not synthesize memory",()=>
        {var w=new World();Check.Throws<OverflowException>(()=>w.Sut().GetSaveVal7e61e2(ulong.MaxValue,1));Check.Eq(0,w.Trace.Count);});
        Console.WriteLine($"RESULT {passed} passed, {failed} failed");return failed==0?0:1;
    }
}
