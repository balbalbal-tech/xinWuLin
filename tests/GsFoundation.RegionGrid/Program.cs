using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Maps;
using Grid = Jianxia2.Server.GS.Maps.Recovered_RegionGrid;
using Snap = Jianxia2.Server.GS.Maps.Recovered_RegionGridSnapshot;

internal static class Program
{
    private static int _checks;
    private static readonly List<string> Passed = [];
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private static void Check(bool ok, string why) { _checks++; if (!ok) throw new Exception(why); }
    private static void Test(string name, Action a) { a(); Passed.Add(name); Console.WriteLine("PASS " + name); }
    private static void Reject(Action a)
    {
        _checks++; try { a(); } catch (Recovered_RegionGridException) { return; } catch (Recovered_MapInputException) { return; }
        throw new Exception("Expected bounded-data rejection");
    }
    private static void Put(byte[] b, int at, uint value) => BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at), value);
    private static string Sha(ReadOnlySpan<byte> b) => Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static byte[] Dwords(IEnumerable<uint> values)
    {
        var v = values.ToArray(); byte[] b = new byte[v.Length * 4]; for (int i = 0; i < v.Length; i++) Put(b, i * 4, v[i]); return b;
    }
    private static Snap Prior(uint b = 99, uint t = 88) => new(Enumerable.Repeat(b, 512).ToArray(), Enumerable.Repeat(t, 512).ToArray());
    private static byte[] Region(byte[] b, byte[] t)
    {
        byte[] all = new byte[52 + b.Length + t.Length]; Put(all, 0, 6);
        Put(all, 8, (uint)b.Length); Put(all, 12, (uint)b.Length); Put(all, 16, (uint)t.Length);
        b.CopyTo(all, 52); t.CopyTo(all, 52 + b.Length); return all;
    }
    private static byte[] Trap(params Recovered_MapTrapRun[] runs)
    {
        byte[] b = new byte[12 + runs.Length * 8]; Put(b, 0, (uint)runs.Length); Put(b, 4, 123); Put(b, 8, 456);
        for (int i = 0; i < runs.Length; i++) { var r = runs[i]; int at = 12 + i * 8;
            b[at] = r.StartX; b[at+1] = r.Y; b[at+2] = r.LengthX; b[at+3] = r.RawByte3; Put(b, at+4, r.ScriptId); }
        return b;
    }
    private static Recovered_RegionGridLoadDecision Plan(byte[] b, byte[] t) => Grid.DescribePresent(Recovered_MapInputs.ParseRegion(Region(b, t)));
    private static void Synthetic()
    {
        Test("01 required prior state and defensive ownership", () => {
            uint[] b = Enumerable.Repeat(17u, 512).ToArray(), t = Enumerable.Repeat(0xf1234567u, 512).ToArray(); var s = new Snap(b,t);
            b[0]=0;t[0]=0;s.CopyBarrierAt170()[0]=0;s.CopyTrapAt970()[0]=0;
            Check(s.ReadBarrierRaw(0,0)==17 && s.ReadMapTrap(0,0)==0xf1234567, "owned input and output");
            Reject(()=>new Snap(new uint[511],new uint[512]));Reject(()=>new Snap(new uint[512],[])); });
        Test("02 observed open failure clears both explicit fields", () => {
            var p=Grid.ObserveOpenFailure(); var old=Prior();var s=p.Apply(old);
            Check(p.Origin==Recovered_GridLoadOrigin.ObservedOpenFailure && p.OriginalBarrierLoaderReturn==0 && p.OriginalTrapLoaderReturn==0,"original loaders called null");
            Check(s.CopyBarrierAt170().All(x=>x==0) && s.CopyTrapAt970().All(x=>x==0),"clear both");
            Check(old.ReadBarrierRaw(0,0)==99 && old.ReadMapTrap(0,0)==88,"prior remains unchanged"); });
        Test("03 every short-file length retains prior trap", () => {
            for(int n=0;n<=51;n++){var p=Grid.DescribePresent(Recovered_MapInputs.ParseRegion(new byte[n]));var s=p.Apply(Prior());
                Check(p.BarrierAt170==Recovered_GridWrite.Clear && p.TrapAt970==Recovered_GridWrite.Retain,"short write decision");
                Check(p.OriginalTrapLoaderReturn is null && p.OriginalBarrierLoaderReturn is null,"loader not called");
                Check(s.ReadBarrierRaw(1,2)==0 && s.ReadMapTrap(1,2)==88,"retained nonzero state");} });
        Test("04 52-byte directory is not short",()=>{
            var p=Plan([],[]);Check(p.Origin==Recovered_GridLoadOrigin.PresentSections && p.TrapAt970==Recovered_GridWrite.Clear,"empty sections clear"); });
        Test("05 section zero exact 2048-byte gate",()=>{
            foreach(int n in new[]{0,1,2047,2049}){var p=Plan(new byte[n],[]);Check(p.OriginalBarrierLoaderReturn==0 && p.Apply(Prior()).ReadBarrierRaw(0,0)==0,"wrong length clear");}
            Check(Plan(new byte[2048],[]).OriginalBarrierLoaderReturn==1,"exact size read"); });
        Test("06 source first-grid X-major Y-minor indexing",()=>{
            var s=Plan(Dwords(Enumerable.Range(0,512).Select(x=>(uint)(x+1))),[]).Apply(Prior());
            for(int x=0;x<16;x++)for(int y=0;y<32;y++)Check(s.ReadBarrierRaw(x,y)==(uint)(x*32+y+1),"serialized order"); });
        Test("07 trap minimum/header size equation",()=>{
            for(int n=0;n<12;n++)Check(Plan([],new byte[n]).TrapSectionStatus==Recovered_TrapSectionStatus.TooShort,"too short clear");
            Check(Plan([],Trap()).OriginalTrapLoaderReturn==1,"12-byte zero count accepted");
            byte[] b=Trap(new Recovered_MapTrapRun(0,0,1,0,1));Put(b,0,0);var p=Plan([],b);Check(p.TrapSectionStatus==Recovered_TrapSectionStatus.SizeMismatch && p.Apply(Prior()).ReadMapTrap(0,0)==0,"wrong size clears");
            Put(b,0,uint.MaxValue);Check(Plan([],b).TrapSectionStatus==Recovered_TrapSectionStatus.SizeMismatch,"64-bit count equation avoids wrap"); });
        Test("08 opaque headers and run byte preserved",()=>{
            var p=Plan([],Trap(new Recovered_MapTrapRun(1,2,3,255,0xf1234567)));Check(p.TrapHeaderRaw4==123 && p.TrapHeaderRaw8==456 && p.Runs[0].RawByte3==255,"raw unnamed fields"); });
        Test("09 runs extend along X and carry signed ID bits",()=>{
            var s=Plan([],Trap(new Recovered_MapTrapRun(2,7,3,0,0x87654321))).Apply(Prior());
            for(int x=0;x<16;x++)for(int y=0;y<32;y++)Check(s.ReadMapTrap(x,y)==(x>=2&&x<=4&&y==7?0x87654321u:0u),"X run expansion"); });
        Test("10 overlapping runs later write wins",()=>{
            var s=Plan([],Trap(new Recovered_MapTrapRun(0,3,4,0,100),new(2,3,2,0,200),new(3,3,1,0,0))).Apply(Prior());
            Check(s.ReadMapTrap(1,3)==100 && s.ReadMapTrap(2,3)==200 && s.ReadMapTrap(3,3)==0,"last including zero"); });
        Test("11 invalid run skipped while later records continue",()=>{
            var p=Plan([],Trap(new Recovered_MapTrapRun(0,32,1,0,9),new(15,1,2,0,9),new(255,1,1,0,9),new(15,31,1,0,42)));
            Check(p.Runs.Count==4 && p.Runs.Count(r=>r.PassesOriginalBounds)==1,"original skip branches");
            var s=p.Apply(Prior());Check(s.ReadMapTrap(15,31)==42 && s.CopyTrapAt970().Count(v=>v!=0)==1,"valid later retained"); });
        Test("12 zero run length original edge cases",()=>{
            var p=Plan([],Trap(new Recovered_MapTrapRun(0,0,0,0,5),new(16,31,0,0,5),new(17,0,0,0,5)));
            Check(p.Runs[0].PassesOriginalBounds && p.Runs[1].PassesOriginalBounds && !p.Runs[2].PassesOriginalBounds,"X+length-1 signed comparison");
            Check(p.Apply(Prior()).CopyTrapAt970().All(v=>v==0),"zero writes"); });
        Test("13 bounded run budget rejected atomically",()=>{
            var prior=Prior();byte[] t=new byte[12+(Grid.MaxTrapRuns+1)*8];Put(t,0,(uint)Grid.MaxTrapRuns+1);
            Reject(()=>Plan([],t).Apply(prior));Check(prior.ReadMapTrap(0,0)==88,"prior unmodified on rejection"); });
        Test("14 malformed directory not converted to clear",()=>{
            byte[] b=Region(new byte[2048],Trap());Put(b,4,uint.MaxValue);Reject(()=>Grid.DescribePresent(Recovered_MapInputs.ParseRegion(b)));
            b=Region(new byte[2048],Trap());Put(b,12,0);Reject(()=>Grid.DescribePresent(Recovered_MapInputs.ParseRegion(b))); });
        Test("15 MapTrap ID does not alter static Barrier result",()=>{
            var s=Plan(new byte[2048],Trap(new Recovered_MapTrapRun(0,0,1,0,uint.MaxValue))).Apply(Prior());
            Check(s.ReadMapTrap(0,0)==uint.MaxValue && s.QueryStaticBarrier(0,0,0,0)==0,"separate original data consumers"); });
        Test("16 MapTrap original invalid-cell return zero",()=>{
            var s=Prior();foreach(var (x,y) in new[]{(-1,0),(16,0),(0,-1),(0,32),(int.MinValue,int.MaxValue)}){
                Check(s.ReadMapTrap(x,y)==0,"source trap invalid -> zero");Reject(()=>s.ReadBarrierRaw(x,y));} });
        Test("17 full source shape/code and offset boundary matrix",()=>{
            for(int shape=0;shape<16;shape++)for(int code=0;code<16;code++)for(int x=0;x<32;x++)for(int y=0;y<32;y++){
                bool keep=shape switch{2=>x+y<=32,3=>x>=y,4=>x<=y,5=>x+y>=32,_=>true};
                Check(Grid.EvaluateStaticBarrier((uint)((shape<<4)|code),x,y)==(keep?code:0),"exact triangle predicate");} });
        Test("18 equality on triangle diagonals is retained",()=>{
            foreach(uint shape in new uint[]{2,3,4,5})Check(Grid.EvaluateStaticBarrier((shape<<4)|7,16,16)==7,"diagonal belongs to source code");
            Check(Grid.EvaluateStaticBarrier(0x21,16,17)==0 && Grid.EvaluateStaticBarrier(0x51,15,16)==0,"opposite diagonals"); });
        Test("19 original signed32 LEA overflow and negative offsets",()=>{
            Check(Grid.EvaluateStaticBarrier(0x21,int.MaxValue,1)==1,"sum wraps negative");
            Check(Grid.EvaluateStaticBarrier(0x51,int.MaxValue,1)==0,"wrapped signed <=31");
            Check(Grid.EvaluateStaticBarrier(0x31,-1,0)==0 && Grid.EvaluateStaticBarrier(0x41,-1,0)==1,"signed comparison");
            Check(Grid.EvaluateStaticBarrier(0xfffffff1,0,0)==1,"high bits preserved but not interpreted"); });
        Test("20 GS cell and region edge location",()=>{
            var rect=new Recovered_RegionRect(76,85,105,102);
            foreach(var (x,y,cx,cy,ix,iy) in new[]{(38912,87040,0,0,0,0),(39423,88063,15,31,31,31),(39424,88064,0,0,0,0)}){
                var l=Grid.LocateGsPoint(rect,x,y);Check(l.Status==Recovered_GsGridLocationStatus.InRange && l.CellX==cx&&l.CellY==cy&&l.WithinCellX==ix&&l.WithinCellY==iy,"edge coordinates");}
            Check(Grid.LocateGsPoint(rect,39424,88064).RegionArrayIndex==31,"region array Y-major unlike grid"); });
        Test("21 negative GS positions use signed truncation",()=>{
            var rect=new Recovered_RegionRect(0,0,1,1);var l=Grid.LocateGsPoint(rect,-1,-31);
            Check(l.Status==Recovered_GsGridLocationStatus.InRange&&l.CellX==0&&l.CellY==0&&l.WithinCellX==-1&&l.WithinCellY==-31,"original negative remainder safely addressable");
            Check(Grid.LocateGsPoint(rect,-32,0).Status==Recovered_GsGridLocationStatus.UnsafeOriginalCellIndex,"negative native index is not emulated");
            Check(Grid.LocateGsPoint(rect,-512,0).StaticBarrierReturnBeforeRegionRead==255,"outside map original result"); });
        Test("22 outside boundaries and signed16 region narrowing",()=>{
            var rect=new Recovered_RegionRect(76,85,105,102);
            foreach(var(x,y)in new[]{(38911,87040),(54272,87040),(38912,87039),(38912,105472),(int.MaxValue,int.MinValue)})
                Check(Grid.LocateGsPoint(rect,x,y).StaticBarrierReturnBeforeRegionRead==255,"world bounds ->255");
            Check(Grid.LocateGsPoint(new(0,0,65535,0),32768*512,0).Status==Recovered_GsGridLocationStatus.UnsupportedSigned16RegionDelta,"unsupported original narrowing fails explicit");
            Reject(()=>Grid.LocateGsPoint(new(0,0,65535,65535),0,0)); });
        Test("23 defensive descriptor and repeated Apply",()=>{
            byte[] b=Region(Dwords(Enumerable.Repeat(81u,512)),Trap(new Recovered_MapTrapRun(1,2,1,0,44)));var d=Recovered_MapInputs.ParseRegion(b);Array.Clear(b);var p=Grid.DescribePresent(d);
            var a=p.Apply(Prior());a.CopyBarrierAt170()[0]=0;var c=p.Apply(Prior(1,2));
            Check(c.ReadBarrierRaw(0,0)==81&&c.ReadMapTrap(1,2)==44,"owned immutable plan result"); });
    }
    public static int Main(string[] args)
    {
        try{
            Synthetic();if(args.Length!=2)throw new ArgumentException("Require fixed maps_s.pak and output directory");
            byte[] raw=File.ReadAllBytes(args[0]);Check(Sha(raw)=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","fixed original maps package SHA");
            var pak=new Recovered_KapkArchive(raw);
            var map=Recovered_MapInputs.DescribeMap(100,pak.Read("\\maps\\map_list.ini"u8),pak.Read(Recovered_MapInputs.WorldsetPath(1)),
                pak.Read(Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72")),1,[1]);
            var fixtures=new List<object>();var rawCounts=new SortedDictionary<uint,long>();var trapCounts=new SortedDictionary<uint,long>();
            var snapshots=new Dictionary<Recovered_RegionCoordinate,Snap>();var trapFiles=new List<object>();
            using var digest=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            int absent=0,present=0,runs=0;long nonzeroTrapCells=0;
            foreach(var coordinate in map.EnumerateRegions()){
                byte[] path=map.GetRegionPath(coordinate);if(!pak.TryFind(path,out var entry)){absent++;continue;}
                byte[] data=pak.Extract(entry);var desc=Recovered_MapInputs.ParseRegion(data);var plan=Grid.DescribePresent(desc);var grid=plan.Apply(Prior());snapshots[coordinate]=grid;present++;
                Check(plan.BarrierAt170==Recovered_GridWrite.Replace && plan.OriginalBarrierLoaderReturn==1,"all actual first sections exact");
                byte[] b=desc.CopySectionBytes(0),t=desc.CopySectionBytes(1);byte[] meta=new byte[12];Put(meta,0,(uint)coordinate.X);Put(meta,4,(uint)coordinate.Y);Put(meta,8,entry.FileId);
                digest.AppendData(meta);digest.AppendData(b);digest.AppendData(Dwords(grid.CopyTrapAt970()));
                for(int x=0;x<16;x++)for(int y=0;y<32;y++){
                    uint value=grid.ReadBarrierRaw(x,y);rawCounts[value]=rawCounts.GetValueOrDefault(value)+1;
                    Check(value==BinaryPrimitives.ReadUInt32LittleEndian(b.AsSpan((x*32+y)*4)),"all actual serialized cells");
                    var loc=Grid.LocateGsPoint(map.Rect,coordinate.X*512+x*32,coordinate.Y*1024+y*32);
                    Check(loc.Status==Recovered_GsGridLocationStatus.InRange&&loc.Region==coordinate&&loc.CellX==x&&loc.CellY==y,"all actual cell origins");
                    uint id=grid.ReadMapTrap(x,y);if(id!=0){nonzeroTrapCells++;trapCounts[id]=trapCounts.GetValueOrDefault(id)+1;}
                }
                fixtures.Add(new{coordinate.X,coordinate.Y,pathHex=Convert.ToHexString(path),fileId=entry.FileId.ToString("x8"),bytes=data.Length,sha256=Sha(data),section0Bytes=b.Length,section0Sha256=Sha(b),section1Bytes=t.Length,section1Sha256=Sha(t),trapGridSha256=Sha(Dwords(grid.CopyTrapAt970()))});
                if(t.Length>0){runs+=plan.Runs.Count;Check(plan.TrapSectionStatus==Recovered_TrapSectionStatus.Decoded,"actual trap section decoded");
                    Check(plan.Runs.All(r=>r.PassesOriginalBounds),"all actual run bounds valid");trapFiles.Add(new{coordinate.X,coordinate.Y,fileId=entry.FileId.ToString("x8"),rawSectionHex=Convert.ToHexString(t),plan.TrapHeaderRaw4,plan.TrapHeaderRaw8,plan.Runs});}
            }
            Check(present==301&&absent==239&&runs==20&&trapFiles.Count==5,"actual fixture counts");
            var left=Grid.LocateGsPoint(map.Rect,82*512-1,87*1024+21*32);var right=Grid.LocateGsPoint(map.Rect,82*512,87*1024+21*32);
            Check(snapshots[left.Region].ReadMapTrap(left.CellX,left.CellY)==0x3d72c6a5&&snapshots[right.Region].ReadMapTrap(right.CellX,right.CellY)==0x3d72c6a5,"real map trap spans region 81->82 border");
            string aggregate=Convert.ToHexString(digest.GetHashAndReset()).ToLowerInvariant();
            Directory.CreateDirectory(args[1]);
            File.WriteAllText(Path.Combine(args[1],"quanzhou-grid-members.json"),JsonSerializer.Serialize(fixtures,Options)+"\n");
            File.WriteAllText(Path.Combine(args[1],"quanzhou-trap-runs.json"),JsonSerializer.Serialize(trapFiles,Options)+"\n");
            var result=new{status="PASS",categories=Passed.Count,assertions=_checks,present,absent,runs,trapFiles=trapFiles.Count,nonzeroTrapCells,aggregateSha256=aggregate,
                rawBarrierValues=rawCounts.ToDictionary(p=>p.Key.ToString("x8"),p=>p.Value),trapIdCellCounts=trapCounts.ToDictionary(p=>p.Key.ToString("x8"),p=>p.Value),
                originalGsExecuted=false,scriptExecuted=false,worldCreated=false,worlddbRead=false,passed=Passed};
            File.WriteAllText(Path.Combine(args[1],"tests.json"),JsonSerializer.Serialize(result,Options)+"\n");
            Console.WriteLine($"REGION_GRID_PASS categories={Passed.Count} assertions={_checks} present={present} absent={absent} aggregate={aggregate}");return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
