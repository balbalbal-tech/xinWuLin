using System.Numerics;
using System.Text.Json;
using Jianxia2.SourceComponents;
int checks=0;
void Check(bool ok){checks++;if(!ok)throw new Exception("check "+checks);}
int Wrap(BigInteger x){x&=uint.MaxValue;return (int)(x>int.MaxValue?x-(BigInteger.One<<32):x);}
int Oracle(int origin,int spacing,int ordinal,int direction)=>Wrap((BigInteger)origin+(Wrap((BigInteger)Wrap((BigInteger)spacing*ordinal)*direction)>>10));
int[] values=[int.MinValue,int.MinValue+1,-65536,-1025,-1024,-1,0,1,1023,1024,65536,int.MaxValue];
foreach(int origin in values)foreach(int spacing in values)foreach(int direction in values)foreach(int ordinal in new[]{0,1,2,31,int.MaxValue-1})
{
 var r=Form1Coordinates.Inspect(int.MaxValue,ordinal,origin,origin,spacing,direction,direction);
 int expected=Oracle(origin,spacing,ordinal,direction);
 Check(r.X==expected&&r.Y==expected);
 Check(r.Disposition==(expected<0?Form1Disposition.SkipNegativeCoordinate:Form1Disposition.SpawnBoundary));
}
foreach(int c in new[]{int.MinValue,-1,0,1,5,int.MaxValue})
 Check(Form1Coordinates.Inspect(c,Math.Max(c,0),0,0,0,null,null).Disposition==Form1Disposition.LoopComplete);
Check(Form1Coordinates.Inspect(1,0,0,0,0,null,0).Disposition==Form1Disposition.DirectionObservationMissing);
Check(Form1Coordinates.Inspect(1,0,0,0,0,0,null).Disposition==Form1Disposition.DirectionObservationMissing);
Check(Form1Coordinates.Inspect(2,1,0,0,-1,1,0).X==-1); // SAR, not truncating division
Check(Form1Coordinates.Inspect(1,0,20,30,int.MaxValue,int.MinValue,int.MaxValue)==new Form1Step(Form1Disposition.SpawnBoundary,20,30));
foreach(int r in values)Check(Form1Coordinates.StopAfterObservedSpawn(r)==(r<=0));
try{Form1Coordinates.Inspect(1,-1,0,0,0,0,0);throw new Exception("negative ordinal accepted");}
catch(ArgumentOutOfRangeException){checks++;}
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,scope="Form1 explicit-observation arithmetic, not gameplay"}));
