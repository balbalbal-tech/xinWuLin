using System.Buffers.Binary;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.Slot5AttributeCaller;
using Jianxia2.Server.GS.CacheReset;

internal static class Program
{
    private static int checks;
    private static void Assert(bool condition, string message)
    { checks++; if (!condition) throw new InvalidOperationException(message); }
    private static string Hex(ReadOnlySpan<byte> value) => Convert.ToHexString(value).ToLowerInvariant();
    private static string Hash(ReadOnlySpan<byte> value) => Hex(SHA256.HashData(value));
    private static ulong Number(JsonNode n)
    {
        if (n is JsonValue v && v.TryGetValue<string>(out string? s))
            return s.StartsWith("0x", StringComparison.Ordinal) ? ulong.Parse(s[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture) : unchecked((ulong)long.Parse(s, CultureInfo.InvariantCulture));
        if (n is JsonValue signed && signed.TryGetValue<long>(out long i)) return unchecked((ulong)i);
        return n.GetValue<ulong>();
    }
    private static string Str(JsonNode n, string key) => n[key]!.GetValue<string>();
    private static void Same(JsonNode? expected, JsonNode? actual, string name)
    { Assert(JsonNode.DeepEquals(expected, actual), $"{name}: expected {expected}, actual {actual}"); }
    private static readonly (int Offset, int Bits)[] Caches =
    [(0x106,16),(0x108,16),(0x10c,32),(0x114,32),(0x110,16),(0x118,16),(0x11a,16),(0x11c,16),(0x11e,16),
     (0x120,16),(0x122,16),(0x124,16),(0x126,16),(0x12c,16),(0x12e,16),(0x130,16),(0x128,16),(0x12a,16)];

    private sealed class State
    {
        public readonly byte[] Base;
        public readonly byte[] Cache;
        public readonly Recovered_RawAttributePair[] Pairs = new Recovered_RawAttributePair[5];
        public int Count;
        public State(byte[] full)
        {
            Assert(full.Length == 0x1c0, "complete checker length");
            Base = (byte[])full.Clone(); Cache = new byte[0xa4]; Load(full);
        }
        public byte[] Full()
        {
            byte[] full = (byte[])Base.Clone(); Cache.CopyTo(full, 0xa8);
            for (int i=0; i<5; i++)
            {
                BinaryPrimitives.WriteUInt16LittleEndian(full.AsSpan(0x1a8+4*i), Pairs[i].RawType);
                BinaryPrimitives.WriteUInt16LittleEndian(full.AsSpan(0x1aa+4*i), Pairs[i].RawValue);
            }
            full[0x1bc] = unchecked((byte)Count); return full;
        }
        public void Load(byte[] full)
        {
            full.CopyTo(Base, 0); full.AsSpan(0xa8,0xa4).CopyTo(Cache); Count=unchecked((sbyte)full[0x1bc]);
            for (int i=0;i<5;i++) Pairs[i]=new(BinaryPrimitives.ReadUInt16LittleEndian(full.AsSpan(0x1a8+4*i)),BinaryPrimitives.ReadUInt16LittleEndian(full.AsSpan(0x1aa+4*i)));
        }
        public void Mutate(JsonNode mutation)
        {
            byte[] full=Full(); int offset=checked((int)Number(mutation["offset"]!));
            int bits=mutation["bits"]!.GetValue<int>(); ulong value=Number(mutation["value"]!);
            for(int i=0;i<bits/8;i++) full[offset+i]=unchecked((byte)(value>>(8*i)));
            Load(full);
        }
        public static State FromCase(JsonNode c)
        {
            byte[] full;
            if(c["state_hex"] is JsonNode provided) full=Convert.FromHexString(provided.GetValue<string>());
            else
            {
                full=Enumerable.Repeat(unchecked((byte)(c["sentinel"]?.GetValue<int>()??0xa5)),0x1c0).ToArray();
                foreach(var x in Caches) full.AsSpan(x.Offset,x.Bits/8).Clear();
                full[0x1bc]=unchecked((byte)(c["count"]?.GetValue<int>()??0));
            }
            State state=new(full);
            if(c["cache_values"] is JsonArray changes) foreach(JsonNode? change in changes) state.Mutate(change!);
            return state;
        }
    }

    private sealed class InvalidRead(string source) : Exception(source);

    // All actual read events come from production invocations of these real ports.
    // No cache/compare/helper/write/stop-stage event is synthesized as runtime evidence.
    private sealed class Ports(State state, JsonNode inputs) : IRecovered_Slot5Npc, IRecovered_Slot5OwnerMemory
    {
        public readonly JsonArray Reads=[];
        public readonly Dictionary<string,int> Consumed=new();
        private ulong Read(string name, ulong fallback, int bits=32, ulong? address=null, int? index=null)
        {
            int ordinal=Consumed.GetValueOrDefault(name); Consumed[name]=ordinal+1;
            JsonNode? item=inputs[name];
            if(item is JsonArray array) item=ordinal<array.Count?array[ordinal]:JsonValue.Create("MISSING_READ");
            if(item is JsonValue s && s.TryGetValue<string>(out string? marker) && marker is "INVALID" or "MISSING_READ" or "POISON") throw new InvalidRead(name);
            if(inputs.AsObject().ContainsKey(name) && item is null) throw new InvalidRead(name);
            JsonArray? mutations=(item as JsonObject)?["mutations"] as JsonArray;
            ulong value=item is JsonObject?Number(item["value"]!):item is null?fallback:Number(item);
            if(bits==32) value&=uint.MaxValue;
            JsonObject row=new(){["source"]=name,["ordinal"]=ordinal+1,["bits"]=bits,["value"]=value,["state_before_sha256"]=Hash(state.Full())};
            JsonArray arguments=[];
            if(address is not null) arguments.Add(address.Value);
            if(index is not null) arguments.Add(index.Value);
            row["arguments"]=arguments;
            Reads.Add(row);
            if(mutations is not null) foreach(JsonNode? mutation in mutations) state.Mutate(mutation!);
            if(inputs["source_hooks"] is JsonArray hooks)
                foreach(JsonNode? hook in hooks)
                    if(Str(hook!,"source")==name && (hook!["ordinal"]?.GetValue<int>()??1)==ordinal+1) state.Mutate(hook);
            return value;
        }
        public uint ReadRawFlags138()=>unchecked((uint)Read("npc_flag",0x200));
        public int ReadOwnerIndex13c()=>unchecked((int)Read("npc_owner_index",0));
        public uint ReadAttribute32(int index)=>unchecked((uint)Read($"attribute_{index:x}",0,index:index));
        public ulong ReadGlobalAddress1e8e4c8()=>Read("global_object",0x1000,64);
        public ulong ReadPoolPointer12a9e0(ulong address)
        { if(address==0) throw new InvalidRead("global_pool"); return Read("global_pool",0x2000,64,address); }
        public int ReadPoolCount8(ulong address)
        { if(address==0) throw new InvalidRead("pool_count"); return unchecked((int)Read("pool_count",1,32,address)); }
        public ulong ReadPoolArray0(ulong address)
        { if(address==0) throw new InvalidRead("pool_array"); return Read("pool_array",0x3000,64,address); }
        public ulong ReadPoolEntry64(ulong address,int index)
        { if(address==0) throw new InvalidRead("owner_entry"); return Read("owner_entry",0x4000,64,address,index); }
        public uint ReadOwnerDword92a90(ulong address)
        { if(address==0) throw new InvalidRead("owner_92a90"); return unchecked((uint)Read("owner_92a90",0,32,address)); }
    }

    private static JsonObject RunCase(JsonNode fixture, State? previous=null)
    {
        JsonNode c=fixture["case"]!, expected=fixture["expected"]!; string id=Str(c,"id");
        State state=previous??State.FromCase(c);
        if(previous is null) Assert(State.FromCase(c).Full().SequenceEqual(state.Full()), id+" actual initial state");
        Ports ports=new(state,c["inputs"]??new JsonObject()); Exception? failure=null;
        try { Recovered_Slot5AttributeCaller.Recovered_Run(state.Cache,state.Pairs,ref state.Count,ports,ports); }
        catch(Exception ex) { failure=ex; }
        bool invalid=Str(expected,"stop")=="invalid_source_precondition";
        Assert(invalid ? failure is InvalidRead or InvalidOperationException : failure is null,id+" exception domain: "+failure);
        byte[] actual=state.Full();
        Assert(Convert.FromHexString(Str(expected,"final_checker_hex")).AsSpan().SequenceEqual(actual),id+" all 448 final bytes");
        Assert(Str(expected,"state_sha256")==Hash(actual),id+" final state hash");
        Same(expected["sources"],ports.Reads,id+" real source ports and complete-state boundary hashes");
        Assert(expected["count"]!.GetValue<int>()==state.Count,id+" count");
        return new(){["id"]=id,["result"]="PASS",["source_count"]=ports.Reads.Count,["trace_sha256"]=Hash(Encoding.UTF8.GetBytes(ports.Reads.ToJsonString())),["state_sha256"]=Hash(actual),["count"]=state.Count,["exception"]=failure?.GetType().Name};
    }

    private sealed class NoReads:IRecovered_Slot5Npc,IRecovered_Slot5OwnerMemory
    {
        public int Calls;
        private ulong Fail(){Calls++;throw new Exception("unexpected source read before guard");}
        public uint ReadRawFlags138()=>(uint)Fail(); public int ReadOwnerIndex13c()=>(int)Fail();
        public uint ReadAttribute32(int i)=>(uint)Fail(); public ulong ReadGlobalAddress1e8e4c8()=>Fail();
        public ulong ReadPoolPointer12a9e0(ulong a)=>Fail(); public int ReadPoolCount8(ulong a)=>(int)Fail();
        public ulong ReadPoolArray0(ulong a)=>Fail(); public ulong ReadPoolEntry64(ulong a,int i)=>Fail();
        public uint ReadOwnerDword92a90(ulong a)=>(uint)Fail();
    }
    private static void Guard(Span<byte> cache,Span<Recovered_RawAttributePair> pairs,ref int count,Type type,string label)
    {
        byte[] before=cache.ToArray(),beforePairs=MemoryMarshal.AsBytes(pairs).ToArray();int old=count;NoReads ports=new();Exception? failure=null;
        try{Recovered_Slot5AttributeCaller.Recovered_Run(cache,pairs,ref count,ports,ports);}catch(Exception ex){failure=ex;}
        Assert(failure?.GetType()==type,label+" expected exception");Assert(ports.Calls==0,label+" no reads");
        Assert(cache.SequenceEqual(before)&&MemoryMarshal.AsBytes(pairs).SequenceEqual(beforePairs)&&count==old,label+" no writes");
    }
    private static int NewGuards()
    {
        int n=0,count=0;byte[] cache=new byte[0xa4];Recovered_RawAttributePair[] pairs=new Recovered_RawAttributePair[5];
        foreach(int len in new[]{0,0xa3,0xa5}){Guard(new byte[len],pairs,ref count,typeof(ArgumentException),"cache shape");n++;}
        foreach(int len in new[]{0,4,6}){Guard(cache,new Recovered_RawAttributePair[len],ref count,typeof(ArgumentException),"pair shape");n++;}
        foreach(int invalid in new[]{-1,6,127,128,int.MinValue,int.MaxValue}){count=invalid;Guard(cache,pairs,ref count,typeof(InvalidOperationException),"count");n++;}
        count=0;byte[] shared=new byte[256];
        Guard(shared.AsSpan(0,0xa4),MemoryMarshal.Cast<byte,Recovered_RawAttributePair>(shared.AsSpan(0x90,20)),ref count,typeof(ArgumentException),"cache-pair alias");n++;
        int[] cc=new int[41];Guard(MemoryMarshal.AsBytes(cc.AsSpan()),pairs,ref cc[0],typeof(ArgumentException),"cache-count alias");n++;
        int[] pc=new int[5];Guard(cache,MemoryMarshal.Cast<int,Recovered_RawAttributePair>(pc.AsSpan()),ref pc[0],typeof(ArgumentException),"pair-count alias");n++;
        Exception? missing=null;try{Recovered_Slot5AttributeCaller.Recovered_Run(cache,pairs,ref count,null,null);}catch(Exception ex){missing=ex;}
        Assert(missing is NullReferenceException&&count==0,"null NPC fails at actual first flag invocation, not successful skip");n++;
        return n;
    }

    private static JsonArray RunLinked(string folder)
    {
        string file=Path.Combine(folder,"linked_fixtures.jsonl");
        Assert(Hash(File.ReadAllBytes(file))==FrozenInputs.LinkedSha256,"linked/reset frozen identity");
        JsonArray results=[];
        foreach(string line in File.ReadLines(file))
        {
            Assert(!string.IsNullOrWhiteSpace(line),"no empty linked fixture line");
            JsonNode scenario=JsonNode.Parse(line)!;string id=Str(scenario,"id");
            State state=new(Convert.FromHexString(Str(scenario,"initial_checker_hex")));JsonArray calls=[];int call=0;
            foreach(JsonNode? item in scenario["calls"]!.AsArray())
            {
                JsonNode row=item!,boundary=row["before"]!;byte[] full=state.Full();
                switch(Str(boundary,"operation"))
                {
                    case "none":break;
                    case "count_only_drain":state.Count=0;full[0x1bc]=0;Assert(full.AsSpan().SequenceEqual(state.Full()),id+" count-only outer drain");break;
                    case "original_full_reset_boundary":Recovered_CheckerDataReset.Recovered_ResetDataState(full,Number(boundary["owner"]!));state.Load(full);break;
                    case "original_partial_reset_boundary":Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(full);state.Load(full);break;
                    default:throw new InvalidOperationException("unexpected boundary operation");
                }
                Assert(Convert.FromHexString(Str(row,"expected_boundary_checker_hex")).AsSpan().SequenceEqual(state.Full()),id+" full actual reset/drain boundary");
                row["case"]!["id"]=id+"/call"+(++call).ToString(CultureInfo.InvariantCulture);
                calls.Add(RunCase(row,state));
            }
            Assert(call>=1,id+" linked or reset-boundary calls must really run");
            results.Add(new JsonObject{["id"]=id,["result"]="PASS",["calls"]=calls});
        }
        Assert(results.Count==FrozenInputs.LinkedCount&&results.Count>0,"non-vacuous linked/reset scenario count");
        return results;
    }

    private static int Main()
    {
        string folder=Environment.GetEnvironmentVariable("SLOT5_ORACLE_DIRECTORY")??throw new InvalidOperationException("SLOT5_ORACLE_DIRECTORY required");
        string fixtureFile=Path.Combine(folder,"fixtures.jsonl");
        Assert(Hash(File.ReadAllBytes(fixtureFile))==FrozenInputs.FixtureSha256,"frozen independent fixture identity");
        JsonArray results=[];int cases=0;
        foreach(string line in File.ReadLines(fixtureFile))
        {
            Assert(!string.IsNullOrWhiteSpace(line),"no empty frozen fixture line");
            JsonNode row=JsonNode.Parse(line)!;results.Add(RunCase(row));cases++;
        }
        Assert(cases==FrozenInputs.FixtureCount&&cases>0,"non-vacuous exact fixture count");
        JsonArray linked=RunLinked(folder);
        int guards=NewGuards();
        JsonObject result=new(){["result"]="PASS",["source_cases"]=cases,["linked_scenarios"]=linked.Count,["linked_results"]=linked,["new_guard_cases"]=guards,["checks"]=checks,["actual_cases"]=results};
        string output=Environment.GetEnvironmentVariable("SLOT5_ACTUAL_RESULTS")??throw new InvalidOperationException("SLOT5_ACTUAL_RESULTS required");
        File.WriteAllText(output,result.ToJsonString(new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine($"PASS: slot5 independent cases={cases}; linked={linked.Count}; NEW guards={guards}; checks={checks}; full bytes and true source ports compared in memory.");
        return 0;
    }
}
