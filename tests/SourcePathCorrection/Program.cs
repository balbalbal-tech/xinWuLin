using System.Numerics;
using System.Reflection;
using System.Text.Json;
using Jianxia2.MovementPrototype;
int checks=0;void Check(bool value,string label){checks++;if(!value)throw new Exception(label);}
void Near(double a,double b,string label)=>Check(Math.Abs(a-b)<3e-6,label+": "+a+" != "+b);
UnityEngine.Vector3 U(Vector3 value)=>new(value.X,value.Y,value.Z);
var timeField=typeof(SmoothMoveComponent).GetField("m_adjustTime",BindingFlags.Instance|BindingFlags.NonPublic)!;
var scaleField=typeof(SmoothMoveComponent).GetField("m_scaleValue",BindingFlags.Instance|BindingFlags.NonPublic)!;
var branchCounts=new Dictionary<string,int>();
void AgainstSource(Vector3 self,Vector3 server,Vector3[] points,int index,float speed,int offset=0)
{
 var source=new SmoothMoveComponent(new Unit(U(self),speed));uint cursor=(uint)(index+offset);
 source.SyncMove4Net(U(server),default,points.Select(U).ToList(),(uint)offset,ref cursor);
 var port=SourcePathCorrection.Evaluate(self,server,points,index,speed);
 Check(port.PathIndex==cursor-offset,"source_path_index");
 Near(port.Seconds,(float)timeField.GetValue(source)!,"source_adjust_seconds");Near(port.Scale,(float)scaleField.GetValue(source)!,"source_scale");
 branchCounts[port.Branch]=branchCounts.GetValueOrDefault(port.Branch)+1;
}
Vector3[] rightAngle=[new(1,0,0),new(1,0,1)];
foreach(var self in new[]{new Vector3(0,0,0),new(1,0,0),new(1,0,.5f),new(1,0,-.5f),new(1.2f,0,.2f)})
 foreach(var server in new[]{new Vector3(0,0,0),new(.91f,0,0),new(1,0,0)})AgainstSource(self,server,rightAngle,0,4,7);
AgainstSource(new(2,0,0),new(0,0,0),[new(1,0,0)],0,4);
AgainstSource(new(0,0,0),new(1,0,0),[new(1,0,0),new(1.05f,0,0)],0,4);
var random=new Random(2832600);
for(int iteration=0;iteration<3000;iteration++)
{
 Vector3 Random()=>new((float)(random.NextDouble()*4-2),0,(float)(random.NextDouble()*4-2));
 var points=Enumerable.Range(0,random.Next(1,8)).Select(_=>Random()).ToArray();
 AgainstSource(Random(),Random(),points,random.Next(points.Length),.1f+(float)random.NextDouble()*20,iteration%17);
}
Check(new[]{"last_segment","same_side","advance_corner","retain_corner"}.All(branchCounts.ContainsKey),"all_four_source_branches");
var corner=SourcePathCorrection.Evaluate(new(1,0,.5f),new(.95f,0,0),rightAngle,0,4);
Check(corner.PathIndex==1&&corner.Branch=="advance_corner","corner_index_advances");
var sourceLast=SourcePathCorrection.Evaluate(new(2,0,0),new(0,0,0),[new(1,0,0)],0,4);
Near(sourceLast.Seconds,.3,"last_segment_min_time");
// Frame ownership, cap, dense path time consumption, last-segment direction.
var stepper=new SourcePathStepper(Vector3.Zero,4);stepper.Start([new(.1f,0,0),new(.1f,0,.1f),new(1,0,.1f)]);
stepper.Step(.1,1);Near(stepper.Position.X,.3,"dense_path_budget");Near(stepper.Position.Z,.1,"no_corner_chord");
Check(stepper.Direction==Vector3.UnitX,"heading_uses_last_segment");
Vector3 once=stepper.Position;stepper.Step(.1,1);Check(stepper.Position==once,"same_frame_only_once");
stepper.Start([new(20,0,.1f)]);stepper.Step(.5,2);Near(stepper.Position.X,.8,"hero_125ms_cap");
stepper.StopFromServer(new(2,0,.1f));stepper.Step(.3,3);Check(!stepper.CorrectingStop,"stop_converges_300ms");
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,branchCounts,scope="source vector oracle and pure stepper; no shared protocol, Host, Godot, or activation"},new JsonSerializerOptions{WriteIndented=true}));
