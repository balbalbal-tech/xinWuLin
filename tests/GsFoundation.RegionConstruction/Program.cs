using System.Buffers.Binary;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.RegionConstruction;
using R = Jianxia2.Server.GS.RegionConstruction.Recovered_RegionConstructionState;
using E = Jianxia2.Server.GS.RegionConstruction.Recovered_RegionByteEvidence;

internal static class Program
{
    private static int assertions;
    private static readonly List<string> scenarios = [];
    private static readonly List<object> vectors = [];
    private static void Check(bool ok, string label) { assertions++; if (!ok) throw new Exception(label); }
    private static void Test(string name, Action action) { action(); scenarios.Add(name); }
    private static void Throws<T>(Action action) where T : Exception
    { try { action(); } catch(T) { Check(true, typeof(T).Name); return; } throw new Exception("Expected " + typeof(T).Name); }
    private static Recovered_DualSentinelList[] Lists(R r) => [r.ListAt08,r.ListAt38,r.ListAt68,r.ListAt98,r.ListAtC8,r.ListAtF8];
    private static bool ResetRange(int i) => i >= 0x1170 && i < 0x1f70 || i >= 0x1f7c && i < 0x1f80;
    private static bool CtorZeroRange(int i) => i >= 0x128 && i < 0x148 || i >= 0x970 && i < 0x1f84;
    private static byte? ConstructorExpected(int i, byte? prior) => i < 8 ? (byte)255 : i < 0x128 ? null : CtorZeroRange(i) ? (byte)0 : prior;
    private static byte[] Pattern(int seed)
    { var bytes = new byte[R.SourceExtent]; for(var i=0;i<bytes.Length;i++)bytes[i]=unchecked((byte)(i*37+seed)); return bytes; }
    private static string ObservationHash(R state)
    {
        var output=new byte[R.SourceExtent*2];for(var i=0;i<R.SourceExtent;i++){var b=state.ReadByteObservation(i);output[i*2]=(byte)b.Evidence;output[i*2+1]=b.Value??0;}
        return Convert.ToHexString(SHA256.HashData(output)).ToLowerInvariant();
    }
    private static byte[] RegionBytes(uint rawBarrier, uint trap)
    {
        var bytes=new byte[52+2048+20];U32(bytes,0,6);U32(bytes,4,0);U32(bytes,8,2048);U32(bytes,12,2048);U32(bytes,16,20);
        for(var i=0;i<512;i++)U32(bytes,52+i*4,rawBarrier);
        U32(bytes,52+2048,1);bytes[52+2048+12]=3;bytes[52+2048+13]=7;bytes[52+2048+14]=2;U32(bytes,52+2048+16,trap);
        return bytes;
    }
    private static void U32(byte[] b,int at,uint v)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at,4),v);
    public static void Main(string[] args)
    {
        Test("full fresh constructor byte knownness",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();var kinds=new Dictionary<E,int>();
            for(var i=0;i<R.SourceExtent;i++){var b=r.ReadByteObservation(i);Check(b.Value==ConstructorExpected(i,null),"ctor byte");kinds[b.Evidence]=kinds.GetValueOrDefault(b.Evidence)+1;}
            Check(kinds[E.ConstructorWrite]==5692 && kinds[E.TypedNodeSlot]==288 && kinds[E.Unknown]==2092,"exact extent partition");
            Check(!kinds.ContainsKey(E.ResetWrite),"separate reset not injected");
            Check(r.RawDwordAt00==-1 && r.RawDwordAt04==-1 && r.Recovered_ActivationAt69b9ec()==0,"scalar initial values");
            foreach(var at in new[]{0x1f70,0x1f74,0x1f78,0x1f7c,0x1f80})Check(r.TryReadUInt32(at,out var value)&&value==0,"tail offset value");
            vectors.Add(new{kind="fresh",hash=ObservationHash(r)});
        });
        Test("six distinct owned list objects and twelve sentinel identities",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();var lists=Lists(r);
            Check(lists.Distinct().Count()==6,"distinct list children");Check(lists.SelectMany(l=>new[]{l.HeadAt00,l.TailAt18}).Distinct().Count()==12,"distinct sentinel nodes");
            foreach(var l in lists){Check(l.ManagedIsEmpty&&l.Recovered_FirstAt4f23a8()is null&&l.Recovered_LastAtF5e24e()is null,"empty queries");Check(ReferenceEquals(l.HeadAt00.LinkAt08,l.TailAt18)&&ReferenceEquals(l.TailAt18.LinkAt10,l.HeadAt00),"inner links");Check(l.HeadAt00.LinkAt10 is null&&l.TailAt18.LinkAt08 is null,"outer nulls");}
        });
        Test("constructor fields are independent per region",()=>{
            var a=R.Recovered_ConstructAt6cdbfc();var b=R.Recovered_ConstructAt6cdbfc();var n=Recovered_KNode.Recovered_ConstructAt4b9cc6();a.ListAt08.Recovered_AppendAt4d4810(n);
            Check(a.ListAt08.ManagedCount==1 && Lists(b).All(l=>l.ManagedIsEmpty),"no alias across regions");Check(Lists(a).Skip(1).All(l=>l.ManagedIsEmpty),"no alias between children");
        });
        Test("fresh static Barrier unknown and MapTrap independently known",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();Check(!r.TryCopyGridSnapshot(out var grid)&&grid is null,"no invented complete grid");
            for(var x=0;x<16;x++)for(var y=0;y<32;y++){Check(r.QueryKnownStaticBarrier(x,y,0,0)is null,"unknown Barrier");Check(r.ReadKnownMapTrap(x,y)==0,"proved ctor MapTrap0");}
            Check(!r.TryReadUInt32(0x170,out _),"unknown Barrier raw");Check(!r.TryReadUInt32(0x168,out _),"unknown coordinate");Check(!r.TryReadUInt32(0x1f84,out _),"unknown tail padding");
        });
        Test("query boundaries preserve source distinction",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();foreach(var (x,y)in new[]{(-1,0),(16,0),(0,-1),(0,32),(int.MinValue,int.MaxValue)}){Check(r.ReadKnownMapTrap(x,y)==0,"source outside trap0");Throws<Recovered_RegionGridException>(()=>r.QueryKnownStaticBarrier(x,y,0,0));}
        });
        Test("explicit storage observations preserve every unwritten byte",()=>{
            for(var seed=0;seed<64;seed++){var input=Pattern(seed);var r=R.Recovered_ConstructWithObservedStorageAt6cdbfc(input);
                for(var i=0;i<R.SourceExtent;i++){var b=r.ReadByteObservation(i);Check(b.Value==ConstructorExpected(i,input[i]),"observed constructor byte");if(i>=0x148&&i<0x970||i>=0x1f84)Check(b.Evidence==E.ExplicitPreconstructorObservation,"unwritten observation source");}
                if(seed<8)vectors.Add(new{kind="observed",seed,hash=ObservationHash(r)});
            }
        });
        Test("observed storage defensive copy",()=>{
            var input=Pattern(91);var r=R.Recovered_ConstructWithObservedStorageAt6cdbfc(input);var before=r.ReadByteObservation(0x170);Array.Fill(input,(byte)0);Check(r.ReadByteObservation(0x170)==before,"input not retained");
            var observed=r.CopyByteObservations();observed[0x170]=new(0,E.Unknown);Check(r.ReadByteObservation(0x170)==before,"output snapshot not retained");
        });
        Test("observed Barrier uses the published triangular query",()=>{
            var input=Pattern(41);U32(input,0x170+(3*32+7)*4,0x21);var r=R.Recovered_ConstructWithObservedStorageAt6cdbfc(input);
            Check(r.QueryKnownStaticBarrier(3,7,16,16)==1&&r.QueryKnownStaticBarrier(3,7,16,17)==0,"exact shape2 boundary");
            Check(r.TryCopyGridSnapshot(out var grid)&&grid!.QueryStaticBarrier(3,7,16,16)==1,"owned complete grid");Check(grid!.ReadMapTrap(3,7)==0,"ctor replaced observed trap");
        });
        Test("separate reset preserves lists including members",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();var lists=Lists(r);var nodes=lists.Select(_=>Recovered_KNode.Recovered_ConstructAt4b9cc6()).ToArray();
            for(var i=0;i<6;i++)lists[i].Recovered_AppendAt4d4810(nodes[i]);r.Recovered_ResetAt6cdd74();
            for(var i=0;i<6;i++)Check(ReferenceEquals(Lists(r)[i],lists[i])&&ReferenceEquals(lists[i].Recovered_FirstAt4f23a8(),nodes[i]),"reset leaves membership");
        });
        Test("separate reset exact byte and evidence partition",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();var before=r.CopyByteObservations();r.Recovered_ResetAt6cdd74();var count=0;
            for(var i=0;i<R.SourceExtent;i++){var b=r.ReadByteObservation(i);if(ResetRange(i)){count++;Check(b.Value==0&&b.Evidence==E.ResetWrite,"reset write");}else Check(b==before[i],"reset retains");}
            Check(count==3588,"reset write extent");Check(r.QueryKnownStaticBarrier(0,0,0,0)is null&&r.ReadKnownMapTrap(0,0)==0,"reset no Barrier invention");vectors.Add(new{kind="freshReset",hash=ObservationHash(r)});
        });
        Test("dirty observed reset projection exhaustive extent",()=>{
            for(var seed=0;seed<32;seed++){var input=Pattern(seed);var copy=(byte[])input.Clone();var result=R.Recovered_CopyAndResetObservedStorageAt6cdd74(input);
                Check(!ReferenceEquals(input,result)&&input.SequenceEqual(copy),"owned reset preserves input");for(var i=0;i<R.SourceExtent;i++)Check(result[i]==(ResetRange(i)?0:input[i]),"reset dirty byte");
                if(seed<8)vectors.Add(new{kind="resetProjection",seed,hash=Convert.ToHexString(SHA256.HashData(result)).ToLowerInvariant()});
            }
        });
        Test("reset preserves observed Barrier and unknown tail",()=>{
            var r=R.Recovered_ConstructWithObservedStorageAt6cdbfc(Pattern(22));var before=r.CopyByteObservations();r.Recovered_ResetAt6cdd74();
            for(var i=0x148;i<0x1170;i++)Check(r.ReadByteObservation(i)==before[i],"coordinates Barrier MapTrap retained");for(var i=0x1f80;i<R.SourceExtent;i++)Check(r.ReadByteObservation(i)==before[i],"activation and tail retained");
        });
        Test("malformed explicit storage rejects before publication",()=>{
            foreach(var length in new[]{0,1,R.SourceExtent-1,R.SourceExtent+1}){var input=new byte[length];Throws<ArgumentException>(()=>R.Recovered_ConstructWithObservedStorageAt6cdbfc(input));Throws<ArgumentException>(()=>R.Recovered_CopyAndResetObservedStorageAt6cdd74(input));Check(input.All(b=>b==0),"rejected input unchanged");}
        });
        Test("bounded observation offsets",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();foreach(var offset in new[]{-1,int.MinValue,R.SourceExtent,int.MaxValue})Throws<ArgumentOutOfRangeException>(()=>r.ReadByteObservation(offset));foreach(var offset in new[]{-1,R.SourceExtent-3,int.MaxValue})Throws<ArgumentOutOfRangeException>(()=>r.TryReadUInt32(offset,out _));Check(!r.TryReadUInt32(8,out _),"typed slot not a native integer pointer");
        });
        Test("explicit short-file decision uses fresh constructed MapTrap prior",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();var decision=Recovered_RegionGrid.DescribePresent(Recovered_MapInputs.ParseRegion(new byte[10]));
            var result=r.ApplyExplicitGridDecision(decision);Check(result.Status==Recovered_RegionGridApplyStatus.Applied&&result.MapTrapPriorUsed&&!result.BarrierPriorUsed&&result.IrrelevantBarrierPlaceholderUsed&&!result.IrrelevantMapTrapPlaceholderUsed,"short composition inputs");
            Check(r.TryCopyGridSnapshot(out var grid)&&grid!.ReadBarrierRaw(0,0)==0&&grid.ReadMapTrap(0,0)==0,"complete after explicit short decision");Check(r.ReadByteObservation(0x970).Evidence==E.ConstructorWrite&&r.ReadByteObservation(0x170).Evidence==E.ExplicitGridLoadDecision,"per-plane origin retained");
        });
        Test("full explicit grid decision and owned query snapshot",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();var input=RegionBytes(0x21,0xabcdef01);var d=Recovered_RegionGrid.DescribePresent(Recovered_MapInputs.ParseRegion(input));var result=r.ApplyExplicitGridDecision(d);Array.Clear(input);
            Check(result.Status==Recovered_RegionGridApplyStatus.Applied&&!result.MapTrapPriorUsed,"full explicit decision");Check(r.QueryKnownStaticBarrier(3,7,16,16)==1&&r.QueryKnownStaticBarrier(3,7,16,17)==0,"grid query");Check(r.ReadKnownMapTrap(3,7)==0xabcdef01&&r.ReadKnownMapTrap(4,7)==0xabcdef01&&r.ReadKnownMapTrap(2,7)==0,"source run layout");
            Check(r.TryCopyGridSnapshot(out var snapshot),"owned grid snapshot");var copied=snapshot!.CopyBarrierAt170();Array.Clear(copied);Check(r.QueryKnownStaticBarrier(3,7,16,16)==1,"copy does not mutate held grid");
            var shortDecision=Recovered_RegionGrid.DescribePresent(Recovered_MapInputs.ParseRegion([]));r.ApplyExplicitGridDecision(shortDecision);Check(r.ReadKnownMapTrap(3,7)==0xabcdef01&&r.QueryKnownStaticBarrier(3,7,0,0)==0,"short decision retains prior loaded trap");Check(snapshot.ReadBarrierRaw(3,7)==0x21,"prior snapshot stays immutable");
        });
        Test("NEW unknown Retain projection admission is not source no-write claim",()=>{
            var d=Recovered_RegionGrid.DescribePresent(Recovered_MapInputs.ParseRegion([]));Check(d.BarrierAt170==Recovered_GridWrite.Clear&&d.TrapAt970==Recovered_GridWrite.Retain,"source partial writes remain described");
            Check(R.EvaluateManagedGridProjectionSupport(d,false,false)==Recovered_RegionGridApplyStatus.NewUnsupportedUnknownRetainedMapTrap,"no fabricated trap prior");Check(R.EvaluateManagedGridProjectionSupport(d,true,false)==Recovered_RegionGridApplyStatus.NewUnsupportedUnknownRetainedMapTrap,"known Barrier not enough");Check(R.EvaluateManagedGridProjectionSupport(d,false,true)==Recovered_RegionGridApplyStatus.Applied,"proved fresh trap sufficient");
            var full=Recovered_RegionGrid.DescribePresent(Recovered_MapInputs.ParseRegion(RegionBytes(1,4)));Check(R.EvaluateManagedGridProjectionSupport(full,false,false)==Recovered_RegionGridApplyStatus.Applied,"both replacement fields ignore prior");
        });
        Test("explicit reset retains loaded grid and activation",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();r.ApplyExplicitGridDecision(Recovered_RegionGrid.DescribePresent(Recovered_MapInputs.ParseRegion(RegionBytes(9,42))));r.Recovered_ResetAt6cdd74();Check(r.QueryKnownStaticBarrier(0,0,0,0)==9&&r.ReadKnownMapTrap(3,7)==42&&r.Recovered_ActivationAt69b9ec()==0,"reset excludes grid and activation");
        });
        Test("null decision rejects and no package/file API exists",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();var before=ObservationHash(r);Throws<ArgumentNullException>(()=>r.ApplyExplicitGridDecision(null!));Check(before==ObservationHash(r),"atomic invalid decision");Check(typeof(R).GetMethods().All(m=>!m.GetParameters().Any(p=>p.ParameterType==typeof(Stream)||p.ParameterType==typeof(FileInfo))),"no source-presence inference API");
        });
        Test("no original execution scheduler or destructor dependencies",()=>{
            var assembly=typeof(R).Assembly;Check(assembly.GetReferencedAssemblies().All(a=>a.Name!.StartsWith("System.",StringComparison.Ordinal)||a.Name=="GsFoundation.IntrusiveLists"||a.Name=="Recovered.GsRegionGrid"),"bounded dependencies");foreach(var t in assembly.GetTypes())foreach(var m in t.GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance))Check(m.GetCustomAttribute<DllImportAttribute>()is null,"no native import");Check(!typeof(IDisposable).IsAssignableFrom(typeof(R)),"no fake destruction");
        });
        var output=args.Length==1?args[0]:throw new ArgumentException("output required");Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output,"tests.json"),JsonSerializer.Serialize(new{status="PASS",scenarios=scenarios.Count,assertions,passed=scenarios,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true})+"\n");
        File.WriteAllText(Path.Combine(output,"region-vectors.json"),JsonSerializer.Serialize(vectors)+"\n");Console.WriteLine($"REGION_CONSTRUCTION_PASS scenarios={scenarios.Count} assertions={assertions} vectors={vectors.Count}");
    }
}
