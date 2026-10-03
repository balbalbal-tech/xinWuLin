using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.IntrusiveLists;

internal static class Program
{
    private static long assertions;
    private static JsonDocument evidence=null!;
    private static void Check(bool x,string message){assertions++;if(!x)throw new Exception(message);}
    private static void Throws<T>(Action run) where T:Exception{try{run();}catch(T){assertions++;return;}throw new Exception("Expected "+typeof(T).Name);}
    private static Recovered_AttributeConstruction Fresh()=>Recovered_AttributeConstruction.Recovered_ConstructAt60633c();
    private static void Main()
    {
        using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"attribute-construction-contract.json")));evidence=d;
        var tests=new(string,Action)[]{("Closed normal ELF contract",Evidence),("26 child construction order",Order),("17 independent tree headers",Trees),
        ("Four exact null vector headers",Vectors),("Distinct circular header identities",Rings),("Separate event and attribute owners",Event),
        ("Same frozen dual-sentinel implementation",Lists),("Root fill bounds and unknown scalar gaps",Scalars),("All 484 unwritten bytes in bounded prefix",UnknownMap),
        ("Owned snapshots and read-only member maps",Ownership),("Scalar and typed-child access guards",Bounds),
        ("Concrete child mutation stays local",LocalMutation),("No cleanup or pool completion facade",NoBroadCompletion),("Repeated fresh-state oracle",Repeated)};
        foreach(var(n,run)in tests){run();Console.WriteLine("PASS "+n);}Console.WriteLine($"PASS {tests.Length}/{tests.Length}; {assertions} assertions");
    }
    private static void Evidence()
    {
        var r=evidence.RootElement;Check(r.GetProperty("elfSha256").GetString()=="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf","pin");
        Check(r.GetProperty("normalPathArtifact").GetProperty("functions").GetInt32()==80,"80 functions");Check(r.GetProperty("normalPathArtifact").GetProperty("callInstructions").GetInt32()==93,"93 calls");
        Check(r.GetProperty("constructor").GetProperty("allNormalCalleesClosed").GetBoolean(),"closed normal graph");
        Check(!r.GetProperty("constructor").GetProperty("nativeSizeofClaimed").GetBoolean(),"bounded representation");
        foreach(var p in r.GetProperty("boundaries").EnumerateObject())Check(!p.Value.GetBoolean(),p.Name);
    }
    private static void Order()
    {
        var s=Fresh();var steps=s.Recovered_CopyConstructionOrder();var expected=evidence.RootElement.GetProperty("children");Check(steps.Length==26,"26 children");
        for(int i=0;i<26;i++){Check(steps[i].Offset==expected[i].GetProperty("offset").GetInt32(),"offset");Check(steps[i].SourceConstructorEntry==expected[i].GetProperty("entry").GetInt32(),"source entry");Check(steps[i].RepresentedExtent==expected[i].GetProperty("extent").GetInt32(),"extent");}
        Check(s.Trees.Count==17 && s.Vectors.Count==4 && s.IntrusiveLists.Count==3,"member counts");
    }
    private static void CheckTree(Recovered_FreshTreeHeader t)
    {
        Check(t.DwordAt08==0 && t.RootAt10 is null && t.CountAt28==0,"zero/root/count");Check(ReferenceEquals(t.LeftAt18,t.HeaderAt08),"left self");Check(ReferenceEquals(t.RightAt20,t.HeaderAt08),"right self");
        Check(t.Recovered_CopyUnwrittenPrefix00To07().All(x=>x is null),"prefix unknown");Check(t.Recovered_CopyUnwrittenPadding0cTo0f().All(x=>x is null),"padding unknown");
    }
    private static void Trees()
    {
        var a=Fresh();var b=Fresh();var sentinels=new HashSet<object>(ReferenceEqualityComparer.Instance);
        foreach(var(o,t)in a.Trees){CheckTree(t);Check(sentinels.Add(t.HeaderAt08),"own sentinel");Check(!ReferenceEquals(t.HeaderAt08,b.Trees[o].HeaderAt08),"not shared between instances");}
    }
    private static void Vectors()
    {
        var s=Fresh();foreach(var(o,v)in s.Vectors){Check(v.PointerAt00 is null && v.PointerAt08 is null && v.PointerAt10 is null,"null pointer words");Check(v.SourceConstructorEntry==(o==0x8e8?0x616976:0x4f501a),"source variant");}
    }
    private static void Rings()
    {
        var s=Fresh();var a=s.CircularHeaderAt890;var b=s.EventChildAtA70.HeaderAt00;
        Check(ReferenceEquals(a.LinkAt00,a.Sentinel) && ReferenceEquals(a.LinkAt08,a.Sentinel),"attribute ring self");
        Check(ReferenceEquals(b.LinkAt00,b.Sentinel) && ReferenceEquals(b.LinkAt08,b.Sentinel),"event ring self");
        Check(!ReferenceEquals(a.Sentinel,b.Sentinel),"distinct circular heads");Check(a.SourceConstructorEntry==0x4bfcc6 && b.SourceConstructorEntry==0xb1e950,"distinct entries");
    }
    private static void Event()
    {
        var s=Fresh();Check(s.OwnerAtA90IsKnown && s.OwnerAtA90 is null,"root owner known null");
        Check(s.EventChildAtA70.OwnerAt10IsKnown && s.EventChildAtA70.OwnerAt10 is null && s.EventChildAtA70.DwordAt18==0,"event owner/raw DWORD");
        Check(s.EventChildAtA70.Recovered_CopyUnwrittenPadding1cTo1f().Length==4 && s.EventChildAtA70.Recovered_CopyUnwrittenPadding1cTo1f().All(x=>x is null),"event padding unknown");
    }
    private static void Lists()
    {
        var s=Fresh();var nodes=new HashSet<object>(ReferenceEqualityComparer.Instance);
        foreach(var(o,l)in s.IntrusiveLists)
        {
            Check(o is 0xa98 or 0xac8 or 0xb58,"source list offsets");Check(l.Recovered_FirstAt4f23a8() is null && l.ManagedIsEmpty,"fresh query empty");
            Check(l.HeadAt00.SourceVirtualType=="KNode" && l.TailAt18.SourceVirtualType=="KNode","symbol type");
            Check(ReferenceEquals(l.HeadAt00.LinkAt08,l.TailAt18) && ReferenceEquals(l.TailAt18.LinkAt10,l.HeadAt00),"inner links");
            Check(l.HeadAt00.LinkAt10 is null && l.TailAt18.LinkAt08 is null,"outer links null");Check(nodes.Add(l.HeadAt00) && nodes.Add(l.TailAt18),"independent nodes");
        }
    }
    private static void Scalars()
    {
        var s=Fresh();var observations=s.Recovered_CopyScalarObservations();Check(observations.Length==2280,"non-container count");Check(observations.Count(x=>x.Value.HasValue)==2004,"known numeric fill plus owner");
        for(int i=0;i<0x7cc;i++)Check(s.Recovered_ReadUncontainedByte(i)==0,"numeric zero-fill exact");
        for(int i=0x7cc;i<0x7d0;i++)Check(s.Recovered_ReadUncontainedByte(i) is null,"boundary gap unknown");
        for(int i=0xa90;i<0xa98;i++)Check(s.Recovered_ReadUncontainedByte(i)==0,"root null QWORD");
        foreach(int o in new[]{0x9c0,0x9c8,0xa60,0xa6f,0xb28,0xb54,0xc18,0xcd4})Check(s.Recovered_ReadUncontainedByte(o) is null,"later-reset field still unknown");
        Check(s.Recovered_ReadUncontainedByte(0x2f8)==0,"constructor zero, not later reset10");
    }
    private static void UnknownMap()
    {
        var s=Fresh();var actual=s.Recovered_CopyScalarObservations().Where(x=>x.Value is null).Select(x=>x.Offset).ToHashSet();
        foreach(var(o,t)in s.Trees)
        {
            for(int j=0;j<8;j++){Check(t.Recovered_CopyUnwrittenPrefix00To07()[j] is null,"tree prefix unknown");actual.Add(o+j);}
            for(int j=0;j<4;j++){Check(t.Recovered_CopyUnwrittenPadding0cTo0f()[j] is null,"tree padding unknown");actual.Add(o+12+j);}
        }
        for(int j=0;j<4;j++){Check(s.EventChildAtA70.Recovered_CopyUnwrittenPadding1cTo1f()[j] is null,"event pad");actual.Add(0xa70+0x1c+j);}
        var expected=evidence.RootElement.GetProperty("preservationProof").GetProperty("unknownByteOffsets").EnumerateArray().Select(x=>x.GetInt32()).ToHashSet();
        Check(actual.Count==484 && actual.SetEquals(expected),"every unknown byte agrees with source write union in represented prefix");
        Check(actual.All(x=>x>=0 && x<Recovered_AttributeConstruction.RepresentedExtent),"no native sizeof assumption");
    }
    private static void Ownership()
    {
        var s=Fresh();var order=s.Recovered_CopyConstructionOrder();order[0]=default;Check(s.Recovered_CopyConstructionOrder()[0].Offset==0x7d0,"order owned");
        var bytes=s.Recovered_CopyScalarObservations();bytes[0]=new(0,91);Check(s.Recovered_ReadUncontainedByte(0)==0,"scalar owned");
        var pad=s.EventChildAtA70.Recovered_CopyUnwrittenPadding1cTo1f();pad[0]=255;Check(s.EventChildAtA70.Recovered_CopyUnwrittenPadding1cTo1f()[0] is null,"event padding owned");
        Throws<NotSupportedException>(()=>((IDictionary<int,Recovered_FreshTreeHeader>)s.Trees).Add(1,s.Trees[0x7d0]));
    }
    private static void Bounds()
    {
        var s=Fresh();foreach(int o in new[]{-1,int.MinValue,0xd38,int.MaxValue})Throws<ArgumentOutOfRangeException>(()=>s.Recovered_ReadUncontainedByte(o));
        foreach(var x in s.Recovered_CopyConstructionOrder())for(int j=0;j<x.RepresentedExtent;j++)Throws<ArgumentException>(()=>s.Recovered_ReadUncontainedByte(x.Offset+j));
    }
    private static void LocalMutation()
    {
        var s=Fresh();var scalar=s.Recovered_CopyScalarObservations();var node=Recovered_KNode.Recovered_ConstructAt4b9cc6();s.IntrusiveLists[0xac8].Recovered_AppendAt4d4810(node);
        Check(ReferenceEquals(node,s.IntrusiveLists[0xac8].Recovered_FirstAt4f23a8()),"real held list state");
        Check(s.IntrusiveLists[0xa98].ManagedIsEmpty && s.IntrusiveLists[0xb58].ManagedIsEmpty,"other lists unaffected");
        Check(s.Recovered_CopyScalarObservations().SequenceEqual(scalar),"scalar state unaffected");node.Recovered_UnlinkAt4f2344();Check(s.IntrusiveLists[0xac8].ManagedIsEmpty,"reused component unlink only");
    }
    private static void NoBroadCompletion()
    {
        var methods=typeof(Recovered_AttributeConstruction).GetMethods();Check(!methods.Any(m=>m.Name.Contains("Reset") || m.Name.Contains("Npc") || m.Name.Contains("Materialize")),"no full reset/actor/pool facade");
        Check(typeof(Recovered_AttributeConstruction).GetConstructors().Length==0,"fresh-only factory");
    }
    private static void Repeated()
    {
        var expected=Fresh().Recovered_CopyScalarObservations();object? old=null;
        for(int n=0;n<300;n++)
        {
            var s=Fresh();var actual=s.Recovered_CopyScalarObservations();for(int i=0;i<expected.Length;i++)Check(actual[i]==expected[i],"fresh scalar oracle");
            foreach(var t in s.Trees.Values)CheckTree(t);
            Check(!ReferenceEquals(old,s.Trees[0x7d0].HeaderAt08),"fresh identity each time");old=s.Trees[0x7d0].HeaderAt08;
            Check(s.IntrusiveLists.Values.All(l=>l.ManagedIsEmpty),"all lists remain fresh");
        }
    }
}
