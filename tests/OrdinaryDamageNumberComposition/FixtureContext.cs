using Godot;
using Jianxia2.Shared.ConfiguredWorld;
// Explicit outer transport/scene/UI adapters. Unused network writes throw; no authentication is simulated.
namespace Jianxia2.Shared
{
 public sealed record Packet(ushort Opcode,byte[] Payload);
 public static class WireJson{public static byte[] Encode<T>(T value)=>throw new NotSupportedException("network serialization outside composition");}
}
namespace Jianxia2.Client.Networking
{
 public sealed class GameConnection
 {
  internal bool Connected=true;internal int ReceiveGeneration=1;
  public enum BinaryWriteOutcome{SocketWriteCompleted}
  internal (bool CanDrain,int Generation) CaptureReceiveLease()=>(Connected,ReceiveGeneration);
  internal bool IsReceiveGeneration(int value)=>value==ReceiveGeneration;
  internal Task SendPacketObservedAsync(Jianxia2.Shared.Packet p,CancellationToken c,Action<BinaryWriteOutcome> callback)=>throw new NotSupportedException("no network writes permitted");
 }
}
namespace Jianxia2.Client.World
{
 public partial class ActorView:Node3D
 {
  internal bool Dead;internal void UpdateState(Vector3 at,bool moving,bool dead,bool snap){Position=at;Dead=dead;}
 }
}
namespace Jianxia2.Client.Business
{
 using Jianxia2.Client.World;using Jianxia2.Client.Networking;using Jianxia2.Client.UI;using System.Reflection;
 internal static class NewConfiguredWorldClientInputs{internal static bool IsRecoverable(Exception e)=>false;}
 public partial class NewConfiguredWorldMain:Node
 {
  private sealed class Options{internal bool ManualLevelEnabled=true,All31CombatEnabled=true,FieldAiEnabled=false;}
  private sealed class Map{internal Vector3 RenderConfiguredActorPosition(double x,double z)=>new((float)x,0,(float)z);}
  private sealed class Ui
  {
   readonly Action<string> trace;readonly string name;internal Ui(string n,Action<string> t){name=n;trace=t;}
   internal void Invalidate(bool x=false)=>trace(name+".Invalidate");internal void Cancel(bool x)=>trace(name+".Cancel");internal void Close()=>trace(name+".Close");
  }
  private sealed class Presentation
  {
   internal bool ApplyOrdinaryAttackCue(int g,NewOrdinaryPlayerLifeState s,NewOrdinaryPlayerDamageProof p)=>false;
   internal ActorView? ResolveCombatNumberTarget(long epoch,uint id)=>throw new NotSupportedException("outgoing target resolution not exercised");
  }
  private sealed class FieldHealth{internal NewPlayerHealthState? State=null;}
  private sealed class Combat{internal Dictionary<uint,NewConfiguredCombatHealthRow> Published=new();internal string InstanceId="";internal long PublishedRevision=0;}
  private readonly GameConnection connection=new();private readonly Options options=new();private int generation=1;
  private bool ready=true,exiting=false,gracefulExitStarted=false,combatJoined=true,travelSent=false,PlayerHealthEnabled=false;
  private NewConfiguredWorldPosition? position;private long mountedEpoch=1;private string? pendingPortal="fixture";private (double X,double Z)? queuedMove=(1,1);private long? commandRevision=1;
  private Node3D? world;private ActorView? hero;private readonly Map map=new();private readonly Presentation presentation=new();private readonly FieldHealth playerHealth=new();private readonly Combat combatClient=new();
  private readonly NewAll31CombatClientState all31Client=new();private NewAll31ClientScope? all31Scope;private NewAll31ClientMapRegistry? all31MapRegistry;
  private readonly Ui defaultGenericView,defaultKillView,defaultGuide1206View,worldMap,manualLevel,guide1203,questClient,quest1202;
  internal readonly List<string> RetirementCalls=new();private double FieldAiNow=>Time.GetTicksMsec();
  public NewConfiguredWorldMain()
  {defaultGenericView=new("generic",RetirementCalls.Add);defaultKillView=new("kill",RetirementCalls.Add);defaultGuide1206View=new("guide1206",RetirementCalls.Add);worldMap=new("worldMap",RetirementCalls.Add);manualLevel=new("manual",RetirementCalls.Add);guide1203=new("guide1203",RetirementCalls.Add);questClient=new("quest",RetirementCalls.Add);quest1202=new("quest1202",RetirementCalls.Add);}
  private void RetireOrdinaryWarningSession()=>RetirementCalls.Add("warning-session");private void RetireOrdinaryWarning()=>RetirementCalls.Add("warning");
  private void RetireOrdinaryPlayerLifeView(){}private void RefreshOrdinaryPlayerLifeView(){}
  private void CancelClickAttack()=>RetirementCalls.Add("click");private void RetireInventory()=>RetirementCalls.Add("inventory");private void RetireTaskTracker()=>RetirementCalls.Add("tracker");private void CancelNpcApproach()=>RetirementCalls.Add("npc");private void ClearBasicAttackSelection()=>RetirementCalls.Add("selection");private void CloseReadOnlyNpc()=>RetirementCalls.Add("readonly-npc");private void ClearFieldAiMap()=>RetirementCalls.Add("field");private void ClearAll31Motion()=>RetirementCalls.Add("motion");
  private bool BeginFieldManualTravel()=>throw new NotSupportedException();private void Fail(string text)=>throw new InvalidOperationException(text);
  private IDisposable TrackGracefulBusinessCallback()=>throw new NotSupportedException();private bool RejectGracefulBusinessEntry()=>throw new NotSupportedException();private void RecordGracefulApplicationFault(string text)=>throw new NotSupportedException();
  internal void Setup(NewAll31ClientMapRegistry registry,Node3D attachedWorld,ActorView attachedHero,string instance)
  {
   world=attachedWorld;hero=attachedHero;all31MapRegistry=registry;position=new(registry.MapId,(int)registry.RuntimeMapId,1,1,0,0);all31Scope=new(1,registry.MapId,registry.RuntimeMapId,1,1,instance);
   all31Client.Bind(all31Scope,registry,registry.Candidates.Keys.Select(id=>new NewAll31InitialLife(id,1,true)));
   ordinaryLifeCharacter="fixture-character";ordinaryLifeServerGeneration=17;ordinaryLifeAckEpoch=1;ordinaryLifeAckCount=1;ordinaryLifeAckPages.Add(0);
   ordinaryLife.Join(1,connection,1,new(ordinaryLifeCharacter,17,registry.MapId,(int)registry.RuntimeMapId,1,instance),1);
  }
  internal NewAll31CombatClientState Monsters=>all31Client;internal NewAll31ClientScope MonsterOwner=>all31Scope!;
  internal NewOrdinaryPlayerLifeState? Life=>ordinaryLife.State;
  internal void Accept(NewOrdinaryPlayerLifeMessage message)=>AcceptOrdinaryPlayerLife(message);
  internal bool CanAct=>ordinaryLife.CanAct;
  internal void DetachHeroReference()=>hero=null;internal void RestoreHeroReference(ActorView value)=>hero=value;
  internal void RetireConnection(){generation++;connection.ReceiveGeneration++;}
  internal bool DeathCommandsRetired=>pendingPortal is null&&queuedMove is null&&commandRevision is null&&!travelSent;
  internal NewConfiguredCombatNumberQueue? NumberQueue=>combatNumbers is null?null:(NewConfiguredCombatNumberQueue)typeof(NewConfiguredCombatNumbers).GetField("queue",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(combatNumbers)!;
  internal Label[] NumberLabels=>combatNumbers is null?Array.Empty<Label>():combatNumbers.GetChildren().OfType<CanvasLayer>().SelectMany(n=>n.GetChildren().OfType<Label>()).ToArray();
  internal string DescribeNumbers()=>System.Text.Json.JsonSerializer.Serialize(new{
   frame=Engine.GetProcessFrames(),ticks=Time.GetTicksMsec(),viewport=GetViewport().GetVisibleRect().ToString(),camera=GetViewport().GetCamera3D()?.GetInstanceId(),
   hero=hero is null?"null":!GodotObject.IsInstanceValid(hero)?"invalid":$"tree={hero.IsInsideTree()}; queued={hero.IsQueuedForDeletion()}; point={hero.GlobalPosition}",
   projected=hero is not null&&GodotObject.IsInstanceValid(hero)&&GetViewport().GetCamera3D() is{} c?c.UnprojectPosition(hero.GlobalPosition).ToString():"unavailable",
   node=combatNumbers is null?"null":$"tree={combatNumbers.IsInsideTree()}; processing={combatNumbers.IsProcessing()}; mode={combatNumbers.ProcessMode}; tick={typeof(NewConfiguredCombatNumbers).GetField("lastTick",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(combatNumbers)}",
   fonts=SourceFonts.CachedFontCount,
   queue=NumberQueue?.Entries.Select(e=>new{e.Style.Text,e.Age,e.Scheduled,e.Visible,current=e.Current(),e.X,e.Y}).ToArray(),
   labels=NumberLabels.Select(l=>new{l.Text,l.Visible,tree=l.IsInsideTree(),rect=l.GetGlobalRect().ToString(),size=l.Size.ToString()}).ToArray()});
  internal void ClearNumbers()=>ClearCombatNumbers();
 }
}
