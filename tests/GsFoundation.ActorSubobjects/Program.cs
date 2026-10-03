using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;

internal static class Program
{
    private static long assertions;
    private static void Check(bool condition, string message) { assertions++; if (!condition) throw new Exception(message); }
    private static void Zero<T>(Recovered_OwnerSubobjectObservations<T> s) where T : class
    {
        Check(s.DwordAt08 == 0, "+8"); Check(s.DwordAt0c == 0, "+c"); Check(s.DwordAt10 == 0, "+10");
        Check(s.DwordAt14 == 0, "+14"); Check(s.DwordAt18 == 0, "+18"); Check(s.DwordAt1c == 0, "+1c");
    }
    private static Recovered_NpcIndexSetupFragment Fragment(Recovered_NpcIndexObservations i = default,
        Recovered_NpcIndexUnwrittenObservations u = default) => new(i, default, u);
    private static void Main()
    {
        var tests = new (string, Action)[] {
            ("Static contract and bounded completion", Evidence),
            ("Unknown differs from witnessed null and zero", Knownness),
            ("Owner helper writes exactly six int32 values", Helper),
            ("Null-owner constructor wrapper is repeatable", NullConstructor),
            ("Managed reference identity and no owner mutation", OwnerIdentity),
            ("Index setup closes original callee sequence", IndexSetup),
            ("All int32 boundary indices retain raw bits", IndexBoundaries),
            ("Owned snapshots retain prior state", Snapshots),
            ("Multiple fragments cannot share mutable child state", Isolation),
            ("Seeded field/byte-store oracle", RandomOracle)
        };
        foreach (var (name, action) in tests) { action(); Console.WriteLine($"PASS {name}"); }
        Console.WriteLine($"PASS {tests.Length}/{tests.Length}; {assertions} assertions");
    }
    private static void Evidence()
    {
        using var d = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "actor-subobjects-contract.json")));
        var r = d.RootElement;
        Check(r.GetProperty("elfSha256").GetString() == "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf", "pin");
        var h = r.GetProperty("ownerHelper"); Check(h.GetProperty("entry").GetInt32() == 0x5e9e48, "helper");
        Check(h.GetProperty("calls").GetArrayLength() == 0, "pure helper");
        Check(h.GetProperty("parentOffset").GetInt32() == 0x118, "child offset");
        Check(h.GetProperty("orderedWrites").GetArrayLength() == 7, "seven writes");
        Check(!h.GetProperty("dereferencesOwner").GetBoolean(), "owner not dereferenced");
        var seq=r.GetProperty("indexSetup").GetProperty("orderedOperations");
        Check(seq[0].GetProperty("offset").GetInt32()==0xc,"first index");
        Check(seq[1].GetProperty("offset").GetInt32()==0x108,"second index");
        Check(seq[2].GetProperty("call").GetInt32()==0x5e9e48,"helper before third index");
        Check(seq[3].GetProperty("offset").GetInt32()==0x14d8,"third index");
        Check(!r.GetProperty("attributeReset").GetProperty("implemented").GetBoolean(),"no fake reset");
        Check(!r.GetProperty("attributePrepare").GetProperty("implemented").GetBoolean(),"no fake prepare");
        foreach(var x in r.GetProperty("boundaries").EnumerateObject()) Check(!x.Value.GetBoolean(),x.Name);
    }
    private static void Knownness()
    {
        var s = new Recovered_OwnerSubobject<object>(default);
        Check(!s.State.OwnerAt00.IsKnown, "unknown owner"); Check(s.State.OwnerAt00.Value is null,"no fabricated owner");
        Check(s.State.DwordAt08 is null && s.State.DwordAt1c is null,"unwritten data unknown");
        var knownNull=Recovered_OwnerObservation<object>.Known(null);
        Check(knownNull.IsKnown && knownNull.Value is null,"explicit null");
        s.Recovered_InitializeAt5e9e48(null);
        Check(s.State.OwnerAt00.IsKnown && s.State.OwnerAt00.Value is null,"null is witnessed after helper"); Zero(s.State);
        var f=Fragment(); Check(f.Indices.IndexAt0c is null && f.Indices.IndexAt108 is null && f.Indices.IndexAt14d8 is null,"no constructor defaults");
        Check(f.Unwritten==default,"context remains unknown"); Check(!f.OwnerSubobject.OwnerAt00.IsKnown,"no self until setup");
    }
    private static void Helper()
    {
        var owner=new object(); var s=new Recovered_OwnerSubobject<object>(new(Recovered_OwnerObservation<object>.Known(owner),int.MinValue,int.MaxValue,-1,32,null,923));
        var next=new object(); s.Recovered_InitializeAt5e9e48(next); Zero(s.State);
        Check(s.State.OwnerAt00.IsKnown && ReferenceEquals(next,s.State.OwnerAt00.Value),"new exact reference");
        Check(!ReferenceEquals(owner,s.State.OwnerAt00.Value),"replaces old owner");
    }
    private static void NullConstructor()
    {
        var s=new Recovered_OwnerSubobject<object>(new(Recovered_OwnerObservation<object>.Known(new object()),1,2,3,4,5,6));
        for(int i=0;i<100;i++) { s.Recovered_InitializeNullOwnerAt5e9e28(); Check(s.State.OwnerAt00.IsKnown && s.State.OwnerAt00.Value is null,"constructor null"); Zero(s.State); }
    }
    private sealed class EqualOwner
    {
        public int Sentinel=77;
        public override bool Equals(object? other)=>other is EqualOwner;
        public override int GetHashCode()=>0;
    }
    private static void OwnerIdentity()
    {
        var a=new EqualOwner();var b=new EqualOwner();Check(a.Equals(b),"test intentionally equal by value");
        var s=new Recovered_OwnerSubobject<EqualOwner>(default);s.Recovered_InitializeAt5e9e48(a);
        Check(ReferenceEquals(s.State.OwnerAt00.Value,a),"a ref");s.Recovered_InitializeAt5e9e48(b);
        Check(ReferenceEquals(s.State.OwnerAt00.Value,b) && !ReferenceEquals(s.State.OwnerAt00.Value,a),"identity not Equals");
        s.Recovered_InitializeNullOwnerAt5e9e28();Check(a.Sentinel==77 && b.Sentinel==77,"does not mutate/destroy owners");
    }
    private static void IndexSetup()
    {
        var u=new Recovered_NpcIndexUnwrittenObservations(0xffffffff,11,123);
        var f=Fragment(new(-9,188,null),u);f.Recovered_SetupIndexAt5ae3ee(817);
        Check(f.Indices==new Recovered_NpcIndexObservations(817,817,817),"all indices set");
        Check(f.OwnerSubobject.OwnerAt00.IsKnown && ReferenceEquals(f,f.OwnerSubobject.OwnerAt00.Value),"self reference");Zero(f.OwnerSubobject);
        Check(f.Unwritten==u,"identity kind heartbeat untouched");
        Check(typeof(Recovered_NpcIndexSetupFragment).GetMethods().All(x=>!x.Name.Contains("Ready") && !x.Name.Contains("Authenticate")),"no completion facade");
    }
    private static void IndexBoundaries()
    {
        int[] values=[int.MinValue,int.MinValue+1,-1,0,1,299,300,1799,1800,int.MaxValue-1,int.MaxValue];
        var f=Fragment();foreach(var i in values) {f.Recovered_SetupIndexAt5ae3ee(i);Check(f.Indices==new Recovered_NpcIndexObservations(i,i,i),"raw int32 no pool filtering");Zero(f.OwnerSubobject);}
    }
    private static void Snapshots()
    {
        var a=new object();var b=new object();var input=new Recovered_OwnerSubobjectObservations<object>(Recovered_OwnerObservation<object>.Known(a),1,2,3,4,5,6);
        var s=new Recovered_OwnerSubobject<object>(input);var before=s.State;s.Recovered_InitializeAt5e9e48(b);
        Check(before==input,"input snapshot unchanged");Check(ReferenceEquals(before.OwnerAt00.Value,a),"prior ref remains");
        var modified=s.State with { DwordAt08=99 };Check(s.State.DwordAt08==0 && modified.DwordAt08==99,"snapshot copy not mutable alias");
        var f=Fragment(new(1,2,3));var old=f.Indices;var child=f.OwnerSubobject;f.Recovered_SetupIndexAt5ae3ee(9);
        Check(old==new Recovered_NpcIndexObservations(1,2,3),"old indexsnapshot");Check(!child.OwnerAt00.IsKnown,"old childsnapshot");
    }
    private static void Isolation()
    {
        var a=Fragment();a.Recovered_SetupIndexAt5ae3ee(7);
        var b=new Recovered_NpcIndexSetupFragment(new(1,2,3),a.OwnerSubobject,default);
        Check(ReferenceEquals(b.OwnerSubobject.OwnerAt00.Value,a),"explicit prior association observed");
        b.Recovered_SetupIndexAt5ae3ee(8);Check(ReferenceEquals(b,b.OwnerSubobject.OwnerAt00.Value),"b resets own reference");
        Check(ReferenceEquals(a,a.OwnerSubobject.OwnerAt00.Value) && a.Indices.IndexAt0c==7,"a unchanged");
    }
    private static void RandomOracle()
    {
        var random=new Random(0x5e9e48);var bytes=new byte[32];var owner=new object();
        for(int n=0;n<10000;n++)
        {
            random.NextBytes(bytes);var oracle=(byte[])bytes.Clone();
            int At(int o)=>BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(o,4));
            var input=new Recovered_OwnerSubobjectObservations<object>(Recovered_OwnerObservation<object>.Unknown,At(8),At(12),At(16),At(20),At(24),At(28));
            var s=new Recovered_OwnerSubobject<object>(input);s.Recovered_InitializeAt5e9e48(owner);
            // Synthetic oracle for scalar writes only. The first 8 bytes are not interpreted as a real pointer.
            foreach(var offset in new[]{8,12,16,20,24,28}) BinaryPrimitives.WriteInt32LittleEndian(oracle.AsSpan(offset,4),0);
            int?[] output=[s.State.DwordAt08,s.State.DwordAt0c,s.State.DwordAt10,s.State.DwordAt14,s.State.DwordAt18,s.State.DwordAt1c];
            for(int k=0;k<6;k++) Check(output[k]==BinaryPrimitives.ReadInt32LittleEndian(oracle.AsSpan(8+k*4,4)),"store oracle");
            Check(ReferenceEquals(s.State.OwnerAt00.Value,owner),"fuzz identity");
            var i=At(0);var u=new Recovered_NpcIndexUnwrittenObservations(unchecked((uint)At(4)),n%2==0?null:At(8),n%3==0?null:unchecked((uint)At(12)));
            var f=Fragment(new(At(16),At(20),At(24)),u);f.Recovered_SetupIndexAt5ae3ee(i);
            Check(f.Indices==new Recovered_NpcIndexObservations(i,i,i),"index oracle");Check(f.Unwritten==u,"unwritten oracle");Zero(f.OwnerSubobject);
            Check(ReferenceEquals(f,f.OwnerSubobject.OwnerAt00.Value),"self oracle");
            var snapshot=f.OwnerSubobject;f.Recovered_SetupIndexAt5ae3ee(~i);
            Check(snapshot==f.OwnerSubobject,"repeat stable owner state");Check(f.Indices.IndexAt14d8==~i,"rewrite bitwise boundary");
        }
    }
}
