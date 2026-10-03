using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;

internal static class Program
{
    private static long assertions;
    private static JsonDocument evidence=null!;
    private static void Check(bool b,string why){assertions++;if(!b)throw new Exception(why);}
    private static Recovered_Ef8HeaderPrerequisite Fresh(bool first)=>first?Recovered_Ef8HeaderPrerequisite.Recovered_ConstructAt59280a():Recovered_Ef8HeaderPrerequisite.Recovered_ConstructAt592c7c();
    private static void Main()
    {
        using var e=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"npc-child-ef8-contract.json")));evidence=e;
        var tests=new (string,Action)[]{("Eight complete source bodies and explicit outer blockers",Evidence),("Two actual constructor entries",Entries),
            ("Exact ten QWORD writes in source order",Writes),("Base no-op then both embedded-record calls",Calls),
            ("Fully written bounded prefix and raw fields",Fields),("Independent embedded records",RecordIdentity),
            ("Owned snapshots never leak aliases",Ownership),("Finite helper footprint preserves every outside observation",Footprint),
            ("No copy, destructor, allocation or readiness facade",Surface),("Separate repeated fresh instances",Repeated)};
        foreach(var(n,a)in tests){a();Console.WriteLine("PASS "+n);}Console.WriteLine($"PASS {tests.Length}/{tests.Length}; {assertions} assertions");
    }
    private static void Evidence()
    {
        var r=evidence.RootElement;Check(r.GetProperty("closedFunctions").GetArrayLength()==8,"eight bodies");
        Check(r.GetProperty("elfSha256").GetString()=="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf","pin");
        foreach(var p in r.GetProperty("boundaries").EnumerateObject())Check(!p.Value.GetBoolean(),p.Name);
        var b=r.GetProperty("firstAllocationBoundary");Check(b.GetProperty("exactSymbol").GetProperty("symbol").GetString()=="_Znam","actual symbol");
        Check(b.GetProperty("requestedBytes").GetInt32()==64 && !b.GetProperty("allocatorNormalBehaviorClosed").GetBoolean(),"real required allocation blocked");
        Check(r.GetProperty("preservation").GetProperty("fullChildPreservesAttributeAndBase").GetString()!.StartsWith("UNPROVED"),"no inferred whole child preservation");
    }
    private static void Entries()
    {
        Check(Fresh(true).SourceConstructorEntry==0x59280a,"first entry");Check(Fresh(false).SourceConstructorEntry==0x592c7c,"second entry");
        foreach(bool first in new[]{true,false}){var a=Fresh(first);int e=first?0x59346e:0x593782;Check(a.RecordAt10.SourceConstructorEntry==e && a.RecordAt30.SourceConstructorEntry==e,"actual child helper variant");}
    }
    private static void Writes()
    {
        foreach(bool first in new[]{true,false})
        {
            var a=Fresh(first);var writes=a.Recovered_CopySourceWrites();var expected=evidence.RootElement.GetProperty("headers")[first?0:1].GetProperty("orderedWrites");
            Check(writes.Length==10 && expected.GetArrayLength()==10,"ten writes");
            for(int i=0;i<10;i++){var w=writes[i];var e=expected[i];Check(w.SourceSite==e.GetProperty("site").GetInt32(),"source site");Check(w.Offset==e.GetProperty("offset").GetInt32() && w.Offset==i*8,"offset/order");Check(w.Width==8 && w.Value==0,"exact store width/value");}
        }
    }
    private static void Calls()
    {
        foreach(bool first in new[]{true,false})
        {
            var a=Fresh(first);var calls=a.Recovered_CopySourceCalls();var expected=evidence.RootElement.GetProperty("headers")[first?0:1].GetProperty("normalCalls");Check(calls.Length==4,"four expanded calls");
            for(int i=0;i<calls.Length;i++){Check(calls[i].SourceSite==expected[i].GetProperty("site").GetInt32(),"call site");Check(calls[i].SourceEntry==expected[i].GetProperty("entry").GetInt32(),"call entry");Check(calls[i].ThisOffset==expected[i].GetProperty("thisOffset").GetInt32(),"call this");}
        }
    }
    private static void Fields()
    {
        foreach(bool first in new[]{true,false})
        {
            var a=Fresh(first);Check(a.RawQwordAt00==0 && a.RawQwordAt08==0,"root fields");
            foreach(var r in new[]{a.RecordAt10,a.RecordAt30}){Check(r.RawQwordAt00==0 && r.RawQwordAt08==0 && r.RawQwordAt10==0 && r.RawQwordAt18==0,"record fields");Check(r.Recovered_CopyKnownPrefixBytes().Length==32,"record extent");}
            var bytes=a.Recovered_CopyKnownPrefixBytes();Check(bytes.Length==0x50 && Recovered_Ef8HeaderPrerequisite.RepresentedExtent==0x50,"bounded extent");foreach(byte b in bytes)Check(b==0,"source proved byte zero");
        }
    }
    private static void RecordIdentity()
    {
        foreach(bool first in new[]{true,false}){var a=Fresh(first);var b=Fresh(first);Check(!ReferenceEquals(a.RecordAt10,a.RecordAt30),"distinct embedded regions");Check(!ReferenceEquals(a.RecordAt10,b.RecordAt10),"per-instance record");}
    }
    private static void Ownership()
    {
        foreach(bool first in new[]{true,false})
        {
            var a=Fresh(first);var bytes=a.Recovered_CopyKnownPrefixBytes();Array.Fill(bytes,(byte)255);Check(a.Recovered_CopyKnownPrefixBytes().All(x=>x==0),"owned root bytes");
            var child=a.RecordAt10.Recovered_CopyKnownPrefixBytes();child[0]=99;Check(a.RecordAt10.Recovered_CopyKnownPrefixBytes()[0]==0,"owned record bytes");
            var w=a.Recovered_CopySourceWrites();w[0]=default;Check(a.Recovered_CopySourceWrites()[0].Width==8,"owned write order");
            var c=a.Recovered_CopySourceCalls();c[0]=default;Check(a.Recovered_CopySourceCalls()[0].SourceEntry!=0,"owned call order");
            var cw=a.RecordAt30.Recovered_CopySourceWrites();cw[0]=default;Check(a.RecordAt30.Recovered_CopySourceWrites()[0].Width==8,"owned child write order");
        }
    }
    private static void Footprint()
    {
        // A test-only symbolic-placement oracle. Production does not import/mutate any enclosing NPC.
        // It demonstrates the proved helper write set, not the unclosed allocating outer child's effects.
        var rng=new Random(59280);
        for(int n=0;n<100;n++)
        {
            var a=Fresh(n%2==0);var prior=new byte?[0x1100];for(int i=0;i<prior.Length;i++)prior[i]=i%7==0?null:(byte)rng.Next(256);
            var result=(byte?[])prior.Clone();int origin=0xef8;
            foreach(var w in a.Recovered_CopySourceWrites())for(int j=0;j<w.Width;j++)result[origin+w.Offset+j]=0;
            for(int i=0;i<prior.Length;i++)Check(result[i]==(i>=origin && i<origin+0x50?(byte?)0:prior[i]),"local footprint preserves observed/unknown outside bytes");
            Check(result[0xef7]==prior[0xef7] && result[0xf48]==prior[0xf48],"immediate boundaries");
        }
    }
    private static void Surface()
    {
        var t=typeof(Recovered_Ef8HeaderPrerequisite);Check(t.GetConstructors().Length==0,"private ctor");
        var methods=t.GetMethods(BindingFlags.Public|BindingFlags.Static|BindingFlags.DeclaredOnly);Check(methods.Length==2 && methods.All(x=>x.GetParameters().Length==0),"two no-argument factories");
        Check(!t.GetMethods().Any(m=>m.Name.Contains("Dispose")||m.Name.Contains("Allocate")||m.Name.Contains("Reset")||m.Name.Contains("Clear")),"no unsupported lifecycle facade");
        Check(!t.GetProperties().Any(p=>p.Name.Contains("Ready")||p.Name.Contains("Complete")||p.Name.Contains("NpcIdentity")),"no grants");
    }
    private static void Repeated()
    {
        for(int i=0;i<1000;i++){var a=Fresh(i%2==0);Check(a.Recovered_CopySourceWrites().Length==10,"complete fresh store set");foreach(byte b in a.Recovered_CopyKnownPrefixBytes())Check(b==0,"isolated zero prefix");Check(!ReferenceEquals(a.RecordAt10,a.RecordAt30),"no reused embedded record");}
    }
}
