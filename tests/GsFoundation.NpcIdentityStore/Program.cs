using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;

static class Program
{
    static int cases;static long checks;
    static void Check(bool b,string why="assertion"){checks++;if(!b)throw new Exception(why);}
    static void Run(string name,Action body){body();cases++;Console.WriteLine("PASS "+name);}
    static void Throws<T>(Action body) where T:Exception {try{body();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static FieldInfo Field(string name)=>typeof(Recovered_NpcFreshConstruction).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)??throw new Exception(name);
    static Recovered_NpcFreshConstruction Fresh(){var r=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c();Check(r.NewFailure is null);return r.State??throw new Exception("construction");}
    static int Main()
    {
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"identity-contract.json")));
        Run("fresh identity remains original zero and no store observation is invented",()=>{
            using var x=Fresh();Check(x.CurrentIdentityAt08==0);Check(x.CopyLastIdentityStoreObservation() is null);Check(x.CopyInitializationFacts().Any(f=>f.Offset==8&&f.Value==0));
        });
        Run("same-root DWORD store matches exact proved source PC and width",()=>{
            var proof=json.RootElement.GetProperty("storeProof").GetProperty("writes")[0];using var x=Fresh();x.Recovered_StoreIdentityAt4d4878(0x89abcdef);Check(x.CurrentIdentityAt08==0x89abcdef);
            var o=x.CopyLastIdentityStoreObservation()!.Value;Check(o.SourceSite==proof.GetProperty("site").GetInt32());Check(o.Offset==proof.GetProperty("offset").GetInt32());Check(o.Width==proof.GetProperty("width").GetInt32());Check(o.SourceIdentityBits==0x89abcdef);
            Check(x.CopyCurrentRange(8,4).Select(b=>b.Value).SequenceEqual(new byte?[]{0xef,0xcd,0xab,0x89}));
        });
        Run("every uint32 boundary including zero and skipped counter residues is accepted",()=>{
            using var x=Fresh();foreach(uint value in new uint[]{0,1,0x7fd,0x7fe,0x7ff,0x800,10000,10001,0x7fffffff,0x80000000,0xfffffffe,uint.MaxValue,0}){
                x.Recovered_StoreIdentityAt4d4878(value);Check(x.CurrentIdentityAt08==value);Check(x.CopyLastIdentityStoreObservation()!.Value.SourceIdentityBits==value);
            }
            Check(x.CopyLastIdentityStoreObservation().HasValue,"zero is a real write, not unknown");
        });
        Run("unknown prior identity is overwritten without an invented pre-read guard",()=>{
            using var x=Fresh();var a=(Recovered_NpcCurrentByte[])Field("current").GetValue(x)!;for(int i=8;i<12;i++)a[i]=new(i,false,null,null,null);
            Throws<InvalidOperationException>(()=>{_ = x.CurrentIdentityAt08;});x.Recovered_StoreIdentityAt4d4878(0);Check(x.CurrentIdentityAt08==0);Check(x.CopyCurrentRange(8,4).All(b=>b.IsKnown&&b.Value==0));
        });
        Run("all other 6700 current byte facts survive identity mutation",()=>{
            using var x=Fresh();x.Recovered_SetupIndexAt5ae3ee(731);x.Recovered_EnterHeartbeatAt5aa094(0xff123456);var before=x.CopyCurrentRange(0,0x1a30);x.Recovered_StoreIdentityAt4d4878(uint.MaxValue);var after=x.CopyCurrentRange(0,0x1a30);
            for(int i=0;i<after.Length;i++)if(i<8||i>=12)Check(after[i]==before[i],"outside DWORD "+i);
            Check(x.CurrentIndexAt0c==731&&x.CurrentFrameStampAt18e8==0xff123456&&x.CurrentKindAt15c==0);Check(after.Count(b=>!b.IsKnown)==before.Count(b=>!b.IsKnown));
        });
        Run("constructor and index heartbeat histories remain independent and unchanged",()=>{
            using var x=Fresh();x.Recovered_SetupIndexAt5ae3ee(2);x.Recovered_EnterHeartbeatAt5aa094(1);var facts=x.CopyInitializationFacts();var pre=x.CopyPreResetConstructorHistory();var index=x.CopyLastIndexSetupTrace();var heartbeat=x.CopyLastHeartbeatEntryTrace();
            int[] offsets=[0,0x1c0,0xef8,0x1058,0x1228,0x1240,0x1388,0x144c,0x14d8,0x1928];var children=offsets.Select(x.CopyConstructorHistory).ToArray();x.Recovered_StoreIdentityAt4d4878(9);
            Check(facts.SequenceEqual(x.CopyInitializationFacts()));Check(pre.SequenceEqual(x.CopyPreResetConstructorHistory()));Check(index.SequenceEqual(x.CopyLastIndexSetupTrace()));Check(heartbeat.SequenceEqual(x.CopyLastHeartbeatEntryTrace()));for(int i=0;i<offsets.Length;i++)Check(children[i].SequenceEqual(x.CopyConstructorHistory(offsets[i])));
        });
        Run("all held tree list map node child owner and backing identities are preserved",()=>{
            using var x=Fresh();x.Recovered_SetupIndexAt5ae3ee(4);var map=(Dictionary<(string,ulong),object>)Field("addresses").GetValue(x)!;var refs=map.ToArray();var bytes=x.CopyCurrentIndexBacking();var accounting=x.ReadManagedAccounting();x.Recovered_StoreIdentityAt4d4878(100);
            foreach(var p in refs)Check(ReferenceEquals(p.Value,map[p.Key]));Check(bytes.SequenceEqual(x.CopyCurrentIndexBacking()));Check(accounting==x.ReadManagedAccounting());Check(ReferenceEquals(x.CurrentOwnerAt118,x));Check(ReferenceEquals(x.CurrentEf8.OwnerAtB8,x));Check(ReferenceEquals(x.CurrentChild1240.OwnerAtA8,x));
        });
        Run("identity is not derived from index and repeated values have no uniqueness gate",()=>{
            using var a=Fresh();using var b=Fresh();a.Recovered_SetupIndexAt5ae3ee(3);b.Recovered_SetupIndexAt5ae3ee(4);a.Recovered_StoreIdentityAt4d4878(77);b.Recovered_StoreIdentityAt4d4878(77);Check(a.CurrentIdentityAt08==b.CurrentIdentityAt08);Check(a.CurrentIndexAt0c!=b.CurrentIndexAt0c);Check(!ReferenceEquals(a,b));a.Recovered_StoreIdentityAt4d4878(77);Check(a.CurrentIdentityAt08==77);
        });
        Run("source counter arithmetic stays separate and zero wrap is not skipped",()=>{
            uint provenSeed=json.RootElement.GetProperty("seed").GetProperty("value").GetUInt32();Check(provenSeed==10000);Check(Recovered_ActorIdentity.Recovered_AdvanceRawCounter(provenSeed)==10001);
            foreach(var (input,expected) in new(uint,uint)[]{(0,1),(0x7fd,0x7fe),(0x7fe,0x800),(uint.MaxValue,0),(0xfffffffe,0)}){
                uint observedResult=Recovered_ActorIdentity.Recovered_AdvanceRawCounter(input);Check(observedResult==expected);using var x=Fresh();x.Recovered_StoreIdentityAt4d4878(observedResult);Check(x.CurrentIdentityAt08==expected);
            }
            Check(!json.RootElement.GetProperty("seed").GetProperty("productionInitializerImplemented").GetBoolean());Check(!json.RootElement.GetProperty("registry").GetProperty("implemented").GetBoolean());
        });
        Run("latest observation is an owned bounded nullable value across repeated stores",()=>{
            using var x=Fresh();x.Recovered_StoreIdentityAt4d4878(10);var old=x.CopyLastIdentityStoreObservation()!.Value;var altered=old with { SourceIdentityBits=20 };Check(altered.SourceIdentityBits==20&&x.CurrentIdentityAt08==10);
            for(uint i=0;i<10000;i++)x.Recovered_StoreIdentityAt4d4878(i);Check(x.CopyLastIdentityStoreObservation()!.Value.SourceIdentityBits==9999);Check(old.SourceIdentityBits==10);Check(Field("lastIdentityStore").FieldType==typeof(Recovered_NpcIdentityStoreObservation?));
        });
        Run("disposed root rejects before any byte or latest-observation mutation",()=>{
            var x=Fresh();x.Recovered_StoreIdentityAt4d4878(55);var trace=x.CopyLastIdentityStoreObservation();var a=(Recovered_NpcCurrentByte[])Field("current").GetValue(x)!;var before=(Recovered_NpcCurrentByte[])a.Clone();x.Dispose();Throws<ObjectDisposedException>(()=>x.Recovered_StoreIdentityAt4d4878(56));Check(trace==x.CopyLastIdentityStoreObservation());Check(before.SequenceEqual(a));Check(x.ReadManagedAccounting().LiveLogicalBytes==0);
        });
        Run("10000 random uint32 writes preserve source bits and neighboring index",()=>{
            using var x=Fresh();x.Recovered_SetupIndexAt5ae3ee(int.MinValue);var r=new Random(4117);
            for(int i=0;i<10000;i++){uint value=(uint)r.NextInt64(0,1L<<32);x.Recovered_StoreIdentityAt4d4878(value);Check(x.CurrentIdentityAt08==value);Check(x.CurrentIndexAt0c==int.MinValue);Check(x.CopyLastIdentityStoreObservation()!.Value.SourceIdentityBits==value);for(int b=0;b<4;b++)Check(x.CopyCurrentRange(8+b,1)[0].Value==unchecked((byte)(value>>(8*b))));}
        });
        Run("no production default seed global counter or registry object is added",()=>{
            var m=typeof(Recovered_NpcFreshConstruction).GetMethod("Recovered_StoreIdentityAt4d4878")!;Check(m.GetParameters().Length==1&&m.GetParameters()[0].ParameterType==typeof(uint)&&!m.GetParameters()[0].IsOptional);Check(m.ReturnType==typeof(void));Check(typeof(Recovered_NpcFreshConstruction).GetProperties().All(p=>p.SetMethod?.IsPublic!=true));Check(typeof(Recovered_NpcIdentityStoreObservation).IsValueType);
        });
        Console.WriteLine($"PASS {cases} scenarios / {checks} assertions");return 0;
    }
}
