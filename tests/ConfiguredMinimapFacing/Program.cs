using Jianxia2.Client.UI;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception("FAIL "+name);checks++;}
foreach(float? invalid in new float?[]{null,float.NaN,float.PositiveInfinity,float.NegativeInfinity})
 Check(!ConfiguredMinimapFacing.TryProject(invalid,out var empty)&&empty==0,"unknown heading hidden, no retained value");
foreach(var (yaw,expected) in new[]{(0f,0f),(MathF.PI/2,-MathF.PI/2),(-MathF.PI/2,MathF.PI/2)})
 Check(ConfiguredMinimapFacing.TryProject(yaw,out var angle)&&Math.Abs(angle-expected)<1e-6,"source +Z up and rendered yaw reflection");
for(int i=-1000;i<=1000;i++)
{
 float yaw=i*.125f;
 Check(ConfiguredMinimapFacing.TryProject(yaw,out var angle)&&float.IsFinite(angle)&&Math.Abs(angle)<=MathF.PI,"finite bounded projection");
 Check(Math.Abs(Math.Sin(angle)-Math.Sin(-yaw))<2e-7&&Math.Abs(Math.Cos(angle)-Math.Cos(-yaw))<2e-7,"preserve reflected visual orientation across full turns");
}
foreach(float extreme in new[]{float.MaxValue,float.MinValue,float.Epsilon,-float.Epsilon,MathF.PI,-MathF.PI})
 Check(ConfiguredMinimapFacing.TryProject(extreme,out var angle)&&float.IsFinite(angle)&&Math.Abs(angle)<=MathF.PI,"finite extreme remains display-bounded");
Check(ConfiguredMinimapFacing.TryProject(1,out _),"known observation visible");
Check(!ConfiguredMinimapFacing.TryProject(null,out _),"following unknown observation hides previous direction");
Check(ConfiguredMinimapFacing.TryProject(-1,out var fresh)&&fresh==1,"new valid observation uses fresh heading");
Console.WriteLine($"PASS TOTAL {checks} CONFIGURED_MINIMAP_FACING; pure display projection only");
