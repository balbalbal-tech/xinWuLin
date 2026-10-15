using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
if(args.Length!=1)throw new ArgumentException("actual source asset directory");
int count=0;void Check(bool value,string label){if(!value)throw new Exception(label);count++;}
var c=SourcePlayerPhysicsConfiguration.Load(args[0]);
Check(c.Controller.Height==.1f&&c.Controller.Radius==.2f,"actual controller dimensions, no diameter normalization");
Check(c.Controller.Center==default(Vector3f)&&c.Controller.MinimumMoveDistance==0,"actual center/minimum");
Check(c.Controller.SlopeLimit==45&&c.Controller.StepOffset==.3f&&c.Controller.SkinWidth==.08f,"actual slope/step/skin");
Check(c.Controller.Enabled&&!c.Controller.IsTrigger,"serialized controller flags");
Check(c.Trigger.Height==1&&c.Trigger.Radius==.2f&&c.Trigger.Center==new Vector3f(0,.5f,0)&&c.Trigger.Direction==1,"separate water trigger shape");
Check(c.Trigger.Enabled&&c.Trigger.IsTrigger&&c.PlayerTag=="Player","actual tagged trigger");
Check(c.PrefabLayer==14&&c.PlayerLayer==15&&c.HeroLayer==18&&c.WaterLayer==27,"preserve prefab layer versus runtime override");
Check(c.WalkableMask==(1|(1<<28))&&c.GroundMask==(1|(1<<21)),"original two rays have distinct actual masks");
Check(c.QueriesHitTriggers&&!c.QueriesHitBackfaces,"actual query settings");
Check(c.LayersCollide(15,28)&&c.LayersCollide(18,27)&&c.LayersCollide(31,31),"actual all-enabled serialized matrix");
try{c.LayersCollide(32,0);throw new Exception("accepted outside matrix");}catch(ArgumentOutOfRangeException){count++;}
try{SourcePlayerPhysicsConfiguration.Load(Path.Combine(args[0],"missing"));throw new Exception("defaulted absent asset");}catch(DirectoryNotFoundException){count++;}
Console.WriteLine($"PASS {count} actual pinned source physics configuration checks; no controller simulation.");
