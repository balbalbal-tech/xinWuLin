using System.Text.Json;
using GsAiStaticRecovery.Position;
int assertions=0,operations=0;var cases=new List<object>();
void Eq<T>(T actual,T expected,string why)
{assertions++;if(!EqualityComparer<T>.Default.Equals(actual,expected))throw new Exception($"{why}: {actual}!={expected}");}
(ScriptedPosition N,PositionCore Core,Actor A,WorldTable WT,World W,RegionTable RX,RegionTable RY,Region X,Region Y,Output OX,Output OY) Rig()
{var n=new ScriptedPosition();return(n,new(n),new("A",n),new("WT",n),new("W",n),new("RX",n),new("RY",n),new("X",n),new("Y",n),new("OX",n),new("OY",n));}
void Done(string name,ScriptedPosition n,string domain="ordinary-valid-storage")
{n.Done();operations+=n.Trace.Count;cases.Add(new{name,domain,strictOperations=n.Trace.Count,exactTrace=n.Trace.ToArray()});}
void Outputs(ScriptedPosition n,int x,int y){n.E("Write:OX:"+x,null);n.E("Write:OY:"+y,null);}
void CheckOutputs(Output x,Output y,int wantX,int wantY)
{Eq(x.Written,(int?)wantX,"X output");Eq(y.Written,(int?)wantY,"Y output");}
void Origins(ScriptedPosition n,World w,RegionTable rx,RegionTable ry,Region x,Region y,long offset,int count,int originX,int originY)
{
 rx.Images[offset]=x;ry.Images[offset]=y;n.E("World32:W:28",count);
 n.E("Regions18:W",rx);n.E($"RegionAddress:{rx}:{offset}",x);n.E($"Region32:{x}:168",originX);
 n.E("Regions18:W",ry);n.E($"RegionAddress:{ry}:{offset}",y);n.E($"Region32:{y}:16c",originY);
}
void Prefix(ScriptedPosition n,WorldTable wt,World? w,int region,int world,long worldOffset,int cx,int cy,int fx,int fy)
{
 n.E("Actor32:A:90",fy);n.E("Actor32:A:8c",fx);n.E("Actor32:A:84",cy);n.E("Actor32:A:80",cx);n.E("Actor32:A:7c",region);
 n.E("WorldRoot",wt);n.E("Actor32:A:74",world);wt.Images[worldOffset]=w;n.E("WorldAddress:WT:"+worldOffset,w);
}
foreach(int region in new[]{-1,int.MinValue})
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();Outputs(n,0,0);
 PositionCore.Convert6D99D0(null,region,1,2,3,4,ox,oy);CheckOutputs(ox,oy,0,0);Done("negative-region-no-world-read-"+region,n);
}
foreach(var item in new[]{(Region:0,Count:0),(Region:1,Count:1),(Region:0,Count:-1),(Region:int.MaxValue,Count:int.MaxValue)})
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();n.E("World32:W:28",item.Count);Outputs(n,0,0);
 PositionCore.Convert6D99D0(w,item.Region,1,2,3,4,ox,oy);CheckOutputs(ox,oy,0,0);Done($"region-bound-{item.Region}-{item.Count}",n);
}
foreach(var item in new[]{
 (Name:"fraction-floor",BX:1000,BY:2000,CX:2,CY:-3,FX:1023,FY:-1,X:1064,Y:1903),
 (Name:"addition-wrap",BX:int.MaxValue,BY:int.MinValue,CX:1,CY:-1,FX:1024,FY:-1,X:-2147483616,Y:2147483615),
 (Name:"shift-wrap",BX:0,BY:0,CX:int.MaxValue,CY:int.MinValue,FX:int.MaxValue,FY:int.MinValue,X:2097119,Y:-2097152),
 (Name:"negative-fractions",BX:0,BY:0,CX:0,CY:0,FX:-1024,FY:-1025,X:-1,Y:-2),
 (Name:"positive-fractions",BX:0,BY:0,CX:0,CY:0,FX:1023,FY:1024,X:0,Y:1),
 (Name:"zero",BX:0,BY:0,CX:0,CY:0,FX:0,FY:0,X:0,Y:0)})
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();Origins(n,w,rx,ry,x,y,0,1,item.BX,item.BY);Outputs(n,item.X,item.Y);
 PositionCore.Convert6D99D0(w,0,item.CX,item.CY,item.FX,item.FY,ox,oy);CheckOutputs(ox,oy,item.X,item.Y);Done("convert-"+item.Name,n);
}
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();Origins(n,w,rx,rx,x,x,8072,2,100,200);Outputs(n,132,263);
 PositionCore.Convert6D99D0(w,1,1,2,0,-1,ox,oy);CheckOutputs(ox,oy,132,263);Done("same-region-base-still-read-twice",n);
}
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();Origins(n,w,rx,ry,x,y,8072,2,100,900);Outputs(n,100,900);
 PositionCore.Convert6D99D0(w,1,0,0,0,0,ox,oy);CheckOutputs(ox,oy,100,900);Done("changed-region-base-X-then-Y",n);
}
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();Origins(n,w,rx,ry,x,y,17334487990512L,int.MaxValue,10,20);Outputs(n,10,20);
 PositionCore.Convert6D99D0(w,int.MaxValue-1,0,0,0,0,ox,oy);CheckOutputs(ox,oy,10,20);Done("region-address-signextend64-stride1F88",n,"address-arithmetic-observation-only");
}
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();Prefix(n,wt,w,1,2,6368,2,-3,1023,-1);Origins(n,w,rx,ry,x,y,8072,2,1000,2000);Outputs(n,1064,1903);
 c.Position5FFC8A(a,ox,oy);CheckOutputs(ox,oy,1064,1903);Done("wrapper-full-field-root-world-read-order",n);
}
foreach(var item in new[]{(World:-1,Offset:-3184L),(World:int.MaxValue,Offset:6837587932048L),(World:int.MinValue,Offset:-6837587935232L)})
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();Prefix(n,wt,null,-1,item.World,item.Offset,2,-3,1023,-1);Outputs(n,0,0);
 c.Position5FFC8A(a,ox,oy);CheckOutputs(ox,oy,0,0);Done("wrapper-world-address-before-negative-region-"+item.World,n,"address-arithmetic-observation-only");
}
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();Prefix(n,wt,w,0,0,0,1,2,3,4);n.E("World32:W:28",0);Outputs(n,0,0);
 c.Position5FFC8A(a,ox,oy);CheckOutputs(ox,oy,0,0);Done("wrapper-invalid-region-still-reads-all-actor-inputs",n);
}
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();var shared=new Output("Shared",n);Origins(n,w,rx,ry,x,y,0,1,17,29);
 n.E("Write:Shared:17",null);n.E("Write:Shared:29",null);PositionCore.Convert6D99D0(w,0,0,0,0,0,shared,shared);
 Eq(shared.Written,(int?)29,"aliased output address observes X then Y, finalY");Done("output-X-Y-alias-final-Y",n);
}
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();Origins(n,w,rx,ry,x,y,0,1,17,29);bool xWritten=false;
 n.E("Write:OX:17",null,()=>xWritten=true);n.E("Write:OY:29",null,()=>Eq(xWritten,true,"Y store follows X store after both origin reads"));
 PositionCore.Convert6D99D0(w,0,0,0,0,0,ox,oy);CheckOutputs(ox,oy,17,29);Done("all-input-reads-before-output-writes",n);
}
foreach(bool invalid in new[]{false,true})
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();Prefix(n,wt,invalid?null:w,invalid?-1:0,0,0,1,2,0,-1);
 if(!invalid)Origins(n,w,rx,ry,x,y,0,1,100,200);
 Eq(c.PositionValue5FFC8A(a),invalid?new Position32(0,0):new Position32(132,263),"private output marshaling, not native return ABI");Done("private-output-value-projection-"+invalid,n);
}
{
 var(n,c,a,wt,w,rx,ry,x,y,ox,oy)=Rig();bool fault=false;
 try{PositionCore.Convert6D99D0(null,0,0,0,0,0,ox,oy);}catch(NullReferenceException){fault=true;}
 Eq(fault,true,"positive region dereferences world; no fabricated null default, managed witness only");Done("outside-domain-null-world-managed-fault",n,"outside-domain-managed-fault-witness");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios=cases.Count,assertions,strictBoundaryOperations=operations,cases,
 originalExecuted=false,originalEmulated=false,productionAdapterProvided=false,
 scope="two newly compiled position wrappers, exact reused scalar source, hypothetical ordered storage observations and labeled address/fault boundaries"},new JsonSerializerOptions{WriteIndented=true}));
