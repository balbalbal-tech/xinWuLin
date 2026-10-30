using Jianxia2.BusinessHost.ConfiguredWorld;
using Route=Jianxia2.BusinessHost.ConfiguredWorld.NewConfiguredOrdinaryReturnRoute;
var s=new Route.Scope(1,3,1,"instance",100013634,1,1);int checks=0;
void Check(bool x,string text){if(!x)throw new Exception(text);Console.WriteLine($"PASS {++checks} {text}");}
var r=new Route(s,0,0,0);double x=2,z=0;Route.Step step=default;
for(int i=0;i<5;i++){step=r.Next(s,i*200,x,z,90,(_,_,_,_)=>true,(_,_,_,_)=>throw new Exception("unneeded path"));Check(Math.Abs(step.X-x)<=.400001,"bounded native candidate step");x=step.X;z=step.Z;}
Check(step.Terminal==Route.End.Arrived&&!step.Moving&&Math.Abs(x)<=Route.HomeTolerance,"home terminal without chase stop gap");
Check(r.Next(s,1200,x,z,90,(_,_,_,_)=>true,(_,_,_,_)=>null).Terminal==Route.End.Rejected,"terminal does not restart");
var stale=new Route(s,0,0,0);Check(stale.Next(s with{Generation=2},0,2,0,0,(_,_,_,_)=>true,(_,_,_,_)=>null).Terminal==Route.End.Rejected,"foreign generation rejected");
var expired=new Route(s,0,0,0);Check(expired.Next(s,30000,2,0,0,(_,_,_,_)=>true,(_,_,_,_)=>null).Terminal==Route.End.Rejected,"absolute deadline");
var blocked=new Route(s,0,0,0);Check(blocked.Next(s,0,2,0,0,(_,_,_,_)=>false,(_,_,_,_)=>null).Terminal==Route.End.Rejected,"blocked no fallback teleport");
Console.WriteLine($"RETURN_SMOKE_PASS {checks}");
