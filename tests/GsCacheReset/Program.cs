using System.Buffers.Binary;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.ScalarPairAttributeHelpers;
using Jianxia2.Server.GS.CacheReset;

internal static class Program
{
    private const int Size = 0x1c0;
    private static long assertions;
    private static int groups;
    private delegate int Scalar(int selector, uint value, Span<byte> cache,
        Span<Recovered_RawAttributePair> pairs, ref int count);

    public static void Main()
    {
        Group("normal full reset: every byte, all slots/counts, 255 nonzero sentinel rotations", FullSentinels);
        Group("partial reset: 31 distinct stores / 84 bytes, every preserved byte", PartialSentinels);
        Group("fresh data initializer: exact data subset, no method table", Initialization);
        Group("repeated full/partial reset and rebinding", Repetition);
        Group("opaque vector words: finish=begin, begin/capacity retained", RelationProjection);
        Group("NEW length guards: no mutation on every rejected length", SafetyGuards);
        Group("all 59 scalar cases then partial/full reset", ScalarComposition);
        Group("three-pair, scalar, reset and 0x34 encoding sequences", PacketComposition);
        Console.WriteLine($"PASS {groups} groups; {assertions:N0} assertions. GS was not executed. No native/Host/client integration.");
    }

    private static void Group(string name, Action run)
    { run(); groups++; Console.WriteLine($"PASS {name}"); }
    private static void Check(bool condition, string reason)
    { assertions++; if (!condition) throw new Exception(reason); }
    private static void Equal(ReadOnlySpan<byte> actual, ReadOnlySpan<byte> expected, string where)
    {
        Check(actual.Length == expected.Length, where + " length");
        for (int i = 0; i < actual.Length; i++) Check(actual[i] == expected[i], $"{where} byte {i:x}: {actual[i]:x2}!={expected[i]:x2}");
    }
    private static byte[] Sentinel(int seed, int size = Size)
    {
        byte[] result = new byte[size];
        for (int i = 0; i < size; i++) result[i] = (byte)(1 + (i + seed) % 255);
        return result;
    }
    private static void U16(Span<byte> data, int at, ushort value) => BinaryPrimitives.WriteUInt16LittleEndian(data[at..], value);
    private static void U32(Span<byte> data, int at, uint value) => BinaryPrimitives.WriteUInt32LittleEndian(data[at..], value);
    private static void U64(Span<byte> data, int at, ulong value) => BinaryPrimitives.WriteUInt64LittleEndian(data[at..], value);
    private static ulong R64(ReadOnlySpan<byte> data, int at) => BinaryPrimitives.ReadUInt64LittleEndian(data[at..]);

    // Independently entered UNION oracle from native asm, not generated from
    // production code or SOURCE_MAP. Exact source-order witnesses are separate.
    private static readonly (int Start, int Length)[] FullZeroUnion =
    [(0xa0,4), (0xa8,0x1a), (0xc4,0x46), (0x10c,6), (0x114,0x1e),
     (0x134,0x18), (0x168,0x38), (0x1bc,1)];
    private static readonly (int Start, int Length)[] PartialZeroUnion =
    [(0xb0,12), (0xbe,2), (0xc4,0x40), (0x17e,4), (0x18c,2)];
    private static byte[] FullExpected(byte[] before, ulong owner, bool initialize = false)
    {
        byte[] result = (byte[])before.Clone();
        foreach (var (start, length) in FullZeroUnion) Array.Clear(result, start, length);
        U16(result, 0x146, 2);
        U64(result, 0x1a0, owner);
        if (initialize) Array.Clear(result, 0x150, 24);
        else Array.Copy(before, 0x150, result, 0x158, 8);
        return result;
    }
    private static byte[] PartialExpected(byte[] before)
    {
        byte[] result = (byte[])before.Clone();
        foreach (var (start, length) in PartialZeroUnion) Array.Clear(result, start, length);
        return result;
    }
    private static void NormalState(Span<byte> data, int slot, int count)
    {
        U32(data, 0xa0, (uint)slot); data[0x1bc] = (byte)count;
        U64(data, 0x150, 0x1000); U64(data, 0x158, 0x1020); U64(data, 0x160, 0x1040);
        U64(data, 0x1a0, 0x12340000);
    }
    private static void FullSentinels()
    {
        for (int seed=0; seed<255; seed++)
        for (int slot=0; slot<10; slot++)
        for (int count=0; count<=5; count++)
        {
            byte[] outer = Sentinel(seed, 37+Size+51);
            Span<byte> data = outer.AsSpan(37,Size); NormalState(data,slot,count);
            byte[] before = data.ToArray(), outside = (byte[])outer.Clone();
            ulong owner = 0x56780000UL + (uint)seed;
            Recovered_CheckerDataReset.Recovered_ResetDataState(data,owner);
            Equal(data,FullExpected(before,owner),"full");
            Equal(outer.AsSpan(0,37),outside.AsSpan(0,37),"prefix guard");
            Equal(outer.AsSpan(37+Size),outside.AsSpan(37+Size),"suffix guard");
            Equal(data.Slice(0x1a8,20),before.AsSpan(0x1a8,20),"physical stale pairs");
        }
    }
    private static void PartialSentinels()
    {
        Check(PartialZeroUnion.Sum(x=>x.Length)==84,"partial union size");
        for (int seed=0; seed<255; seed++)
        for (int slot=0; slot<10; slot++)
        for (int count=0; count<=5; count++)
        {
            byte[] outer = Sentinel(seed, 37+Size+51);
            Span<byte> data = outer.AsSpan(37,Size); NormalState(data,slot,count);
            byte[] before = data.ToArray(), outside = (byte[])outer.Clone();
            Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(data);
            Equal(data,PartialExpected(before),"partial");
            Equal(outer.AsSpan(0,37),outside.AsSpan(0,37),"prefix guard");
            Equal(outer.AsSpan(37+Size),outside.AsSpan(37+Size),"suffix guard");
            Check(data[0x1bc]==count,"partial preserves pending count");
        }
    }
    private static void Initialization()
    {
        for(int seed=0;seed<255;seed++)
        {
            byte[] data=Sentinel(seed),before=(byte[])data.Clone();
            Recovered_CheckerDataReset.Recovered_InitializeDataState(data);
            Equal(data,FullExpected(before,0,true),"initialize data subset");
            Check(BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(0x146))==2,"special initial WORD=2");
            Equal(data.AsSpan(0,0xa0),before.AsSpan(0,0xa0),"method table deliberately untouched");
            Equal(data.AsSpan(0x1a8,20),before.AsSpan(0x1a8,20),"init does not initialize physical pending");
        }
    }
    private static void Repetition()
    {
        byte[] data=Sentinel(19); NormalState(data,9,5);
        Recovered_CheckerDataReset.Recovered_ResetDataState(data,0x55);
        byte[] first=(byte[])data.Clone();
        for(int i=0;i<100;i++) { Recovered_CheckerDataReset.Recovered_ResetDataState(data,0x55); Equal(data,first,"repeat full"); }
        Recovered_CheckerDataReset.Recovered_ResetDataState(data,0x66);
        U64(first,0x1a0,0x66); Equal(data,first,"rebind changes owner only after reset");
        data=Sentinel(31); NormalState(data,8,4);
        Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(data); first=(byte[])data.Clone();
        for(int i=0;i<100;i++) { Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(data); Equal(data,first,"repeat partial"); }
    }
    private static void RelationProjection()
    {
        // These arbitrary-bit cases verify the NEW pure opaque representation,
        // not validity of the corresponding native pointer/container states.
        ulong[] words=[0,1,0x1000,0x1122334455667788,ulong.MaxValue];
        foreach(ulong begin in words) foreach(ulong finish in words) foreach(ulong capacity in words)
        {
            byte[] data=Sentinel(4); U64(data,0x150,begin); U64(data,0x158,finish); U64(data,0x160,capacity);
            byte[] before=(byte[])data.Clone();
            Recovered_CheckerDataReset.Recovered_ResetDataState(data,begin);
            Equal(data,FullExpected(before,begin),"opaque clear projection");
            Check(R64(data,0x150)==begin && R64(data,0x158)==begin && R64(data,0x160)==capacity,"retains allocation/capacity words");
        }
    }
    private static void SafetyGuards()
    {
        for(int length=0;length<=Size+64;length++)
        {
            if(length==Size) continue;
            for(int operation=0;operation<3;operation++)
            {
                byte[] data=Sentinel(5,length), before=(byte[])data.Clone(); bool thrown=false;
                try
                {
                    if(operation==0) Recovered_CheckerDataReset.Recovered_InitializeDataState(data);
                    else if(operation==1) Recovered_CheckerDataReset.Recovered_ResetDataState(data,0x77);
                    else Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(data);
                }
                catch(ArgumentException ex) { thrown=ex.Message.StartsWith("NEW safety guard:",StringComparison.Ordinal); }
                Check(thrown,"NEW exact-length rejection"); Equal(data,before,"guard atomicity");
            }
        }
    }
    private static readonly (Scalar Call, int[] Selectors)[] Cases =
    [
        (Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6,[0x0f,0x13,0x17,0x1a,0x1b,0x40,0x41]),
        (Recovered_ScalarPairAttributeHelpers.Recovered_Append532334,[0x11,0x15,0x18,0x19,0x25,0x27,0x29,0x2b]),
        (Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a,[0x2f,0x30,0x31,0x32,0x33,0x39,0x3a,0x3b]),
        (Recovered_ScalarPairAttributeHelpers.Recovered_Append5329b2,[0x34,0x35,0x36,0x37,0x38,0x3d,0x3e,0x3f,0x4f]),
        (Recovered_ScalarPairAttributeHelpers.Recovered_Append532b2e,[0x42,0x43,0x44,0x47,0x48,0x4a,0x4b,0x4d,0x4e,0x82,0x83,0x84,0x85,0x86,0x87,0x88,0x89,0x8a]),
        (Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00,[0x1c,0x59,0x5a,0x5b,0x5c,0x60,0x61,0x69,0x70])
    ];
    private static void ScalarComposition()
    {
        int visited=0;
        foreach(var (call,selectors) in Cases) foreach(int selector in selectors)
        {
            byte[] data=Sentinel(selector); Recovered_CheckerDataReset.Recovered_InitializeDataState(data);
            Recovered_CheckerDataReset.Recovered_ResetDataState(data,0x12340000);
            Check(AppendScalar(data,call,selector,0x89abcdef)==1,"scalar success");
            byte[] before=(byte[])data.Clone();
            Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(data);
            Equal(data,PartialExpected(before),"scalar then partial");
            byte[] partial=(byte[])data.Clone();
            Recovered_CheckerDataReset.Recovered_ResetDataState(data,0x12340000);
            Equal(data,FullExpected(partial,0x12340000),"scalar then full");
            Equal(data.AsSpan(0x1a8,20),before.AsSpan(0x1a8,20),"reset retains scalar pairs");
            Check(AppendScalar(data,call,selector,0)==1,"zero append after full reset has no invented dedup");
            visited++;
        }
        Check(visited==59,"all existing scalar cases");
    }
    private static void PacketComposition()
    {
        byte[] data=Sentinel(9); Recovered_CheckerDataReset.Recovered_InitializeDataState(data);
        Recovered_CheckerDataReset.Recovered_ResetDataState(data,0x12340000);
        Check(AppendThree(data,0x0f,0xabcd112233445566)==1,"three append after init");
        Check(AppendScalar(data,Cases[0].Call,0x1a,0x11223344)==1,"scalar fourth slot");
        Check(AppendScalar(data,Cases[5].Call,0x69,7)==1,"scalar fifth slot");
        Check(data[0x1bc]==5,"five active pairs");
        byte[] encoded=Recovered_S2C34Encoder.Recovered_EncodePending(0x10203040,ReadPairs(data).AsSpan(0,data[0x1bc]));
        Equal(encoded,Convert.FromHexString("341c000000403020100a0022110e0044330f0066551a00443369000700"),"five-pair sequence golden");
        byte[] before=(byte[])data.Clone();
        Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(data);
        Equal(data,PartialExpected(before),"partial preserves three-pair/cache/pending state");
        Check(R64(data,0xa8)==0xabcd112233445566 && data[0x1bc]==5,"partial does not clear a8/count");
        Check(AppendScalar(data,Cases[0].Call,0x1a,1)==0,"partial does not free capacity");
        Equal(Recovered_S2C34Encoder.Recovered_EncodePending(0x10203040,ReadPairs(data)),encoded,"partial leaves same pending encoding");
        byte[] stale=data.AsSpan(0x1a8,20).ToArray();
        Recovered_CheckerDataReset.Recovered_ResetDataState(data,0x12340000);
        Check(data[0x1bc]==0 && R64(data,0xa8)==0,"full clears active count/cache");
        Equal(data.AsSpan(0x1a8,20),stale,"full keeps old pending slots");
        Check(AppendScalar(data,Cases[0].Call,0x1a,0x55667788)==1,"new active prefix after reset");
        Equal(data.AsSpan(0x1ac,16),stale.AsSpan(4),"inactive stale four slots survive new append");
        Equal(Recovered_S2C34Encoder.Recovered_EncodePending(0x10203040,ReadPairs(data).AsSpan(0,1)),
            Convert.FromHexString("340c000000403020101a008877"),"one active pair encoding");

        // Cached-subset encoder reads exactly the reset output, with no getter.
        ushort[] words=new ushort[18];
        for(int i=0;i<18;i++) U16(data,0x17c+2*i,(ushort)(0x9000+i));
        before=(byte[])data.Clone(); Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(data);
        for(int i=0;i<18;i++) words[i]=BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(0x17c+2*i));
        byte[] subset=Recovered_S2C34Encoder.Recovered_EncodeCachedSubset18(0x10203040,words);
        for(int i=0;i<18;i++) Check(BinaryPrimitives.ReadUInt16LittleEndian(subset.AsSpan(11+4*i)) ==
            (i is 1 or 2 or 8 ? 0 : 0x9000+i),"partial subset indices 1/2/8 only");
        Recovered_CheckerDataReset.Recovered_ResetDataState(data,0x12340000);
        for(int i=0;i<18;i++) words[i]=BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(0x17c+2*i));
        subset=Recovered_S2C34Encoder.Recovered_EncodeCachedSubset18(0x10203040,words);
        for(int i=0;i<18;i++) Check(BinaryPrimitives.ReadUInt16LittleEndian(subset.AsSpan(11+4*i))==0,"full subset zero cache");
    }

    // TEST-ONLY lossless adapters. These are not production packet/checker mapping
    // APIs and assume no native record-struct layout or little-endian host runtime.
    private static Recovered_RawAttributePair[] ReadPairs(ReadOnlySpan<byte> data)
    {
        var pairs=new Recovered_RawAttributePair[5];
        for(int i=0;i<5;i++) pairs[i]=new(BinaryPrimitives.ReadUInt16LittleEndian(data[(0x1a8+4*i)..]),
            BinaryPrimitives.ReadUInt16LittleEndian(data[(0x1aa+4*i)..]));
        return pairs;
    }
    private static void WritePairs(Span<byte> data, Recovered_RawAttributePair[] pairs, int count)
    {
        for(int i=0;i<5;i++) { U16(data,0x1a8+4*i,pairs[i].RawType); U16(data,0x1aa+4*i,pairs[i].RawValue); }
        data[0x1bc]=(byte)count;
    }
    private static int AppendScalar(Span<byte> data, Scalar call, int selector, uint value)
    {
        var pairs=ReadPairs(data); int count=data[0x1bc];
        int result=call(selector,value,data.Slice(0xa8,0xa4),pairs,ref count);
        WritePairs(data,pairs,count); return result;
    }
    private static int AppendThree(Span<byte> data, int selector, ulong value)
    {
        var pairs=ReadPairs(data); int count=data[0x1bc]; ulong cache=R64(data,0xa8);
        int result=Recovered_ThreePairAttributeHelper.Recovered_Append(selector,value,ref cache,pairs,ref count);
        U64(data,0xa8,cache); WritePairs(data,pairs,count); return result;
    }
}
