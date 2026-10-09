using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using System.Diagnostics;
using System.Text.Json;
namespace Jianxia2.Client.QA;
public partial class MovementTcpCadenceProbe:Node3D
{
 private readonly GameConnection _connection=new();
 private readonly List<Packet> _replies=[];
 private readonly List<object> _samples=[],_frames=[];
 private readonly Stopwatch _clock=Stopwatch.StartNew();
 private AnimationPlayer? _animation;
 private ActorView? _actor; private AdventureMovementState? _state;
 private Camera3D? _camera;private bool _record;private string _out="";
 private Vector3 _last;private double _begin;private int _zeros,_movingFrames,_idleFrames;
 public override async void _Ready(){try{
  ProcessPriority=100;_out=OS.GetEnvironment("MOVEMENT_TCP_OUTPUT");Directory.CreateDirectory(_out);
  var pump=new MovementTcpPump{Drain=Drain,ProcessPriority=-100};AddChild(pump);
  int port=int.Parse(OS.GetEnvironment("MOVEMENT_TCP_PORT"));if(!await _connection.ConnectAsync("127.0.0.1",port))throw new Exception("connection failed");
  string username="motion"+Guid.NewGuid().ToString("N")[..12],password=Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24));
  var auth=(await Request(Op.AuthRegister,new AuthRequest{Username=username,Password=password},Op.AuthResult)).Json<AuthResult>();if(!auth.Success)throw new Exception("register "+auth.Error);
  var catalogue=(await Request(AdventureOp.CreationCatalogRequest,new EmptyRequest(),AdventureOp.CreationCatalog)).Json<AdventureCreationCatalog>();
  var created=(await Request(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="移动"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=catalogue.PolicyId,PolicyVersion=catalogue.PolicyVersion},AdventureOp.CreateResult)).Json<AdventureCreateResult>();
  if(!created.Accepted)throw new Exception("create "+created.Code);
  var selected=(await Request(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId},Op.Result)).Json<ActionResult>();if(!selected.Success)throw new Exception("select "+selected.Error);
  var world=(await Request(AdventureOp.WorldRequest,new EmptyRequest(),AdventureOp.World)).Json<AdventureWorldState>();
  var initial=(await Request(AdventureMovementOp.StateRequest,new EmptyRequest(),AdventureMovementOp.Reply)).Json<AdventureMovementReply>();_state=initial.State??throw new Exception("movement state missing");
  _actor=new ActorView();AddChild(_actor);_actor.Initialize(created.CharacterId,"TCP", "res://assets/characters/player_unity_1011.gltf",Colors.White,true);_actor.ConfigureSnapshotMotion((float)_state.Speed);_actor.UpdateState(Render(_state.Position),false,false,true);_last=_actor.Position;_animation=FindAnimation(_actor);
  _camera=new Camera3D{ProcessPriority=100,Projection=Camera3D.ProjectionType.Orthogonal,RotationDegrees=new(-90,0,0)};AddChild(_camera);
  var target=world.Npcs.First(n=>n.Key=="weapons").Position;
  _begin=_clock.Elapsed.TotalSeconds;_record=true;
  var moved=(await Request(AdventureMovementOp.Move,new AdventureMoveRequest{CharacterId=_state.CharacterId,CharacterGeneration=_state.CharacterGeneration,Session=_state.Session,PolicyId=_state.PolicyId,PolicyVersion=_state.PolicyVersion,Sequence=1,TargetX=target.X,TargetZ=target.Z},AdventureMovementOp.Reply)).Json<AdventureMovementReply>();if(!moved.Accepted)throw new Exception("move "+moved.Code);
  await Seconds(8);
  var stopped=(await Request(AdventureMovementOp.Stop,new AdventureStopRequest{CharacterId=_state.CharacterId,CharacterGeneration=_state.CharacterGeneration,Session=_state.Session,PolicyId=_state.PolicyId,PolicyVersion=_state.PolicyVersion,Sequence=2},AdventureMovementOp.Reply)).Json<AdventureMovementReply>();if(!stopped.Accepted)throw new Exception("stop "+stopped.Code);
  await Seconds(.7);_record=false;
  bool settled=_actor.Position.DistanceTo(Render(_state.Position))<.001f&&_actor.CurrentClip=="idle";
  File.WriteAllText(Path.Combine(_out,"tcp-cadence.json"),JsonSerializer.Serialize(new{passed=settled,transport="production GameConnection + production BusinessServer real loopback TCP; newly registered and created ordinary character; real monotonic scheduler; no injected server points",headless=true,samples=_samples,frames=_frames,movingFrames=_movingFrames,zeroDisplacementWhileServerMoving=_zeros,idleFramesWhileServerMoving=_idleFrames,settled},new JsonSerializerOptions{WriteIndented=true}));
  GD.Print($"MOVEMENT_TCP_CADENCE movingFrames={_movingFrames} zeroFrames={_zeros} idleFrames={_idleFrames} settled={settled}");_connection.Dispose();GetTree().Quit(settled?0:1);
 }catch(Exception e){GD.PushError(e.ToString());if(_out.Length>0)File.WriteAllText(Path.Combine(_out,"failure.txt"),e.ToString());_connection.Dispose();GetTree().Quit(1);}}
 private static AnimationPlayer? FindAnimation(Node n){if(n is AnimationPlayer a)return a;foreach(Node c in n.GetChildren()){var found=FindAnimation(c);if(found is not null)return found;}return null;}
 private static Vector3 Render(Vec3 p)=>new(p.X,p.Y,-p.Z);
 private void Drain(){while(_connection.Incoming.TryDequeue(out var p)){
  _replies.Add(p);
  if(p.Opcode is AdventureMovementOp.Reply or AdventureMovementOp.Changed){var reply=p.Json<AdventureMovementReply>();if(reply.State is{} s){_state=s;_actor?.UpdateState(Render(s.Position),s.Moving,false);if(_record)_samples.Add(new{time=_clock.Elapsed.TotalSeconds-_begin,opcode=p.Opcode,s.PositionRevision,s.Position,s.Moving,s.Speed,s.Code});}}
 }}
 public override void _Process(double delta){if(_actor is null||_camera is null)return;_camera.Position=_actor.Position+new Vector3(0,14.001f,0);if(!_record)return;double time=_clock.Elapsed.TotalSeconds-_begin;float distance=_actor.Position.DistanceTo(_last);if(time>.6&&time<7.8&&_state?.Moving==true){_movingFrames++;if(distance<1e-6)_zeros++;if(_actor.CurrentClip=="idle")_idleFrames++;}_frames.Add(new{time,delta,x=_actor.Position.X,z=_actor.Position.Z,distance,clip=_actor.CurrentClip,sourceClip=_animation?.CurrentAnimation.ToString(),animationTime=_animation?.CurrentAnimationPosition,networkMoving=_state?.Moving,cameraX=_camera.Position.X,cameraZ=_camera.Position.Z});_last=_actor.Position;}
 private async Task<Packet> Request<T>(ushort opcode,T value,ushort response) where T:Versioned{
  string id=Guid.NewGuid().ToString("N");await _connection.SendAsync(opcode,value with{RequestId=id});double end=_clock.Elapsed.TotalSeconds+20;
  while(_clock.Elapsed.TotalSeconds<end){var found=_replies.Find(p=>p.Opcode==response&&p.Json<Versioned>().RequestId==id);if(found is not null){_replies.Remove(found);return found;}await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}throw new TimeoutException("opcode "+opcode+" response "+response);
 }
 private async Task Seconds(double seconds){double end=_clock.Elapsed.TotalSeconds+seconds;while(_clock.Elapsed.TotalSeconds<end)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
}
public partial class MovementTcpPump:Node{public Action? Drain;public override void _Process(double delta)=>Drain?.Invoke();}
