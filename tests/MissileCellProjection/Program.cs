using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;
void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
int Wrap(long v){long n=(v%4294967296L+4294967296L)%4294967296L;return (int)(n>=2147483648L?n-4294967296L:n);}
(int c,int f) Oracle(int c,int f,int delta)
{
 int sum=Wrap((long)f+delta);int carry=sum<0?-1:sum>32768?1:0;
 return(Wrap((long)c+carry),Wrap((long)sum-carry*32768L));
}
int[] v=[int.MinValue,-65537,-32769,-1,0,1,32767,32768,32769,65537,int.MaxValue];
foreach(int cell in v)foreach(int fraction in v)foreach(int delta in v)
{
 if(delta==0)continue;
 var r=MissileCellProjection.Inspect(new(0,cell,cell,fraction,fraction),0,delta,delta);
 var e=Oracle(cell,fraction,delta);
 Check(r.Boundary==CellProjectionBoundary.RegionResolution&&r.Locals==new MissileCellFields(0,e.c,e.c,e.f,e.f));
}
var p=new MissileCellFields(0,1,2,32767,0);
Check(MissileCellProjection.Inspect(p,0,1,0).Locals==new MissileCellFields(0,1,2,32768,0));
Check(MissileCellProjection.Inspect(p,0,2,-1).Locals==new MissileCellFields(0,2,1,1,32767));
Check(MissileCellProjection.Inspect(new(0,0,0,0,0),0,100000,1).Locals!.Value.Fraction9c==67232);
Check(MissileCellProjection.Inspect(p with{Region90=-1},null,0,0).Boundary==CellProjectionBoundary.ReturnZero);
Check(MissileCellProjection.Inspect(p,null,0,0).Boundary==CellProjectionBoundary.SelectorUnavailable);
Check(MissileCellProjection.Inspect(p,1,0,0).Boundary==CellProjectionBoundary.RelativeBranch);
Check(MissileCellProjection.Inspect(p,0,0,0).Boundary==CellProjectionBoundary.ReturnOneWithoutWrite);
// Actual production component composition, with explicit synthetic external observations.
var move=MissileMoveSubstep.Inspect(new(2,null,1,null,10,1,200,100));
Check(move.Boundary==MoveSubstepBoundary.PositionUpdate);
var pos=MissileCellProjection.Inspect(p,0,move.DeltaX!.Value,move.DeltaY!.Value);
Check(pos.Locals==new MissileCellFields(0,2,2,1999,1000));
// Stopped terrain branch must not feed any coordinate calculation.
Check(MissileMoveSubstep.Inspect(new(0,1,0,null,10,1,200,100)).Boundary==MoveSubstepBoundary.Returned);
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,scope="compiled move-substep to local coordinate projection, no region or runtime commit"}));
