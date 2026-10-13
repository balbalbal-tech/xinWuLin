using System.Buffers.Binary;
using System.Globalization;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.CacheReset;
using Jianxia2.Server.GS.IndexedAttributeHelpers;
using Jianxia2.Server.GS.ScalarPairAttributeHelpers;

internal static class Program
{
    private const int Size = 0x1c0;
    private const int CountOffset = 0x1bc;
    private static long assertions;
    private static int groups;
    private sealed record Row(uint Function, uint Input, int CacheOffset, ushort WireType);
    private static Row[] oracle = [];

    public static void Main()
    {
        oracle = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "oracle.tsv"))
            .Where(x => x.Length != 0 && !x.StartsWith('#') && !x.StartsWith("function"))
            .Select(x => x.Split('\t')).Select(x => new Row(Hex(x[0]), Hex(x[1]),
                checked((int)Hex(x[2])), checked((ushort)Hex(x[3])))).ToArray();
        Check(oracle.Length == 29 && oracle.Select(x => (x.Function,x.Input)).Distinct().Count() == 29, "independent 29-case oracle");
        Group("all 29 ELF-derived mappings x counts0..5 x value bit patterns x sentinel rotations", MappingMatrix);
        Group("full WORD selector domain, high WORD non-aliases and wrapped signed32 boundaries", SelectorDomain);
        Group("all eighteen broadcast indices in caller order, table order and cache order", BroadcastOrder);
        Group("no dedup; all five slots; slot9 index10 aliases broadcast0 exactly", RepetitionAndOverlap);
        Group("NEW view/count/index guards: every corrupt byte count and state preservation", SafetyGuards);
        Group("independent literal ordinary/cached18 0x34 goldens and source-state preservation", PacketGoldens);
        Group("unmodified three-pair/scalar/reset cores composed with indexed view", PreviousCoreComposition);
        Console.WriteLine($"PASS {groups} groups; {assertions:N0} assertions. GS was not executed. No Host/client/scheduler/network integration.");
    }

    private static uint Hex(string text) => uint.Parse(text.StartsWith("0x") ? text[2..] : text, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    private static void Group(string name, Action run) { run(); groups++; Console.WriteLine("PASS " + name); }
    private static void Check(bool condition, string why)
    { assertions++; if (!condition) throw new Exception(why); }
    private static void Equal(ReadOnlySpan<byte> actual, ReadOnlySpan<byte> expected, string why)
    {
        Check(actual.Length == expected.Length, why + " length");
        assertions += actual.Length;
        if (!actual.SequenceEqual(expected))
        {
            int at = 0; while (at < actual.Length && actual[at] == expected[at]) at++;
            throw new Exception($"{why}: byte {at:x} differs");
        }
    }
    private static byte[] Sentinel(int seed, int size = Size)
    {
        byte[] data = new byte[size];
        for (int i = 0; i < size; i++) data[i] = (byte)(1 + (i + seed) % 255);
        return data;
    }
    private static void U16(Span<byte> data, int at, ushort value) => BinaryPrimitives.WriteUInt16LittleEndian(data[at..], value);
    private static ushort R16(ReadOnlySpan<byte> data, int at) => BinaryPrimitives.ReadUInt16LittleEndian(data[at..]);
    private static int Append(uint function, int input, uint value, Span<byte> data) => function switch
    {
        0x5330c8 => Recovered_IndexedAttributeHelpers.Recovered_Append5330c8DefaultGlobals(input, value, data),
        0x5331aa => Recovered_IndexedAttributeHelpers.Recovered_Append5331aaDefaultTable(input, value, data),
        _ => throw new Exception("bad test oracle function")
    };
    private static byte[] Expected(byte[] before, Row row, uint value)
    {
        byte[] expected = (byte[])before.Clone();
        int count = before[CountOffset];
        if (count == 5) return expected;
        U16(expected, row.CacheOffset, unchecked((ushort)value));
        U16(expected, 0x1a8 + 4 * count, row.WireType);
        U16(expected, 0x1aa + 4 * count, unchecked((ushort)value));
        expected[CountOffset]++;
        return expected;
    }
    private static void MappingMatrix()
    {
        uint[] values = [0,1,0xffff,0x10000,0x12345678,0x89abcdef,0x80000000,0x7fffffff,0xffffffff,0x00008000,0xffff0001,0x5aa5a55a];
        foreach (Row row in oracle)
        foreach (int seed in new[] {0,1,17,63,127,191,254})
        for (int count = 0; count <= 5; count++)
        foreach (uint value in values)
        {
            byte[] outer = Sentinel(seed, 37 + Size + 51);
            Span<byte> data = outer.AsSpan(37, Size); data[CountOffset] = (byte)count;
            byte[] before = data.ToArray(), originalOuter = (byte[])outer.Clone();
            int result = Append(row.Function, unchecked((int)row.Input), value, data);
            Check(result == (count < 5 ? 1 : 0), "native normal return");
            Equal(data, Expected(before,row,value), "all checker bytes and physical pending slots");
            Equal(outer.AsSpan(0,37),originalOuter.AsSpan(0,37),"slice prefix");
            Equal(outer.AsSpan(37+Size),originalOuter.AsSpan(37+Size),"slice suffix");
        }
    }
    private static void CheckSelector(uint selector, int count)
    {
        byte[] data = Sentinel(count); data[CountOffset] = (byte)count;
        byte[] before = (byte[])data.Clone();
        Row? row = oracle.FirstOrDefault(x => x.Function == 0x5330c8 && x.Input == selector);
        int result = Append(0x5330c8, unchecked((int)selector), 0x1234beef, data);
        Check(result == (row is not null && count < 5 ? 1 : 0), "full32 selector outcome");
        Equal(data, row is null ? before : Expected(before,row,0x1234beef),"selector full-state outcome");
    }
    private static void SelectorDomain()
    {
        for (uint selector=0; selector<=0xffff; selector++)
        { CheckSelector(selector,0); CheckSelector(selector,5); }
        foreach (Row row in oracle.Where(x=>x.Function==0x5330c8))
        foreach (uint high in new uint[] {0x10000,0x7fff0000,0x80000000,0xffff0000})
        for (int count=0; count<=5; count++) CheckSelector(row.Input | high,count);
        foreach (uint selector in new uint[] {0,0x71,0x72,0x7b,0x7c,0x7d,0x80000000,0x7fffffff,0xffffffff,0x80000071,0x80000072,0x8000007c,0xffffff71,0xffffff72})
        for (int count=0; count<=5; count++) CheckSelector(selector,count);
        uint random=0x6b7981ab;
        for (int i=0;i<20000;i++)
        { random=unchecked(random*1664525+1013904223); CheckSelector(random,i%6); }
    }
    private static void BroadcastOrder()
    {
        int[] callerOrder=[0,1,3,2,4,5,6,8,7,9,10,11,12,13,14,15,16,17];
        byte[] data=Sentinel(33); data[CountOffset]=0;
        ushort[] wanted=new ushort[18];
        foreach (int index in callerOrder)
        {
            // Test-harness batch boundary, not production drain/scheduler/reset.
            if(data[CountOffset]==5) data[CountOffset]=0;
            int count=data[CountOffset];
            Row row=oracle.Single(x=>x.Function==0x5331aa && x.Input==(uint)index);
            uint value=0xffff8000U+(uint)index; byte[] before=(byte[])data.Clone();
            Check(Append(0x5331aa,index,value,data)==1,"all18 success");
            Equal(data,Expected(before,row,value),"all18 individual state");
            Check(R16(data,0x1a8+4*count)==row.WireType,"table index not caller order");
            wanted[index]=unchecked((ushort)value);
        }
        for(int index=0;index<18;index++) Check(R16(data,0x17c+2*index)==wanted[index],"all18 final cache");
    }
    private static void RepetitionAndOverlap()
    {
        foreach (uint function in new uint[]{0x5330c8,0x5331aa})
        {
            Row row=oracle.First(x=>x.Function==function);
            byte[] data=Sentinel(97); data[CountOffset]=0; U16(data,row.CacheOffset,0xabcd);
            for(int count=0;count<5;count++)
            {
                byte[] before=(byte[])data.Clone();
                Check(Append(function,unchecked((int)row.Input),0xabcd,data)==1,"same-value still appends");
                Equal(data,Expected(before,row,0xabcd),"same-value exact-state");
            }
            byte[] full=(byte[])data.Clone();
            Check(Append(function,unchecked((int)row.Input),0xdeadbeef,data)==0,"capacity failure");
            Equal(data,full,"count5 retains every byte");
        }
        byte[] overlap=Sentinel(71);overlap[CountOffset]=0;
        Check(Append(0x5330c8,0x7c,0x12345678,overlap)==1,"helper-only index10");
        Check(R16(overlap,0x17c)==0x5678,"index10 real overlap");
        Check(Append(0x5331aa,0,0xabcd4321,overlap)==1,"broadcast0 after index10");
        Check(R16(overlap,0x17c)==0x4321,"same physical cache location");
        Check(R16(overlap,0x1a8)==0x7c && R16(overlap,0x1aa)==0x5678 && R16(overlap,0x1ac)==0x1e,"distinct pending types retained");
    }
    private static void SafetyGuards()
    {
        foreach(uint function in new uint[]{0x5330c8,0x5331aa})
        {
            int input=function==0x5330c8?0x72:0;
            for(int length=0;length<=512;length++)
            {
                if(length==Size) continue;
                byte[] data=Sentinel(4,length),before=(byte[])data.Clone();bool threw=false;
                try{Append(function,input,0xffffffff,data);}catch(ArgumentException){threw=true;}
                Check(threw,"NEW exact length guard"); Equal(data,before,"bad length no mutation");
            }
            for(int count=6;count<=255;count++)
            {
                byte[] data=Sentinel(count);data[CountOffset]=(byte)count;byte[] before=(byte[])data.Clone();bool threw=false;
                try{Append(function,input,0xffffffff,data);}catch(InvalidOperationException){threw=true;}
                Check(threw,"NEW invalid unsigned/signed BYTE count"); Equal(data,before,"bad count no mutation");
            }
        }
        foreach(int index in new[]{int.MinValue,-65536,-18,-1,18,19,255,65536,int.MaxValue})
        for(int count=0;count<=5;count++)
        {
            byte[] data=Sentinel(count);data[CountOffset]=(byte)count;byte[] before=(byte[])data.Clone();bool threw=false;
            try{Append(0x5331aa,index,0xffffffff,data);}catch(ArgumentOutOfRangeException){threw=true;}
            Check(threw,"NEW invalid broadcast index"); Equal(data,before,"bad index no mutation, including count5");
        }
    }
    private static Recovered_RawAttributePair[] Pending(byte[] data)
        => Enumerable.Range(0,data[CountOffset]).Select(i=>new Recovered_RawAttributePair(R16(data,0x1a8+4*i),R16(data,0x1aa+4*i))).ToArray();
    private static ushort[] Cached(byte[] data)=>Enumerable.Range(0,18).Select(i=>R16(data,0x17c+2*i)).ToArray();
    private static void PacketGoldens()
    {
        var golden=File.ReadLines(Path.Combine(AppContext.BaseDirectory,"goldens.tsv"))
            .Where(x=>x.Length!=0&&!x.StartsWith('#')&&!x.StartsWith("name"))
            .Select(x=>x.Split('\t')).ToDictionary(x=>x[0],x=>Convert.FromHexString(x[1]));
        byte[] data=Sentinel(13);data[CountOffset]=0;
        for(int i=0;i<18;i++)U16(data,0x17c+2*i,(ushort)(0x9000+i));
        Check(Append(0x5330c8,0x72,0xdeadbeef,data)==1,"golden slot9 first");
        Check(Append(0x5330c8,0x7c,0xabcd1234,data)==1,"golden slot9 extra overlap");
        Check(Append(0x5331aa,2,0x7654face,data)==1,"golden table index2");
        Check(Append(0x5331aa,7,0xffff8001,data)==1,"golden table index7");
        Check(Append(0x5331aa,8,0x1234ffff,data)==1,"golden table index8");
        byte[] before=(byte[])data.Clone();
        Equal(Recovered_S2C34Encoder.Recovered_EncodePending(0x12345678,Pending(data)),golden["ordinary"],"ordinary independent golden");
        Equal(Recovered_S2C34Encoder.Recovered_EncodeCachedSubset18(0x12345678,Cached(data)),golden["cached18"],"cached18 independent golden");
        Equal(data,before,"encoder does not drain or refresh");
        Check(data[CountOffset]==5,"count remains5 after encoding");
    }
    private static void PreviousCoreComposition()
    {
        byte[] data=Sentinel(51);Recovered_CheckerDataReset.Recovered_InitializeDataState(data);
        Check(data[CountOffset]==0 && R16(data,0x146)==2,"prior initializer");
        Check(Append(0x5330c8,0x72,0x12345678,data)==1,"indexed before partial reset");
        Check(Append(0x5331aa,1,0xabcdef01,data)==1,"broadcast before partial reset");
        byte[] pairBytes=data.AsSpan(0x1a8,20).ToArray();
        Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(data);
        Check(data[CountOffset]==2 && R16(data,0x168)==0x5678 && R16(data,0x17e)==0,"prior partial reset cache distinctions");
        Equal(data.AsSpan(0x1a8,20),pairBytes,"partial reset stale pairs survive");
        Recovered_CheckerDataReset.Recovered_ResetDataState(data,0x0123456789abcdef);
        Check(data[CountOffset]==0,"prior full reset count0");
        Equal(data.AsSpan(0x1a8,20),pairBytes,"full reset stale pairs survive");
        // Existing typed APIs stay unchanged. Copy bridge is test-only and NEW;
        // no aliasing assumption or production adapter is added to either core.
        var pairs=new Recovered_RawAttributePair[5];int count=0;ulong cache=0;
        Check(Recovered_ThreePairAttributeHelper.Recovered_Append(0x0f,0x1122334455667788,ref cache,pairs,ref count)==1,"prior three-pair");
        Check(cache==0x1122334455667788 && count==3,"prior three-pair full64 cache");
        byte[] scalarCache=data.AsSpan(0xa8,0xa4).ToArray();
        Check(Recovered_ScalarPairAttributeHelpers.Recovered_Append53284a(0x2f,0x1234beef,scalarCache,pairs,ref count)==1,"prior scalar word");
        for(int i=0;i<5;i++){U16(data,0x1a8+4*i,pairs[i].RawType);U16(data,0x1aa+4*i,pairs[i].RawValue);}
        data[CountOffset]=(byte)count;BinaryPrimitives.WriteUInt64LittleEndian(data.AsSpan(0xa8),cache);
        Check(Append(0x5331aa,17,0xabcd8001,data)==1,"indexed fifth slot");
        var encoded=Recovered_S2C34Encoder.Recovered_EncodePending(0x12345678,Pending(data));
        Equal(encoded,Convert.FromHexString("341c000000785634120a0044330e0066550f0088772f00efbe81000180"),"mixed three/scalar/indexed golden");
        Check(BinaryPrimitives.ReadUInt64LittleEndian(data.AsSpan(0xa8))==cache,"indexed preserves original full64 cache");
        byte[] full=(byte[])data.Clone();Check(Append(0x5330c8,0x73,123,data)==0,"mixed full rejection");Equal(data,full,"mixed failure state");
    }
}
