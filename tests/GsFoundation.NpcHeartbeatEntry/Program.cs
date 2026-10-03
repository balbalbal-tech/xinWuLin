using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;

static class Program
{
    static int cases;static long checks;
    static void Check(bool b,string why="assertion"){checks++;if(!b)throw new Exception(why);}
    static void Run(string name,Action body){body();cases++;Console.WriteLine("PASS "+name);}
    static void Throws<T>(Action a) where T:Exception {try{a();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static FieldInfo Field(string n)=>typeof(Recovered_NpcFreshConstruction).GetField(n,BindingFlags.NonPublic|BindingFlags.Instance)??throw new Exception(n);
    static Recovered_NpcFreshConstruction Fresh(){var r=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c();Check(r.NewFailure is null);return r.State??throw new Exception("construction");}
    // Explicit test-only synthetic observation injection. No production arbitrary
    // kind/template/frame setter or fake pool entity is introduced.
    static void Observe(Recovered_NpcFreshConstruction x,int offset,uint? bits)
    {
        var a=(Recovered_NpcCurrentByte[])Field("current").GetValue(x)!;
        for(int i=0;i<4;i++)a[offset+i]=bits is uint n?new(offset+i,true,unchecked((byte)(n>>(8*i))),null,null):new(offset+i,false,null,null,null);
    }
    static uint? Number(JsonElement value)=>value.ValueKind==JsonValueKind.Null?null:value.GetUInt32();
    static void Compare(JsonElement expected,Recovered_HeldNpcHeartbeatResult r,Recovered_NpcHeartbeatObservation[] trace)
    {
        Check(r.Outcome.ToString()==expected.GetProperty("outcome").GetString());Check(r.BoundaryPc==expected.GetProperty("boundaryPc").GetInt32());Check(r.StampWritten==expected.GetProperty("stampWritten").GetBoolean());
        var unknown=expected.GetProperty("unknownRootOffset");Check(r.UnknownRootOffset==(unknown.ValueKind==JsonValueKind.Null?null:unknown.GetInt32()));
        Check(r.ReachedSourceReturn==(r.Outcome is Recovered_HeldNpcHeartbeatOutcome.SameFrameReturned or Recovered_HeldNpcHeartbeatOutcome.Kind11Returned or Recovered_HeldNpcHeartbeatOutcome.NonPositiveIndexReturned));
        var t=expected.GetProperty("trace");Check(trace.Length==t.GetArrayLength());
        for(int i=0;i<trace.Length;i++){
            Check(trace[i].SourceSite==t[i][0].GetInt32());Check(trace[i].Kind.ToString()==t[i][1].GetString());Check(trace[i].Offset==t[i][2].GetInt32());Check(trace[i].Bits==Number(t[i][3]));Check(trace[i].BranchTaken==(t[i][4].ValueKind==JsonValueKind.Null?null:t[i][4].GetBoolean()));
        }
    }
    static int Main()
    {
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"entry-contract.json")));
        Run("13 static decoded path witnesses agree with actual root reads writes and outcomes",()=>{
            foreach(var row in json.RootElement.GetProperty("witnesses").EnumerateArray()){
                using var x=Fresh();Observe(x,0x18e8,Number(row.GetProperty("stamp")));Observe(x,0x15c,Number(row.GetProperty("kind")));Observe(x,0xc,Number(row.GetProperty("index")));
                uint frame=row.GetProperty("frame").GetUInt32();var r=x.Recovered_EnterHeartbeatAt5aa094(frame);Compare(row.GetProperty("analysis"),r,x.CopyLastHeartbeatEntryTrace());
                if(r.StampWritten)Check(x.CurrentFrameStampAt18e8==frame);
            }
        });
        Run("actual fresh kind0 index0 reaches original return without a host body callback",()=>{
            using var x=Fresh();Check(x.CurrentKindAt15c==0&&x.CurrentIndexAt0c==0&&x.CurrentFrameStampAt18e8==0);
            var first=x.Recovered_EnterHeartbeatAt5aa094(0);Check(first.Outcome==Recovered_HeldNpcHeartbeatOutcome.SameFrameReturned&&!first.StampWritten&&first.ReachedSourceReturn);
            var next=x.Recovered_EnterHeartbeatAt5aa094(1);Check(next.Outcome==Recovered_HeldNpcHeartbeatOutcome.NonPositiveIndexReturned&&next.StampWritten&&next.ReachedSourceReturn);Check(x.CurrentFrameStampAt18e8==1);
        });
        Run("same frame never reads unknown kind or unknown index",()=>{
            using var x=Fresh();Observe(x,0x15c,null);Observe(x,0xc,null);var r=x.Recovered_EnterHeartbeatAt5aa094(0);Check(r.Outcome==Recovered_HeldNpcHeartbeatOutcome.SameFrameReturned);
            var trace=x.CopyLastHeartbeatEntryTrace();Check(trace.Length==4);Check(trace.Count(x=>x.Kind==Recovered_NpcHeartbeatObservationKind.RootRead)==1);Check(trace.All(x=>x.Offset!=0x15c&&x.Offset!=0xc));Check(!r.StampWritten);
        });
        Run("unknown stamp rejects before any write or supplied frame consumption",()=>{
            using var x=Fresh();Observe(x,0x18e8,null);var before=x.CopyCurrentRange(0,0x1a30);var r=x.Recovered_EnterHeartbeatAt5aa094(78);
            Check(r.Outcome==Recovered_HeldNpcHeartbeatOutcome.UnknownCurrentField&&r.BoundaryPc==0x5aa0a8&&!r.StampWritten&&!r.ReachedSourceReturn);Check(before.SequenceEqual(x.CopyCurrentRange(0,0x1a30)));Check(x.CopyLastHeartbeatEntryTrace().Length==1);
        });
        Run("unknown kind after changed frame preserves the source stamp store and stops at read",()=>{
            using var x=Fresh();Observe(x,0x15c,null);var r=x.Recovered_EnterHeartbeatAt5aa094(88);Check(r.Outcome==Recovered_HeldNpcHeartbeatOutcome.UnknownCurrentField&&r.BoundaryPc==0x5aa0d8&&r.UnknownRootOffset==0x15c&&r.StampWritten&&!r.ReachedSourceReturn);Check(x.CurrentFrameStampAt18e8==88);
            var t=x.CopyLastHeartbeatEntryTrace();Check(t[^2].Kind==Recovered_NpcHeartbeatObservationKind.StampWrite&&t[^1].Kind==Recovered_NpcHeartbeatObservationKind.UnknownCurrentField);Check(x.CopyCurrentRange(0x15c,4).All(b=>!b.IsKnown));
            var repeat=x.Recovered_EnterHeartbeatAt5aa094(88);Check(repeat.Outcome==Recovered_HeldNpcHeartbeatOutcome.SameFrameReturned&&!repeat.StampWritten);Check(r.Outcome==Recovered_HeldNpcHeartbeatOutcome.UnknownCurrentField,"prior body remains uncompleted");
        });
        Run("unknown index is reached only after three real kind loads and retains stamp",()=>{
            using var x=Fresh();Observe(x,0xc,null);var r=x.Recovered_EnterHeartbeatAt5aa094(89);Check(r.BoundaryPc==0x5aa8b3&&r.StampWritten&&r.UnknownRootOffset==0xc&&!r.ReachedSourceReturn);Check(x.CurrentFrameStampAt18e8==89);
            var reads=x.CopyLastHeartbeatEntryTrace().Where(o=>o.Kind==Recovered_NpcHeartbeatObservationKind.RootRead&&o.Offset==0x15c).Select(o=>o.SourceSite).ToArray();Check(reads.SequenceEqual(new[]{0x5aa0d8,0x5aa0eb,0x5aa792}));
        });
        Run("test-only kind11 observation returns after store without accessing unknown index",()=>{
            using var x=Fresh();Observe(x,0x15c,11);Observe(x,0xc,null);var r=x.Recovered_EnterHeartbeatAt5aa094(uint.MaxValue);Check(r.Outcome==Recovered_HeldNpcHeartbeatOutcome.Kind11Returned&&r.ReachedSourceReturn&&r.StampWritten);Check(x.CurrentFrameStampAt18e8==uint.MaxValue);
            var t=x.CopyLastHeartbeatEntryTrace();Check(t.All(o=>o.Offset!=0xc));Check(t.Count(o=>o.Offset==0x15c)==1);Check(t.Single(o=>o.Kind==Recovered_NpcHeartbeatObservationKind.StampWrite).SourceSite==0x5aa0ce);
        });
        Run("test-only kind4 and kind14 stop before all linkage reads even with negative index",()=>{
            foreach(var (kind,pc,outcome) in new[]{(4u,0x5aa0fa,Recovered_HeldNpcHeartbeatOutcome.UnsupportedKind4Body),(14u,0x5aa7a1,Recovered_HeldNpcHeartbeatOutcome.UnsupportedKind14Body)}){
                using var x=Fresh();Observe(x,0x15c,kind);Observe(x,0xc,uint.MaxValue);var r=x.Recovered_EnterHeartbeatAt5aa094(1);Check(r.Outcome==outcome&&r.BoundaryPc==pc&&r.StampWritten&&!r.ReachedSourceReturn);Check(x.CopyLastHeartbeatEntryTrace().All(o=>o.Offset!=0xc&&o.Offset!=0x1348));
            }
        });
        Run("public same-root index setup feeds signed index gate without granting body execution",()=>{
            using var x=Fresh();uint frame=1;
            foreach(int index in new[]{int.MinValue,-1,0,1,300,int.MaxValue}){
                x.Recovered_SetupIndexAt5ae3ee(index);var indexTrace=x.CopyLastIndexSetupTrace();var r=x.Recovered_EnterHeartbeatAt5aa094(frame++);
                Check(r.Outcome==(index<=0?Recovered_HeldNpcHeartbeatOutcome.NonPositiveIndexReturned:Recovered_HeldNpcHeartbeatOutcome.UnsupportedPositiveIndexBody));Check(r.ReachedSourceReturn==(index<=0));Check(r.BoundaryPc==(index<=0?0x5aaec4:0x5aa8be));Check(indexTrace.SequenceEqual(x.CopyLastIndexSetupTrace()));Check(ReferenceEquals(x.CurrentOwnerAt118,x));
            }
        });
        Run("all uint32 wrap and decreasing frame patterns use equality alone",()=>{
            using var x=Fresh();uint previous=0;
            foreach(uint frame in new uint[]{0,1,0x7fffffff,0x80000000,uint.MaxValue,0,99,1,1}){
                var r=x.Recovered_EnterHeartbeatAt5aa094(frame);Check(r.StampWritten==(previous!=frame));Check(r.Outcome==(previous==frame?Recovered_HeldNpcHeartbeatOutcome.SameFrameReturned:Recovered_HeldNpcHeartbeatOutcome.NonPositiveIndexReturned));Check(x.CurrentFrameStampAt18e8==frame);previous=frame;
            }
        });
        Run("only four stamp bytes change and all historical facts and physical resources survive",()=>{
            using var x=Fresh();x.Recovered_SetupIndexAt5ae3ee(1);var facts=x.CopyInitializationFacts();var history=x.CopyPreResetConstructorHistory();var indices=x.CopyLastIndexSetupTrace();var bytes=x.CopyCurrentIndexBacking();var accounting=x.ReadManagedAccounting();
            var addresses=(Dictionary<(string,ulong),object>)Field("addresses").GetValue(x)!;var refs=addresses.ToArray();var before=x.CopyCurrentRange(0,0x1a30);var r=x.Recovered_EnterHeartbeatAt5aa094(0x12345678);Check(!r.ReachedSourceReturn);
            var after=x.CopyCurrentRange(0,0x1a30);for(int i=0;i<after.Length;i++)if(i<0x18e8||i>=0x18ec)Check(after[i]==before[i],"unexpected write "+i);
            Check(after.Count(b=>!b.IsKnown)==before.Count(b=>!b.IsKnown));Check(facts.SequenceEqual(x.CopyInitializationFacts()));Check(history.SequenceEqual(x.CopyPreResetConstructorHistory()));Check(indices.SequenceEqual(x.CopyLastIndexSetupTrace()));Check(bytes.SequenceEqual(x.CopyCurrentIndexBacking()));Check(accounting==x.ReadManagedAccounting());
            foreach(var p in refs)Check(ReferenceEquals(p.Value,addresses[p.Key]));Check(ReferenceEquals(x.CurrentEf8.OwnerAtB8,x)&&ReferenceEquals(x.CurrentChild1240.OwnerAtA8,x)&&ReferenceEquals(x.CurrentOwnerAt118,x));Check(x.CurrentIdentityAt08==0);
        });
        Run("both source global sites explicitly consume the one supplied stable observation",()=>{
            using var x=Fresh();x.Recovered_EnterHeartbeatAt5aa094(65535);var observations=x.CopyLastHeartbeatEntryTrace().Where(o=>o.Kind==Recovered_NpcHeartbeatObservationKind.SuppliedStableFrameObservation).ToArray();Check(observations.Length==2);Check(observations[0].SourceSite==0x5aa0b5&&observations[1].SourceSite==0x5aa0c7);Check(observations.All(o=>o.Bits==65535&&o.Offset==0x1c));
        });
        Run("diagnostics are bounded owned snapshots and retain no mutable callback",()=>{
            using var x=Fresh();x.Recovered_EnterHeartbeatAt5aa094(1);var first=x.CopyLastHeartbeatEntryTrace();first[0]=default;Check(x.CopyLastHeartbeatEntryTrace()[0].SourceSite==0x5aa0a8);
            for(uint i=2;i<1002;i++){x.Recovered_EnterHeartbeatAt5aa094(i);Check(x.CopyLastHeartbeatEntryTrace().Length==14);}
            Check(((List<Recovered_NpcHeartbeatObservation>)Field("heartbeatEntryTrace").GetValue(x)!).Capacity==14);Check(first.Length==14);x.Recovered_EnterHeartbeatAt5aa094(1001);Check(x.CopyLastHeartbeatEntryTrace().Length==4);
        });
        Run("disposed root rejects before clearing prior trace or changing current bytes",()=>{
            var x=Fresh();x.Recovered_EnterHeartbeatAt5aa094(1);var t=x.CopyLastHeartbeatEntryTrace();var current=(Recovered_NpcCurrentByte[])Field("current").GetValue(x)!;var before=(Recovered_NpcCurrentByte[])current.Clone();x.Dispose();Throws<ObjectDisposedException>(()=>x.Recovered_EnterHeartbeatAt5aa094(2));Check(t.SequenceEqual(x.CopyLastHeartbeatEntryTrace()));Check(before.SequenceEqual(current));
        });
        Run("each partially unknown dword is blocked rather than given a CLR zero default",()=>{
            foreach(int offset in new[]{0x18e8,0x15c,0xc})for(int b=0;b<4;b++){
                using var x=Fresh();var a=(Recovered_NpcCurrentByte[])Field("current").GetValue(x)!;a[offset+b]=new(offset+b,false,null,null,null);var r=x.Recovered_EnterHeartbeatAt5aa094(1);Check(r.Outcome==Recovered_HeldNpcHeartbeatOutcome.UnknownCurrentField&&r.UnknownRootOffset==offset);Check(r.StampWritten==(offset!=0x18e8));
            }
        });
        Run("random known-state cases agree with old prefix projection and signed local gate",()=>{
            using var x=Fresh();var rng=new Random(2191);
            for(int i=0;i<10000;i++){
                uint stamp=(uint)rng.NextInt64(0,1L<<32),frame=i%7==0?stamp:(uint)rng.NextInt64(0,1L<<32);uint kind=new uint[]{0,4,11,14,7,uint.MaxValue}[i%6];int index=unchecked((int)rng.NextInt64(0,1L<<32));Observe(x,0x18e8,stamp);Observe(x,0x15c,kind);Observe(x,0xc,unchecked((uint)index));
                var old=Recovered_ActorHeartbeatEntry.EvaluateNpcEntry(unchecked((int)stamp),unchecked((int)kind),unchecked((int)frame));var r=x.Recovered_EnterHeartbeatAt5aa094(frame);Check(r.StampWritten==old.WritesFrameStamp);Check(x.CurrentFrameStampAt18e8==unchecked((uint)old.FrameStampAfterAt18E8));
                var expected=stamp==frame?Recovered_HeldNpcHeartbeatOutcome.SameFrameReturned:kind==11?Recovered_HeldNpcHeartbeatOutcome.Kind11Returned:kind==4?Recovered_HeldNpcHeartbeatOutcome.UnsupportedKind4Body:kind==14?Recovered_HeldNpcHeartbeatOutcome.UnsupportedKind14Body:index<=0?Recovered_HeldNpcHeartbeatOutcome.NonPositiveIndexReturned:Recovered_HeldNpcHeartbeatOutcome.UnsupportedPositiveIndexBody;
                Check(r.Outcome==expected);Check(x.CopyLastHeartbeatEntryTrace().Length<=14);
            }
        });
        Run("public production API has no arbitrary kind setter default frame or execution callback",()=>{
            var m=typeof(Recovered_NpcFreshConstruction).GetMethod("Recovered_EnterHeartbeatAt5aa094")!;Check(m.GetParameters().Length==1);Check(m.GetParameters()[0].ParameterType==typeof(uint)&&!m.GetParameters()[0].IsOptional);Check(!typeof(Recovered_NpcFreshConstruction).GetProperties().Any(p=>p.SetMethod?.IsPublic==true));Check(typeof(Recovered_NpcFreshConstruction).GetMethods().All(m=>!m.GetParameters().Any(p=>typeof(Delegate).IsAssignableFrom(p.ParameterType))));
        });
        Console.WriteLine($"PASS {cases} scenarios / {checks} assertions");return 0;
    }
}
