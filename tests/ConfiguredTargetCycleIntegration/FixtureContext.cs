using Godot;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
// These objects supply the outer Main/transport/render-registration context, not authenticated game ownership.
namespace Jianxia2.Shared.ConfiguredWorld
{
 public sealed record NewConfiguredCombatHealthRow(uint EntityId);
 public sealed record NewConfiguredCombatAttack(uint EntityId);
 public sealed record NewConfiguredCombatResult;
}
namespace Jianxia2.Client.World
{
 public sealed record NewWorldCombatMotionScope(long Generation,long MapEpoch,string InstanceId);
 public partial class NewWorldSourceMotionPresentation:Node
 {
  public string Diagnostic=>"fixture-unused";
  public void Clear(){}public void Cancel(){}
  public void Bind(NewWorldCombatMotionScope s,object hero,Func<uint,object?> resolve)=>throw new NotSupportedException();
  public void AcceptedFullHealth(NewWorldCombatMotionScope s,long r,IReadOnlyCollection<NewConfiguredCombatHealthRow> rows)=>throw new NotSupportedException();
  public void Issued(NewWorldCombatMotionScope s,NewConfiguredCombatAttack q,NewConfiguredCombatHealthRow before,long r)=>throw new NotSupportedException();
  public void AcceptedResult(NewWorldCombatMotionScope s,NewConfiguredCombatResult r)=>throw new NotSupportedException();
 }
 public partial class ActorView:Node3D
 {
  private readonly Dictionary<ulong,MeshInstance3D> _sourceMeshes=new();
  public bool Dead;public string ModelPath="fixture";
  public bool HasConfiguredRetainedBody()=>throw new NotSupportedException("retained-model admission not tested");
  public bool ApplyNewConfiguredCombatHealth(long g,long r,int h,int m)=>throw new NotSupportedException("presentation health application not tested");
  public void AddFixtureMesh(){var m=new MeshInstance3D{Mesh=new BoxMesh{Size=Vector3.One}};AddChild(m);_sourceMeshes.Add(m.GetInstanceId(),m);}
 }
}
namespace Jianxia2.Client.Business.ConfiguredWorld
{
 using Jianxia2.Client.World;
 internal sealed record FixtureRow(uint EntityId,uint SourceId,uint PrototypeId,uint ModelId,uint ClientMapId,string Role,long Generation,bool Alive,bool CombatEnabled);
 internal sealed record FixtureMesh(bool IsFallback,string ModelPath);
 internal static class NewConfiguredPresentationPolicy
 {
  public const string WulaiModelPath="unused",StaticWoodstakeModelPath="unused";
  public static bool IsConfiguredRetainedBody(FixtureRow r)=>throw new NotSupportedException();
  public static bool IsConfiguredStaticWoodstake(FixtureRow r)=>throw new NotSupportedException();
 }
 public partial class NewConfiguredWorldPresentation:Node3D
 {
  private readonly Dictionary<uint,(FixtureRow Row,ActorView Actor,FixtureMesh Mesh)> _actors=new();
  internal long FixtureEpoch=1;public long Epoch=>FixtureEpoch;
  internal bool FixtureCurrent=true;public bool Current=>FixtureCurrent&&IsInsideTree()&&!IsQueuedForDeletion();
  internal uint Selection;internal void Seed(NewAll31ClientMapRegistry source,uint[] visible)
  {
   all31Registry=source;
   for(int i=0;i<visible.Length;i++){var row=source.Candidates[visible[i]];var a=new ActorView{Position=new Vector3((i-1)*3,0,0)};AddChild(a);a.AddFixtureMesh();_actors.Add(row.EntityId,(new(row.EntityId,row.SpawnId,row.PrototypeId,row.ModelId,row.MapId,row.Role,1,true,true),a,new(false,"fixture")));}
  }
  internal void SetLife(uint id,long g,bool alive){var v=_actors[id];_actors[id]=(v.Row with{Generation=g,Alive=alive},v.Actor,v.Mesh);}
  internal void HideAll(){foreach(var v in _actors.Values)v.Actor.Hide();}
  internal void ShowAll(){foreach(var v in _actors.Values)v.Actor.Show();}
  public void SelectNewCombatTarget(uint id)=>Selection=id;
  public object? ResolveNewWorldMotionTarget(long epoch,uint id)=>null;
 }
}
namespace Jianxia2.Client.Business
{
 using Jianxia2.Client.Business.ConfiguredWorld;
 public partial class NewConfiguredWorldMain:Node
 {
  private sealed class Connection{internal bool Connected=true;internal int Lease=1;internal (bool CanDrain,int Generation) CaptureReceiveLease()=>(Connected,Lease);}
  private sealed class Options{internal bool All31CombatEnabled=true,SourceMotionEnabled=false,All31MotionEnabled=false,FieldAiV2Enabled=false,FieldAiV3Enabled=false,FieldAiV4Enabled=false;}
  private sealed class Pane{internal bool IsOpen=false;}
  private sealed class NpcState{internal object? Pending=null;}
  private sealed class Hud{internal bool NavigationMenuOpen=false;internal bool TryDismissMenu(InputEvent input)=>false;}
  private sealed class Combat{internal Dictionary<uint,NewConfiguredCombatHealthRow> Published=new();internal string InstanceId="";internal long PublishedRevision=0;}
  private sealed class Navigation
  {
   internal bool UsesExperimentalPointRoad=false;
   internal bool IsNativeOrdinarySegment(double a,double b,double c,double d)=>throw new NotSupportedException("navigation not tested");
   internal bool TryConfiguredClickAttackPath(NewConfiguredWorldPosition p,double tx,double tz,out double x,out double z){x=z=0;throw new NotSupportedException("no movement should be requested");}
  }
  private sealed class Pose
  {
   internal bool TryPosition(params object[] args)=>throw new NotSupportedException();
   internal bool TryPosition(int g,object s,uint id,long life,long rev,long now,out double x,out double z){x=z=0;throw new NotSupportedException();}
   internal bool TryPosition(object s,uint id,long life,long rev,long now,out double x,out double z){x=z=0;throw new NotSupportedException();}
  }
  private readonly Connection connection=new();private int generation=1;private bool exiting=false,ready=true,combatJoined=false,travelSent=false,ordinaryPoseNegotiated=false;
  private readonly Options options=new();private NewConfiguredWorldPosition? position;private Navigation? map=new();private long mountedEpoch=1,commandEpoch=1;private long? commandRevision=null;private (double X,double Z)? queuedMove=null;private string? pendingPortal=null;
  private readonly NpcState npcClient=new();private readonly Hud sourceHud=new();private readonly Combat combatClient=new();private object? hero=null;
  private bool TalkFamilyWorldAdmitted=true,PlayerHealthAllowsAction=true,PlayerHealthHeroDead=false;
  private bool RecordedQuestJournalOpen=false,TrainingEquipmentOpen=false,CharacterOpen=false,InventoryOpen=false,GenericTalkOpen=false;
  private readonly Pane worldMap=new(),npcView=new(),questClient=new(),quest1202=new(),guide1203=new(),manualLevel=new();
  private readonly Pose fieldAi=new(),fieldAiV2=new(),fieldAiV3=new(),fieldAiV4=new();private object? CurrentFieldAiScope=>null;private object? CurrentFieldAiV2Scope=>null;private object? CurrentFieldAiV3Scope=>null;private object? CurrentFieldAiV4Scope=>null;private long FieldAiNow=>0;
  private readonly NewAll31CombatClientState all31Client=new();private NewAll31ClientScope? all31Scope;private NewAll31ClientMapRegistry? all31MapRegistry;
  private NewConfiguredWorldPresentation presentation=null!;private Camera3D? camera;private readonly Label status=new();
  public NewConfiguredWorldMain(){AddChild(status);}
  internal int AttackCalls,MoveCalls,NpcCancels,InputSeen;internal bool NpcNavigationActive=true;internal bool HoldPose=true;
  private void CloseNpc(){}private void RefreshSourceHud(){}private void CancelAll31Motion(){}private void ClearAll31Motion(){}
  private void CancelNpcApproach(){NpcCancels++;NpcNavigationActive=false;}
  private void ObserveNpcApproachInput(InputEvent e){} // outside test scope; production static audit confirms T is not its cancel key.
  private bool OrdinaryClickAttackPosition(uint id,NewConfiguredAll31HealthRow life,out double x,out double z){x=z=0;throw new NotSupportedException();}
  private bool RuntimeAttackPose(uint id,out long? revision){revision=null;return !HoldPose;}
  private void FlushMove(){MoveCalls++;throw new NotSupportedException("T must not request movement");}
  private void AttackAll31Monster(uint id){AttackCalls++;var q=all31Client.TryAttack(all31Scope!,id,position!.Revision,true);if(q is not null){RememberBasicAttackTarget(q);ObserveClickAttackIssued(q);}}
  public override void _UnhandledInput(InputEvent e)
  {InputSeen++;if(HandleCancelBasicAttackShortcut(e))return;if(HandleTargetCycleShortcut(e))return;if(HandleBasicAttackShortcut(e))return;}
  internal void Setup(NewAll31ClientMapRegistry registry,NewConfiguredWorldPresentation view,Camera3D eye)
  {all31MapRegistry=registry;presentation=view;camera=eye;position=new(registry.MapId,(int)registry.RuntimeMapId,1,1,0,0);all31Scope=new(1,registry.MapId,registry.RuntimeMapId,1,1,new string('a',32));Bind();}
  internal NewAll31ClientScope Scope=>all31Scope!;internal NewAll31CombatClientState State=>all31Client;
  internal NewAll31ClientMapRegistry Registry=>all31MapRegistry!;internal string Instance=>Scope.ExpectedInstanceId;
  internal void Bind()=>all31Client.Bind(Scope,Registry,Registry.Candidates.Keys.Select(id=>new NewAll31InitialLife(id,1,true)));
  internal void Click(uint id)=>RequestClickAttack(id);internal bool Active=>clickAttack.Active;
  internal uint Selected=>TryResolveBasicAttackTarget(out var id)?id:0;
  internal void SetModal(bool x)=>RecordedQuestJournalOpen=x;
  internal void SetDead(bool x)=>PlayerHealthHeroDead=x;
  internal void LoseOwner(){generation++;connection.Lease++;}
  internal void Tick()=>TickClickAttack();internal void Receipt(NewConfiguredAll31AttackResult r)=>ObserveClickAttackResult(r);
  internal void ResumeNpcNavigation()=>NpcNavigationActive=true;
  internal void BeginWithoutCapture(uint id)=>clickAttack.Begin(ClickAttackOwner!,id,1,ClickAttackNow);
  internal bool Remember(uint id,long life)=>RememberClickedTargetBeforeApproach(id,life,ClickAttackOwner!);
 }
}
