using System.Numerics;using Jianxia2.Client.World;
int checks=0;void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
var report=new List<object>();
foreach(int fps in new[]{30,60,144})foreach(bool jitter in new[]{false,true}){
 var m=new BufferedActorMotion(4);m.Reset(Vector3.Zero,false);double next=.1;int tick=1;var speeds=new List<double>();var last=m.Position;
 for(int f=1;f<=fps*5;f++){
  double time=(double)f/fps;
  while(next<=time+1e-9&&tick<=45){m.Push(new(tick*.4f,0,0),true);tick++;next=tick*.1+(jitter?new[]{0,.02,-.02,.01,-.01}[tick%5]:0);}
  m.Step(1.0/fps);double speed=Vector3.Distance(m.Position,last)*fps;if(time>1&&time<4)speeds.Add(speed);last=m.Position;
  Check(m.Position.X<=m.Latest.X+1e-5f,"never extrapolate");
 }
 double mean=speeds.Average(),sd=Math.Sqrt(speeds.Average(x=>(x-mean)*(x-mean)));Check(Math.Abs(mean-4)<.0001&&sd<.0002,"constant server speed");
 report.Add(new{fps,jitter,mean,sd,min=speeds.Min(),max=speeds.Max()});
 m.Push(m.Latest,false);for(int f=0;f<fps;f++)m.Step(1.0/fps);Check(m.Position==m.Latest&&!m.IsMoving,"stop drains finite tail");
}
foreach(var direction in new[]{Vector3.UnitX,-Vector3.UnitX,Vector3.UnitZ,-Vector3.UnitZ,Vector3.Normalize(new Vector3(1,0,1)),Vector3.Normalize(new Vector3(-1,0,1)),Vector3.Normalize(new Vector3(1,0,-1)),Vector3.Normalize(new Vector3(-1,0,-1))}){
 var m=new BufferedActorMotion(4);m.Reset(Vector3.Zero,false);m.Push(direction*.4f,true);for(int n=0;n<15;n++)m.Step(.02);Check(Vector3.Distance(m.Position,direction*.4f)<1e-6,"eight directions exact");var p=m.Position;for(int n=0;n<100;n++)m.Step(.02);Check(m.Position==p&&!m.IsMoving,"stream gap freezes");
}
{
 var m=new BufferedActorMotion(4);m.Reset(Vector3.Zero,false);m.Push(new(.4f,0,0),true);m.Push(new(.4f,0,.4f),true);for(int n=0;n<10;n++)m.Step(.02);Check(Math.Abs(m.Position.Z)<1e-6,"turn preserves first segment");for(int n=0;n<10;n++)m.Step(.02);Check(Vector3.Distance(m.Position,new(.4f,0,.4f))<1e-5,"turn reaches received endpoint");
 m.Push(new(.8f,0,.4f),true);int count=m.PendingPoints;m.Push(new(.8f,0,.4f),true);Check(m.PendingPoints==count,"duplicate no reset");m.Push(new(100,0,100),false,true);Check(m.Position==new Vector3(100,0,100)&&m.PendingPoints==0,"teleport flush");m.Push(new(100.4f,0,100),true);m.Step(2);Check(m.Position==m.Latest&&m.PendingPoints==0,"long frame resets stale queue");
 m.Reset(Vector3.Zero,false);Check(m.Position==Vector3.Zero&&m.PendingPoints==0&&!m.IsMoving,"relogin fresh state");
}
{
 var m=new BufferedActorMotion(4);m.Reset(Vector3.Zero,false);m.Push(new(2,0,0),true);
 Check(m.Position==Vector3.Zero&&m.PendingPoints==1,"exact 500ms remaining travel retained");
 m.Push(new(2.001f,0,0),true);Check(m.Position==m.Latest&&m.PendingPoints==0,"over 500ms remaining travel flushes to received point");
 m.Reset(Vector3.Zero,false);m.Push(new(.4f,0,0),true);m.Push(new(.4f,0,0),false);m.Push(new(.4f,0,0),true);m.Push(new(.4f,0,0),false);
 Check(m.PendingPoints==1,"same point moving flips retain one segment");for(int i=0;i<20;i++)m.Step(.02);Check(m.Position==m.Latest&&!m.IsMoving,"metadata-only stop drains then idle");
 m.Reset(Vector3.Zero,false);for(int i=1;i<=4;i++)m.Push(new(.4f*i,0,0),true);
 Check(m.PendingPoints==4&&m.Position==Vector3.Zero,"coalesced burst retains received segments");m.Step(.1);Check(m.Position==Vector3.Zero,"burst respects start buffer");var before=m.Position;m.Step(.02);Check(Vector3.Distance(before,m.Position)<=.080001f,"burst frame speed bounded");
 m.Reset(Vector3.Zero,false);m.Push(new(.4f,0,0),true);m.Step(.5);Check(m.Position==m.Latest,"exact 500ms frame allowed");
}
{
 var m=new BufferedActorMotion(4);m.Reset(Vector3.Zero,false);m.Push(Vector3.Zero,true);Check(m.WantsLocomotion,"same-point path start runs");m.Step(.2);Check(!m.IsMoving&&m.WantsLocomotion,"short empty queue keeps path animation");
 for(int i=0;i<20;i++){m.Push(Vector3.Zero,true);m.Step(.02);}Check(!m.WantsLocomotion,"duplicate points cannot renew stale path");
 m.Push(new(.4f,0,0),true);Check(m.WantsLocomotion,"fresh point resumes path");m.Push(m.Latest,false);Check(m.WantsLocomotion,"stop preserves queued tail animation");for(int i=0;i<20;i++)m.Step(.02);Check(!m.WantsLocomotion&&m.Position==m.Latest,"stop tail releases animation");
 m.Push(m.Latest,true);m.Step(.2);Check(m.WantsLocomotion,"metadata restart runs without displacement");m.Push(m.Latest,false);Check(!m.WantsLocomotion,"metadata stop releases empty queue");
 m.Push(new(.8f,0,0),true);m.Step(.6);Check(!m.WantsLocomotion&&m.Position==m.Latest,"long frame clears stale motion animation");m.Reset(Vector3.Zero,false);Check(!m.WantsLocomotion,"new session clears path intent");
}
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{passed=true,checks,metrics=report},new System.Text.Json.JsonSerializerOptions{WriteIndented=true}));
