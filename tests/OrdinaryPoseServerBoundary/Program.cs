using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using P=Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryChasePolicy;
int checks=0;
void Check(bool value,string label){checks++;if(!value)throw new Exception(label);}
void Bad(NewOrdinaryMonsterPosePage p,string label){try{NewConfiguredOrdinaryPoseProtocol.Validate(p);throw new Exception("accepted:"+label);}catch(InvalidDataException){checks++;}}
bool Near(double a,double b)=>Math.Abs(a-b)<1e-9;
var step=P.Next(0,0,0,5,0,0,0);Check(Near(step.X,.4)&&Near(step.Z,0)&&Near(step.Heading,90)&&step.Moving&&!step.Retire&&step.NeedsNavigation,"fixed 0.4m per tick");
step=P.Next(0,0,17,1,0,0,0);Check(step.X==0&&!step.Moving&&!step.Retire&&!step.NeedsNavigation&&step.Heading==90,"stop faces owner without position teleport");
step=P.Next(0,0,0,1.3,0,0,0);Check(Near(step.X,.1)&&!step.Moving&&!step.Retire&&step.NeedsNavigation,"no overshoot stop range");
step=P.Next(0,0,0,12.001,0,0,0);Check(step.Retire&&!step.NeedsNavigation&&step.X==0,"12m leash");
step=P.Next(0,0,0,12,0,0,0);Check(!step.Retire&&Near(step.X,.4),"12m boundary admitted");
step=P.Next(0,0,0,3,4,0,0);Check(Near(step.X,.24)&&Near(step.Z,.32),"diagonal same speed");
step=P.Next(0,0,0,0,0,0,0);Check(!step.NeedsNavigation&&!step.Moving&&!step.Retire,"coincident no divide zero");
step=P.Next(0,0,0,double.NaN,0,0,0);Check(step.Retire&&!step.NeedsNavigation,"nan stops");
for(int i=0;i<50;i++){double px=Math.Cos(i)*11.9,pz=Math.Sin(i)*11.9;step=P.Next(0,0,0,px,pz,0,0);Check(Near(step.X*step.X+step.Z*step.Z,.16),"speed radial "+i);}
for(int i=0;i<16;i++){double a=i*Math.PI/8,px=Math.Sin(a),pz=Math.Cos(a);step=P.Next(0,0,17,px,pz,0,0);Check(step.X==0&&step.Z==0&&!step.Moving&&!step.NeedsNavigation&&!step.Retire,"near face no movement "+i);Check(Near(step.Heading,Math.Atan2(px,pz)*180/Math.PI),"near facing quadrant "+i);}
step=P.Next(0,0,17,0,0,0,0);Check(step.Heading==17,"coincident heading retained");
step=P.Next(0,0,17,1.2,0,0,0);Check(step.Heading==90&&!step.NeedsNavigation,"exact stop boundary turns only");
step=P.Next(0,0,17,1,0,30,0);Check(step.Retire&&step.Heading==17,"leash reject does not turn");
var row=new NewOrdinaryMonsterPoseRow(1,1,"instance:1:1",1,0,0,0,0,false);
var full=new NewOrdinaryMonsterPosePage(1,NewConfiguredOrdinaryPoseProtocol.Mode,"owner",1,25,1_000_025,2,1,"instance",0,new string('a',64),1,0,true,0,1,1,new[]{row});
NewConfiguredOrdinaryPoseProtocol.Validate(full);checks++;
NewConfiguredOrdinaryPoseProtocol.Validate(full with{Total=0,Rows=[]});checks++;
NewConfiguredOrdinaryPoseProtocol.Validate(full with{Full=false,BasePoseRevision=1,PoseRevision=2});checks++;
Bad(full with{RuntimeMapId=25},"runtime namespace");Bad(full with{CombatRevision=-1},"negative combat rev");Bad(full with{PoseRevision=0},"zero pose rev");Bad(full with{BasePoseRevision=1},"full base");Bad(full with{Full=false},"delta zero base");Bad(full with{Full=false,BasePoseRevision=1},"delta duplicate rev");Bad(full with{Pages=2},"full page count");Bad(full with{Page=1},"page index");Bad(full with{Total=961},"budget");Bad(full with{Rows=[row with{X=double.NaN}]},"nan coords");Bad(full with{Rows=[row with{Generation=2}]},"life id");Bad(full with{Total=2,Rows=[row,row]},"duplicate target");Bad(full with{Rows=[row with{Heading=361}]},"heading bounds");
Bad(full with{Rows=[null!]},"null row");Bad(null!,"null frame");
Console.WriteLine($"PASS ordinary chase/protocol checks={checks}");
