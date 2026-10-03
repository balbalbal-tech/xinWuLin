using System.Buffers.Binary;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.RegionConstruction;
using R = Jianxia2.Server.GS.RegionConstruction.Recovered_RegionConstructionState;
using E = Jianxia2.Server.GS.RegionConstruction.Recovered_RegionByteEvidence;
using S = Jianxia2.Server.GS.RegionConstruction.Recovered_RegionNeighborStatus;

internal static class Program
{
    private static int assertions;
    private static readonly List<string> scenarios=[];
    private static readonly List<object> vectors=[];
    private static void Check(bool ok,string label){assertions++;if(!ok)throw new Exception(label);}
    private static void Test(string name,Action action){action();scenarios.Add(name);}
    private static short S16(BigInteger n)=>(short)((int)((n%65536+65536)%65536+32768)%65536-32768);
    private static int I32(BigInteger n)=>unchecked((int)(uint)((n%(BigInteger.One<<32)+(BigInteger.One<<32))%(BigInteger.One<<32)));
    private static uint Pack(int x,int y)=>unchecked(((uint)y<<16)|(ushort)x);
    private static int Oracle(uint packed,int width,int height,int left,int top)
    {
        int dx=S16((BigInteger)(packed&65535)-left),dy=S16((BigInteger)(packed>>16)-top);
        return dx<0||dy<0||dx>=width||dy>=height?-1:I32((BigInteger)dy*width+dx);
    }
    private static Recovered_DualSentinelList[] Lists(R r)=>[r.ListAt08,r.ListAt38,r.ListAt68,r.ListAt98,r.ListAtC8,r.ListAtF8];
    private static R Observed(uint[] packed,int seed=29)
    {
        var input=new byte[R.SourceExtent];for(var i=0;i<input.Length;i++)input[i]=unchecked((byte)(i*31+seed));
        for(var i=0;i<8;i++)BinaryPrimitives.WriteUInt32LittleEndian(input.AsSpan(0x148+i*4,4),packed[i]);
        return R.Recovered_ConstructWithObservedStorageAt6cdbfc(input);
    }
    private static int[] Indices(R r)
    {
        var values=new int[8];for(var i=0;i<8;i++){Check(r.TryReadUInt32(0x128+i*4,out var v),"known output word");values[i]=unchecked((int)v);}return values;
    }
    private static uint[] PackedInputs(R r)
    {
        var values=new uint[8];for(var i=0;i<8;i++)Check(r.TryReadUInt32(0x148+i*4,out values[i]),"known packed word");return values;
    }
    private static void Verify(R r,uint[] packed,int w,int h,int l,int t,bool capture=false)
    {
        var result=r.Recovered_AssignNeighborIndicesAt6daacb(w,h,l,t);Check(result.Status==S.AppliedEightStores&&result.UnknownPackedSlot is null,"finite loop applied");var actual=Indices(r);
        for(var i=0;i<8;i++)Check(actual[i]==Oracle(packed[i],w,h,l,t),"independent slot oracle");
        if(capture)vectors.Add(new{packed,width=w,height=h,left=l,top=t,indices=actual});
    }
    public static void Main(string[] args)
    {
        Test("fresh unknown neighbor inputs reject before all writes",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();var before=r.CopyByteObservations();var result=r.Recovered_AssignNeighborIndicesAt6daacb(30,18,76,85);
            Check(result.Status==S.NewUnsupportedUnknownPackedNeighbor&&result.UnknownPackedSlot==0,"unknown0 admission");Check(r.CopyByteObservations().SequenceEqual(before),"complete atomic preservation");Check(r.QueryKnownStaticBarrier(0,0,0,0)is null,"no zero Barrier inference");
        });
        Test("every byte of every packed slot must be known",()=>{
            // Test-only partial-observation fixture. No production API exposes evidence mutation.
            var field=typeof(R).GetField("evidence",BindingFlags.Instance|BindingFlags.NonPublic)!;
            for(var slot=0;slot<8;slot++)for(var byteIndex=0;byteIndex<4;byteIndex++){
                var r=R.Recovered_ConstructAt6cdbfc();r.Recovered_AssignCoordinatesAt6cde00(78,88);var kinds=(E[])field.GetValue(r)!;kinds[0x148+slot*4+byteIndex]=E.Unknown;var before=r.CopyByteObservations();
                var result=r.Recovered_AssignNeighborIndicesAt6daacb(30,18,76,85);Check(result.Status==S.NewUnsupportedUnknownPackedNeighbor&&result.UnknownPackedSlot==slot,"first unknown slot reported");
                for(var i=0;i<R.SourceExtent;i++)Check(r.ReadByteObservation(i)==before[i],"later unknown prevents earlier stores");
            }
        });
        Test("8 neighboring IDs map to source order at interior cell",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();r.Recovered_AssignCoordinatesAt6cde00(78,88);var p=PackedInputs(r);Verify(r,p,30,18,76,85,true);Check(Indices(r).SequenceEqual(new[]{122,121,91,61,62,63,93,123}),"directional slot order");
        });
        Test("all540 numeric region coordinates edges and corners",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();for(var row=0;row<18;row++)for(var column=0;column<30;column++){r.Recovered_AssignCoordinatesAt6cde00(76+column,85+row);Verify(r,PackedInputs(r),30,18,76,85,row==0&&column==0||row==17&&column==29);}
        });
        Test("signed16 thresholds32767 and32768",()=>{
            uint[] p=[Pack(32767,0),Pack(32768,0),Pack(65535,0),Pack(0,32767),Pack(0,32768),Pack(0,65535),Pack(0,0),Pack(1,1)];var r=Observed(p);Verify(r,p,65536,65536,0,0,true);var actual=Indices(r);Check(actual[0]==32767&&actual[1]==-1&&actual[2]==-1&&actual[3]==2147418112&&actual[4]==-1&&actual[5]==-1,"signed delta behavior");
        });
        Test("16bit subtraction wraps before comparison",()=>{
            uint[] p=[Pack(0,0),Pack(65535,65535),Pack(32767,32767),Pack(32768,32768),Pack(1,2),Pack(2,1),Pack(100,200),Pack(65534,65534)];
            foreach(var left in new[]{-1,65535,65536,int.MinValue,int.MaxValue})foreach(var top in new[]{-1,65535,65536,int.MinValue,int.MaxValue})Verify(Observed(p),p,32768,32768,left,top,left==int.MaxValue&&top==int.MinValue);
        });
        Test("width height signed comparisons include equality",()=>{
            uint[] p=[Pack(0,0),Pack(1,0),Pack(0,1),Pack(1,1),Pack(2,0),Pack(0,2),Pack(2,2),Pack(32767,32767)];
            foreach(var w in new[]{int.MinValue,-1,0,1,2,32767,32768,int.MaxValue})foreach(var h in new[]{int.MinValue,-1,0,1,2,32767,32768,int.MaxValue})Verify(Observed(p),p,w,h,0,0,w==0&&h==int.MaxValue||w==2&&h==2);
        });
        Test("accepted index multiply add wraps and can equal minus1",()=>{
            uint[] p=[Pack(1,1),Pack(1,2),Pack(0,2),Pack(2,2),Pack(32767,32767),Pack(0,0),Pack(1,0),Pack(0,1)];var r=Observed(p);Verify(r,p,int.MaxValue,int.MaxValue,0,0,true);var actual=Indices(r);Check(actual[0]==int.MinValue&&actual[1]==-1&&actual[2]==-2,"accepted index wraps with sentinel collision");
        });
        Test("10000 raw worlds and arbitrary packed fields independent oracle",()=>{
            var random=new Random(20261003);for(var i=0;i<10000;i++){
                uint[] p=Enumerable.Range(0,8).Select(_=>(uint)random.NextInt64(0,1L<<32)).ToArray();int w=(int)random.NextInt64(int.MinValue,(long)int.MaxValue+1),h=(int)random.NextInt64(int.MinValue,(long)int.MaxValue+1),l=(int)random.NextInt64(int.MinValue,(long)int.MaxValue+1),t=(int)random.NextInt64(int.MinValue,(long)int.MaxValue+1);
                Verify(Observed(p),p,w,h,l,t,i<24);
            }
        });
        Test("held state writes exactly32bytes with distinct evidence",()=>{
            foreach(var observed in new[]{false,true}){
                var r=observed?Observed(Enumerable.Repeat(Pack(78,88),8).ToArray()):R.Recovered_ConstructAt6cdbfc();r.Recovered_AssignCoordinatesAt6cde00(78,88);var before=r.CopyByteObservations();Verify(r,PackedInputs(r),30,18,76,85);var writes=0;
                for(var i=0;i<R.SourceExtent;i++){var after=r.ReadByteObservation(i);if(i>=0x128&&i<0x148){writes++;Check(after.Value.HasValue&&after.Evidence==E.NeighborIndexAssignmentWrite,"new numerical provenance");}else Check(after==before[i],"all other values and knowledge retained");}
                Check(writes==32,"exact8DWORD extent");
            }
        });
        Test("all six list identities sentinels and current members preserved",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();r.Recovered_AssignCoordinatesAt6cde00(76,85);var lists=Lists(r);var nodes=lists.Select(_=>Recovered_KNode.Recovered_ConstructAt4b9cc6()).ToArray();for(var i=0;i<6;i++)lists[i].Recovered_AppendAt4d4810(nodes[i]);Verify(r,PackedInputs(r),30,18,76,85);
            for(var i=0;i<6;i++){Check(ReferenceEquals(lists[i],Lists(r)[i])&&ReferenceEquals(lists[i].Recovered_FirstAt4f23a8(),nodes[i]),"identity preserved");Check(ReferenceEquals(nodes[i].LinkAt10,lists[i].HeadAt00)&&ReferenceEquals(nodes[i].LinkAt08,lists[i].TailAt18),"links preserved");}
        });
        Test("repeated conversion uses new raw fields not cached indices",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();r.Recovered_AssignCoordinatesAt6cde00(78,88);var p=PackedInputs(r);Verify(r,p,30,18,76,85);var first=Indices(r);Verify(r,p,1,1,78,88);Check(Indices(r).All(x=>x==-1),"new world fields recomputed");Verify(r,p,30,18,76,85);Check(first.SequenceEqual(Indices(r)),"deterministic repeat");
        });
        Test("coordinate reassignment does not auto-convert stale indices",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();r.Recovered_AssignCoordinatesAt6cde00(78,88);Verify(r,PackedInputs(r),30,18,76,85);var before=Indices(r);r.Recovered_AssignCoordinatesAt6cde00(79,89);Check(before.SequenceEqual(Indices(r)),"separate operation stays explicit");Verify(r,PackedInputs(r),30,18,76,85);Check(!before.SequenceEqual(Indices(r)),"subsequent conversion updates");
        });
        Test("separate source reset keeps computed adjacency indices",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();r.Recovered_AssignCoordinatesAt6cde00(78,88);Verify(r,PackedInputs(r),30,18,76,85);var before=Indices(r);r.Recovered_ResetAt6cdd74();Check(before.SequenceEqual(Indices(r)),"reset preserves indices");Check(r.ReadByteObservation(0x128).Evidence==E.NeighborIndexAssignmentWrite&&r.ReadByteObservation(0x1170).Evidence==E.ResetWrite,"provenance separate");
        });
        Test("no inferred descriptor array or readiness result",()=>{
            var method=typeof(R).GetMethod("Recovered_AssignNeighborIndicesAt6daacb")!;Check(method.GetParameters().Select(p=>p.ParameterType).All(t=>t==typeof(int))&&method.GetParameters().Length==4,"four explicit raw world fields");Check(method.ReturnType==typeof(Recovered_RegionNeighborAssignment),"NEW result not a native return");Check(typeof(R).GetMethods().All(m=>m.Name!="SetupWorld"),"no world wrapper");
        });
        var output=args.Length==1?args[0]:throw new ArgumentException("output required");Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"tests.json"),JsonSerializer.Serialize(new{status="PASS",scenarios=scenarios.Count,assertions,passed=scenarios,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true})+"\n");File.WriteAllText(Path.Combine(output,"neighbor-vectors.json"),JsonSerializer.Serialize(vectors)+"\n");Console.WriteLine($"REGION_NEIGHBORS_PASS scenarios={scenarios.Count} assertions={assertions} vectors={vectors.Count}");
    }
}
