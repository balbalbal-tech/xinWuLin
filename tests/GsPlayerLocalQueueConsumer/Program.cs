using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerLocalQueueConsumer;

static class Program
{
    private static int passed, failed;
    static void Test(string name, Action body)
    {
        try { body(); passed++; Console.WriteLine("PASS " + name); }
        catch (Exception e) { failed++; Console.WriteLine("FAIL " + name + ": " + e.Message); }
    }
    public static void Eq<T>(T expected, T actual)
    { if (!EqualityComparer<T>.Default.Equals(expected, actual)) throw new Exception($"expected {expected}; actual {actual}"); }
    public static void Yes(bool condition, string message = "assertion failed")
    { if (!condition) throw new Exception(message); }
    static T Throws<T>(Action a) where T : Exception
    {
        try { a(); } catch (T e) { return e; }
        throw new Exception("expected " + typeof(T).Name);
    }
    static void Trace(Fixture f, params string[] expected) => Eq(string.Join("|", expected), string.Join("|", f.Trace));
    static void Detached(Recovered_KNode n) { Yes(n.ManagedOwner is null); Eq(0, n.Recovered_BothLinksAt4d47dc()); }
    static void Main()
    {
        Test("empty still First then both flag reads, no counter", () =>
        { var f = new Fixture(); f.Run(0); Trace(f, "First", "flags", "flags"); Eq(7u, f.Stamp); });
        Test("entry flag10 short-circuits flag40, even empty", () =>
        { var f = new Fixture { Flags = 0x10, Raw = 36 }; f.Run(0); Trace(f, "First", "flags", "global", "raw", "stamp"); });
        Test("entry flag40 gate at exact29 retains node", () =>
        { var f = new Fixture { Flags = 0x40, Raw = 36 }; f.Add("A", 0); f.Run(); Eq(1, f.Local.ManagedCount); Trace(f, "First", "flags", "flags", "global", "raw", "stamp"); });
        Test("entry exact30 logs then consumes", () =>
        { var f = new Fixture { Flags = 0x10, Raw = 37 }; f.Add("A", 0); f.Run(); Eq(0, f.Local.ManagedCount); Eq(37u, f.Stamp);
          Trace(f,"First","flags","global","raw","stamp","tag:A","flags","flags","timeout","tag:A","index","global","remove","First","global","raw","write:37"); });
        Test("unflagged ignores prior and never takes entry raw gate", () =>
        { var f = new Fixture { Raw = 0, Stamp = uint.MaxValue }; f.Add("A", 0); f.Run(); Eq(1, f.Count("raw")); Eq(0, f.Count("stamp")); Eq(0, f.Count("timeout")); Eq(0u,f.Stamp); });
        Test("flagged overdue empty has no tag diagnostic or timestamp", () =>
        { var f = new Fixture { Flags = 0x10, Raw = 1000 }; f.Run(); Trace(f,"First","flags","global","raw","stamp"); Eq(7u,f.Stamp); });
        foreach (var sample in new (uint Now, uint Prior, bool Consume)[] {
            (28, uint.MaxValue, false), (29, uint.MaxValue, true),
            (0x80000000, 0, false), (0, 1, false), (0x7fffffff, 0, true),
            (0, 0x80000001, true), (0xffffffff, 0x80000000, true) })
        {
            var s=sample;
            Test($"signed low32 gate {s.Now:x8}-{s.Prior:x8}", () =>
            { var f=new Fixture{Flags=0x10,Raw=s.Now,Stamp=s.Prior}; f.Add("A",0); f.Run(); Eq(s.Consume?0:1,f.Local.ManagedCount); });
        }
        Test("timeout captures tag then fresh40 then fresh10, preserves printf order", () =>
        { var f=new Fixture{Raw=100}; f.Add("A",0); f.FlagTape=new Queue<uint>(new uint[]{0x10,0x40,0}); f.Run();
          Eq((4,0x1363d28UL,0x1363d20UL,0x1363d1cUL,0),f.Diagnostic); Eq(3,f.Count("flags")); });
        Test("diagnostic mutation changes dispatch tag, not captured diagnostic", () =>
        { var f=new Fixture{Flags=0x10,Raw=100}; f.Add("A",0); f.On("timeout",()=>f.Tag("A",3)); f.Run();
          Eq(0,f.Diagnostic.Item5); Eq(0,f.Count("remove")); Yes(ReferenceEquals(f.Queue3,f.QNode.ManagedOwner)); });
        Test("diagnostic failure retains node and timestamp", () =>
        { var f=new Fixture{Flags=0x10,Raw=100}; f.Add("A",0); f.ThrowAt="timeout"; Throws<TestFault>(()=>f.Run()); Eq(1,f.Local.ManagedCount); Eq(7u,f.Stamp); Eq(1,f.Count("tag:A")); });
        Test("entry First precedes flags, first binding failure stops reads", () =>
        { var f=new Fixture{ThrowAt="First"}; Throws<TestFault>(()=>f.Run()); Trace(f,"First"); });
        Test("entry captured empty stays empty despite flags callback insertion", () =>
        { var f=new Fixture(); f.Tag("A",0); f.On("flags",()=>{if(f.Count("flags")==1)f.Local.Recovered_AppendAt4d4810(f.A);}); f.Run(); Eq(1,f.Local.ManagedCount); Eq(0,f.Count("tag:A")); Eq(7u,f.Stamp); });
        Test("entry captured node survives flags callback head replacement", () =>
        { var f=new Fixture(); f.Add("A",0); f.Tag("B",0); f.On("flags",()=>{if(f.Count("flags")==1){f.A.Recovered_UnlinkAt4f2344();f.Local.Recovered_AppendAt4d4810(f.B);}}); f.Run();
          Eq("tag:A,tag:B",string.Join(",",f.Trace.Where(x=>x.StartsWith("tag:")))); Eq(2,f.Count("remove")); });
        Test("flagged entry raw failure leaves captured node and prior stamp intact", () =>
        { var f=new Fixture{Flags=0x10,ThrowAt="raw"}; f.Add("A",0); Throws<TestFault>(()=>f.Run()); Eq(1,f.Local.ManagedCount); Eq(7u,f.Stamp); Eq(0,f.Count("tag:A")); });
        Test("flagged entry gate not repeated after callback resets raw difference", () =>
        { var f=new Fixture{Flags=0x10,Raw=100}; f.Add("A",0); f.Add("B",0); f.On("remove",()=>f.Raw=7); f.Run(); Eq(2,f.Count("remove")); Eq(1,f.Count("stamp")); Eq(1,f.Count("timeout")); });
        Test("tag0 unlinks before fresh signed index, ignores normal failure", () =>
        { var f=new Fixture{Index=uint.MaxValue,RemoveResult=0,Raw=123}; f.Add("A",0);
          f.On("index",()=>Detached(f.A)); f.Run(); Eq(-1,f.RemovedIndex); Eq(Fixture.G+0x28,f.RemoveThis);
          Trace(f,"First","flags","flags","tag:A","index","global","remove","First","global","raw","write:123"); });
        Test("tag2 reuses save wrapper, queues freshly resolved player node", () =>
        { var f=new Fixture(); f.Add("A",2); f.On("index",()=>Detached(f.A)); f.Run(); Detached(f.A); Yes(ReferenceEquals(f.Save,f.QNode.ManagedOwner)); Detached(f.PNode);
          Trace(f,"First","flags","flags","tag:A","index","global","global","playerPool","resolvePlayer:17","global","First","global","raw","write:100"); });
        Test("tag2 null PLAYER result still completes timestamp", () =>
        { var f=new Fixture{PlayerResult=0}; f.Add("A",2); f.Run(); Eq(0,f.Save.ManagedCount); Eq(100u,f.Stamp); });
        Test("tag2 linked resolved node uses existing diagnostic and ignores return0", () =>
        { var f=new Fixture(); f.Add("A",2); f.Queue1.Recovered_AppendAt4d4810(f.QNode); f.Run(); Eq(1,f.Count("saveDiagnostic")); Eq(100u,f.Stamp); Yes(ReferenceEquals(f.Queue1,f.QNode.ManagedOwner)); });
        foreach(int tag in new[]{1,3})
        {
            int t=tag;
            Test($"tag{t} exact NPC routing and effects order", () =>
            { var f=new Fixture(); f.Add("A",t); f.On("npcIndex",()=>Detached(f.A)); f.Run();
              Yes(ReferenceEquals(t==1?f.Queue1:f.Queue3,f.QNode.ManagedOwner)); Eq(0,f.Save.ManagedCount);
              Eq((Fixture.Npc,0x200u,1),f.NpcEffect); Eq((Fixture.P,0x10u,1),f.PlayerEffect); Eq((Fixture.P,1),f.ApplyEffect);
              Trace(f,"First","flags","flags","tag:A","npcIndex","global","npcPool","resolveNpc:23","index","global","global","playerPool","resolvePlayer:17","global","npcEffect","playerEffect","apply","First","global","raw","write:100"); });
            Test($"tag{t} null NPC skips player index and helper effects", () =>
            { var f=new Fixture{NpcResult=0,NpcIndex=uint.MaxValue}; f.Add("A",t); f.Run(); Eq(1,f.Count("resolveNpc:-1")); Eq(0,f.Count("index")); Eq(0,f.Count("playerPool")); Eq(0,f.Count("npcEffect")); Eq(100u,f.Stamp); });
            Test($"tag{t} null PLAYER result suppresses effects but completes", () =>
            { var f=new Fixture{PlayerResult=0}; f.Add("A",t); f.Run(); Eq(0,f.Count("npcEffect")); Eq(100u,f.Stamp); });
            Test($"tag{t} linked resolved node suppresses effects without relinking", () =>
            { var f=new Fixture(); f.Add("A",t); f.Save.Recovered_AppendAt4d4810(f.QNode); f.Run(); Eq(0,f.Count("npcEffect")); Eq(0,f.Count("saveDiagnostic")); Yes(ReferenceEquals(f.Save,f.QNode.ManagedOwner)); Eq(100u,f.Stamp); });
            Test($"tag{t} preserves saved NPC and original Player across pool mutation", () =>
            { var f=new Fixture(); f.Add("A",t); f.On("resolvePlayer:17",()=>{ f.NpcResult=Fixture.OtherNpc; f.NpcIndex=99; }); f.Run(); Eq(Fixture.Npc,f.NpcEffect.Item1); Eq(Fixture.P,f.PlayerEffect.Item1); Eq(1,f.Count("resolveNpc:23")); });
            Test($"tag{t} fresh Player index after NPC callback", () =>
            { var f=new Fixture(); f.Add("A",t); f.On("resolveNpc:23",()=>f.Index=uint.MaxValue); f.Run(); Eq(1,f.Count("resolvePlayer:-1")); });
            Test($"tag{t} wrapper fresh global queue after PLAYER lookup", () =>
            { var f=new Fixture(); f.Add("A",t); f.On("resolvePlayer:17",()=>f.Global=Fixture.H); f.Run(); Yes(ReferenceEquals(t==1?f.OtherQueue1:f.OtherQueue3,f.QNode.ManagedOwner)); Eq(777u,f.Stamp); });
        }
        Test("thin wrappers ignore unusedThis and do not invent range rejection", () =>
        { var f=new Fixture(); Eq(1,f.Consumer.AttemptQueue4cd056(ulong.MaxValue,-10)); Yes(ReferenceEquals(f.Queue1,f.QNode.ManagedOwner));
          f.QNode.Recovered_UnlinkAt4f2344(); Eq(1,f.Consumer.AttemptQueue4cd0e0(0,int.MaxValue)); Yes(ReferenceEquals(f.Queue3,f.QNode.ManagedOwner)); });
        Test("thin wrapper null result reads neither node nor destination", () =>
        { var f=new Fixture{PlayerResult=0}; Eq(0,f.Consumer.AttemptQueue4cd056(0,1)); Trace(f,"global","playerPool","resolvePlayer:1"); });
        Test("resolved node may equal dequeued node without premature membership failure", () =>
        { var f=new Fixture{PlayerResult=Fixture.P}; f.AddPlayerNode(3); f.Run(); Yes(ReferenceEquals(f.Queue3,f.PNode.ManagedOwner)); Eq(100u,f.Stamp); });
        Test("all four branches use fresh First and fresh counter per completion", () =>
        { var f=new Fixture(); f.Add("A",0); f.Add("B",2); f.Add("C",1); f.AddPlayerNode(3); f.PlayerResult=0;
          f.RawTape=new Queue<uint>(new uint[]{1,2,3,4}); f.Run(); Eq(0,f.Local.ManagedCount); Eq(5,f.Count("First")); Eq("1,2,3,4",string.Join(",",f.Writes)); Eq(0,f.Count("stamp")); });
        Test("entry gate never repeats after effects set flag10", () =>
        { var f=new Fixture{Raw=1,Stamp=0}; f.Add("A",1); f.Add("B",0); f.Run(); Eq(1,f.Count("remove")); Eq(2,f.Count("flags")); Eq(2,f.Writes.Count); });
        Test("callback inserts new head and removes old next before fresh First", () =>
        { var f=new Fixture(); f.Add("A",0); f.Add("B",0); f.Tag("C",2);
          f.On("remove",()=>{ f.B.Recovered_UnlinkAt4f2344(); f.Local.HeadAt00.Recovered_InsertAfterAtF5e1ee(f.C); });
          f.Run(); Eq(1,f.Count("tag:A")); Eq(0,f.Count("tag:B")); Eq(1,f.Count("tag:C")); Yes(ReferenceEquals(f.Save,f.QNode.ManagedOwner)); });
        Test("callback reorder uses fresh head, no saved Next or snapshot", () =>
        { var f=new Fixture(); f.Add("A",0); f.Add("B",0); f.Add("C",0);
          f.On("remove",()=>{ if(f.Count("remove")==1){f.C.Recovered_UnlinkAt4f2344();f.Local.HeadAt00.Recovered_InsertAfterAtF5e1ee(f.C);} }); f.Run();
          Eq("tag:A,tag:C,tag:B",string.Join(",",f.Trace.Where(x=>x.StartsWith("tag:")))); });
        Test("same node reinsertion is visible and NEW explicit budget preserves prefix", () =>
        { var f=new Fixture(); f.Add("A",0); f.On("remove",()=>f.Local.Recovered_AppendAt4d4810(f.A));
          var e=Throws<New_PlayerEventIterationBudgetException>(()=>f.Run(3)); Eq(3,e.CompletedIterations); Eq(3,e.IterationBudget);
          Eq(3,f.Count("remove")); Eq(3,f.Writes.Count); Eq(1,f.Local.ManagedCount); Eq(4,f.Count("First")); });
        Test("budget exact exhaustion on empty returns normally", () =>
        { var f=new Fixture(); f.Add("A",0); f.Run(1); Eq(0,f.Local.ManagedCount); Eq(1,f.Writes.Count); });
        Test("budget zero retains first node after source entry reads", () =>
        { var f=new Fixture(); f.Add("A",0); Throws<New_PlayerEventIterationBudgetException>(()=>f.Run(0)); Trace(f,"First","flags","flags"); Eq(1,f.Local.ManagedCount); Eq(7u,f.Stamp); });
        Test("negative budget is explicitly NEW input rejection", () =>
        { var f=new Fixture(); Throws<ArgumentOutOfRangeException>(()=>f.Run(-1)); Eq(0,f.Trace.Count); });
        Test("budget partial prefix retains second node with first timestamp", () =>
        { var f=new Fixture(); f.Add("A",0); f.Add("B",0); Throws<New_PlayerEventIterationBudgetException>(()=>f.Run(1)); Detached(f.A); Yes(ReferenceEquals(f.Local,f.B.ManagedOwner)); Eq(100u,f.Stamp); Eq(0,f.Count("tag:B")); });
        foreach(int tag in new[]{-1,4,int.MinValue,int.MaxValue})
        {
            int t=tag;
            Test($"NEW unsupported tag {t} retains node without First or timestamp", () =>
            { var f=new Fixture(); f.Add("A",t); var e=Throws<New_UnsupportedPlayerEventException>(()=>f.Run()); Eq(t,e.EventTag); Eq(Fixture.AAddress,e.NodeAddress);
              Eq(1,f.Local.ManagedCount); Eq(1,f.Count("First")); Eq(0,f.Count("raw")); Eq(7u,f.Stamp); });
        }
        Test("unknown after completed prefix does not undo first completion", () =>
        { var f=new Fixture(); f.Add("A",0); f.Add("B",9); Throws<New_UnsupportedPlayerEventException>(()=>f.Run()); Detached(f.A); Yes(ReferenceEquals(f.Local,f.B.ManagedOwner)); Eq(100u,f.Stamp); Eq(1,f.Writes.Count); });
        Test("unknown still obeys native early gate before NEW rejection", () =>
        { var f=new Fixture{Flags=0x10,Raw=7}; f.Add("A",9); f.Run(); Eq(0,f.Count("tag:A")); Eq(1,f.Local.ManagedCount); });
        Test("fresh First capture occurs before timestamp memory callbacks", () =>
        { var f=new Fixture(); f.Add("A",0); f.Add("B",0);
          f.On("raw",()=>{ if(f.Count("raw")==1)f.B.Recovered_UnlinkAt4f2344(); }); f.Run(); Eq(2,f.Count("remove")); Eq(2,f.Writes.Count); });
        Test("node appended by timestamp write is invisible after saved null First", () =>
        { var f=new Fixture(); f.Add("A",0); f.Tag("B",0); f.On("write:100",()=>f.Local.Recovered_AppendAt4d4810(f.B)); f.Run(); Eq(1,f.Local.ManagedCount); Eq(0,f.Count("tag:B")); });
        Test("completion raw sample occurs after fresh First binding callback", () =>
        { var f=new Fixture(); f.Add("A",0); f.On("First",()=>{ if(f.Count("First")==2)f.Raw=345; }); f.Run(); Eq(345u,f.Stamp); });
        Test("fresh First binding failure leaves unlink and callback committed, old stamp", () =>
        { var f=new Fixture(); f.Add("A",0); f.On("First",()=>{if(f.Count("First")==2)throw new TestFault();}); Throws<TestFault>(()=>f.Run()); Detached(f.A); Eq(1,f.Count("remove")); Eq(7u,f.Stamp); Eq(0,f.Count("raw")); });
        Test("stable queue identity replacement is NEW binding error after committed prefix", () =>
        { var f=new Fixture(); f.Add("A",0); f.On("remove",()=>f.ReturnWrongList=true); var e=Throws<InvalidOperationException>(()=>f.Run()); Yes(e.Message.StartsWith("NEW")); Detached(f.A); Eq(7u,f.Stamp); Eq(0,f.Count("raw")); });
        foreach(string phase in new[]{"index","remove","global","raw","write:100"})
        {
            string p=phase;
            Test($"tag0 reached {p} failure preserves correct prefix", () =>
            { var f=new Fixture{ThrowAt=p}; f.Add("A",0); Throws<TestFault>(()=>f.Run()); Detached(f.A); Eq(7u,f.Stamp); Eq(0,f.Writes.Count);
              if(p is "raw" or "write:100")Eq(1,f.Count("remove")); });
        }
        foreach(string phase in new[]{"npcIndex","npcPool","resolveNpc:23","index","playerPool","resolvePlayer:17","npcEffect","playerEffect","apply"})
        {
            string p=phase;
            Test($"tag1 reached {p} failure preserves exact committed effects", () =>
            { var f=new Fixture{ThrowAt=p}; f.Add("A",1); Throws<TestFault>(()=>f.Run()); Detached(f.A); Eq(7u,f.Stamp);
              bool inserted=p is "npcEffect" or "playerEffect" or "apply";
              Eq(inserted,ReferenceEquals(f.Queue1,f.QNode.ManagedOwner));
              Eq(p is "playerEffect" or "apply",f.NpcEffectApplied); Eq(p=="apply",f.PlayerEffectApplied); Eq(false,f.ApplyEffectApplied); });
        }
        Test("save append capacity failure is NEW, dequeued node stays detached", () =>
        { var f=new Fixture(saveCapacity:0); f.Add("A",2); Throws<InvalidOperationException>(()=>f.Run()); Detached(f.A); Detached(f.QNode); Eq(7u,f.Stamp); Eq(1,f.Count("First")); });
        Test("distinct queue append failure does not perform effects or rollback", () =>
        { var f=new Fixture(queue1Capacity:0); f.Add("A",1); Throws<InvalidOperationException>(()=>f.Run()); Detached(f.A); Detached(f.QNode); Eq(0,f.Count("npcEffect")); Eq(7u,f.Stamp); });
        Test("save failure after one success preserves first raw write", () =>
        { var f=new Fixture(saveCapacity:0); f.Add("A",0); f.Add("B",2); Throws<InvalidOperationException>(()=>f.Run()); Detached(f.A); Detached(f.B); Eq(100u,f.Stamp); Eq(1,f.Writes.Count); });
        Test("unmapped payload fails at reached tag before unlink", () =>
        { var f=new Fixture(omitA:true); f.Add("A",0); Throws<InvalidOperationException>(()=>f.Run()); Eq(1,f.Local.ManagedCount); Eq(7u,f.Stamp); });
        Test("missing resolved node mapping fails after dequeue, not false success", () =>
        { var f=new Fixture{PlayerResult=0xeeee0000}; f.Add("A",3); Throws<InvalidOperationException>(()=>f.Run()); Detached(f.A); Eq(7u,f.Stamp); Eq(0,f.Count("npcEffect")); });
        Test("payload mappings reject duplicate identity or mismatched source address", () =>
        { var f=new Fixture(); Throws<ArgumentException>(()=>new New_PlayerEventPayloads(f.Objects,new[]{KeyValuePair.Create(Fixture.AAddress,f.A),KeyValuePair.Create(Fixture.AAddress,f.A)}));
          Throws<ArgumentException>(()=>new New_PlayerEventPayloads(f.Objects,new[]{KeyValuePair.Create(Fixture.AAddress,f.B)})); });
        Test("payload mapping must share same queue identity domain", () =>
        { var f=new Fixture(); var g=new Fixture(); Throws<ArgumentException>(()=>new Recovered_PlayerLocalQueueConsumer(f,f,f.Objects,g.Payloads)); });
        Console.WriteLine($"RESULT {passed} passed, {failed} failed");
        Environment.ExitCode = failed == 0 ? 0 : 1;
    }
}

sealed class TestFault : Exception { public TestFault():base("intentional reached-boundary failure"){} }

sealed class Fixture : IExternal_PlayerCallbackMemory, IExternal_PlayerLocalQueueBoundaries
{
    public const ulong P=0x10000000,Q=0x20000000,G=0x30000000,H=0x40000000;
    public const ulong AAddress=0x50000000,BAddress=0x50000100,CAddress=0x50000200;
    public const ulong PlayerPool=0x60000000,NpcPool=0x70000000,Npc=0x80000000,OtherNpc=0x80001000;
    public readonly Recovered_KNode A=Recovered_KNode.Recovered_ConstructAt4b9cc6(),B=Recovered_KNode.Recovered_ConstructAt4b9cc6(),C=Recovered_KNode.Recovered_ConstructAt4b9cc6();
    public readonly Recovered_KNode PNode=Recovered_KNode.Recovered_ConstructAt4b9cc6(),QNode=Recovered_KNode.Recovered_ConstructAt4b9cc6();
    public readonly Recovered_DualSentinelList Local=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
    public readonly Recovered_DualSentinelList Save,Queue1,Queue3=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
    public readonly Recovered_DualSentinelList OtherSave=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(),OtherQueue1=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(),OtherQueue3=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
    public readonly New_PlayerQueueObjects Objects; public readonly New_PlayerEventPayloads Payloads; public readonly Recovered_PlayerLocalQueueConsumer Consumer;
    public readonly List<string> Trace=new(); public readonly List<uint> Writes=new();
    public uint Flags,Raw=100,Stamp=7,Index=17,NpcIndex=23;
    public ulong Global=G,PlayerResult=Q,NpcResult=Npc;
    public int RemoveResult=1,RemovedIndex; public ulong RemoveThis;
    public string? ThrowAt; public bool ReturnWrongList,NpcEffectApplied,PlayerEffectApplied,ApplyEffectApplied;
    public Queue<uint>? FlagTape,RawTape;
    public (int,ulong,ulong,ulong,int) Diagnostic;
    public (ulong,uint,int) NpcEffect,PlayerEffect;
    public (ulong,int) ApplyEffect;
    private readonly Dictionary<string,Action> actions=new();
    private readonly Dictionary<ulong,uint> tags=new();
    public Fixture(int saveCapacity=16,int queue1Capacity=16,bool omitA=false)
    {
        Save=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(saveCapacity); Queue1=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(queue1Capacity);
        var nodes=new[]{KeyValuePair.Create(AAddress,A),KeyValuePair.Create(BAddress,B),KeyValuePair.Create(CAddress,C),KeyValuePair.Create(P+0x5fa0,PNode),KeyValuePair.Create(Q+0x5fa0,QNode)};
        var lists=new[]{KeyValuePair.Create(P+0x5f70,Local),KeyValuePair.Create(G+0x130a38,Save),KeyValuePair.Create(G+0x130ac0,Queue1),KeyValuePair.Create(G+0x130af0,Queue3),
            KeyValuePair.Create(H+0x130a38,OtherSave),KeyValuePair.Create(H+0x130ac0,OtherQueue1),KeyValuePair.Create(H+0x130af0,OtherQueue3)};
        Objects=new New_PlayerQueueObjects(nodes,lists); Payloads=new New_PlayerEventPayloads(Objects,omitA?nodes.Skip(1):nodes);
        Consumer=new Recovered_PlayerLocalQueueConsumer(this,this,Objects,Payloads);
    }
    public void Run(int budget=100)=>Consumer.Run4e72c0(P,budget);
    public int Count(string name)=>Trace.Count(x=>x==name);
    public void On(string name,Action callback)=>actions[name]=callback;
    private void Emit(string name){Trace.Add(name); if(ThrowAt==name)throw new TestFault(); if(actions.TryGetValue(name,out var callback))callback();}
    public void Tag(string name,int tag)=>tags[Address(name)+0x24]=unchecked((uint)tag);
    public void Add(string name,int tag){Tag(name,tag); Local.Recovered_AppendAt4d4810(Node(name));}
    public void AddPlayerNode(int tag){tags[P+0x5fc4]=unchecked((uint)tag);Local.Recovered_AppendAt4d4810(PNode);}
    private ulong Address(string name)=>name switch{"A"=>AAddress,"B"=>BAddress,"C"=>CAddress,_=>throw new Exception("bad fixture name")};
    private Recovered_KNode Node(string name)=>name switch{"A"=>A,"B"=>B,"C"=>C,_=>throw new Exception("bad fixture node")};
    public uint Read32(ulong address)
    {
        if(address==P+0x8720c){Emit("flags");return FlagTape?.Dequeue()??Flags;}
        if(address==G+0x24||address==H+0x24){Emit("raw");return RawTape?.Dequeue()??(address==H+0x24?777:Raw);}
        if(address==P+0x5fc8){Emit("stamp");return Stamp;}
        if(address==P+0x0c){Emit("index");return Index;}
        if(address==P+0x178){Emit("npcIndex");return NpcIndex;}
        if(address==Q+0x178){Emit("resolvedNpcIndex");return 0;}
        string? name=address switch{AAddress+0x24=>"A",BAddress+0x24=>"B",CAddress+0x24=>"C",P+0x5fc4=>"P",Q+0x5fc4=>"Q",_=>null};
        if(name is not null){Emit("tag:"+name);return tags[address];}
        throw new InvalidOperationException("unavailable DWORD "+address.ToString("x"));
    }
    public ulong Read64(ulong address)
    {
        if(address==Recovered_PlayerLocalQueueConsumer.GlobalVariableGot){Emit("global");return Global;}
        if(address==G+0x12a9e0||address==H+0x12a9e0){Emit("playerPool");return PlayerPool;}
        if(address==G+0x12a9e8||address==H+0x12a9e8){Emit("npcPool");return NpcPool;}
        throw new InvalidOperationException("unavailable QWORD "+address.ToString("x"));
    }
    public void Write32(ulong address,uint value)
    { Program.Eq(P+0x5fc8,address);Emit("write:"+value);Stamp=value;Writes.Add(value); }
    public Recovered_DualSentinelList ResolveLocalQueue5f70(ulong address)
    {Program.Eq(P+0x5f70,address);Emit("First");return ReturnWrongList?OtherSave:Local;}
    public ulong ResolvePlayer4d4f3c(ulong pool,int index)
    {Program.Eq(PlayerPool,pool);Emit("resolvePlayer:"+index);return PlayerResult;}
    public ulong ResolveNpc4bb42e(ulong pool,int index)
    {Program.Eq(NpcPool,pool);Emit("resolveNpc:"+index);return NpcResult;}
    public int PrepareRemovePlayer4cbb50(ulong sourceThis,int index)
    {Emit("remove");RemovedIndex=index;RemoveThis=sourceThis;return RemoveResult;}
    public void SetNpcFlag5a9398(ulong npc,uint mask,int enabled)
    {Emit("npcEffect");NpcEffect=(npc,mask,enabled);NpcEffectApplied=true;}
    public void SetPlayerFlag4dcea8(ulong player,uint mask,int enabled)
    {Emit("playerEffect");PlayerEffect=(player,mask,enabled);PlayerEffectApplied=true;Flags|=mask;}
    public void ApplyPlayer4e3538(ulong player,int value)
    {Emit("apply");ApplyEffect=(player,value);ApplyEffectApplied=true;}
    public void LogDataEventTimeoutF6029c(int level,ulong format,ulong exchanging,ulong quitting,int tag)
    {Emit("timeout");Diagnostic=(level,format,exchanging,quitting,tag);}
    public void LogF6029c(int level,ulong format,ulong playerString,ulong npcString)
    {Program.Eq(4,level);Program.Eq(0x1361c32UL,format);Program.Eq(Q+0x380,playerString);Program.Eq(0x1361c30UL,npcString);Emit("saveDiagnostic");}
}
