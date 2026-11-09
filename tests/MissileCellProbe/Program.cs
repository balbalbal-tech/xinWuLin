using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
for(int shape=0;shape<16;shape++)for(int value=0;value<16;value++)for(int u=0;u<=32;u++)for(int v=0;v<=32;v++)
{
 int result=value;if(shape==2&&u+v>32||shape==3&&u<v||shape==4&&u>v||shape==5&&u+v<=31)result=0;
 Check(MissileCellProbe.Inspect(new((shape<<4)|value,1,1),u,v)==(result==0?5:result));
}
Check(MissileCellProbe.Inspect(new(0x21,1,null),20,20)==5);
Check(MissileCellProbe.Inspect(new(0x21,null,0),20,20)==null);
Check(MissileCellProbe.Inspect(new(0,0,1),0,0)==4);
Check(MissileCellProbe.Inspect(new(0,0,0),0,0)==0);
Check(MissileCellProbe.Inspect(new(1,null,null),0,0)==1);
var bodies=Enumerable.Range(0,3).Select(_=>new byte[0x120]).ToArray();foreach(var b in bodies){BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0x2c,4),-1);b[0x24]=1;BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0xa8,4),20);}
var owner=MissileCreationSlice.FromFreshIndexInitialization(0,bodies);owner.BindRegionObservation(0,true);owner.CreateFromCoordinateObservation(new(0,2,3,20480,20480));var neighbors=new Dictionary<RegionNeighborKey,int>();var before=owner.CopyBody(1);
Check(owner.MoveHeldWithCellProbe(1,new(0,0),q=>{Check(q==new MissileCellQuery(0,2,3));return new(1,null,null);},0,null,1,0,neighbors).NativeSubstepReturn==2);
Check(owner.CopyBody(1).SequenceEqual(before));
Check(owner.MoveHeldWithCellProbe(1,new(0,0),_=>new(0x21,null,null),0,null,1,0,neighbors).Boundary==HeldMovementBoundary.SubstepBoundary);
Check(owner.CopyBody(1).SequenceEqual(before));
Check(owner.MoveHeldWithCellProbe(1,new(0,0),_=>new(0x21,1,null),0,null,1,0,neighbors).Boundary==HeldMovementBoundary.PositionCommitted);
Check(BinaryPrimitives.ReadInt32LittleEndian(owner.CopyBody(1).AsSpan(0x9c,4))==20500);
Check(owner.MoveHeldWithCellProbe(1,new(0,2),_=>throw new Exception("type2 skips terrain"),0,null,1,0,neighbors).Boundary==HeldMovementBoundary.PositionCommitted);
owner.CreateFromCoordinateObservation(new(0,2,3,32768,0));Check(owner.MoveHeldWithCellProbe(2,new(0,0),_=>throw new Exception(),0,null,1,0,neighbors).Boundary==HeldMovementBoundary.TerrainQueryUnsupported);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,gameRuntimeHook=false}));
