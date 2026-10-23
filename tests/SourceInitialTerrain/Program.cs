using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.SourceInitialTerrain;
using System.Security.Cryptography;
int synthetic=0,realStatic=0;
void Check(bool ok,string name,bool real=false){if(real)realStatic++;else synthetic++;if(!ok)throw new Exception(name);}
InitialTerrainResult Q(Terrain t,int x=0,int y=0)=>Recovered_InitialTerrainQuery.QueryCell(0,0,0,x,y,t);
var t=new Terrain{Raw=1,A=null,B=null};Check(Q(t).Code==1&&t.Trace=="S","static nonzero skips overlays");
t=new(){Raw=0x21,A=1,B=null};Check(Q(t,31,31).Code==5&&t.Trace=="SA","shape zero enters first overlay unlike movement");
t=new(){Raw=0,A=0,B=1};Check(Q(t).Code==4&&t.Trace=="SAB","second layer");
t=new(){Raw=0,A=0,B=0};Check(Q(t).Code==0&&t.Trace=="SAB","empty layers");
t=new(){Raw=null,A=0,B=0};Check(Q(t).Status==InitialTerrainStatus.Unknown&&t.Trace=="S","unknown static");
t=new(){Raw=0,A=null,B=0};Check(Q(t).Status==InitialTerrainStatus.Unknown&&t.Trace=="SA","unknown first not default zero");
t=new(){Raw=0,A=0,B=null};Check(Q(t).Status==InitialTerrainStatus.Unknown&&t.Trace=="SAB","unknown second");
for(int shape=0;shape<16;shape++)for(int code=0;code<16;code++)for(int x=0;x<32;x++)for(int y=0;y<32;y++){
 int expected=code;
 if(shape==2&&x+y>32||shape==3&&x<y||shape==4&&x>y||shape==5&&x+y<=31)expected=0;
 t=new(){Raw=(uint)(shape*16+code),A=1,B=null};var q=Q(t,x,y);
 Check(q.Code==(expected==0?5:expected)&&t.Trace==(expected==0?"SA":"S"),"exhaustive shape and overlay branch");
}
var rect=new Recovered_RegionRect(1,1,2,2);
t=new(){Raw=0,A=0,B=0};var loc=Recovered_InitialTerrainQuery.Query(rect,512+31,1024+31,t);
Check(loc.Code==0&&t.Last==(0,0,0),"native local cell no double divide");
t=new(){Raw=0,A=0,B=0};loc=Recovered_InitialTerrainQuery.Query(rect,1023,2047,t);
Check(loc.Code==0&&t.Last==(0,15,31),"region end inclusive");
t=new(){Raw=0,A=0,B=0};loc=Recovered_InitialTerrainQuery.Query(rect,1024,2048,t);
Check(loc.Code==0&&t.Last==(3,0,0),"next region correct index");
t=new(){Raw=null};Check(Recovered_InitialTerrainQuery.Query(rect,-1,-1,t).Code==255&&t.Trace=="","outside no read");
t=new(){Raw=null};var zero=new Recovered_RegionRect(0,0,0,0);
Check(Recovered_InitialTerrainQuery.Query(zero,-1,0,t).Status==InitialTerrainStatus.UnsupportedCoordinate&&t.Trace=="","negative trunc region zero not floor outside");
Check(Recovered_InitialTerrainQuery.Query(zero,-512,0,t).Code==255,"negative full region outside");
Check(Recovered_InitialTerrainQuery.QueryCell(0,16,0,0,0,t).Status==InitialTerrainStatus.UnsupportedCoordinate,"unsafe cell");
if(args.Length!=1||!Path.IsPathFullyQualified(args[0]))throw new ArgumentException("absolute local original-region directory required");
(string File,string Sha)[] inputs=[
("region-99-91.dat","f9cc4011bea8a78ac1f7964ba9bdf218f81d67f522fd04fdedcca13dedcdfd50"),
("region-98-95.dat","88d5d8ad8c6444bd372d63d7d5292de0ceb5b87584fe703e6e1f02636d1dd515"),
("region-87-92.dat","f013bc977282ed4ebdc60e74cb11eac97daeb68746dd65fb288895154da4e840"),
("region-89-89.dat","38f8b420bb9fdcc86e413b8cdc2686b001d678a8f5ef60787dcb17c6bc49d430")];
foreach(var input in inputs){
 using var f=File.OpenRead(Path.Combine(args[0],input.File));if(f.Length!=2100)throw new Exception("source_size");
 byte[] bytes=new byte[2100];f.ReadExactly(bytes);if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=input.Sha)throw new Exception("source_sha");
 var descriptor=Recovered_MapInputs.ParseRegion(bytes);var decision=Recovered_RegionGrid.DescribePresent(descriptor);
 Check(decision.BarrierAt170==Recovered_GridWrite.Replace,"real section static replacement",true);
 var snapshot=decision.Apply(new(new uint[512],new uint[512]));
 for(int x=0;x<16;x++)for(int y=0;y<32;y++){
  uint raw=snapshot.ReadBarrierRaw(x,y);t=new(){Raw=raw,A=null,B=null};
  var result=Recovered_InitialTerrainQuery.QueryCell(0,x,y,0,0,t);
  int expected=Recovered_RegionGrid.EvaluateStaticBarrier(raw,0,0);
  Check(expected!=0?result.Code==expected&&t.Trace=="S":result.Status==InitialTerrainStatus.Unknown&&t.Trace=="SA","real static plus explicit unknown occupancy",true);
 }
}
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{syntheticChecks=synthetic,realStaticChecks=realStatic,passed=true,actualOccupancyKnown=false,hostWired=false,originalBinaryExecuted=false}));
sealed class Terrain:ISourceInitialTerrain{
 public uint? Raw;public byte? A,B;public string Trace="";public (int,int,int) Last;
 public uint? StaticCell(int r,int x,int y){Trace+="S";Last=(r,x,y);return Raw;}
 public byte? Overlay1570(int r,int x,int y){Trace+="A";return A;}
 public byte? Overlay1170(int r,int x,int y){Trace+="B";return B;}
}
