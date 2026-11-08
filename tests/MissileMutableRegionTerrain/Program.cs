using Jianxia2.SourceComponents;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.MovementOccupancy;
using Jianxia2.GS;
using System.Security.Cryptography;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
byte?[] Zero()=>Enumerable.Repeat<byte?>(0,512).ToArray();
var pakBytes=File.ReadAllBytes(args[0]);Check(Convert.ToHexString(SHA256.HashData(pakBytes)).ToLowerInvariant()=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585");
var pak=new Recovered_KapkArchive(pakBytes);var data=pak.Read(Convert.FromHexString("5C6D6170735CBDADC4CFC7F85CC8AAD6DD5C765F3038355C3039305F526567696F6E5F532E646174"));
var decision=Recovered_RegionGrid.DescribePresent(Recovered_MapInputs.ParseRegion(data));Check(decision.BarrierAt170==Recovered_GridWrite.Replace);var grid=decision.Apply(new(new uint[512],new uint[512]));
int x=2,y=2;bool found=false;for(int a=1;a<15&&!found;a++)for(int b=1;b<31;b++)if((grid.ReadBarrierRaw(a,b)&15)==0){x=a;y=b;found=true;break;}Check(found);
var terrain=new MissileMutableRegionTerrain(7,grid,Zero(),Zero(),Zero(),"synthetic explicitly empty occupancy over real loaded static region");
Check(MissileCellProbe.Inspect(terrain.Observe(new(7,x,y)),0,0)==0);
Check(terrain.AddObservedMode(x,y,0,123).SourceReturn==1);Check(MissileCellProbe.Inspect(terrain.Observe(new(7,x,y)),0,0)==4);
Check(terrain.RemoveObservedMode(x,y,0).SourceReturn==1);
for(int cycle=0;cycle<100;cycle++)
{
 Check(terrain.AddObservedMode(x,y,2,0).SourceReturn==1);
 for(int dx=-1;dx<=1;dx++)for(int dy=-1;dy<=1;dy++)Check(terrain.Observe(new(7,x+dx,y+dy)).Overlay1570==1);
 Check(MissileCellProbe.Inspect(terrain.Observe(new(7,x,y)),0,0)==5);
 Check(terrain.RemoveObservedMode(x,y,2).SourceReturn==1);Check(terrain.Observe(new(7,x,y)).Overlay1170==0&&terrain.Observe(new(7,x,y)).Overlay1570==0);
}
var images=Enumerable.Range(0,2).Select(_=>new byte[0x120]).ToArray();foreach(var b in images){BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0x2c,4),-1);b[0x24]=1;BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0xa8,4),10);}
var owner=MissileCreationSlice.FromFreshIndexInitialization(0,images);owner.BindRegionObservation(7,true);owner.CreateFromCoordinateObservation(new(7,x,y,0,0));terrain.AddObservedMode(x,y,2,0);
Check(owner.MoveHeldWithCellProbe(1,new(0,0),terrain.Observe,0,null,1,0,new Dictionary<RegionNeighborKey,int>()).Boundary==HeldMovementBoundary.PositionCommitted); // terrain5 does not mean hit/block
var unknown=Zero();unknown[(y+1)*16+x]=null;var partial=new MissileMutableRegionTerrain(7,grid,Zero(),Zero(),unknown,"partial fixture");
Check(partial.AddObservedMode(x,y,2,0).Status==Recovered_OccupancyStatus.NewUnsupportedUnknownByte);Check(partial.HasIncompleteMutation&&partial.ReadDiagnostic(new(7,x,y)).Overlay1170==1);
bool stop=false;try{partial.AddObservedMode(x,y,2,0);}catch(InvalidOperationException){stop=true;}Check(stop);
stop=false;try{partial.Observe(new(7,x,y));}catch(InvalidOperationException){stop=true;}Check(stop);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,gameRuntimeHook=false,syntheticInitialOverlays=true}));
