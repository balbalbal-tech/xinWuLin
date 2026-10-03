using System.Buffers.Binary;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.IntrusiveLists;

internal static class Program
{
    private static long assertions;
    private static JsonDocument evidence = null!;
    private static void Check(bool b, string message) { assertions++; if (!b) throw new Exception(message); }
    private static void Throws<T>(Action a) where T:Exception { try { a(); } catch (T) { assertions++; return; } throw new Exception("Expected " + typeof(T).Name); }
    private static Recovered_FreshAttributeReset Fresh() => Recovered_FreshAttributeReset.Recovered_ConstructAt60633cThenResetAt606ee2();
    private static void Main()
    {
        using var d = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "attribute-fresh-reset-contract.json"))); evidence=d;
        var tests = new (string,Action)[] { ("Closed fresh-path ELF evidence", Evidence), ("Exact constructor then reset source order", Order),
            ("All scalar bytes against independent ELF write oracle", Scalars), ("Fill endpoints and override order", Endpoints),
            ("223 unknown bytes within bounded represented prefix", Unknowns), ("Original 26 child instances retained", Identity),
            ("Tree header clears preserve same sentinels and padding", Trees), ("Vector capacity and three sentinel lists preserved", Containers),
            ("Two separate known-null owners and event early return", Owners), ("Owned output arrays and guarded scalar reads", Ownership),
            ("No arbitrary-state reset or freshness-token API", Surface), ("Existing constructor boundary remains truthful", Historical),
            ("Post-publication list mutation cannot enable cleanup", Mutation), ("Repeated isolated complete state oracle", Repeated) };
        foreach(var(n,a) in tests){a();Console.WriteLine("PASS " + n);}Console.WriteLine($"PASS {tests.Length}/{tests.Length}; {assertions} assertions");
    }
    private static void Evidence()
    {
        var r=evidence.RootElement; Check(r.GetProperty("elfSha256").GetString()=="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf","source pin");
        var s=r.GetProperty("scope");Check(s.GetProperty("freshResetFunctions").GetInt32()==76,"76 paths");Check(s.GetProperty("conditionalDecisions").GetInt32()==29,"29 branches");
        Check(s.GetProperty("objectReads").GetInt32()==37 && s.GetProperty("expandedWrites").GetInt32()==93,"closed read/write set");
        Check(s.GetProperty("representedExtent").GetInt32()==0xd38 && !s.GetProperty("nativeSizeofClaimed").GetBoolean(),"bounded prefix");
        foreach(var p in r.GetProperty("boundaries").EnumerateObject())Check(!p.Value.GetBoolean(),p.Name);
    }
    private static void Order()
    {
        var a=Fresh();var ctor=a.Recovered_CopyConstructionOrder();var raw=Recovered_AttributeConstruction.Recovered_ConstructAt60633c().Recovered_CopyConstructionOrder();
        Check(ctor.SequenceEqual(raw) && ctor.Length==26,"same published constructor order");var actual=a.Recovered_CopyResetOrder();var expected=evidence.RootElement.GetProperty("rootBoundaryOrder");
        Check(actual.Length==expected.GetArrayLength(),"boundary count");
        for(int i=0;i<actual.Length;i++){Check(actual[i].SourceSite==expected[i].GetProperty("site").GetInt32(),"site/order");Check(actual[i].SourceEntry==expected[i].GetProperty("entry").GetInt32(),"callee");Check(actual[i].Offset==expected[i].GetProperty("offset").GetInt32(),"this offset");}
        Check(actual[0].SourceSite==0x606efb && actual[1].Offset==0xa98,"prerequisite precedes reset root");Check(actual[^1].SourceEntry==0xb1727a,"event gate last");
    }
    private static void CheckScalarOracle(Recovered_FreshAttributeReset a)
    {
        var rows=evidence.RootElement.GetProperty("sourceScalarFinalBytes");var arr=a.Recovered_CopyScalarObservations();Check(rows.GetArrayLength()==arr.Length,"scalar domain");
        for(int i=0;i<arr.Length;i++)
        {
            var x=rows[i];int offset=x.GetProperty("offset").GetInt32();byte? expected=x.GetProperty("value").ValueKind==JsonValueKind.Null?null:x.GetProperty("value").GetByte();
            Check(arr[i].Offset==offset && arr[i].Value==expected,"ELF scalar fact");Check(a.Recovered_ReadUncontainedByte(offset)==expected,"direct read");
        }
    }
    private static void Scalars()=>CheckScalarOracle(Fresh());
    private static int Dword(Recovered_FreshAttributeReset a,int o)
    {Span<byte>b=stackalloc byte[4];for(int i=0;i<4;i++){var v=a.Recovered_ReadUncontainedByte(o+i);Check(v.HasValue,"known dword");b[i]=v!.Value;}return BinaryPrimitives.ReadInt32LittleEndian(b);}
    private static void Endpoints()
    {
        var a=Fresh();Check(Dword(a,0x2f8)==10 && Dword(a,0xb54)==-10 && Dword(a,0xa60)==-1,"exact signed constants");
        foreach(var(o,n) in new[]{(0,0x7cc),(0x9c8,4),(0xc18,0x40),(0xc58,0x50),(0xca8,0x2c),(0xb28,0x28)})
            for(int i=o;i<o+n;i++)Check(a.Recovered_ReadUncontainedByte(i)==(i==0x2f8?10:0),"exact zero range/overwrite");
        Check(a.Recovered_ReadUncontainedByte(0x7cb)==0 && a.Recovered_ReadUncontainedByte(0x7cc) is null,"7cc exclusive");
        Check(a.Recovered_ReadUncontainedByte(0xcd3)==0 && a.Recovered_ReadUncontainedByte(0xcd4)==1 && a.Recovered_ReadUncontainedByte(0xcd5) is null,"cd4 byte only");
        foreach(int o in new[]{0x9c0,0x9c4,0xb50,0xa64,0xa68})Check(Dword(a,o)==0,"new known zeros");
    }
    private static void Unknowns()
    {
        var a=Fresh();var expected=evidence.RootElement.GetProperty("preservation").GetProperty("uncontainedUnknownOffsets").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
        var actual=a.Recovered_CopyScalarObservations().Where(x=>x.Value is null).Select(x=>x.Offset).ToArray();Check(actual.SequenceEqual(expected) && actual.Length==15,"15 scalar unknowns");
        int total=actual.Length;foreach(var t in a.Trees.Values){total+=t.Recovered_CopyUnwrittenPrefix00To07().Count(x=>x is null);total+=t.Recovered_CopyUnwrittenPadding0cTo0f().Count(x=>x is null);}
        total+=a.EventChildAtA70.Recovered_CopyUnwrittenPadding1cTo1f().Count(x=>x is null);Check(total==223,"223 in represented prefix only");
    }
    private static Recovered_AttributeConstruction Held(Recovered_FreshAttributeReset a) => (Recovered_AttributeConstruction)typeof(Recovered_FreshAttributeReset).GetField("constructed",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(a)!;
    private static void Identity()
    {
        var a=Fresh();var before=Held(a);int count=0;
        foreach(var(o,t) in a.Trees){Check(ReferenceEquals(t,before.Trees[o]),"tree identity retained");count++;}
        foreach(var(o,v) in a.Vectors){Check(ReferenceEquals(v,before.Vectors[o]),"vector identity retained");count++;}
        foreach(var(o,l) in a.IntrusiveLists){Check(ReferenceEquals(l,before.IntrusiveLists[o]),"list identity retained");count++;}
        Check(ReferenceEquals(a.CircularHeaderAt890,before.CircularHeaderAt890),"ring identity retained");count++;
        Check(ReferenceEquals(a.EventChildAtA70,before.EventChildAtA70),"event identity retained");count++;Check(count==26,"all 26");
    }
    private static void Trees()
    {
        var a=Fresh();var nodes=new HashSet<object>(ReferenceEqualityComparer.Instance);
        foreach(var(o,t) in a.Trees)
        {
            Check(t.RootAt10 is null && t.CountAt28==0 && t.DwordAt08==0,"header scalar facts");Check(ReferenceEquals(t.LeftAt18,t.HeaderAt08) && ReferenceEquals(t.RightAt20,t.HeaderAt08),"same self links");
            Check(nodes.Add(t.HeaderAt08),"independent sentinels");Check(t.Recovered_CopyUnwrittenPrefix00To07().All(x=>x is null) && t.Recovered_CopyUnwrittenPadding0cTo0f().All(x=>x is null),"unknown padding");
        }
        foreach(int untouched in new[]{0xaf8,0xd08})Check(!a.Recovered_CopyResetOrder().Any(x=>x.Offset==untouched),"untouched tree not invented clear");
    }
    private static void Containers()
    {
        var a=Fresh();foreach(var v in a.Vectors.Values)Check(v.PointerAt00 is null && v.PointerAt08 is null && v.PointerAt10 is null,"all original null pointers");
        foreach(var l in a.IntrusiveLists.Values)
        {Check(l.ManagedIsEmpty && l.ManagedCount==0 && l.Recovered_FirstAt4f23a8() is null,"empty query");Check(ReferenceEquals(l.HeadAt00.LinkAt08,l.TailAt18) && ReferenceEquals(l.TailAt18.LinkAt10,l.HeadAt00),"inner links");Check(l.HeadAt00.LinkAt10 is null && l.TailAt18.LinkAt08 is null,"outer nulls");}
        Check(ReferenceEquals(a.CircularHeaderAt890.LinkAt00,a.CircularHeaderAt890.Sentinel) && ReferenceEquals(a.CircularHeaderAt890.LinkAt08,a.CircularHeaderAt890.Sentinel),"same circular sentinel");
    }
    private static void Owners()
    {
        var a=Fresh();Check(a.OwnerAtA90IsKnown && a.OwnerAtA90 is null,"root owner");Check(a.EventChildAtA70.OwnerAt10IsKnown && a.EventChildAtA70.OwnerAt10 is null,"event owner");
        Check(a.EventChildAtA70.DwordAt18==0 && a.EventChildAtA70.Recovered_CopyUnwrittenPadding1cTo1f().All(x=>x is null),"event untouched");
        Check(!ReferenceEquals(a.CircularHeaderAt890.Sentinel,a.EventChildAtA70.HeaderAt00.Sentinel),"distinct headers");
        Check(a.Recovered_ReadUncontainedByte(0xa90)==0,"source root owner numeric-null observation");
    }
    private static void Ownership()
    {
        var a=Fresh();var bytes=a.Recovered_CopyScalarObservations();bytes[0]=new(0,99);Check(a.Recovered_ReadUncontainedByte(0)==0,"owned scalar array");
        var reset=a.Recovered_CopyResetOrder();reset[0]=default;Check(a.Recovered_CopyResetOrder()[0].SourceSite==0x606efb,"owned reset order");
        var ctor=a.Recovered_CopyConstructionOrder();ctor[0]=default;Check(a.Recovered_CopyConstructionOrder()[0].Offset==0x7d0,"owned constructor order");
        var b=Fresh();Check(!ReferenceEquals(a.Trees[0x7d0],b.Trees[0x7d0]) && !ReferenceEquals(a.IntrusiveLists[0xa98],b.IntrusiveLists[0xa98]),"instances own children");
        foreach(int i in new[]{-1,0xd38,int.MaxValue,int.MinValue})Throws<ArgumentOutOfRangeException>(()=>a.Recovered_ReadUncontainedByte(i));
        foreach(var x in a.Recovered_CopyConstructionOrder())for(int i=x.Offset;i<x.Offset+x.RepresentedExtent;i++)Throws<ArgumentException>(()=>a.Recovered_ReadUncontainedByte(i));
    }
    private static void Surface()
    {
        var type=typeof(Recovered_FreshAttributeReset);Check(type.GetConstructors().Length==0,"no public ctor");
        var factories=type.GetMethods(BindingFlags.Public|BindingFlags.Static|BindingFlags.DeclaredOnly);Check(factories.Length==1 && factories[0].GetParameters().Length==0,"only no-argument factory");
        Check(!type.GetMethods(BindingFlags.Public|BindingFlags.Instance|BindingFlags.DeclaredOnly).Any(m=>m.Name.StartsWith("Apply") || (m.Name.Contains("Reset") && !m.Name.StartsWith("Recovered_Copy"))),"no reusable reset");
        Check(!type.GetProperties().Any(p=>p.Name.Contains("Ready") || p.Name.Contains("Complete") || p.Name.Contains("Token")),"no broad completion token");
    }
    private static void Historical()
    {
        var a=Recovered_AttributeConstruction.Recovered_ConstructAt60633c();Check(a.Recovered_ReadUncontainedByte(0x2f8)==0,"constructor stays constructor");
        foreach(int o in new[]{0x9c0,0xb54,0xa60,0xcd4})Check(a.Recovered_ReadUncontainedByte(o) is null,"unwritten constructor fact unchanged");
        var b=Fresh();Check(Dword(b,0x2f8)==10 && b.Recovered_ReadUncontainedByte(0xcd4)==1,"new combined phase");
    }
    private static void Mutation()
    {
        var a=Fresh();var node=Recovered_KNode.Recovered_ConstructAt4b9cc6();a.IntrusiveLists[0xa98].Recovered_AppendAt4d4810(node);
        Check(ReferenceEquals(a.IntrusiveLists[0xa98].Recovered_FirstAt4f23a8(),node),"actual mutable child held");
        Check(a.IntrusiveLists[0xac8].ManagedIsEmpty && a.IntrusiveLists[0xb58].ManagedIsEmpty,"other children unchanged");
        var b=Fresh();Check(b.IntrusiveLists[0xa98].ManagedIsEmpty,"new factory does not clean or import old state");CheckScalarOracle(a);
    }
    private static void Repeated()
    {
        for(int i=0;i<150;i++){var a=Fresh();CheckScalarOracle(a);Check(a.IntrusiveLists.Values.All(x=>x.ManagedIsEmpty),"no cross-instance contamination");Check(a.Trees.Count==17 && a.Vectors.Count==4,"all held children");}
    }
}
