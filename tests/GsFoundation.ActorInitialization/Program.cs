using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;

static class Program
{
    static long assertions;
    static void Eq<T>(T expected,T actual) { assertions++; if(!EqualityComparer<T>.Default.Equals(expected,actual)) throw new Exception($"Expected {expected}, got {actual}"); }
    static void Seq<T>(IEnumerable<T> a,IEnumerable<T> b) { assertions++; if(!a.SequenceEqual(b))throw new Exception("sequence mismatch"); }
    static void Throws<T>(Action f) where T:Exception { assertions++;try{f();}catch(T){return;}throw new Exception("missing exception"); }
    static Recovered_CharacterResetFragment Make(byte[]? location=null,Recovered_CharacterScalarObservations scalars=default,
        Recovered_UntouchedActorObservations untouched=default,Recovered_CommandQueueObservation? queue=null)
        =>new(scalars,location,untouched,queue);
    static void Main()
    {
        var cases=new (string,Action)[]{
            ("source evidence/write-set boundaries",Evidence),
            ("unknown observations stay unknown until explicit reset",Unknown),
            ("all ten scalar writes, exact widths and preserved derived state",Scalars),
            ("60-byte memset end boundary and overlapping byte94 overwrite",Location),
            ("owned inputs and snapshots, known and unknown queue preserved",Ownership),
            ("input extents/read bounds and no partial initialization on reject",Bounds),
            ("reset idempotence and fresh snapshot independence",Repeated),
            ("zero world/region here is not final placement",NoPlacement),
            ("10,000 synthetic byte-store oracle cases",Oracle)
        };
        foreach(var (name,test) in cases){test();Console.WriteLine("PASS "+name);}
        Console.WriteLine($"PASS {cases.Length}/{cases.Length} scenarios, {assertions} assertions");
    }
    static JsonDocument ReadEvidence()
        =>JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"actor-initialization-contract.json")));
    static void Evidence()
    {
        using var doc=ReadEvidence();var r=doc.RootElement;
        Eq(0x5ffada,r.GetProperty("characterReset").GetProperty("entry").GetInt32());
        Eq(0xab,r.GetProperty("characterReset").GetProperty("locationLastByteInclusive").GetInt32());
        Eq(12,r.GetProperty("characterReset").GetProperty("orderedWrites").GetArrayLength());
        Eq(false,r.GetProperty("boundaries").GetProperty("npcResetComplete").GetBoolean());
        Eq(false,r.GetProperty("boundaries").GetProperty("heartbeatOrNetworkBinding").GetBoolean());
        Eq(false,r.GetProperty("indexSetup").GetProperty("implemented").GetBoolean());
    }
    static void Unknown()
    {
        var s=Make();Eq(default,s.Scalars);Eq(default,s.Untouched);Eq(false,s.HasKnownLocationBlock);
        Eq<byte[]?>(null,s.Recovered_CopyLocationBlock());Eq<int?>(null,s.Recovered_ReadLocationInt32(0x74));
        Eq<Recovered_CommandQueueObservation?>(null,s.ObservedQueue);
        s.Recovered_ApplyResetAt5ffada();Eq(true,s.HasKnownLocationBlock);Eq<int?>(0,s.Scalars.IndexAt0c);
        Eq(default,s.Untouched);Eq<Recovered_CommandQueueObservation?>(null,s.ObservedQueue);
        Eq<uint?>(null,s.Untouched.IdentityAt08);Eq<int?>(null,s.Untouched.NpcKindAt15c);Eq<uint?>(null,s.Untouched.NpcHeartbeatStampAt18e8);
    }
    static void Scalars()
    {
        var old=new Recovered_CharacterScalarObservations(int.MinValue,255,uint.MaxValue,ushort.MaxValue,0x80000000,int.MaxValue,ulong.MaxValue,0x8000000000000000,uint.MaxValue,99);
        var preserved=new Recovered_UntouchedActorObservations(0xfedcba98,-11,0x80000000);
        var queue=new Recovered_CommandQueueObservation(Enumerable.Range(1,30).ToArray(),5,4);
        var s=Make(Enumerable.Repeat((byte)255,60).ToArray(),old,preserved,queue);Eq(old,s.Scalars);
        s.Recovered_ApplyResetAt5ffada();Eq(new Recovered_CharacterScalarObservations(0,0,0,0,0,0,0,0,0,0),s.Scalars);
        Eq(preserved,s.Untouched);Eq(true,ReferenceEquals(queue,s.ObservedQueue));Seq(Enumerable.Range(1,30),s.ObservedQueue!.Recovered_CopyRawSlotWords()!);
        Eq<sbyte?>(5,s.ObservedQueue.CountByteAt78);Eq<sbyte?>(4,s.ObservedQueue.HeadByteAt79);
    }
    static void Location()
    {
        var s=Make(Enumerable.Repeat((byte)0xa5,60).ToArray());s.Recovered_ApplyResetAt5ffada();
        Eq(60,s.Recovered_CopyLocationBlock()!.Length);
        for(int a=0x70;a<=0xab;a++)Eq<byte?>(a==0x94?(byte)0x20:(byte)0,s.Recovered_ReadLocationByte(a));
        for(int a=0x70;a<=0xa8;a+=4)Eq<int?>(a==0x94?0x20:0,s.Recovered_ReadLocationInt32(a));
        Eq<byte?>(0,s.Scalars.FirstByteAtAc); // separate write, outside memset range
        Throws<ArgumentOutOfRangeException>(()=>s.Recovered_ReadLocationByte(0xac));
        Throws<ArgumentOutOfRangeException>(()=>s.Recovered_ReadLocationInt32(0xac));
    }
    static void Ownership()
    {
        byte[] input=Enumerable.Repeat((byte)0x71,60).ToArray();int[] words=Enumerable.Range(0,30).Select(i=>-i).ToArray();
        var queue=new Recovered_CommandQueueObservation(words,-128,127);var s=Make(input,queue:queue);
        Array.Fill(input,(byte)0);Array.Fill(words,42);Eq<byte?>(0x71,s.Recovered_ReadLocationByte(0x70));
        Seq(Enumerable.Range(0,30).Select(i=>-i),queue.Recovered_CopyRawSlotWords()!);
        var copied=s.Recovered_CopyLocationBlock()!;Array.Fill(copied,(byte)99);Eq<byte?>(0x71,s.Recovered_ReadLocationByte(0xab));
        var copiedQueue=queue.Recovered_CopyRawSlotWords()!;Array.Fill(copiedQueue,int.MaxValue);
        s.Recovered_ApplyResetAt5ffada();Seq(Enumerable.Range(0,30).Select(i=>-i),s.ObservedQueue!.Recovered_CopyRawSlotWords()!);
        Eq<sbyte?>(-128,s.ObservedQueue.CountByteAt78);Eq<sbyte?>(127,s.ObservedQueue.HeadByteAt79);
        var unknownQueue=new Recovered_CommandQueueObservation(null,null,null);var u=Make(queue:unknownQueue);u.Recovered_ApplyResetAt5ffada();
        Eq(false,u.ObservedQueue!.HasKnownSlotWords);Eq<int[]?>(null,u.ObservedQueue.Recovered_CopyRawSlotWords());Eq<sbyte?>(null,u.ObservedQueue.CountByteAt78);
    }
    static void Bounds()
    {
        foreach(int n in new[]{0,1,59,61,122})Throws<ArgumentException>(()=>Make(new byte[n]));
        foreach(int n in new[]{0,1,29,31})Throws<ArgumentException>(()=>new Recovered_CommandQueueObservation(new int[n],0,0));
        var s=Make(new byte[60]);
        foreach(int a in new[]{int.MinValue,-1,0x6f,0xac,int.MaxValue})Throws<ArgumentOutOfRangeException>(()=>s.Recovered_ReadLocationByte(a));
        foreach(int a in new[]{int.MinValue,-1,0x6c,0x71,0x73,0xa9,0xac,int.MaxValue})Throws<ArgumentOutOfRangeException>(()=>s.Recovered_ReadLocationInt32(a));
        Eq(default,s.Scalars);Eq(default,s.Untouched);Seq(new byte[60],s.Recovered_CopyLocationBlock()!);
    }
    static void Repeated()
    {
        var s=Make(Enumerable.Repeat((byte)255,60).ToArray(),untouched:new(0,0,0));
        s.Recovered_ApplyResetAt5ffada();var first=s.Recovered_CopyLocationBlock()!;var scalar=s.Scalars;
        for(int i=0;i<100;i++){s.Recovered_ApplyResetAt5ffada();Eq(scalar,s.Scalars);Seq(first,s.Recovered_CopyLocationBlock()!);Eq(new Recovered_UntouchedActorObservations(0,0,0),s.Untouched);}
        first[0]=255;Eq<byte?>(0,s.Recovered_ReadLocationByte(0x70));
    }
    static void NoPlacement()
    {
        var location=new byte[60];BinaryPrimitives.WriteInt32LittleEndian(location.AsSpan(4),-1);BinaryPrimitives.WriteInt32LittleEndian(location.AsSpan(12),-1);
        var s=Make(location,untouched:new(null,11,500));s.Recovered_ApplyResetAt5ffada();
        Eq<int?>(0,s.Recovered_ReadLocationInt32(0x74));Eq<int?>(0,s.Recovered_ReadLocationInt32(0x7c));
        Eq<int?>(11,s.Untouched.NpcKindAt15c);Eq<uint?>(500,s.Untouched.NpcHeartbeatStampAt18e8);
        // No placement/ready result exists. The later original outer function writes its explicit arguments.
    }
    static void Oracle()
    {
        using var doc=ReadEvidence();var writes=doc.RootElement.GetProperty("characterReset").GetProperty("orderedWrites");
        var rng=new Random(570031);byte[] fake=new byte[0x140];
        for(int k=0;k<10000;k++)
        {
            rng.NextBytes(fake);var before=(byte[])fake.Clone();
            int I(int a)=>BinaryPrimitives.ReadInt32LittleEndian(before.AsSpan(a,4));uint U(int a)=>BinaryPrimitives.ReadUInt32LittleEndian(before.AsSpan(a,4));
            ulong Q(int a)=>BinaryPrimitives.ReadUInt64LittleEndian(before.AsSpan(a,8));
            var scalar=new Recovered_CharacterScalarObservations(I(0xc),before[0xac],U(0xcc),BinaryPrimitives.ReadUInt16LittleEndian(before.AsSpan(0xd6,2)),U(0x138),I(0x13c),Q(0xd8),Q(0xe0),U(0xe8),U(0xec));
            var other=new Recovered_UntouchedActorObservations(U(8),I(0x10),U(0x14));
            var s=Make(before.AsSpan(0x70,60).ToArray(),scalar,other);
            foreach(var w in writes.EnumerateArray())
            {
                int a=w.GetProperty("offset").GetInt32(),n=w.GetProperty("width").GetInt32();
                var value=w.GetProperty("value");if(value.ValueKind==JsonValueKind.String)Array.Clear(fake,a,n);
                else { ulong x=value.GetUInt64();for(int j=0;j<n;j++){fake[a+j]=(byte)(x&255);x>>=8;} }
            }
            s.Recovered_ApplyResetAt5ffada();
            Seq(fake.AsSpan(0x70,60).ToArray(),s.Recovered_CopyLocationBlock()!);
            Eq<int?>(BinaryPrimitives.ReadInt32LittleEndian(fake.AsSpan(0xc)),s.Scalars.IndexAt0c);
            Eq<byte?>(fake[0xac],s.Scalars.FirstByteAtAc);Eq<uint?>(BinaryPrimitives.ReadUInt32LittleEndian(fake.AsSpan(0xcc)),s.Scalars.DwordAtCc);
            Eq<ushort?>(BinaryPrimitives.ReadUInt16LittleEndian(fake.AsSpan(0xd6)),s.Scalars.WordAtD6);
            Eq<uint?>(BinaryPrimitives.ReadUInt32LittleEndian(fake.AsSpan(0x138)),s.Scalars.FlagsAt138);Eq<int?>(BinaryPrimitives.ReadInt32LittleEndian(fake.AsSpan(0x13c)),s.Scalars.RelatedPlayerIndexAt13c);
            Eq<ulong?>(BinaryPrimitives.ReadUInt64LittleEndian(fake.AsSpan(0xd8)),s.Scalars.QwordAtD8);Eq<ulong?>(BinaryPrimitives.ReadUInt64LittleEndian(fake.AsSpan(0xe0)),s.Scalars.QwordAtE0);
            Eq<uint?>(BinaryPrimitives.ReadUInt32LittleEndian(fake.AsSpan(0xe8)),s.Scalars.DwordAtE8);Eq<uint?>(BinaryPrimitives.ReadUInt32LittleEndian(fake.AsSpan(0xec)),s.Scalars.DwordAtEc);
            Eq(other,s.Untouched);Seq(before.AsSpan(8,4).ToArray(),fake.AsSpan(8,4).ToArray());
        }
    }
}
