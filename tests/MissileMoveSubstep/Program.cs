using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;
void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
var b=new MoveSubstepObservation(0,0,0,null,10,1,1024,-1024);
Check(MissileMoveSubstep.Inspect(b with{Template20=null}).Boundary==MoveSubstepBoundary.TemplateUnknown);
Check(MissileMoveSubstep.Inspect(b with{TerrainReturnAl=null}).Boundary==MoveSubstepBoundary.TerrainUnknown);
Check(MissileMoveSubstep.Inspect(b with{CheckCollisionArgument=-1}).Boundary==MoveSubstepBoundary.CollisionUnknown);
Check(MissileMoveSubstep.Inspect(b with{Template20=2,TerrainReturnAl=null,CheckCollisionArgument=1}).DeltaX==10240);
for(int terrain=0;terrain<256;terrain++)for(int collision=0;collision<256;collision++)
{
 var r=MissileMoveSubstep.Inspect(b with{TerrainReturnAl=(byte)terrain,CheckCollisionArgument=1,CollisionReturnAl=(byte)collision,StepArgument=0});
 int expected=terrain==1||terrain==3?2:collision!=0?1:0;
 Check(r.NativeReturn==expected&&r.Boundary==MoveSubstepBoundary.Returned);
}
int[] values=[int.MinValue,-65536,-1,0,1,10,65536,int.MaxValue];
foreach(int v in values)foreach(int step in values)for(int kind=0;kind<256;kind++)
{
 var r=MissileMoveSubstep.Inspect(b with{Field24=(byte)kind,FieldA8=v,FieldA4=v,StepArgument=step});
 if(step==0&&kind!=0){Check(r.NativeReturn==0);continue;}
 long bits=(((long)v*step)%4294967296L+4294967296L)%4294967296L;
 int product=(int)(bits>=2147483648L?bits-4294967296L:bits);
 int expected=kind>=1&&kind<=3?product:0;
 Check(r.Boundary==MoveSubstepBoundary.PositionUpdate&&r.DeltaX==expected&&r.DeltaY==expected);
}
for(int x=0;x<256;x++)Check(MissileMoveSubstep.FinishObservedPositionUpdate((byte)x)==(x==1?0:2));
Check(MissileMoveSubstep.Inspect(b with{Field24=0,StepArgument=0,FieldA8=null,FieldA4=null}).Boundary==MoveSubstepBoundary.PositionUpdate);
Check(MissileMoveSubstep.Inspect(b with{FieldA8=null}).Boundary==MoveSubstepBoundary.FieldsUnknown);
Check(MissileMoveSubstep.Inspect(b with{Field24=128,FieldA8=null,FieldA4=null}).DeltaX==0);
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,scope="explicit-observation move-substep, no runtime calls"}));
