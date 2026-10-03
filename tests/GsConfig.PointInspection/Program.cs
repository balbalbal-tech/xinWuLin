using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Bootstrap;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.WorldMap;

internal static class Program
{
    private static int Checks, Scenarios; private static readonly List<string> Assertions = [];
    private static byte[] B(string s) => Encoding.ASCII.GetBytes(s);
    private static string Sha(byte[] b) => Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static void Put(byte[] b,int at,uint value) => BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at),value);
    private static void Check(bool ok,string why) { if(!ok) throw new Exception(why); Checks++; Assertions.Add(why); }
    private static void Test(string name,Action a) { a();Scenarios++;Console.WriteLine("PASS "+name); }
    private static void Reject(Action a,string name) { bool caught=false;try{a();}catch(ArgumentException){caught=true;}Check(caught,name); }
    private static SuppliedInput[] Base(string packs="") => [new(SuppliedInputKind.LooseIni,"/server_package.ini"u8,B("[Package]\nPath=\\data\n"+packs),"config"),new(SuppliedInputKind.LooseIni,"/settings/gs_version.ini"u8,"[version]\nGameSvrVerion=309\n"u8,"version")];
    private static SuppliedInput Loose(string path,byte[] bytes) => new(SuppliedInputKind.MapLooseBytes,B(path),bytes,"explicit-fixture");
    private static SuppliedInput[] Metadata(string rect="0,0,1,1",string assignment="1") => [Loose("/maps/map_list.ini","[List]\n100=fixture\n"u8.ToArray()),Loose("/maps/worldset_1.ini",B("[WorldList]\nWorld_100="+assignment+"\n")),Loose("/maps/fixture.wor",B("[MAIN]\nrect="+rect+"\n"))];
    private static byte[] Region(uint raw=0x21,uint trap=0xf1234567)
    {
        byte[] b=new byte[2120];Put(b,0,6);Put(b,8,2048);Put(b,12,2048);Put(b,16,20);
        for(int i=0;i<512;i++)Put(b,52+i*4,raw);
        Put(b,2100,1);b[2114]=16;Put(b,2116,trap);return b;
    }
    private static byte[] Package(byte[] bytes,bool corrupt=false)
    {
        int index=32+bytes.Length;byte[] b=new byte[index+16];"KAPK"u8.CopyTo(b);Put(b,4,1);Put(b,8,(uint)index);Put(b,12,32);bytes.CopyTo(b,32);
        Put(b,index,Recovered_KapkArchive.FilenameHash("/maps/fixture/v_000/000_Region_S.dat"u8));Put(b,index+4,32);Put(b,index+8,corrupt?3U:(uint)bytes.Length);Put(b,index+12,(uint)bytes.Length|(corrupt?Recovered_KapkArchive.CompressedMethod:0));Put(b,16,Recovered_KapkArchive.Crc32(b.AsSpan(index)));return b;
    }
    private static BootstrapReport Inspect(SuppliedInput[]? loose=null,GsInspectionPoint[]? points=null,SuppliedInput[]? basis=null) => Recovered_ConfigBootstrap.Inspect(basis??Base(),new(100,1,[1]),loose??[..Metadata(),Loose("/maps/fixture/v_000/000_Region_S.dat",Region())],pointRequest:new(points??[new(16,16),new(16,17)]));
    private static void Synthetic()
    {
        Test("optional and actual metadata descriptor",()=>{
            Check(Recovered_ConfigBootstrap.Inspect(Base()).PointInspection is null,"point inspection not automatic");
            var r=Inspect();var p=r.PointInspection!;
            Check(p.PointInspectionSucceeded&&p.Complete&&p.DescriptorAvailable&&p.AssignmentMatched==true&&p.MetadataSources.Count==3,"descriptor handed from actual metadata parsing");
            Check(p.Results[0].StaticBarrier.Value==1&&p.Results[1].StaticBarrier.Value==0,"source triangle sum32/sum33 integer results without scaling");
            Check(p.Results[0].GsX==16&&p.Results[0].GsY==16&&p.Results[0].MapTrapScriptId.Value==0xf1234567,"GS inputs and full uint32 trap retained");
            Check(p.Results[0].ContentSha256==Sha(Region())&&p.Results[0].Origin?.Kind==Recovered_FileOriginKind.LooseMemory,"point hash and selected origin from actual bytes");
            Check(p.Cache.Entries==1&&p.Cache.SourceReadAttempts==1&&p.Cache.Hits==1&&p.Cache.OwnedGridBytes==4096,"same request shares bounded region cache");
            Check(!r.ServerReady&&!p.WorldCreated&&!p.ScriptExecuted&&p.Movement==Recovered_MapMovementExecution.NotPerformed&&p.Results.All(x=>!x.ScriptExecuted&&x.Movement==Recovered_MapMovementExecution.NotPerformed),"zero code and inspection success do not perform movement");
        });
        Test("assignment and metadata gates",()=>{
            var unselected=Inspect(Metadata(assignment:"2")).PointInspection!;
            Check(unselected.AssignmentMatched==false&&!unselected.DescriptorAvailable&&unselected.Results.Count==0&&unselected.Cache.SourceReadAttempts==0&&unselected.Complete&&!unselected.PointInspectionSucceeded,"unselected map does not construct query or read region");
            var missing=Inspect(Metadata().Take(2).ToArray()).PointInspection!;
            Check(!missing.Complete&&missing.Results.Count==0&&missing.Cache.SourceReadAttempts==0,"missing wor prevents descriptor/query");
            var malformed=Inspect([..Metadata().Take(2),Loose("/maps/fixture.wor","bad_without_equals"u8.ToArray())]).PointInspection!;
            Check(!malformed.Complete&&!malformed.DescriptorAvailable,"malformed present metadata not reconstructed from report fields");
            var over=Inspect(Metadata("0,0,2048,0")).PointInspection!;Check(!over.DescriptorAvailable&&over.Results.Count==0&&over.Cache.SourceReadAttempts==0,"existing Map100 candidate cap rejects descriptor before point reads");
            Reject(()=>Recovered_ConfigBootstrap.Inspect(Base(),pointRequest:new([new(0,0)])),"explicit map selection required");
        });
        Test("outside unobserved short and unsafe have independent fields",()=>{
            var unknown=Inspect(Metadata(),[new(0,0),new(1,1),new(1024,0),new(-32,0)]).PointInspection!;
            Check(unknown.Complete&&!unknown.PointInspectionSucceeded&&unknown.Results[0].Status==Recovered_MapQueryStatus.RegionNotObserved&&unknown.Results[0].StaticBarrier.Status==Recovered_MapFieldStatus.NotObserved&&unknown.Results[0].MapTrapScriptId.Status==Recovered_MapFieldStatus.NotObserved,"catalog miss does not imply source open-failure clearing");
            Check(unknown.Results[1].CacheHit&&unknown.Cache.SourceReadAttempts==1,"unobserved source cached as observation without grids");
            Check(unknown.Results[2].StaticBarrier.Value==255&&unknown.Results[2].MapTrapScriptId.Status==Recovered_MapFieldStatus.NotApplicable&&unknown.Results[2].ContentSha256 is null,"outside source return255 with no trap/region provenance invented");
            Check(unknown.Results[3].Status==Recovered_MapQueryStatus.CoordinateUnsupported&&unknown.Results[3].StaticBarrier.Value is null,"unsafe signed cell remains unsupported");
            foreach(int size in new[]{0,51}){
                var shortFile=Inspect([..Metadata(),Loose("/maps/fixture/v_000/000_Region_S.dat",new byte[size])]).PointInspection!;
                Check(shortFile.Complete&&!shortFile.PointInspectionSucceeded&&shortFile.Results[0].Status==Recovered_MapQueryStatus.PriorStateRequired&&shortFile.Results[0].StaticBarrier.Status==Recovered_MapFieldStatus.Known&&shortFile.Results[0].StaticBarrier.Value==0&&shortFile.Results[0].MapTrapScriptId.Status==Recovered_MapFieldStatus.MissingPrior&&!shortFile.Results[0].UsedExplicitPrior,"short present file needs trap prior; adapter does not supply one "+size);
                Check(shortFile.Results[1].CacheHit&&shortFile.Results[1].MapTrapScriptId.Status==Recovered_MapFieldStatus.MissingPrior&&shortFile.Cache.OwnedGridBytes==0,"cached short file never absorbs invented prior "+size);
            }
        });
        Test("bad selected source never falls back or destroys accepted metadata",()=>{
            var goodPackage=new SuppliedInput(SuppliedInputKind.Package,"/data/good.pak"u8,Package(Region()),"same-label");
            var bad=new byte[52];var loose=Inspect([..Metadata(),Loose("/maps/fixture/v_000/000_Region_S.dat",bad)],basis:[..Base("0=good.pak\n"),goodPackage]);var p=loose.PointInspection!;
            Check(!loose.MapInspection!.MapInspectionSucceeded&&p.DescriptorAvailable&&p.Results.Count==2&&p.Results[0].Status==Recovered_MapQueryStatus.RegionFormatRejected,"accepted actual descriptor survives bad-region full-map rejection");
            Check(p.Results[0].ContentSha256==Sha(bad)&&p.Results[0].Origin?.Kind==Recovered_FileOriginKind.LooseMemory&&p.Results[0].StaticBarrier.Status==Recovered_MapFieldStatus.Rejected&&p.Results[0].MapTrapScriptId.Status==Recovered_MapFieldStatus.Rejected,"bad loose selected origin/hash retained without package replacement");
            var first=new SuppliedInput(SuppliedInputKind.Package,"/data/bad.pak"u8,Package([0],true),"same-label");
            var corrupt=Inspect(Metadata(),basis:[..Base("0=bad.pak\n1=good.pak\n"),first,goodPackage]).PointInspection!;
            Check(corrupt.Results[0].Status==Recovered_MapQueryStatus.SourceReadRejected&&corrupt.Results[0].ContentSha256 is null&&corrupt.Results[0].Origin is null,"first package decode failure does not invent origin/hash or try later package");
            Check(corrupt.Results[1].CacheHit&&corrupt.Cache.SourceReadAttempts==1,"repeated rejected query does not decode repeatedly");
            var laterBytes=Region(0x14,44);var later=Inspect([..Metadata(),Loose("/maps/fixture/v_000/001_Region_S.dat",laterBytes)],[new(512,0)], [..Base("0=bad.pak\n1=good.pak\n"),first,goodPackage]);
            Check(!later.MapInspection!.Complete&&later.PointInspection!.PointInspectionSucceeded&&later.PointInspection.Results[0].StaticBarrier.Value==4&&later.PointInspection.Results[0].ContentSha256==Sha(laterBytes),"earlier unrelated decode rejection cannot suppress later healthy requested point");
            var cleared=Region();Put(cleared,2100,20);var clear=Inspect([..Metadata(),Loose("/maps/fixture/v_000/000_Region_S.dat",cleared)]).PointInspection!.Results[0];
            Check(clear.MapTrapScriptId.IsKnown&&clear.MapTrapScriptId.Value==0&&clear.Load?.TrapLoaderReturn==0,"original field-loader return0 distinct from known cleared data");
        });
        Test("source mutation changes results not cache identity",()=>{
            var a=Inspect().PointInspection!;var changed=Region(0x12,0xabcdef01);var b=Inspect([..Metadata(),Loose("/maps/fixture/v_000/000_Region_S.dat",changed)]).PointInspection!;
            Check(b.Results[0].StaticBarrier.Value==2&&b.Results[0].MapTrapScriptId.Value==0xabcdef01&&b.Results[0].ContentSha256==Sha(changed)&&b.Results[0].ContentSha256!=a.Results[0].ContentSha256,"explicit byte edits alter code, trap and source hash");
            Check(!b.Results[0].CacheHit&&b.Cache.SourceReadAttempts==1,"cache lifetime is request/source instance not caller label");
        });
        Test("bounded immutable point inputs",()=>{
            Reject(()=>new GsPointInspectionRequest([]),"zero points rejected");
            Reject(()=>new GsPointInspectionRequest(Enumerable.Repeat(new GsInspectionPoint(0,0),65)),"65 points rejected");
            int yielded=0;IEnumerable<GsInspectionPoint> Infinite(){while(true){yielded++;yield return new(0,0);}}
            Reject(()=>new GsPointInspectionRequest(Infinite()),"infinite sequence bounded");Check(yielded==65,"input enumeration stops on65th point");
            var input=new[]{new GsInspectionPoint(1,2)};var req=new GsPointInspectionRequest(input);input[0]=new(3,4);Check(req.Points[0]==new GsInspectionPoint(1,2),"input point array copied");
            var max=Inspect(Metadata("0,0,63,0"),Enumerable.Range(0,64).Select(x=>new GsInspectionPoint(x*512,0)).ToArray()).PointInspection!;
            Check(max.Results.Count==64&&max.Cache.Entries==64&&max.Cache.SourceReadAttempts==64&&max.Cache.OwnedGridBytes==0,"64 distinct unavailable points fit bounded cache with no invented grids");
            var ints=Inspect(Metadata(),[new(int.MinValue,int.MinValue),new(int.MaxValue,int.MaxValue)]).PointInspection!;
            Check(ints.Results.All(p=>p.Status is Recovered_MapQueryStatus.OutsideMap or Recovered_MapQueryStatus.CoordinateUnsupported),"signed32 extremes handled by recovered coordinate rules without scaling overflow");
        });
    }
    public static int Main(string[] args)
    {
        Synthetic();object? actual=null;
        if(args.Length==4)Test("actual Map100 points and source profile",()=>{
            var original=args.Take(3).Select(File.ReadAllBytes).ToArray();var hashes=original.Select(Sha).ToArray();
            Check(hashes[0]=="7b698beadf13a51bd1e78b2e165e9cc7efb72532a703d974960d74a08ab79b01"&&hashes[1]=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0"&&hashes[2]=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","actual source package/config hashes pinned");
            SuppliedInput[] inputs=[new(SuppliedInputKind.LooseIni,"/server_package.ini"u8,original[0],"original-config"),new(SuppliedInputKind.Package,"/data/settings_s.pak"u8,original[1],"original-settings"),new(SuppliedInputKind.Package,"/data/maps_s.pak"u8,original[2],"original-maps")];
            var report=Recovered_ConfigBootstrap.Inspect(inputs,new(100,1,[1]),pointRequest:new([new(46320,88048),new(46320,88049),new(41983,89760),new(41984,89760),new(0,0),new(46320,88048)]));var p=report.PointInspection!;
            Check(report.ConfigurationReadSuccess&&report.MapInspection!.MapInspectionSucceeded&&p.PointInspectionSucceeded&&p.Results.Count==6&&!report.ServerReady,"actual combined map/point inspection is readonly success");
            Check(p.Results[0].StaticBarrier.Value==1&&p.Results[1].StaticBarrier.Value==0&&p.Results[0].ContentSha256=="12e266b9610bce61e101c3cbee1c61832a1a4d93218afb6a7203318dc3a96c02","actual46320 triangle boundary original codes/hash");
            Check(p.Results[2].MapTrapScriptId.Value==0x3d72c6a5&&p.Results[3].MapTrapScriptId.Value==0x3d72c6a5&&p.Results[2].Location.Region!=p.Results[3].Location.Region,"cross-region raw MapTrap ID preserved");
            Check(p.Results[4].StaticBarrier.Value==255&&p.Results[4].Origin is null&&p.Cache.SourceReadAttempts==3&&p.Cache.Hits==2&&p.Cache.OwnedGridBytes==12288,"outside no-read and repeated point cache counts exact");
            var absent=report.MapInspection!.Regions.First(x=>x.Status=="AbsentRegionMember");var missing=Recovered_ConfigBootstrap.Inspect(inputs,new(100,1,[1]),pointRequest:new([new(absent.X*512,absent.Y*1024)])).PointInspection!;
            Check(missing.Results[0].Status==Recovered_MapQueryStatus.RegionNotObserved&&missing.Results[0].StaticBarrier.Value is null&&missing.Results[0].MapTrapScriptId.Value is null,"actual runtime-observed missing member stays NotObserved");
            // Own reader extracts the exact selected GS member; edit a runtime copy only.
            var pak=new Recovered_KapkArchive(original[2]);Check(pak.TryFind(Convert.FromHexString(p.Results[0].RequestedPathHex!),out var member),"actual edit member resolved through live raw query path");
            var edited=pak.Extract(member);var region=Jianxia2.Server.GS.Maps.Recovered_MapInputs.ParseRegion(edited);
            int cell=p.Results[0].Location.CellX*32+p.Results[0].Location.CellY;Put(edited,region.Sections[0].AbsoluteOffset+cell*4,0x12);
            string editedFile=Path.Combine(Path.GetDirectoryName(args[3])!,"explicit-NEW-point-region.dat");File.WriteAllBytes(editedFile,edited);
            var edit=Recovered_ConfigBootstrap.Inspect(inputs,new(100,1,[1]),[new(SuppliedInputKind.MapLooseBytes,Convert.FromHexString(p.Results[0].RequestedPathHex!),edited,"explicit-NEW-cell-edit")],pointRequest:new([new(46320,88048)])).PointInspection!;
            Check(edit.PointInspectionSucceeded&&edit.Results[0].StaticBarrier.Value==2&&edit.Results[0].ContentSha256==Sha(edited)&&edit.Results[0].ContentSha256!=p.Results[0].ContentSha256,"actual explicit loose cell edit changes raw code and hash");
            actual=new{points=p,unobserved=missing,looseEdit=edit,fullMapCounts=new{report.MapInspection.CandidateCount,report.MapInspection.ReadableRegionMembers,report.MapInspection.AbsentRegionMembers}};
            for(int i=0;i<3;i++)Check(Sha(File.ReadAllBytes(args[i]))==hashes[i],"original input unchanged "+Path.GetFileName(args[i]));
        });
        if(args.Length==4)File.WriteAllText(args[3],JsonSerializer.Serialize(new{passed=true,scenarios=Scenarios,assertions=Checks,assertionNames=Assertions,actual,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine($"GS_POINT_INSPECTION PASS scenarios={Scenarios} assertions={Checks}");return 0;
    }
}
