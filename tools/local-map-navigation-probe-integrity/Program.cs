using Jianxia2.Client.QA;
using Jianxia2.Shared;
using System.Text.Json;
int checks=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
var down=new Vec3(0,-1,0);
Check(NewMapNavigationProbe.TrySourceRay(new(2,14,-3),down,out var p)&&p==new Vec3(2,14,3),"source reflection only");
foreach(var direction in new[]{new Vec3(0,1,0),new Vec3(1,-1,0),new Vec3(0,0,0),new Vec3(float.NaN,-1,0)})
 Check(!NewMapNavigationProbe.TrySourceRay(new(2,14,-3),direction,out _),"invalid direction");
Check(!NewMapNavigationProbe.TrySourceRay(new(float.PositiveInfinity,14,0),down,out _),"nonfinite origin");
Check(!NewMapNavigationProbe.TrySourceRay(new(100001,14,0),down,out _),"origin budget");
var probe=new NewMapNavigationProbe(new(1,0,1));
bool Ground(Vec3 p,out float y){y=0;return true;}
bool Missing(Vec3 p,out float y){y=0;return false;}
NewMapNavigationProbe.Result Click(Func<Vec3,bool>? nav=null,Func<Vec3,Vec3,bool>? segment=null,NewMapNavigationProbe.GroundQuery? ground=null)
 =>probe.Click(new(2,14,-3),down,nav??(_=>true),segment??((_,_)=>true),ground??Ground);
Check(Click(_=>false).Status=="outside_native_navigation"&&probe.Position==new Vec3(1,0,1),"outside rejected unchanged");
Check(Click(segment:(_,_)=>false).Status=="disconnected_native_segment"&&probe.Position==new Vec3(1,0,1),"disconnected rejected unchanged");
Check(Click(ground:Missing).Status=="no_source_ground"&&probe.Position==new Vec3(1,0,1),"ground miss unchanged");
foreach(float value in new[]{float.NaN,float.PositiveInfinity,15f,-51f})
 {bool Bad(Vec3 p,out float y){y=value;return true;}Check(Click(ground:Bad).Status=="no_source_ground","invalid hit rejected");}
var accepted=Click();Check(accepted.Changed&&accepted.Status=="accepted_diagnostic_only"&&probe.Position==new Vec3(2,0,3),"diagnostic marker target");
Check(!Click().Changed&&Click().Status=="repeat","repeat idempotent");
probe.Close();probe.Close();Check(probe.Closed&&probe.Position is null,"close clears state idempotently");
Check(Click(_=>throw new Exception("closed callback")).Status=="closed","closed ignores callbacks");
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,engineExecuted=false,role="diagnostic marker, not actor",inputConversion="Godot X/Y/-Z to source X/Y/Z",wholeScenePhysicsVerified=false}));
