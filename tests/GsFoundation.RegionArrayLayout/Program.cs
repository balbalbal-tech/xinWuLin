using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.PathContext;
using Jianxia2.Server.GS.RegionConstruction;
using Jianxia2.Server.GS.RegionArrayLayout;
using L = Jianxia2.Server.GS.RegionArrayLayout.Recovered_RegionArrayLayout;
using P = Jianxia2.Server.GS.RegionArrayLayout.Recovered_RegionLayoutPhase;
using E = Jianxia2.Server.GS.RegionConstruction.Recovered_RegionByteEvidence;
using M = Jianxia2.Server.GS.Maps.Recovered_MapInputs;

internal static class Program
{
    private static int checks;
    private static readonly List<string> scenarios = [];
    private static readonly List<object> vectors = [];
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };
    private static readonly (int X,int Y)[] D = [(0,1),(-1,1),(-1,0),(-1,-1),(0,-1),(1,-1),(1,0),(1,1)];
    private static void Check(bool ok,string label) { checks++; if(!ok)throw new Exception(label); }
    private static void Test(string name,Action action) { action();scenarios.Add(name);Console.WriteLine("PASS "+name); }
    private static void Reject<T>(Action action)where T:Exception {checks++;try{action();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
    private static byte[] A(string s)=>Encoding.ASCII.GetBytes(s);
    private static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static Recovered_ObservedPath Obs(string text,int capacity=256,byte tail=0xa5){var b=Enumerable.Repeat(tail,capacity).ToArray();A(text+"\0").CopyTo(b,0);return new(b);}
    private static Recovered_MapDescriptor Map(string rect="76,85,105,102",string stem="Place\\Inner.wor")=>M.DescribeMap(100,A("[List]\n100="+stem+"\n"),A("[WorldList]\nWorld_100=1\n"),A("[MAIN]\nrect="+rect+"\n"),1,[1]);
    private static L Begin(Recovered_MapDescriptor? map=null)=>L.Recovered_BeginNormalLayoutAt6da8f8(map??Map("2,3,3,4"),Obs("ROOT/"),Obs("old/",256,0x5a));
    private static int I32(L l,int index,int offset){Span<byte>b=stackalloc byte[4];for(int i=0;i<4;i++){var o=l.ObserveConstructedRegionByte(index,offset+i);Check(o.Value.HasValue,"known word byte");b[i]=o.Value!.Value;}return BinaryPrimitives.ReadInt32LittleEndian(b);}
    private static int Word(Recovered_RegionConstructionState r,int off){Check(r.TryReadUInt32(off,out var v),"known held DWORD");return unchecked((int)v);}
    private static void VerifyLayout(L layout,bool capture=false,bool scanPlanes=true)
    {
        Check(layout.Recovered_RunToLayoutBoundary()==P.LayoutBoundaryAt6dac3f,"layout-only boundary");
        Check(layout.ArrayPublishedAt6da9d1&&layout.ConstructedCount==layout.CountAt28&&layout.PlacedCount==layout.CountAt28&&layout.PrefixSetCount==layout.CountAt28,"counts and publication");
        var identities=new HashSet<object>();
        for(int row=0;row<layout.HeightAt24;row++)for(int column=0;column<layout.WidthAt20;column++){
            int index=row*layout.WidthAt20+column,x=layout.Rect.Left+column,y=layout.Rect.Top+row;
            var r=layout.GetHeldRegionAtTerminalBoundary(index);Check(ReferenceEquals(r,layout.GetHeldRegionAtTerminalBoundary(index)),"actual stable held region");
            Check(Word(r,0)==index&&unchecked((uint)Word(r,4))==((uint)y<<16|(ushort)x),"own index and packed coordinate");
            Check(Word(r,0x168)==x*512&&Word(r,0x16c)==y*1024,"source origin shifts");
            var indices=new int[8];
            for(int slot=0;slot<8;slot++){
                int dx=unchecked((short)(ushort)(x+D[slot].X-layout.Rect.Left)),dy=unchecked((short)(ushort)(y+D[slot].Y-layout.Rect.Top));
                int expected=dx<0||dy<0||dx>=layout.WidthAt20||dy>=layout.HeightAt24?-1:dy*layout.WidthAt20+dx;
                indices[slot]=Word(r,0x128+slot*4);Check(indices[slot]==expected,"eight exact neighbor slots");
                Check(r.ReadByteObservation(0x128+slot*4).Evidence==E.NeighborIndexAssignmentWrite,"neighbor provenance");
            }
            Check(r.ReadByteObservation(0x1170).Evidence==E.ResetWrite&&r.ReadByteObservation(0).Evidence==E.ArrayIndexAssignmentWrite,"separate reset and index provenance");
            Check(r.ReadByteObservation(0x1f84).Value is null&&r.ReadByteObservation(0x1f84).Evidence==E.Unknown,"unwritten tail unknown");
            Check(r.Recovered_ActivationAt69b9ec()==0&&r.QueryKnownStaticBarrier(0,0,0,0)is null,"activation zero but Barrier unknown");
            foreach(var list in new[]{r.ListAt08,r.ListAt38,r.ListAt68,r.ListAt98,r.ListAtC8,r.ListAtF8}){
                Check(identities.Add(list)&&identities.Add(list.HeadAt00)&&identities.Add(list.TailAt18),"distinct owned list and sentinels");
                Check(list.ManagedIsEmpty&&list.Recovered_FirstAt4f23a8()is null,"actual empty query");
            }
            if(scanPlanes){for(int at=0x170;at<0x970;at++)Check(r.ReadByteObservation(at).Evidence==E.Unknown&&r.ReadByteObservation(at).Value is null,"Barrier never fabricated");
                for(int at=0x970;at<0x1170;at+=4)Check(Word(r,at)==0&&r.ReadByteObservation(at).Evidence==E.ConstructorWrite,"only constructed MapTrap zero");}
            if(capture)vectors.Add(new{left=layout.Rect.Left,top=layout.Rect.Top,width=layout.WidthAt20,height=layout.HeightAt24,index,x,y,indices});
        }
    }
    public static void Main(string[] args)
    {
        if(args.Length!=2)throw new ArgumentException("Require original GS package directory and runtime output directory");
        string input=args[0],output=args[1];Directory.CreateDirectory(output);
        Test("admission creates no source region or prefix write",()=>{
            var l=Begin();Check(l.ConstructedCount==0&&!l.ArrayPublishedAt6da9d1&&l.Phase==P.ConstructNextRegion,"begin not constructor");Check(l.CopyPrefixObservation().CopyCStringBytes().SequenceEqual(A("old/")),"prior retained");
            Reject<ArgumentOutOfRangeException>(()=>l.ObserveConstructedRegionByte(0,0));Reject<Recovered_RegionArrayLayoutException>(()=>l.GetHeldRegionAtTerminalBoundary(0));
        });
        Test("all constructors precede array publication and every assignment",()=>{
            var l=Begin();for(int i=0;i<4;i++){l.Recovered_AdvanceNormalLayout();Check(l.ConstructedCount==i+1&&!l.ArrayPublishedAt6da9d1&&l.PlacedCount==0,"unpublished complete prior constructors");Check(I32(l,i,0)==-1&&l.ObserveConstructedRegionByte(i,0x148).Value is null,"constructor only");}
            Check(l.Phase==P.PublishConstructedArray&&l.LastCompletedSourceCheckpoint==0x6da949,"ctor checkpoint");l.Recovered_AdvanceNormalLayout();Check(l.ArrayPublishedAt6da9d1&&l.Phase==P.FormatMapPrefix,"source pointer publication");
            Check(l.CopyFormattedPrefixArgumentBytes()is null,"format occurs after publication");
            l.Recovered_AdvanceNormalLayout();Check(l.CopyFormattedPrefixArgumentBytes()!.SequenceEqual(A("\\maps\\Place\\Inner.wor")),"literal map stem retains extension");
            Check(l.CopyPrefixObservation().CopyCStringBytes().SequenceEqual(A("old/")),"format is not setter");
            l.Recovered_AdvanceNormalLayout();Check(l.PrefixSetCount==1&&l.CopyPrefixObservation().CopyCStringBytes().SequenceEqual(A("maps/Place/Inner.wor/")),"source setter formatting case preserved");
            Check(I32(l,0,0)==-1,"prefix before coordinates");l.Recovered_AdvanceNormalLayout();Check(l.Phase==P.ResetRegion&&I32(l,0,4)==(3<<16|2),"coordinates before reset");
            Check(l.ObserveConstructedRegionByte(0,0x1170).Evidence==E.ConstructorWrite,"reset not premature");l.Recovered_AdvanceNormalLayout();
            Check(l.ObserveConstructedRegionByte(0,0x1170).Evidence==E.ResetWrite&&I32(l,0,0)==-1,"reset before own index");l.Recovered_AdvanceNormalLayout();
            Check(I32(l,0,0)==0&&l.ObserveConstructedRegionByte(0,0x128).Evidence==E.ConstructorWrite,"index before neighbor writes");l.Recovered_AdvanceNormalLayout();
            Check(l.Phase==P.SetPrefix&&l.PlacedCount==1&&l.PrefixSetCount==1,"next region repeats prefix");VerifyLayout(l,true);
        });
        Test("NEW prefix admission retains all constructed source-earlier state",()=>{
            var prior=Obs("x",2);var l=L.Recovered_BeginNormalLayoutAt6da8f8(Map("0,0,1,0"),Obs("root"),prior);
            Check(l.Recovered_RunToLayoutBoundary()==P.NewUnsupportedPrefixObservation,"bounded prefix refusal");
            Check(l.ConstructedCount==2&&l.ArrayPublishedAt6da9d1&&l.PlacedCount==0&&l.PrefixSetCount==0&&l.LastCompletedSourceCheckpoint==0x6da9f2,"no coordinate writes after refused setter");
            Check(l.CopyPrefixObservation().CopyStorage().SequenceEqual(prior.CopyStorage())&&l.NewUnsupportedReason is not null,"helper NEW atomic refusal explicit");
            var r=l.GetHeldRegionAtTerminalBoundary(0);Check(r.RawDwordAt00==-1&&r.RawDwordAt04==-1&&r.ReadByteObservation(0x148).Value is null,"constructed object retained without layout claim");
            Check(r.ReadKnownMapTrap(0,0)==0&&r.QueryKnownStaticBarrier(0,0,0,0)is null,"per-plane constructor knowledge");
            Check(l.Recovered_AdvanceNormalLayout()==P.NewUnsupportedPrefixObservation,"terminal no retry/no fabricated continuation");
        });
        Test("NEW count and payload budgets reject before construction",()=>{
            var map=Map("0,0,1,1");long needed=4L*(8072*5+IntPtr.Size);
            foreach(var budget in new[]{new Recovered_RegionLayoutBudget(3),new Recovered_RegionLayoutBudget(4,needed-1),new Recovered_RegionLayoutBudget(0),new Recovered_RegionLayoutBudget(4097),new Recovered_RegionLayoutBudget(4,0),new Recovered_RegionLayoutBudget(4,L.ManagedMaximumAccountedBytes+1)})
                Reject<Recovered_RegionArrayLayoutException>(()=>L.Recovered_BeginNormalLayoutAt6da8f8(map,Obs("r"),Obs("p"),budget));
            var l=L.Recovered_BeginNormalLayoutAt6da8f8(map,Obs("r"),Obs("p"),new(4,needed));Check(l.AccountedManagedPayloadBytes==needed&&l.SourceAllocationRequestBytes==4L*8072+8,"managed payload versus native allocation expression");
        });
        Test("explicit observations and defensive ownership",()=>{
            var bytes=Enumerable.Repeat((byte)0x6b,256).ToArray();bytes[0]=0;var observed=new Recovered_ObservedPath(bytes);var l=L.Recovered_BeginNormalLayoutAt6da8f8(Map("0,0,0,0"),observed,observed);
            Array.Fill(bytes,(byte)0);l.CopyPrefixObservation().CopyStorage()[100]=0;l.CopyMapStemBytes()[0]=0;VerifyLayout(l);
            Check(l.CopyRootObservation().CopyStorage()[100]==0x6b&&l.CopyPrefixObservation().CopyStorage()[100]==0x6b,"explicit warm tails preserved");
            Reject<ArgumentNullException>(()=>L.Recovered_BeginNormalLayoutAt6da8f8(Map(),null!,observed));Reject<ArgumentNullException>(()=>L.Recovered_BeginNormalLayoutAt6da8f8(Map(),observed,null!));
        });
        Test("origin edges singleton and unsigned16 coordinate wrap",()=>{foreach(string rect in new[]{"0,0,0,0","0,0,1,1","65534,65534,65535,65535","32767,32767,32768,32768"})VerifyLayout(Begin(Map(rect)),true);});
        Test("held lists and grids remain usable after layout without rerun reset",()=>{
            var l=Begin();VerifyLayout(l,false,false);var r=l.GetHeldRegionAtTerminalBoundary(0);var node=Jianxia2.Server.GS.IntrusiveLists.Recovered_KNode.Recovered_ConstructAt4b9cc6();r.ListAt08.Recovered_AppendAt4d4810(node);
            var before=r.CopyByteObservations();var context=l.GetHeldPathContextAtTerminalBoundary();context.Recovered_SetPrefixAtF55fa3(Obs("later"));
            l.Recovered_RunToLayoutBoundary();Check(r.CopyByteObservations().SequenceEqual(before)&&ReferenceEquals(r.ListAt08.Recovered_FirstAt4f23a8(),node),"terminal repeat does not reset caller state");
            Check(l.CopyPrefixObservation().CopyCStringBytes().SequenceEqual(A("later/")),"actual owned context handed to caller");Reject<ArgumentOutOfRangeException>(()=>l.GetHeldRegionAtTerminalBoundary(-1));Reject<ArgumentOutOfRangeException>(()=>l.GetHeldRegionAtTerminalBoundary(4));
        });
        Test("different layout instances isolate objects and path state",()=>{
            var a=Begin();var b=Begin();VerifyLayout(a,false,false);VerifyLayout(b,false,false);Check(!ReferenceEquals(a.GetHeldRegionAtTerminalBoundary(0),b.GetHeldRegionAtTerminalBoundary(0)),"independent objects");a.GetHeldPathContextAtTerminalBoundary().Recovered_SetPrefixAtF55fa3(Obs("changed"));Check(!a.CopyPrefixObservation().CopyStorage().SequenceEqual(b.CopyPrefixObservation().CopyStorage()),"independent context");
        });
        Test("row-major outer/inner loop count and finite checkpoint count",()=>{var l=Begin(Map("9,8,11,9"));int n=0;while(!l.IsTerminal){l.Recovered_AdvanceNormalLayout();n++;}Check(n==6*6+2,"constructor + publication/format +5 per region");VerifyLayout(l,true);});
        byte[] package=File.ReadAllBytes(Path.Combine(input,"maps_s.pak"));Check(Sha(package)=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","fixed maps package");var pak=new Recovered_KapkArchive(package);
        byte[] listPath="\\maps\\map_list.ini"u8.ToArray(),worldPath=M.WorldsetPath(1),worPath=Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72");
        byte[] list=pak.Read(listPath),world=pak.Read(worldPath),wor=pak.Read(worPath);
        Check(Sha(list)=="53ff19c4d9e53b53772abd77a3536a19e7301f09ee50d46457ca71ab202e0495"&&Sha(world)=="908f55002b3912370c8e4d942ce46443bd94a957942e8fdfbfda756297a3d552"&&Sha(wor)=="565cd4b73513dd9c9f60a1b069072d42768c375b9da65906031576445cde53a3","original descriptor members");
        var map100=M.DescribeMap(100,list,world,wor,1,[1]);var actual=Begin(map100);int present=0,absent=0;var sources=new List<object>();
        foreach(var path in new[]{listPath,worldPath,worPath}){Check(pak.TryFind(path,out var entry),"actual descriptor member");var bytes=pak.Extract(entry);sources.Add(new{pathHex=Convert.ToHexString(path),fileId=entry.FileId.ToString("x8"),bytes=bytes.Length,sha256=Sha(bytes)});}
        Test("original Map100 byte-backed540 held regions and4320 edge neighbors",()=>{
            Check(map100.Rect==new Recovered_RegionRect(76,85,105,102),"actual rectangle");VerifyLayout(actual,true);
            Check(actual.CopyFormattedPrefixArgumentBytes()!.SequenceEqual(Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd")),"actual raw prefix argument");
            Check(actual.CopyPrefixObservation().CopyCStringBytes().SequenceEqual(Convert.FromHexString("6d6170732fbdadc4cfc7f82fc8aad6dd2f")),"only literal separators changed, GBK raw bytes retained");
            foreach(var region in map100.EnumerateRegions()){bool found=pak.TryFind(map100.GetRegionPath(region),out _);if(found)present++;else absent++;var r=actual.GetHeldRegionAtTerminalBoundary((region.Y-85)*30+region.X-76);Check(r.QueryKnownStaticBarrier(0,0,0,0)is null,"layout ignores member presence");}
            Check(present==301&&absent==239,"source member observations separate from540 constructor calls");
        });
        byte[] editedWor=[];L? edited=null;
        Test("deliberate supplied wor rect edit changes actual held array",()=>{
            byte[] pattern=map100.CopyRawRectBytes(),replacement=A("76,85,77,86");int at=wor.AsSpan().IndexOf(pattern);Check(at>=0,"locate original raw rect bytes");
            editedWor=[..wor.AsSpan(0,at),..replacement,..wor.AsSpan(at+pattern.Length)];var m=M.DescribeMap(100,list,world,editedWor,1,[1]);edited=Begin(m);VerifyLayout(edited,true);
            Check(edited.CountAt28==4&&edited.RawRectSha256!=actual.RawRectSha256&&edited.MapStemSha256==actual.MapStemSha256,"source edit reflected without name/ID lookup cache");
            Check(actual.CountAt28==540&&actual.GetHeldRegionAtTerminalBoundary(539).RawDwordAt00==539,"earlier source instance unchanged");
        });
        File.WriteAllText(Path.Combine(output,"layout-vectors.json"),JsonSerializer.Serialize(vectors,Json)+"\n");
        File.WriteAllText(Path.Combine(output,"tests.json"),JsonSerializer.Serialize(new{status="PASS",scenarios=scenarios.Count,checks,passed=scenarios,originalGsExecuted=false,worldReadyClaimed=false},Json)+"\n");
        File.WriteAllText(Path.Combine(output,"source-inputs.json"),JsonSerializer.Serialize(new{packageSha256=Sha(package),sources,map100=new{mapId=100,rect=map100.Rect,constructed=actual.ConstructedCount,presentMembers=present,unobservedMembers=absent,prefixArgumentHex=Convert.ToHexString(actual.CopyFormattedPrefixArgumentBytes()!),prefixResultHex=Convert.ToHexString(actual.CopyPrefixObservation().CopyCStringBytes()),sourceAllocationRequestBytes=actual.SourceAllocationRequestBytes,accountedManagedPayloadBytes=actual.AccountedManagedPayloadBytes},deliberateEdit=new{originalWorSha256=Sha(wor),editedWorSha256=Sha(editedWor),constructed=edited!.CountAt28,rect=edited.Rect}},Json)+"\n");
        Console.WriteLine($"REGION_ARRAY_LAYOUT_PASS scenarios={scenarios.Count} checks={checks}");
    }
}
