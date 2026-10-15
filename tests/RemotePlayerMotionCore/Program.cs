using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
int checks=0;
void Check(bool pass,string text){if(!pass)throw new Exception(text);checks++;}
bool Near(float a,float b)=>MathF.Abs(a-b)<0.00001f;
RemoteNetworkTransform Net(float speed=2,float y=0,Vector3f? position=null)=>new(default,position??default,new(12,90,34),speed,y,4,3,false,true,[new(99,99,99)]);
try{_ = new RecoveredRemotePlayerMotion(null!);throw new Exception("accepted absent provider");}catch(ArgumentNullException){checks++;}
var e=new ScriptedEnvironment();var core=new RecoveredRemotePlayerMotion(e);
Check(core.State.PredictionSeconds==8&&core.State.LastPacketSeconds==0,"Awake overwrites constructor3 with8");
e.Now=.5f;core.PredictMove(Net(),true);
Check(core.State.SmoothPosition==new Vector3f(16,0,0)&&Near(core.State.PredictionSeconds,7.98f)&&core.State.LastPacketSeconds==0,"target uses OLD prediction then valid interval reduces without lastPack write");
Check(e.Calls.SequenceEqual(new[]{"forward:90","run"}),"outer enterState and yaw only; ignored inner data no side effects");
e.Now=.75f;core.PredictMove(Net(),false);
Check(Near(core.State.SmoothPosition.X,15.96f)&&Near(core.State.PredictionSeconds,7.96f)&&core.State.LastPacketSeconds==0,"second valid packet still relative to old lastPack");
e.Now=1.1f;core.PredictMove(Net(),false);
Check(core.State.LastPacketSeconds==1.1f&&Near(core.State.PredictionSeconds,7.96f),"outside interval resets lastPack only");
e.Now=1.2f;core.PredictMove(Net(position:new(4,0,0)),false);
Check(e.Position==new Vector3f(4,0,0)&&e.Calls.Contains("transform"),"greater3 correction uses direct transform");
e.Calls.Clear();e.Corrected=new(4,7,0);core.PredictMove(Net(0),true);
Check(e.Calls.SequenceEqual(new[]{"set:True","stand"})&&e.Position==e.Corrected&&core.State.Speed==0&&!core.State.InSmooth,"zero52 invokes real SetPosition and stops");
// Explicit scripted physics replies test dataflow, not flat-world production physics.
e=new();core=new(e);core.PredictMove(Net(),false);e.Calls.Clear();e.Delta=.1f;
e.Moved=new(.2f,3,0);e.Hit=new(.2f,2,0);e.Corrected=new(.3f,1,0);core.Update();
Check(e.Calls.SequenceEqual(new[]{"run","transform","move","ray:0.3","set:True","direction"}),"Update original collision/ray/SetPosition/orientation order");
Check(e.MoveStart==new Vector3f(0,.1f,0)&&e.RayOrigin==e.Moved&&e.SetArgument==e.Hit&&e.Position==e.Corrected,"each mandatory provider result feeds next original step");
Check(Near(e.Displacement.X,16f/8.2f*.1f)&&e.Displacement.Y==0&&Near(core.State.MoveMaxSeconds,8.1f),"float speed denominator and decrement");
Check(core.State.Speed>0&&e.Direction==new Vector3f(1,0,0),"post-physics position determines continuing approach");
// Collision result moving away must stop, with no fabricated acceptable ground.
e.Calls.Clear();e.Corrected=new(-1,0,0);core.Update();
Check(core.State.Speed==0&&e.Calls.Contains("stand"),"nonimproving actual position stops");
e=new();core=new(e);core.PredictMove(Net(),false);e.Conditions=e.Conditions with{Casting=true,SpellPrototypeFound=false};e.Calls.Clear();core.Update();
Check(e.Calls.Count==0&&core.State.InSmooth,"unknown casting prototype blocks update before smooth consumption");
e.Conditions=e.Conditions with{SpellPrototypeFound=true,CastMovable=true,Mounted=true};e.Calls.Clear();core.PredictMove(Net(),true);
Check(e.Calls.SequenceEqual(new[]{"forward:90","mount-run"}),"movable casting suppresses outer enterState and drives mounted animation");
e.Conditions=e.Conditions with{OutOfMove=true,AutoPlayer=true,Stall=true};e.Calls.Clear();core.Update();
Check(core.State.Speed==0&&!core.State.InSmooth&&e.Calls.Count==0,"AutoPlayer stall StopMove avoids stand");
e.Conditions=e.Conditions with{OutOfMove=false,HasSpell=true,Combo=true,MountCastable=true,MountNecessary=true};e.Calls.Clear();e.Corrected=new(3,8,4);core.NetEndMove(new(3,0,4),180,true);
Check(e.Calls.SequenceEqual(new[]{"mount-stand","stand","set:True","yaw:180"})&&e.Position==e.Corrected,"53 combo/mount then ground-set then immediate yaw");
Check(core.State.Speed==0&&!core.State.InSmooth,"53 stops only remote core");
e=new();e.Conditions=e.Conditions with{OnGround=false};core=new(e);core.PredictMove(Net(0,2),false);e.Calls.Clear();e.Delta=.25f;e.Corrected=new(0,1,0);core.Update();
// Original smooth target has zero distance, so speed==0 returns before vertical Move.
Check(e.Calls.Count==0&&core.GetYSpeed()==2,"vertical-only zero-distance follows original zero-speed early return");
e=new();core=new(e);for(int i=0;i<500;i++){e.Now=.5f;core.PredictMove(Net(),false);}
Check(core.State.PredictionSeconds>=.2f&&core.State.PredictionSeconds<=.52f&&core.State.LastPacketSeconds==0,"repeated valid time adapts around interval without rewriting lastPack");
Console.WriteLine($"PASS {checks} recovered RemotePlayer pure-state/provider-order checks; scripted physics only, no engine integration.");
sealed class ScriptedEnvironment:IRemotePlayerMotionEnvironment
{
 public Vector3f Position{get;private set;}
 public float Now,Delta=.1f;
 public float RealtimeSinceStartupSeconds=>Now;
 public float RealDeltaTimeSeconds=>Delta;
 public RemoteMotionConditions Conditions=new(false,false,false,false,false,false,false,false,false,false,false,false,true);
 public RemoteMotionConditions ReadConditions()=>Conditions;
 public readonly List<string> Calls=[];
 public Vector3f Moved,Hit,Corrected,Displacement,MoveStart,RayOrigin,SetArgument,Direction;
 public Vector3f ForwardFromYaw(float y){Calls.Add("forward:"+y);return new(1,0,0);}
 public void SetTransformPosition(Vector3f p){Calls.Add("transform");Position=p;}
 public Vector3f GetCharacterControllerMove(Vector3f d){Calls.Add("move");Displacement=d;MoveStart=Position;return Moved;}
 public bool RaycastWalkableDown(Vector3f p,float distance,out Vector3f hit){Calls.Add("ray:"+distance);RayOrigin=p;hit=Hit;return true;}
 public void SetPlayerPosition(Vector3f p,bool physics){Calls.Add("set:"+physics);SetArgument=p;Position=Corrected;}
 public void SetDirectionYawImmediate(float y)=>Calls.Add("yaw:"+y);
 public void SetDirectionForwardImmediate(Vector3f d){Calls.Add("direction");Direction=d;}
 public void EnterRun()=>Calls.Add("run");public void EnterStand()=>Calls.Add("stand");
 public void PlayMountRun()=>Calls.Add("mount-run");public void PlayMountStand()=>Calls.Add("mount-stand");
}
