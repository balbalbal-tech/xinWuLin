using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.PathContext;
using Jianxia2.Server.GS.RegionArrayLayout;
using Jianxia2.Server.GS.RegionConstruction;
using Jianxia2.Server.GS.RegionMemberLoading;
using R=Jianxia2.Server.GS.RegionConstruction.Recovered_RegionConstructionState;
using L=Jianxia2.Server.GS.RegionMemberLoading.Recovered_RegionMemberLoading;
using P=Jianxia2.Server.GS.RegionMemberLoading.Recovered_RegionMemberPhase;
using O=Jianxia2.Server.GS.RegionMemberLoading.Recovered_RegionOpenObservation;

internal static class Program
{
    static int checks;static readonly List<string> passed=[];static readonly List<object> reports=[];static readonly JsonSerializerOptions Json=new(){WriteIndented=true};
    static void Check(bool yes,string label){checks++;if(!yes)throw new Exception(label);}
    static void Test(string name,Action action){action();passed.Add(name);Console.WriteLine("PASS "+name);}
    static void Reject<T>(Action action)where T:Exception{checks++;try{action();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
    static byte[] A(string s)=>Encoding.ASCII.GetBytes(s);static string Sha(byte[]b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    static void Put(byte[]b,int at,uint n)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at),n);
    static Recovered_PathContext Context(string prefix="maps/test/")=>new(new Recovered_ObservedPath("root\0"u8),new Recovered_ObservedPath([..A(prefix),0,..new byte[200]]));
    static byte[] Trap(params(uint X,uint Y,uint N,uint Id)[]runs){byte[]b=new byte[12+runs.Length*8];Put(b,0,(uint)runs.Length);for(int i=0;i<runs.Length;i++){int at=12+i*8;b[at]=(byte)runs[i].X;b[at+1]=(byte)runs[i].Y;b[at+2]=(byte)runs[i].N;Put(b,at+4,runs[i].Id);}return b;}
    static byte[] Region(byte[]?barrier=null,byte[]?trap=null,byte[]?npc=null,byte[]?obj=null,int count=6){byte[][]s=[barrier??new byte[2048],trap??[],npc??[],obj??[],[],[]];int h=4+count*8;byte[]b=new byte[h+s.Sum(v=>v.Length)];Put(b,0,(uint)count);int p=h;for(int i=0;i<6;i++){Put(b,4+i*8,(uint)(p-h));Put(b,8+i*8,(uint)s[i].Length);s[i].CopyTo(b,p);p+=s[i].Length;}return b;}
    static O Open(byte[]b,Recovered_PathContext?c=null,int x=2,int y=3,Recovered_FileOriginKind kind=Recovered_FileOriginKind.LooseMemory){c??=Context();string path=Convert.ToHexString(L.Recovered_FormatFilenameAt6cdf81(c,x,y));return O.OpenedBytes(new(b,new(kind,"explicit-test-observation",path,path,false,kind==Recovered_FileOriginKind.Package?0:null,kind==Recovered_FileOriginKind.Package?3:null,kind==Recovered_FileOriginKind.Package?123u:null)));}
    static L Load(R r,byte[]b,Recovered_PathContext?c=null){c??=Context();return new(r,c,7,2,3,Open(b,c));}
    static byte[] EncodeWords(uint[] values){var result=new byte[values.Length*4];for(int i=0;i<values.Length;i++)Put(result,i*4,values[i]);return result;}
    static uint Word(R r,int at){Check(r.TryReadUInt32(at,out uint v),"known field word");return v;}
    static void ChangedOnly(R r,Recovered_RegionByteObservation[]before,params(int Start,int Length)[]ranges){for(int i=0;i<before.Length;i++)if(!ranges.Any(v=>i>=v.Start&&i<v.Start+v.Length))Check(r.ReadByteObservation(i)==before[i],"unrelated byte/knowledge preserved");}
    static R Dirty(){var r=R.Recovered_ConstructAt6cdbfc();var barrier=Enumerable.Repeat((byte)0x55,2048).ToArray();r.Recovered_LoadObservedBarrierAt6ce2e8(true,2048,barrier);r.Recovered_LoadObservedMapTrapAt6ce362(true,20,Trap((1,2,1,99)));return r;}
    public static void Main(string[]args)
    {
        if(args.Length!=2)throw new ArgumentException("Require original package directory and runtime output");string output=args[1];Directory.CreateDirectory(output);
        Test("exact filename composition preserves warm prefix and printf width",()=>{
            foreach(var v in new[]{(2,3,"\\maps/test/v_003\\002_Region_S.dat"),(-1,-2,"\\maps/test/v_-02\\-01_Region_S.dat"),(1000,1001,"\\maps/test/v_1001\\1000_Region_S.dat"),(int.MinValue,int.MaxValue,"\\maps/test/v_2147483647\\-2147483648_Region_S.dat")})
                Check(L.Recovered_FormatFilenameAt6cdf81(Context(),v.Item1,v.Item2).SequenceEqual(A(v.Item3)),"printf exact signed min width");
            Check(L.Recovered_FormatFilenameAt6cdf81(Context("raw"),2,3).SequenceEqual(A("\\rawv_003\\002_Region_S.dat")),"no separator silently inserted");
            Check(L.Recovered_FormatFilenameAt6cdf81(Context("/raw/"),2,3).SequenceEqual(A("\\/raw/v_003\\002_Region_S.dat")),"leading duplicate separators not normalized");
            Reject<ArgumentException>(()=>L.Recovered_FormatFilenameAt6cdf81(Context(new string('x',60)),2,3));
            var c=Context();var before=c.CopyPrefixObservation().CopyStorage();L.Recovered_FormatFilenameAt6cdf81(c,2,3);Check(c.CopyPrefixObservation().CopyStorage().SequenceEqual(before),"getter leaves held context intact");
        });
        Test("supplied absence is not whole open failure and makes no writes",()=>{
            var r=Dirty();var before=r.CopyByteObservations();var l=new L(r,Context(),7,2,3,O.Unobserved("partial-mount-profile"));Check(l.Recovered_RunToFirstBoundary()==P.SuppliedSourceUnobserved&&l.OriginalOuterReturn is null,"unobserved boundary");Check(r.CopyByteObservations().SequenceEqual(before),"no implicit clear");
        });
        Test("observed complete open failure orders two clears and outer1 separately",()=>{
            var r=Dirty();var before=r.CopyByteObservations();var lists=new[]{r.ListAt08,r.ListAt38,r.ListAt68,r.ListAt98,r.ListAtC8,r.ListAtF8};var l=new L(r,Context(),7,2,3,O.WholeOpenFailed("explicit-whole-open-failure"));
            l.Recovered_AdvanceObservedPrefix();Check(Word(r,0x170)==0x55555555&&r.ReadKnownMapTrap(1,2)==99,"classification no writes");l.Recovered_AdvanceObservedPrefix();Check(Word(r,0x170)==0&&r.ReadKnownMapTrap(1,2)==99&&l.OriginalBarrierLoaderReturn==0&&l.OriginalTrapLoaderReturn is null,"first plane only");
            l.Recovered_AdvanceObservedPrefix();Check(r.ReadKnownMapTrap(1,2)==0&&l.OriginalTrapLoaderReturn==0&&l.OriginalOuterReturn is null,"second helper0 before outer return");l.Recovered_AdvanceObservedPrefix();Check(l.Phase==P.SourceReturned1AfterWholeOpenFailure&&l.OriginalOuterReturn==1,"null wrapper release no virtual callback");
            ChangedOnly(r,before,(0x170,4096));Check(ReferenceEquals(lists[0],r.ListAt08)&&ReferenceEquals(lists[5],r.ListAtF8),"list identities retained");
        });
        Test("all0..51 positive lengths retain old trap and pend release",()=>{
            for(int size=0;size<=51;size++){var r=Dirty();var before=r.CopyByteObservations();var l=Load(r,new byte[size]);Check(l.Recovered_RunToFirstBoundary()==P.PendingFileReleaseAt6ce270,"short file release still pending");Check(Word(r,0x170)==0&&r.ReadKnownMapTrap(1,2)==99&&l.OriginalBarrierLoaderReturn is null&&l.OriginalTrapLoaderReturn is null&&l.OriginalOuterReturn is null,"memset not helper calls");ChangedOnly(r,before,(0x170,2048));}
        });
        Test("52-byte empty directory calls all four section helpers without entities",()=>{
            var b=Region([],[],[],[]);Check(b.Length==52,"empty fixture");var r=Dirty();var l=Load(r,b);Check(l.Recovered_RunToFirstBoundary()==P.PendingFileReleaseAt6ce270&&l.OriginalBarrierLoaderReturn==0&&l.OriginalTrapLoaderReturn==0&&l.OriginalNpcLoaderReturn==0&&l.OriginalObjectLoaderReturn==0&&l.OriginalOuterReturn is null,"empty sections exact returns");Check(Word(r,0x170)==0&&r.ReadKnownMapTrap(1,2)==0,"grid clears retained");
        });
        Test("nonempty NPC blocks object stage while keeping both grids",()=>{
            var npc=new byte[12];Put(npc,0,1);var b=Region(Enumerable.Repeat((byte)0x33,2048).ToArray(),Trap((2,3,1,123)),npc);var r=Dirty();var l=Load(r,b);Check(l.Recovered_RunToFirstBoundary()==P.PendingNpcRecordAt6ce51e&&l.PendingNpcCount==1&&l.OriginalNpcLoaderReturn is null&&l.OriginalObjectLoaderReturn is null,"unclosed callback not skipped");Check(Word(r,0x170)==0x33333333&&r.ReadKnownMapTrap(2,3)==123,"source-earlier plane updates survive stop");
        });
        Test("NPC signed nonpositive count and object unsigned count differ",()=>{
            foreach(uint count in new uint[]{0,0x80000000,uint.MaxValue}){var npc=new byte[12];Put(npc,0,count);var l=Load(Dirty(),Region(npc:npc));Check(l.Recovered_RunToFirstBoundary()==P.PendingFileReleaseAt6ce270&&l.OriginalNpcLoaderReturn==1,"NPC signed empty branch");}
            foreach(uint count in new uint[]{1,0x80000000,uint.MaxValue}){var obj=new byte[12];Put(obj,0,count);var l=Load(Dirty(),Region(obj:obj));Check(l.Recovered_RunToFirstBoundary()==P.PendingObjectRecordAt7b2fe4&&l.PendingObjectCount==count&&l.OriginalObjectLoaderReturn is null,"object unsigned positive branch");}
            var empty=Load(Dirty(),Region(obj:new byte[12]));Check(empty.Recovered_RunToFirstBoundary()==P.PendingFileReleaseAt6ce270&&empty.OriginalObjectLoaderReturn==1,"zero object count returns1");
        });
        Test("late malformed NPC header preserves earlier grid writes",()=>{
            var b=Region(Enumerable.Repeat((byte)0x22,2048).ToArray(),Trap((2,3,1,555)));Put(b,24,12);var r=Dirty();var l=Load(r,b);Check(l.Recovered_RunToFirstBoundary()==P.NewUnsupportedInput&&l.UnsupportedSourceBoundary==0x6ce510,"missing NPC header precise boundary");Check(Word(r,0x170)==0x22222222&&r.ReadKnownMapTrap(2,3)==555&&l.OriginalTrapLoaderReturn==1,"not prevalidated atomically before grids");
        });
        Test("bad section1 seek preserves barrier and prior trap",()=>{
            var b=Region(Enumerable.Repeat((byte)0x66,2048).ToArray());Put(b,12,uint.MaxValue);var r=Dirty();var l=Load(r,b);Check(l.Recovered_RunToFirstBoundary()==P.NewUnsupportedInput&&l.UnsupportedSourceBoundary==0x6ce193,"seek rejected before helper");Check(Word(r,0x170)==0x66666666&&r.ReadKnownMapTrap(1,2)==99&&l.OriginalTrapLoaderReturn is null,"no future trap clear");
        });
        Test("short MapTrap header clears before NEW refusal",()=>{
            var b=Region(trap:new byte[3]);Put(b,16,12);var r=Dirty();var l=Load(r,b);Check(l.Recovered_RunToFirstBoundary()==P.NewUnsupportedInput&&l.UnsupportedSourceBoundary==0x6ce3c6&&l.OriginalTrapLoaderReturn is null,"read failure after clear");Check(r.ReadKnownMapTrap(1,2)==0,"source clear committed");
        });
        Test("MapTrap later short run preserves earlier completed run",()=>{
            var trap=Trap((4,5,1,456));Put(trap,0,2);var b=Region(trap:trap);Put(b,16,28);var r=Dirty();var l=Load(r,b);Check(l.Recovered_RunToFirstBoundary()==P.NewUnsupportedInput&&l.UnsupportedSourceBoundary==0x6ce410,"second run unsupported");Check(r.ReadKnownMapTrap(4,5)==456&&r.ReadKnownMapTrap(1,2)==0,"earlier run and initial clear preserved");
        });
        Test("barrier short read refuses without fabricating partial field bytes",()=>{
            var b=Region(new byte[100]);Put(b,8,2048);var r=Dirty();var before=r.CopyByteObservations();var l=Load(r,b);Check(l.Recovered_RunToFirstBoundary()==P.NewUnsupportedInput&&l.UnsupportedSourceBoundary==0x6ce353,"missing complete read");Check(r.CopyByteObservations().SequenceEqual(before),"NEW pre-read refusal not native partial-copy emulation");
        });
        Test("directory admission and unused directory entries are distinct",()=>{
            foreach(uint count in new uint[]{0,5,65,uint.MaxValue}){var b=Region();Put(b,0,count);var r=Dirty();var before=r.CopyByteObservations();Check(Load(r,b).Recovered_RunToFirstBoundary()==P.NewUnsupportedInput&&r.CopyByteObservations().SequenceEqual(before),"NEW unsafe header admission");}
            var extended=Region(count:7);Put(extended,36,uint.MaxValue);Put(extended,40,uint.MaxValue);Put(extended,44,uint.MaxValue);Put(extended,48,uint.MaxValue);Check(Load(Dirty(),extended).Recovered_RunToFirstBoundary()==P.PendingFileReleaseAt6ce270,"source only loads first four sections");
        });
        Test("map trap invalid records overlapping0 and size mismatch exact effects",()=>{
            var trap=Trap((16,0,0,1),(0,32,1,2),(15,0,2,3),(1,2,2,4),(2,2,1,0));var r=Dirty();Check(r.Recovered_LoadObservedMapTrapAt6ce362(true,(uint)trap.Length,trap)==1,"bounded trap complete");Check(r.ReadKnownMapTrap(1,2)==4&&r.ReadKnownMapTrap(2,2)==0&&r.ReadKnownMapTrap(15,0)==0,"bounds and ordered override");Check(r.Recovered_LoadObservedMapTrapAt6ce362(true,99,trap)==0&&r.ReadKnownMapTrap(1,2)==0,"size mismatch retains initial clear");
        });
        Test("observations own bytes origins and terminal calls preserve state",()=>{
            var b=Region();var o=Open(b,kind:Recovered_FileOriginKind.Package);var hash=o.ContentSha256;b[52]=99;o.CopyBytes()[52]=33;var r=Dirty();var l=new L(r,Context(),7,2,3,o);Check(l.Recovered_RunToFirstBoundary()==P.PendingFileReleaseAt6ce270&&Word(r,0x170)==0&&l.SuppliedOrigin!.Kind==Recovered_FileOriginKind.Package&&l.SuppliedContentSha256==hash,"owned content and supplied origin retained");
            r.Recovered_LoadObservedBarrierAt6ce2e8(false,0,[]);var before=r.CopyByteObservations();l.Recovered_AdvanceObservedPrefix();Check(r.CopyByteObservations().SequenceEqual(before),"terminal idempotence");
            Reject<ArgumentException>(()=>new L(r,Context("different/"),7,2,3,o));Reject<ArgumentException>(()=>O.OpenedBytes(new(new byte[O.MaximumBytes+1],o.Origin!)));
        });
        byte[] packed=File.ReadAllBytes(Path.Combine(args[0],"maps_s.pak"));Check(Sha(packed)=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","fixed package hash");var pak=new Recovered_KapkArchive(packed);
        byte[] list=pak.Read("\\maps\\map_list.ini"u8),world=pak.Read(Recovered_MapInputs.WorldsetPath(1)),wor=pak.Read(Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72"));var map=Recovered_MapInputs.DescribeMap(100,list,world,wor,1,[1]);
        var prefixStorage=new byte[256];var layout=Recovered_RegionArrayLayout.Recovered_BeginNormalLayoutAt6da8f8(map,new("root\0"u8),new(prefixStorage));layout.Recovered_RunToLayoutBoundary();var context=layout.GetHeldPathContextAtTerminalBoundary();var source=new Recovered_GsFileSource([new(3,"original-maps-pak-only",pak)],[]);
        int present=0,absent=0,npcPending=0,releasePending=0;object? sourceEdit=null;byte[]? sample=null;byte[]? samplePath=null;int sampleX=0,sampleY=0;
        Test("actual Map100540 requests compare descriptor bytes and loaded held grids",()=>{
            foreach(var coordinate in map.EnumerateRegions()){
                int index=(coordinate.Y-map.Rect.Top)*map.Rect.Width+coordinate.X-map.Rect.Left;var r=layout.GetHeldRegionAtTerminalBoundary(index);byte[]path=L.Recovered_FormatFilenameAt6cdf81(context,coordinate.X,coordinate.Y),canonical=map.GetRegionPath(coordinate);
                // Source getter returns slash-normalized prefix, while descriptor writes backslashes.
                Check(path.Select(v=>v==47?(byte)92:v).SequenceEqual(canonical),"exact path byte difference limited to source-proved separator normalization");
                Check(Recovered_KapkArchive.FilenameHash(path)==Recovered_KapkArchive.FilenameHash(canonical),"same original member hash");
                O observation;Recovered_FileRead?read=null;if(source.TryRead(path,out read)){present++;observation=O.OpenedBytes(read!);}else{absent++;observation=O.Unobserved("PAK-only-source-does-not-observe-whole-open-failure");}
                var load=new L(r,context,7,coordinate.X,coordinate.Y,observation);var status=load.Recovered_RunToFirstBoundary();
                if(read is null){Check(status==P.SuppliedSourceUnobserved&&r.QueryKnownStaticBarrier(0,0,0,0)is null&&r.ReadKnownMapTrap(0,0)==0,"only constructor knowledge survives missing source");continue;}
                if(status==P.PendingNpcRecordAt6ce51e)npcPending++;else if(status==P.PendingFileReleaseAt6ce270)releasePending++;else throw new Exception("Unexpected original member stop");
                var region=Recovered_MapInputs.ParseRegion(read.Bytes);var expected=Recovered_RegionGrid.DescribePresent(region).Apply(new(new uint[512],new uint[512]));Check(r.TryCopyGridSnapshot(out var actual),"both actual held planes known after member prefix");
                Check(actual!.CopyBarrierAt170().SequenceEqual(expected.CopyBarrierAt170())&&actual.CopyTrapAt970().SequenceEqual(expected.CopyTrapAt970()),"independent existing grid projection agrees");
                Check(load.OriginalOuterReturn is null&&load.OriginalBarrierLoaderReturn==1,"no original completion before pending callbacks/release");
                var expectedBarrier=expected.CopyBarrierAt170();var expectedTrap=expected.CopyTrapAt970();for(int i=0;i<512;i++){Check(Word(r,0x170+i*4)==expectedBarrier[i],"every actual Barrier word");Check(Word(r,0x970+i*4)==expectedTrap[i],"every actual MapTrap word");}
                reports.Add(new{x=coordinate.X,y=coordinate.Y,pathHex=Convert.ToHexString(path),descriptorPathHex=Convert.ToHexString(canonical),fileId=read.Origin.PackageFileId!.Value.ToString("x8"),memberSha256=Sha(read.Bytes),stop=status.ToString(),pendingNpcCount=load.PendingNpcCount,barrierSha256=Sha(region.CopySectionBytes(0)),trapWordsSha256=Sha(EncodeWords(actual.CopyTrapAt970()))});
                if(sample is null){sample=read.Bytes;samplePath=path;sampleX=coordinate.X;sampleY=coordinate.Y;}
            }
            Check(present==301&&absent==239&&npcPending==36&&releasePending==265,"actual first-unclosed-boundary distribution");
        });
        Test("modified original member changes actual held barrier and loose origin",()=>{
            var edited=(byte[])sample!.Clone();int header=checked(4+(int)BinaryPrimitives.ReadUInt32LittleEndian(edited)*8);int at=checked(header+(int)BinaryPrimitives.ReadUInt32LittleEndian(edited.AsSpan(4)));Put(edited,at,0x12345678);
            var loose=new Recovered_GsFileSource([new(3,"original-maps",pak)],[new(samplePath!,edited,"explicit-edited-loose-observation")]);var read=loose.Read(samplePath!);var r=R.Recovered_ConstructAt6cdbfc();var load=new L(r,context,7,sampleX,sampleY,O.OpenedBytes(read));load.Recovered_RunToFirstBoundary();
            sourceEdit=new{pathHex=Convert.ToHexString(samplePath!),originalSha256=Sha(sample),editedSha256=Sha(edited),byteOffset=at,barrierWord0=Word(r,0x170),kind=load.SuppliedOrigin!.Kind.ToString(),stop=load.Phase.ToString()};
            Check(Word(r,0x170)==0x12345678&&load.SuppliedOrigin!.Kind==Recovered_FileOriginKind.LooseMemory&&load.SuppliedContentSha256==Sha(edited)&&Sha(edited)!=Sha(sample),"changed bytes and origin propagated without source cache reuse");
        });
        File.WriteAllText(Path.Combine(output,"tests.json"),JsonSerializer.Serialize(new{status="PASS",scenarios=passed.Count,checks,passed,originalGsExecuted=false,outerReturnClaimedForOpenedMembers=false},Json)+"\n");
        File.WriteAllText(Path.Combine(output,"map100-members.json"),JsonSerializer.Serialize(new{packageSha256=Sha(packed),present,absent,npcPending,releasePending,sourceEdit,members=reports},Json)+"\n");Console.WriteLine($"REGION_MEMBER_LOADING_PASS scenarios={passed.Count} checks={checks}");
    }
}
