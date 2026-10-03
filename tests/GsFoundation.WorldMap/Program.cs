using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.WorldMap;
using Query = Jianxia2.Server.GS.WorldMap.Recovered_WorldMapQuery;
using Pak = Jianxia2.GS.Recovered_KapkArchive;
using Snap = Jianxia2.Server.GS.Maps.Recovered_RegionGridSnapshot;

internal static class Program
{
    private static int _checks;
    private static readonly List<string> Passed=[];
    private static readonly JsonSerializerOptions Options=new(){WriteIndented=true};
    private static void Check(bool ok,string why){_checks++;if(!ok)throw new Exception(why);}
    private static void Test(string name,Action a){a();Passed.Add(name);Console.WriteLine("PASS "+name);}
    private static byte[] B(string s)=>Encoding.ASCII.GetBytes(s);
    private static void Put(byte[] b,int at,uint v)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at),v);
    private static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static Recovered_MapDescriptor Map(string rect="0,0,1,1",string stem="fixture",int id=100)=>Recovered_MapInputs.DescribeMap(id,
        B($"[List]\n{id}={stem}\n"),B($"[WorldList]\nWorld_{id}=1\n"),B($"[MAIN]\nrect={rect}\n"),1,[1]);
    private static byte[] Region(uint raw=17,uint trap=123,bool populateTrap=true)
    {
        byte[] b=new byte[52+2048+(populateTrap?20:0)];Put(b,0,6);Put(b,8,2048);Put(b,12,2048);Put(b,16,populateTrap?20u:0u);
        for(int i=0;i<512;i++)Put(b,52+i*4,raw);
        if(populateTrap){Put(b,2100,1);b[2112]=0;b[2113]=0;b[2114]=16;Put(b,2116,trap);}return b;
    }
    private static Snap Prior(uint trap)=>new(Enumerable.Repeat(777u,512).ToArray(),Enumerable.Repeat(trap,512).ToArray());
    private static Recovered_GsFileSource Loose(Recovered_MapDescriptor map,byte[] bytes,string sourceId="same-label",Recovered_RegionCoordinate? region=null)
        =>new([], [new(map.GetRegionPath(region??new(0,0)),bytes,sourceId)]);
    private static Pak Package(byte[] path,byte[] data,uint? decoded=null,uint method=0)
    {
        int index=32+data.Length;byte[] b=new byte[index+16];"KAPK"u8.CopyTo(b);Put(b,4,1);Put(b,8,(uint)index);Put(b,12,32);data.CopyTo(b,32);
        Put(b,index,Pak.FilenameHash(path));Put(b,index+4,32);Put(b,index+8,decoded??(uint)data.Length);Put(b,index+12,method|(uint)data.Length);Put(b,16,Pak.Crc32(b.AsSpan(index)));return new(b);
    }
    private static void Synthetic()
    {
        Test("01 original static return and exact selected-source metadata",()=>{
            var m=Map();byte[] b=Region(0x21,0xf1234567);var q=new Query(m,Loose(m,b));var r=q.QueryGsPoint(16,0);
            Check(r.Status==Recovered_MapQueryStatus.Resolved&&r.StaticBarrier.Value==1&&r.MapTrapScriptId.Value==0xf1234567,"source values");
            Check(r.Origin?.Kind==Recovered_FileOriginKind.LooseMemory&&r.ContentSha256==Sha(b)&&r.ContentBytes==b.Length,"origin/hash");
            Check(r.RequestedPathHex==Convert.ToHexString(m.GetRegionPath(new(0,0)))&&r.RequestedMemberId==Pak.FilenameHash(m.GetRegionPath(new(0,0))),"original raw byte path and ID"); });
        Test("02 triangle strict edges through full query",()=>{
            foreach(uint shape in new uint[]{2,3,4,5}){var m=Map();var q=new Query(m,Loose(m,Region((shape<<4)|7)));
                foreach(var(x,y)in new[]{(0,0),(15,16),(16,16),(16,17),(31,31)}){
                    bool keep=shape switch{2=>x+y<=32,3=>x>=y,4=>x<=y,_=>x+y>=32};
                    Check(q.QueryGsPoint(x,y).StaticBarrier.Value==(keep?7:0),"full source query diagonal");}} });
        Test("03 outside map returns static255 with no source read",()=>{
            var q=new Query(Map(),new([],[]));var r=q.QueryGsPoint(1024,0);
            Check(r.Status==Recovered_MapQueryStatus.OutsideMap&&r.StaticBarrier.IsKnown&&r.StaticBarrier.Value==255,"source outside result");
            Check(!r.MapTrapScriptId.IsKnown&&r.MapTrapScriptId.Value is null&&r.Origin is null&&q.CacheStatistics.SourceReadAttempts==0,"no invented region/trap"); });
        Test("04 unobserved region remains unknown and cached as observation only",()=>{
            var q=new Query(Map(),new([],[]));var r=q.QueryGsPoint(0,0);var again=q.QueryGsPoint(31,31);
            Check(r.Status==Recovered_MapQueryStatus.RegionNotObserved&&!r.StaticBarrier.IsKnown&&!r.MapTrapScriptId.IsKnown&&r.Load is null,"not implicit open-failure clearing");
            Check(again.CacheHit&&q.CacheStatistics.SourceReadAttempts==1&&q.CacheStatistics.OwnedGridBytes==0,"immutable-source missing observation cached"); });
        Test("05 short file partial knowledge requires prior",()=>{
            var m=Map();var q=new Query(m,Loose(m,new byte[51]));var r=q.QueryGsPoint(0,0);
            Check(r.Status==Recovered_MapQueryStatus.PriorStateRequired&&r.StaticBarrier.Value==0&&r.MapTrapScriptId.Status==Recovered_MapFieldStatus.MissingPrior,"partial fields");
            Check(r.Load?.TrapWrite==Recovered_GridWrite.Retain&&!r.UsedIrrelevantManagedPlaceholder&&r.ContentSha256==Sha(new byte[51]),"retain provenance"); });
        Test("06 cached short file none then priorA then priorB then none",()=>{
            var m=Map();var q=new Query(m,Loose(m,[]));var a=new Recovered_MapRegionPrior(100,new(0,0),Prior(321));var b=new Recovered_MapRegionPrior(100,new(0,0),Prior(654));
            var none=q.QueryGsPoint(0,0);var ra=q.QueryGsPoint(0,0,a);var rb=q.QueryGsPoint(0,0,b);var after=q.QueryGsPoint(0,0);
            Check(none.MapTrapScriptId.Value is null&&ra.MapTrapScriptId.Value==321&&rb.MapTrapScriptId.Value==654&&after.MapTrapScriptId.Value is null,"prior never absorbed by cache");
            Check(ra.UsedExplicitPrior&&rb.CacheHit&&q.CacheStatistics.SourceReadAttempts==1&&q.CacheStatistics.OwnedGridBytes==0,"explicit apply each query"); });
        Test("07 prior map/region mismatch does not become source zero",()=>{
            var m=Map();var q=new Query(m,Loose(m,[]));foreach(var prior in new[]{new Recovered_MapRegionPrior(99,new(0,0),Prior(1)),new(100,new(1,0),Prior(1))}){
                var r=q.QueryGsPoint(0,0,prior);Check(r.Status==Recovered_MapQueryStatus.PriorStateMismatch&&r.StaticBarrier.Value==0&&r.MapTrapScriptId.Value is null,"identity mismatch explicit");} });
        Test("08 prior snapshot and caller arrays remain owned",()=>{
            var m=Map();uint[] a=Enumerable.Repeat(888u,512).ToArray();var s=new Snap(new uint[512],a);var prior=new Recovered_MapRegionPrior(100,new(0,0),s);a[0]=0;s.CopyTrapAt970()[0]=0;
            Check(new Query(m,Loose(m,[])).QueryGsPoint(0,0,prior).MapTrapScriptId.Value==888,"owned explicit prior"); });
        Test("09 both overwrite/clear actions independent of any prior",()=>{
            foreach(var bytes in new[]{Region(0x41,34),Region(0,0,false),new byte[52]}){
                if(bytes.Length==52)Put(bytes,0,6);var d=Recovered_MapInputs.ParseRegion(bytes);var plan=Recovered_RegionGrid.DescribePresent(d);
                var a=plan.Apply(Prior(0x11111111));var b=plan.Apply(Prior(0xffffffff));
                Check(a.CopyBarrierAt170().SequenceEqual(b.CopyBarrierAt170())&&a.CopyTrapAt970().SequenceEqual(b.CopyTrapAt970()),"entire arrays prior independent");
                var m=Map();var q=new Query(m,Loose(m,bytes));var r=q.QueryGsPoint(0,0,new(99,new(8,8),Prior(55)));
                Check(r.Status==Recovered_MapQueryStatus.Resolved&&r.UsedIrrelevantManagedPlaceholder&&!r.UsedExplicitPrior,"placeholder not constructor, mismatch irrelevant without retain");} });
        Test("10 exact loose content shadows package and changes digest",()=>{
            var m=Map();byte[] path=m.GetRegionPath(new(0,0)),original=Region(17,123),overlay=Region(20,999);var pak=Package(path,original);
            var baseline=new Query(m,new([new(3,"pak",pak)],[])).QueryGsPoint(0,0);
            var changed=new Query(m,new([new(3,"pak",pak)],[new(path,overlay,"loose")])).QueryGsPoint(0,0);
            Check(baseline.StaticBarrier.Value==1&&changed.StaticBarrier.Value==4&&changed.MapTrapScriptId.Value==999,"loose wins");
            Check(baseline.ContentSha256!=changed.ContentSha256&&changed.ContentSha256==Sha(overlay)&&changed.Origin?.Kind==Recovered_FileOriginKind.LooseMemory,"content-based evidence"); });
        Test("11 same SourceId different source instances have isolated caches",()=>{
            var m=Map();var qa=new Query(m,Loose(m,Region(17,111)));var qb=new Query(m,Loose(m,Region(18,222)));
            for(int i=0;i<4;i++){Check(qa.QueryGsPoint(0,0).MapTrapScriptId.Value==111&&qb.QueryGsPoint(0,0).MapTrapScriptId.Value==222,"not keyed globally by label");}
            Check(qa.QueryGsPoint(0,0).ContentSha256!=qb.QueryGsPoint(0,0).ContentSha256,"distinct hashes with same label"); });
        Test("12 same source different descriptor instances preserve path binding",()=>{
            var a=Map(stem:"a");var b=Map(stem:"b");var src=new Recovered_GsFileSource([],[new(a.GetRegionPath(new(0,0)),Region(17,1),"same"),new(b.GetRegionPath(new(0,0)),Region(18,2),"same")]);
            var qa=new Query(a,src);var qb=new Query(b,src);Check(qa.QueryGsPoint(0,0).MapTrapScriptId.Value==1&&qb.QueryGsPoint(0,0).MapTrapScriptId.Value==2,"catalog-bound paths"); });
        Test("13 malformed opened loose member rejects without package fallback",()=>{
            var m=Map();byte[] path=m.GetRegionPath(new(0,0));var pak=Package(path,Region());byte[] bad=new byte[52];Put(bad,0,5);
            var q=new Query(m,new([new(3,"valid-pack",pak)],[new(path,bad,"bad-loose")]));var r=q.QueryGsPoint(0,0);
            Check(r.Status==Recovered_MapQueryStatus.RegionFormatRejected&&!r.StaticBarrier.IsKnown&&r.ContentSha256==Sha(bad)&&r.Origin?.SourceId=="bad-loose","known rejected origin retained");
            Check(q.QueryGsPoint(1,1).CacheHit&&q.CacheStatistics.SourceReadAttempts==1,"rejection stable within immutable source"); });
        Test("14 package decode rejection does not try later valid mount",()=>{
            var m=Map();byte[] path=m.GetRegionPath(new(0,0));var bad=Package(path,[0],10,Pak.CompressedMethod);var good=Package(path,Region());
            var r=new Query(m,new([new(0,"selected-bad",bad),new(1,"later-valid",good)],[])).QueryGsPoint(0,0);
            Check(r.Status==Recovered_MapQueryStatus.SourceReadRejected&&!r.StaticBarrier.IsKnown&&r.ContentSha256 is null&&r.Origin is null&&r.Rejection is not null,"no fake decoded digest/origin"); });
        Test("15 empty opened loose file stays short and suppresses package",()=>{
            var m=Map();byte[] path=m.GetRegionPath(new(0,0));var r=new Query(m,new([new(3,"pack",Package(path,Region()))],[new(path,[],"empty-loose")])).QueryGsPoint(0,0);
            Check(r.Status==Recovered_MapQueryStatus.PriorStateRequired&&r.ContentBytes==0&&r.Origin?.SourceId=="empty-loose","empty is successful open"); });
        Test("16 failed loose observation allows package fallback",()=>{
            var m=Map();byte[] path=m.GetRegionPath(new(0,0));var r=new Query(m,new([new(3,"pack",Package(path,Region()))],[new(path,[],"unavailable",false)])).QueryGsPoint(0,0);
            Check(r.Status==Recovered_MapQueryStatus.Resolved&&r.Origin?.Kind==Recovered_FileOriginKind.Package&&r.Origin.ConfigurationKey==3,"open failure differs from bad contents"); });
        Test("17 member byte budget rejects present without forgetting its digest",()=>{
            var m=Map();byte[] bytes=Region();var r=new Query(m,Loose(m,bytes),maxRegionBytes:52).QueryGsPoint(0,0);
            Check(r.Status==Recovered_MapQueryStatus.RegionFormatRejected&&r.ContentBytes==bytes.Length&&r.ContentSha256==Sha(bytes),"decoded bytes budget, not stored package size"); });
        Test("18 cache entry cap affects performance only",()=>{
            var m=Map();var s=new Recovered_GsFileSource([],[new(m.GetRegionPath(new(0,0)),Region(17,1),"a"),new(m.GetRegionPath(new(1,0)),Region(18,2),"b")]);
            var q=new Query(m,s,maxCacheEntries:1);Check(q.QueryGsPoint(0,0).StaticBarrier.Value==1&&q.QueryGsPoint(512,0).StaticBarrier.Value==2,"both source results");
            Check(!q.QueryGsPoint(512,0).CacheHit&&q.CacheStatistics.Entries==1&&q.CacheStatistics.OwnedGridBytes==4096,"bounded entries and no false failure"); });
        Test("19 owned grid budget and fully disabled cache",()=>{
            var m=Map();foreach(var q in new[]{new Query(m,Loose(m,Region()),maxOwnedGridBytes:4095),new Query(m,Loose(m,Region()),maxCacheEntries:0)}){
                Check(q.QueryGsPoint(0,0).StaticBarrier.Value==1&&!q.QueryGsPoint(0,0).CacheHit&&q.CacheStatistics.Entries==0&&q.CacheStatistics.SourceReadAttempts==2,"no retained grid beyond budget");} });
        Test("20 cache validates limits before query",()=>{
            foreach(var limits in new[]{(-1,4096L),(4097,4096L),(1,-1L),(1,Query.MaximumOwnedGridBytes+1)}){
                bool rejected=false;try{_=new Query(Map(),new([],[]),limits.Item1,limits.Item2);}catch(ArgumentOutOfRangeException){rejected=true;}Check(rejected,"invalid budget rejected");} });
        Test("21 unsafe signed cell or region narrowing remains unsupported",()=>{
            var q=new Query(Map(),new([],[]));var r=q.QueryGsPoint(-32,0);Check(r.Status==Recovered_MapQueryStatus.CoordinateUnsupported&&r.StaticBarrier.Value is null&&q.CacheStatistics.SourceReadAttempts==0,"unsafe source native index");
            var wide=new Query(Map("0,0,65535,0"),new([],[]));Check(wide.QueryGsPoint(32768*512,0).Status==Recovered_MapQueryStatus.CoordinateUnsupported,"signed16 source boundary"); });
        Test("22 negative offsets preserve source truncation on safe cell zero",()=>{
            var m=Map();var q=new Query(m,Loose(m,Region(0x31)));var r=q.QueryGsPoint(-1,0);
            Check(r.Status==Recovered_MapQueryStatus.Resolved&&r.Location.WithinCellX==-1&&r.StaticBarrier.Value==0,"negative signed triangle input"); });
        Test("23 query knowledge never reports movement or script execution",()=>{
            var m=Map();var r=new Query(m,Loose(m,Region(0,123))).QueryGsPoint(0,0);
            Check(r.StaticBarrier.IsKnown&&r.StaticBarrier.Value==0&&r.DynamicBarrier==Recovered_MapUnrestoredOperation.Unsupported&&r.PathPlanning==Recovered_MapUnrestoredOperation.Unsupported&&r.Movement==Recovered_MapMovementExecution.NotPerformed&&!r.ScriptExecuted,"state and execution separate"); });
        Test("24 source input mutation cannot alter warm or fresh queries",()=>{
            var m=Map();byte[] data=Region(17,123);var source=Loose(m,data);var q=new Query(m,source);_=q.QueryGsPoint(0,0);Array.Clear(data);
            Check(q.QueryGsPoint(0,0).StaticBarrier.Value==1&&new Query(m,source).QueryGsPoint(0,0).MapTrapScriptId.Value==123,"source owns bytes"); });
        Test("25 concurrent readers preserve one cache entry and source result",()=>{
            var m=Map();var q=new Query(m,Loose(m,Region()));var results=new Recovered_MapPointQuery[64];Parallel.For(0,64,i=>results[i]=q.QueryGsPoint(i%32,0));
            Check(results.All(r=>r.StaticBarrier.Value==1&&r.MapTrapScriptId.Value==123)&&q.CacheStatistics.SourceReadAttempts==1&&q.CacheStatistics.Hits==63,"atomic bounded cache"); });
        Test("26 source field-loader failure may still project known cleared data",()=>{
            var m=Map();byte[] bytes=Region(populateTrap:false)[..^1];Put(bytes,8,2047);Put(bytes,12,2047);
            var r=new Query(m,Loose(m,bytes)).QueryGsPoint(0,0);
            Check(r.Status==Recovered_MapQueryStatus.Resolved&&r.StaticBarrier.Value==0&&r.Load?.BarrierLoaderReturn==0&&r.Load.BarrierWrite==Recovered_GridWrite.Clear,"known cleared field is separate from loader success"); });
        Test("27 trap size mismatch clears only that field and records source failure",()=>{
            var m=Map();byte[] bytes=Region();Put(bytes,2100,20);var r=new Query(m,Loose(m,bytes)).QueryGsPoint(0,0);
            Check(r.Status==Recovered_MapQueryStatus.Resolved&&r.StaticBarrier.Value==1&&r.MapTrapScriptId.Value==0&&r.Load?.TrapLoaderReturn==0&&r.Load.TrapSectionStatus==Recovered_TrapSectionStatus.SizeMismatch,"exact source clear decision without fallback"); });
    }

    public static int Main(string[] args)
    {
        try{
            Synthetic();if(args.Length!=2)throw new ArgumentException("Require original package directory and output directory");
            byte[] mapsBytes=File.ReadAllBytes(Path.Combine(args[0],"maps_s.pak")),settingsBytes=File.ReadAllBytes(Path.Combine(args[0],"settings_s.pak"));
            Check(Sha(mapsBytes)=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585"&&Sha(settingsBytes)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","fixed original package hashes");
            var maps=new Pak(mapsBytes);var settings=new Pak(settingsBytes);var source=new Recovered_GsFileSource([new(2,"settings_s.pak",settings),new(3,"maps_s.pak",maps)],[]);
            byte[] list=source.Read("\\maps\\map_list.ini"u8).Bytes,worldset=source.Read(Recovered_MapInputs.WorldsetPath(1)).Bytes;
            byte[] worPath=Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72"),wor=source.Read(worPath).Bytes;
            var map=Recovered_MapInputs.DescribeMap(100,list,worldset,wor,1,[1]);var query=new Query(map,source,maxCacheEntries:540);
            using var aggregate=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);int found=0,absent=0,points=0;
            var samples=new List<object>();var origins=new List<object>();var counts=new SortedDictionary<int,long>();var triangleProof=new List<object>();
            foreach(var rc in map.EnumerateRegions()){
                byte[] path=map.GetRegionPath(rc);var initial=query.QueryGsPoint(rc.X*512,rc.Y*1024);
                if(!maps.TryFind(path,out var entry)){
                    absent++;Check(initial.Status==Recovered_MapQueryStatus.RegionNotObserved&&initial.StaticBarrier.Value is null&&initial.MapTrapScriptId.Value is null&&initial.Load is null,"actual absent never materialized");continue;}
                found++;byte[] member=maps.Extract(entry);var desc=Recovered_MapInputs.ParseRegion(member);var expected=Recovered_RegionGrid.DescribePresent(desc).Apply(Prior(0xdeadbeef));
                Check(initial.Status==Recovered_MapQueryStatus.Resolved&&initial.Origin?.Kind==Recovered_FileOriginKind.Package&&initial.Origin.MountIndex==1&&initial.Origin.ConfigurationKey==3&&initial.ContentSha256==Sha(member),"original selected source provenance");
                origins.Add(new{rc.X,rc.Y,pathHex=initial.RequestedPathHex,fileId=entry.FileId.ToString("x8"),sha256=initial.ContentSha256,bytes=initial.ContentBytes,initial.Origin});
                if(triangleProof.Count==0){
                    for(int tx=0;tx<16&&triangleProof.Count==0;tx++)for(int ty=0;ty<32;ty++){
                        uint rawCell=expected.ReadBarrierRaw(tx,ty);if(((rawCell>>4)&15)!=2||(rawCell&15)==0)continue;
                        var edge=query.QueryGsPoint(rc.X*512+tx*32+16,rc.Y*1024+ty*32+16);
                        var beyond=query.QueryGsPoint(rc.X*512+tx*32+16,rc.Y*1024+ty*32+17);
                        Check(edge.StaticBarrier.Value==(int)(rawCell&15)&&beyond.StaticBarrier.Value==0,"actual source triangle sum32 retained/sum33 cleared");
                        triangleProof.Add(new{rawCell,edge,beyond});break;
                    }
                }
                for(int x=0;x<16;x++)for(int y=0;y<32;y++)foreach(int offset in new[]{0,16,31}){
                    int gx=rc.X*512+x*32+offset,gy=rc.Y*1024+y*32+offset;var result=query.QueryGsPoint(gx,gy);int barrier=expected.QueryStaticBarrier(x,y,offset,offset);uint trap=expected.ReadMapTrap(x,y);
                    Check(result.Status==Recovered_MapQueryStatus.Resolved&&result.StaticBarrier.IsKnown&&result.StaticBarrier.Value==barrier&&result.MapTrapScriptId.IsKnown&&result.MapTrapScriptId.Value==trap,"actual point results against parsed source");
                    Check(result.ContentSha256==initial.ContentSha256&&result.CacheHit&&result.Origin==initial.Origin,"warm source identity stable");
                    byte[] row=new byte[20];Put(row,0,entry.FileId);Put(row,4,(uint)gx);Put(row,8,(uint)gy);Put(row,12,(uint)barrier);Put(row,16,trap);aggregate.AppendData(row);points++;counts[barrier]=counts.GetValueOrDefault(barrier)+1;
                }
            }
            foreach(var(gx,gy)in new[]{(82*512-1,87*1024+21*32),(82*512,87*1024+21*32),(38911,87040),(54272,87040),(38912,87039),(38912,105472)}){
                var r=query.QueryGsPoint(gx,gy);samples.Add(r);if(gx==82*512-1||gx==82*512)Check(r.MapTrapScriptId.Value==0x3d72c6a5,"actual cross region trap");else Check(r.StaticBarrier.Value==255&&r.Origin is null,"actual outside source255");}
            Check(found==301&&absent==239&&points==462336,"actual coverage");
            Check(query.CacheStatistics.Entries==540&&query.CacheStatistics.OwnedGridBytes==301*4096L&&query.CacheStatistics.SourceReadAttempts==540,"actual bounded source-local cache");
            string digest=Convert.ToHexString(aggregate.GetHashAndReset()).ToLowerInvariant();Directory.CreateDirectory(args[1]);
            File.WriteAllText(Path.Combine(args[1],"point-samples.json"),JsonSerializer.Serialize(samples,Options)+"\n");
            File.WriteAllText(Path.Combine(args[1],"region-origins.json"),JsonSerializer.Serialize(origins,Options)+"\n");
            var report=new{status="PASS",categories=Passed.Count,assertions=_checks,present=found,unobserved=absent,points,aggregateSha256=digest,barrierReturnCounts=counts,
                cache=query.CacheStatistics,actualTriangleProof=triangleProof,sourceProfile="explicit successful configuration keys2,3; no supplied loose observations",originalGsExecuted=false,scriptExecuted=false,movementPerformed=false,worlddbRead=false,passed=Passed};
            File.WriteAllText(Path.Combine(args[1],"tests.json"),JsonSerializer.Serialize(report,Options)+"\n");Console.WriteLine($"WORLD_MAP_PASS categories={Passed.Count} assertions={_checks} present={found} unobserved={absent} points={points} digest={digest}");return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
}
