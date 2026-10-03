using System.Buffers.Binary;
using System.Numerics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.RegionConstruction;
using R = Jianxia2.Server.GS.RegionConstruction.Recovered_RegionConstructionState;
using E = Jianxia2.Server.GS.RegionConstruction.Recovered_RegionByteEvidence;

internal static class Program
{
    private static int assertions;
    private static readonly List<string> scenarios=[];
    private static readonly List<object> vectors=[];
    private static readonly (int X,int Y)[] Deltas=[(0,1),(-1,1),(-1,0),(-1,-1),(0,-1),(1,-1),(1,0),(1,1)];
    private static void Check(bool ok,string label){assertions++;if(!ok)throw new Exception(label);}
    private static void Test(string name,Action action){action();scenarios.Add(name);}
    private static uint U32(BigInteger value)=>(uint)((value%(BigInteger.One<<32)+(BigInteger.One<<32))%(BigInteger.One<<32));
    private static int I32(BigInteger value)=>unchecked((int)U32(value));
    private static uint Packed(BigInteger x,BigInteger y)=>U32((U32(x)&65535u)|((BigInteger)(U32(y)&65535u)*65536));
    private static Dictionary<int,uint> Expected(int x,int y)
    {
        var result=new Dictionary<int,uint>{{4,Packed(x,y)},{0x168,U32((BigInteger)x*512)},{0x16c,U32((BigInteger)y*1024)}};
        for(var i=0;i<8;i++)result.Add(0x148+i*4,Packed((BigInteger)x+Deltas[i].X,(BigInteger)y+Deltas[i].Y));
        return result;
    }
    private static void Verify(R r,int x,int y)
    {
        foreach(var (at,value)in Expected(x,y))Check(r.TryReadUInt32(at,out var actual)&&actual==value,"assignment word"+at);
    }
    private static object[] CaptureWords(R r) => new[]{4,0x168,0x16c,0x148,0x14c,0x150,0x154,0x158,0x15c,0x160,0x164}.Select(at=>{Check(r.TryReadUInt32(at,out var value),"vector observed word");return (object)new{offset=at,value};}).ToArray();
    private static byte[] Pattern(int seed){var b=new byte[R.SourceExtent];for(var i=0;i<b.Length;i++)b[i]=unchecked((byte)(i*29+seed));return b;}
    private static Recovered_DualSentinelList[] Lists(R r)=>[r.ListAt08,r.ListAt38,r.ListAt68,r.ListAt98,r.ListAtC8,r.ListAtF8];
    private static string Hash(R r)
    {
        var bytes=new byte[R.SourceExtent*2];for(var i=0;i<R.SourceExtent;i++){var b=r.ReadByteObservation(i);bytes[i*2]=(byte)b.Evidence;bytes[i*2+1]=b.Value??0;}
        return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    }
    public static void Main(string[] args)
    {
        Test("fresh held-state assignment exact words and source return",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();Check(r.Recovered_AssignCoordinatesAt6cde00(76,85)==1,"source success1");Verify(r,76,85);Check(r.RawDwordAt00==-1,"assignment leaves index unassigned");Check(r.ReadKnownMapTrap(0,0)==0&&r.QueryKnownStaticBarrier(0,0,0,0)is null,"constructor grid knowledge preserved");
            vectors.Add(new{kind="freshAssign",x=76,y=85,hash=Hash(r)});
        });
        Test("all8072 bytes and provenance preservation",()=>{
            foreach(var observed in new[]{false,true}){var r=observed?R.Recovered_ConstructWithObservedStorageAt6cdbfc(Pattern(39)):R.Recovered_ConstructAt6cdbfc();var before=r.CopyByteObservations();r.Recovered_AssignCoordinatesAt6cde00(-1,int.MaxValue);var expected=Expected(-1,int.MaxValue);var changed=0;
                for(var i=0;i<R.SourceExtent;i++){var aligned=i&~3;var b=r.ReadByteObservation(i);if(expected.TryGetValue(aligned,out var word)){changed++;Check(b.Value==(byte)(word>>((i&3)*8)&255)&&b.Evidence==E.CoordinateAssignmentWrite,"exact44 byte writes");}else Check(b==before[i],"every other observation preserved");}
                Check(changed==44,"44bytes");
            }
        });
        Test("existing list objects sentinels members and links preserved",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();var lists=Lists(r);var nodes=lists.Select(_=>new[]{Recovered_KNode.Recovered_ConstructAt4b9cc6(),Recovered_KNode.Recovered_ConstructAt4b9cc6()}).ToArray();
            for(var i=0;i<6;i++)foreach(var n in nodes[i])lists[i].Recovered_AppendAt4d4810(n);
            r.Recovered_AssignCoordinatesAt6cde00(3,7);
            for(var i=0;i<6;i++){Check(ReferenceEquals(lists[i],Lists(r)[i]),"same list identity");Check(lists[i].ManagedCopyMembers().SequenceEqual(nodes[i]),"same member identities order");Check(ReferenceEquals(nodes[i][0].LinkAt10,lists[i].HeadAt00)&&ReferenceEquals(nodes[i][1].LinkAt08,lists[i].TailAt18),"same sentinel links");}
        });
        Test("packed low16 boundaries and every neighbor direction",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();foreach(var x in new[]{int.MinValue,-65537,-65536,-1,0,1,32767,32768,65535,65536,65537,int.MaxValue})foreach(var y in new[]{int.MinValue,-65536,-1,0,1,32768,65535,65536,int.MaxValue}){Check(r.Recovered_AssignCoordinatesAt6cde00(x,y)==1,"every signed input returns1");Verify(r,x,y);}
        });
        Test("full input shifts differ from packed truncation",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();r.Recovered_AssignCoordinatesAt6cde00(65536,65536);Check(r.TryReadUInt32(4,out var packed)&&packed==0,"ID truncates");Check(r.TryReadUInt32(0x168,out var x)&&x==33554432&&r.TryReadUInt32(0x16c,out var y)&&y==67108864,"origins use full input low32 shifts");
        });
        Test("32bit add subtract overflow at neighbor generation",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();foreach(var (x,y)in new[]{(int.MinValue,int.MaxValue),(int.MaxValue,int.MinValue),(int.MaxValue,int.MaxValue),(int.MinValue,int.MinValue)}){r.Recovered_AssignCoordinatesAt6cde00(x,y);Verify(r,x,y);vectors.Add(new{kind="words",x,y,words=CaptureWords(r)});}
        });
        Test("10000 full-width coordinate pairs independent BigInteger oracle",()=>{
            var random=new Random(6000);var r=R.Recovered_ConstructAt6cdbfc();for(var i=0;i<10000;i++){int x=(int)random.NextInt64(int.MinValue,(long)int.MaxValue+1),y=(int)random.NextInt64(int.MinValue,(long)int.MaxValue+1);r.Recovered_AssignCoordinatesAt6cde00(x,y);Verify(r,x,y);if(i<16)vectors.Add(new{kind="words",x,y,words=CaptureWords(r)});}
        });
        Test("reassignment updates coordinates without implicit reset",()=>{
            var r=R.Recovered_ConstructWithObservedStorageAt6cdbfc(Pattern(23));r.Recovered_AssignCoordinatesAt6cde00(9,8);var before=r.ReadByteObservation(0x170);r.Recovered_StoreArrayIndexAt6daabd(7);r.Recovered_AssignCoordinatesAt6cde00(7,6);Verify(r,7,6);Check(r.RawDwordAt00==7&&r.ReadByteObservation(0).Evidence==E.ArrayIndexAssignmentWrite,"index unchanged by reassignment");Check(r.ReadByteObservation(0x170)==before,"no implicit Barrier clear");Check(r.ReadByteObservation(0x1170).Evidence==E.ConstructorWrite,"no reset injected");
        });
        Test("explicit reset preserves assigned IDs origins and slot",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();r.Recovered_AssignCoordinatesAt6cde00(78,90);r.Recovered_StoreArrayIndexAt6daabd(152);r.Recovered_ResetAt6cdd74();Verify(r,78,90);Check(r.RawDwordAt00==152&&r.ReadByteObservation(4).Evidence==E.CoordinateAssignmentWrite&&r.ReadByteObservation(0).Evidence==E.ArrayIndexAssignmentWrite,"separate reset preserves placement");Check(r.ReadByteObservation(0x1170).Evidence==E.ResetWrite,"reset still executes its fields");
        });
        Test("isolated index store writes only4 bytes and preserves signed bits",()=>{
            foreach(var index in new[]{int.MinValue,-1,0,1,int.MaxValue}){var r=R.Recovered_ConstructAt6cdbfc();r.Recovered_AssignCoordinatesAt6cde00(5,6);var before=r.CopyByteObservations();r.Recovered_StoreArrayIndexAt6daabd(index);Check(r.RawDwordAt00==index,"signed32 store");for(var i=4;i<R.SourceExtent;i++)Check(r.ReadByteObservation(i)==before[i],"index store preservation");for(var i=0;i<4;i++)Check(r.ReadByteObservation(i).Evidence==E.ArrayIndexAssignmentWrite,"distinct index provenance");}
        });
        Test("source caller column row and signed displacement arithmetic",()=>{
            var r=R.Recovered_CalculateSlotAt6daa1e(30,76,85,29,17);Check(r.RegionXForEsi==105&&r.RegionYForEdx==102&&r.IndexBitsForDword00==539&&r.SignedRegionByteDisplacement==539L*8072,"source known rect endpoint");
            for(var row=0;row<18;row++)for(var col=0;col<30;col++){var a=R.Recovered_CalculateSlotAt6daa1e(30,76,85,col,row);Check(a.RegionXForEsi==76+col&&a.RegionYForEdx==85+row&&a.IndexBitsForDword00==row*30+col,"Youter Xinner");}
        });
        Test("10000 raw caller inputs with wrap and sign extension",()=>{
            var random=new Random(9449);for(var i=0;i<10000;i++){int[] a=Enumerable.Range(0,5).Select(_=>(int)random.NextInt64(int.MinValue,(long)int.MaxValue+1)).ToArray();var r=R.Recovered_CalculateSlotAt6daa1e(a[0],a[1],a[2],a[3],a[4]);int idx=I32((BigInteger)a[0]*a[4]+a[3]);Check(r.IndexBitsForDword00==idx&&r.RegionXForEsi==I32((BigInteger)a[1]+a[3])&&r.RegionYForEdx==I32((BigInteger)a[2]+a[4])&&r.SignedRegionByteDisplacement==(long)idx*8072,"caller arithmetic oracle");if(i<16)vectors.Add(new{kind="slot",input=a,x=r.RegionXForEsi,y=r.RegionYForEdx,index=r.IndexBitsForDword00,displacement=r.SignedRegionByteDisplacement});}
        });
        Test("manual finite source sequence has no world readiness implication",()=>{
            var r=R.Recovered_ConstructAt6cdbfc();var a=R.Recovered_CalculateSlotAt6daa1e(30,76,85,3,2);Check(r.Recovered_AssignCoordinatesAt6cde00(a.RegionXForEsi,a.RegionYForEdx)==1,"source assignment condition");r.Recovered_ResetAt6cdd74();r.Recovered_StoreArrayIndexAt6daabd(a.IndexBitsForDword00);Check(r.RawDwordAt00==63,"separate source store");Verify(r,79,87);Check(r.QueryKnownStaticBarrier(0,0,0,0)is null,"no file load implied");for(var i=0x128;i<0x148;i++)Check(r.ReadByteObservation(i).Value==0&&r.ReadByteObservation(i).Evidence==E.ConstructorWrite,"neighbor index conversion not performed");vectors.Add(new{kind="sequence",x=79,y=87,index=63,hash=Hash(r)});
        });
        Test("no generic memory mutator or automatic setup API",()=>{
            var allowed=new[]{"Recovered_AssignCoordinatesAt6cde00","Recovered_CalculateSlotAt6daa1e","Recovered_StoreArrayIndexAt6daabd"};foreach(var name in allowed)Check(typeof(R).GetMethod(name)is not null,"bounded public method");Check(typeof(R).GetMethods().All(m=>m.Name!="WriteDword"&&m.Name!="SetupWorld"),"no generic setter facade");Check(typeof(R).GetMethod("Recovered_AssignCoordinatesAt6cde00")!.ReturnType==typeof(int),"original return type");
        });
        var output=args.Length==1?args[0]:throw new ArgumentException("output required");Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"tests.json"),JsonSerializer.Serialize(new{status="PASS",scenarios=scenarios.Count,assertions,passed=scenarios,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true})+"\n");File.WriteAllText(Path.Combine(output,"placement-vectors.json"),JsonSerializer.Serialize(vectors)+"\n");Console.WriteLine($"REGION_PLACEMENT_PASS scenarios={scenarios.Count} assertions={assertions} vectors={vectors.Count}");
    }
}
