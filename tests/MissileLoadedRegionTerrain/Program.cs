using Jianxia2.SourceComponents;
using Jianxia2.Server.GS.Maps;
using Jianxia2.GS;
using System.Buffers.Binary;
using System.Security.Cryptography;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
var bytes=File.ReadAllBytes(args[0]);Check(Sha(bytes)=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585");
var pak=new Recovered_KapkArchive(bytes);
var data=pak.Read(Convert.FromHexString("5C6D6170735CBDADC4CFC7F85CC8AAD6DD5C765F3038355C3039305F526567696F6E5F532E646174"));
Check(Sha(data)=="12e266b9610bce61e101c3cbee1c61832a1a4d93218afb6a7203318dc3a96c02");
var desc=Recovered_MapInputs.ParseRegion(data);var decision=Recovered_RegionGrid.DescribePresent(desc);Check(decision.BarrierAt170==Recovered_GridWrite.Replace);
var grid=decision.Apply(new(new uint[512],new uint[512]));var unknown=new byte?[512];var adapter=new MissileLoadedRegionTerrain(7,grid,unknown,unknown);
int known=0,unresolved=0;var blocked=new List<(int x,int y)>();var section=desc.CopySectionBytes(0);
for(int x=0;x<16;x++)for(int y=0;y<32;y++)
{
 var observation=adapter.Observe(new(7,x,y));Check(observation.Raw170==unchecked((int)BinaryPrimitives.ReadUInt32LittleEndian(section.AsSpan((x*32+y)*4,4))));
 Check(observation.Overlay1570==null&&observation.Overlay1170==null);
 var r=MissileCellProbe.Inspect(observation,0,0);if(r.HasValue)known++;else unresolved++;if(r is 1 or 3)blocked.Add((x,y));
}
Check(known+unresolved==512&&blocked.Count>0);Check(adapter.Observe(new(8,0,0)).Raw170==null);
var a=new byte?[512];var b=new byte?[512];a[3*16+2]=9;b[3*16+2]=8;var indexed=new MissileLoadedRegionTerrain(7,grid,a,b);a[50]=0;b[50]=0;
Check(indexed.Observe(new(7,2,3)).Overlay1570==9&&indexed.Observe(new(7,2,3)).Overlay1170==8);
var images=Enumerable.Range(0,2).Select(_=>new byte[0x120]).ToArray();foreach(var image in images){BinaryPrimitives.WriteInt32LittleEndian(image.AsSpan(0x2c,4),-1);image[0x24]=1;BinaryPrimitives.WriteInt32LittleEndian(image.AsSpan(0xa8,4),10);}
var owner=MissileCreationSlice.FromFreshIndexInitialization(0,images);owner.BindRegionObservation(7,true);owner.CreateFromCoordinateObservation(new(7,blocked[0].x,blocked[0].y,0,0));var before=owner.CopyBody(1);
var result=owner.MoveHeldWithCellProbe(1,new(0,0),adapter.Observe,0,null,1,0,new Dictionary<RegionNeighborKey,int>());
Check(result.NativeSubstepReturn==2&&owner.CopyBody(1).SequenceEqual(before));
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,knownAtZeroOffsets=known,unknownAtZeroOffsets=unresolved,blockedCells=blocked.Count,regionSha256=Sha(data),syntheticWorldSlot=7,gameRuntimeHook=false}));
