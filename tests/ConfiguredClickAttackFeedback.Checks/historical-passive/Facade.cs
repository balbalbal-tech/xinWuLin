// External facade / Godot-named and DTO doubles. No engine, socket, renderer or real Main.
using System.Reflection;
using Jianxia2.Shared.ConfiguredWorld;
namespace Godot
{
 public class InputEvent {}
 public class InputEventMouseButton:InputEvent {public bool Pressed{get;set;}}
 public class InputEventScreenTouch:InputEvent {public bool Pressed{get;set;}}
 public class InputEventKey:InputEvent {public bool Pressed{get;set;}public bool Echo{get;set;}}
 public class Label
 {
  private string text="";
  public Action? NextWrite;public int Writes;
  public string Text {get=>text;set{text=value;Writes++;var action=NextWrite;NextWrite=null;action?.Invoke();}}
 }
}
namespace Jianxia2.Shared.ConfiguredWorld
{
 public sealed record NewConfiguredAll31HealthRow(uint EntityId,long Generation,string LifeId,long TargetRevision,int Hp);
 public sealed record NewConfiguredAll31Attack(int Version,long RequestSequence,uint MapId,long MapEpoch,long WorldRevision,uint EntityId,long Generation,long TargetRevision,long? RuntimePoseRevision=null);
 public sealed record NewConfiguredAll31AttackResult(int Version,long RequestSequence,uint MapId,long MapEpoch,long WorldRevision,string CombatInstanceId,string Code);
}
namespace Jianxia2.Client.Business
{
 public partial class NewConfiguredWorldMain
 {
  // Matches production concrete field declaration; the rest is an explicit external facade.
  private HeaderStatusLabel status=new();
  private partial class HeaderStatusLabel:Godot.Label {}
  private sealed class Transport
  {internal bool Connected=true;internal int ReceiveGeneration=1;internal (bool CanDrain,int Generation) CaptureReceiveLease()=>(true,ReceiveGeneration);}
  private sealed class Position {internal uint ClientMapId=1;internal long MapEpoch=1,Revision=1;internal double X=0,Z=0;}
  private sealed class Options {internal bool All31CombatEnabled=true,FieldAiV4Enabled=false,FieldAiV3Enabled=false,FieldAiV2Enabled=false;}
  private sealed class Client
  {internal string InstanceId=new('a',32);internal bool HasPublished=true,Ready=false;internal Dictionary<uint,NewConfiguredAll31HealthRow> Published=new();}
  private sealed record Spawn(double X,double Z);
  private sealed class Registry
  {internal Dictionary<uint,Spawn> ReadOnly=new(),Candidates=new();internal string ReadOnlyReason(uint entity)=>"read-only";}
  private sealed class Map
  {
   internal bool UsesExperimentalPointRoad=false;
   internal bool IsNativeOrdinarySegment(double a,double b,double c,double d)=>false;
   internal bool TryConfiguredClickAttackPath(Position p,double a,double b,out double x,out double z){x=z=0;throw new Exception("unexpected path");}
  }
  private sealed class View {internal uint Selected;internal void SelectNewCombatTarget(uint entity)=>Selected=entity;}
  private sealed class Npc {internal object? Pending=null;}
  private sealed class Ai
  {
   internal bool TryPosition(int generation,object scope,uint entity,long life,long revision,long now,out double x,out double z){x=z=0;return false;}
   internal bool TryPosition(object scope,uint entity,long life,long revision,long now,out double x,out double z){x=z=0;return false;}
  }
  private Transport connection=new();private int generation=1;
  private Position? position=new();private Options? options=new();private Map? map=new();private View? presentation=new();
  private Client all31Client=new();private Registry? all31MapRegistry=new();private Npc npcClient=new();
  private bool exiting=false,ready=true,TalkFamilyWorldAdmitted=true,PlayerHealthAllowsAction=true,PlayerHealthHeroDead=false;
  private bool travelSent=false,BasicAttackModalOpen=false,BasicAttackTextFocused=false,ordinaryPoseNegotiated=false;
  private string? pendingPortal=null;private long mountedEpoch=1,commandEpoch=1;private long? commandRevision=null;private (double X,double Z)? queuedMove=null;
  private object? CurrentFieldAiV4Scope=null,CurrentFieldAiV3Scope=null,CurrentFieldAiV2Scope=null,CurrentFieldAiScope=null;
  private Ai fieldAiV4=new(),fieldAiV3=new(),fieldAiV2=new(),fieldAi=new();private long FieldAiNow=>0;
  internal int AttackCalls,MoveCalls;
  private void CancelNpcApproach(){}private void ClearBasicAttackSelection(){}private void CloseNpc(){}
  private bool RememberClickedTargetBeforeApproach(uint entity,long life,NewClickAttackOwner owner)=>true;
  private bool RuntimeAttackPose(uint entity,out long? revision){revision=null;return false;}
  private bool OrdinaryClickAttackPosition(uint entity,NewConfiguredAll31HealthRow life,out double x,out double z){x=z=0;return false;}
  private void AttackAll31Monster(uint entity){AttackCalls++;throw new Exception("unexpected attack");}
  private void FlushMove(){MoveCalls++;throw new Exception("unexpected move");}
  internal NewConfiguredWorldMain()
  {
   foreach(uint entity in new uint[]{17,18}){all31Client.Published.Add(entity,new(entity,1,$"{all31Client.InstanceId}:{entity}:1",1,100));all31MapRegistry!.Candidates.Add(entity,new(10,10));}
  }
  internal string Notice=>status.Text;
  internal int NoticeWrites=>((Godot.Label)status).Writes;
  internal bool Active=>clickAttack.Active;
  internal uint Entity=>clickAttack.EntityId;
  internal bool Clean=>!clickAttack.Active&&clickAttackGoal is null&&clickAttackIssuedRequest is null&&clickAttackIssuedOwner is null;
  internal bool NoDispatch=>AttackCalls==0&&MoveCalls==0;
  internal void Request(uint entity=17)=>RequestClickAttack(entity);
  internal void Tick()=>TickClickAttack();
  internal void Expire()=>typeof(NewConfiguredClickAttackIntent).GetField("started",BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(clickAttack,ClickAttackNow-31000);
  internal void RemoveLife()=>all31Client.Published.Remove(clickAttack.EntityId);
  internal void KillLife(){var row=all31Client.Published[clickAttack.EntityId];all31Client.Published[row.EntityId]=row with{Hp=0};}
  internal void ReplaceLife(){var row=all31Client.Published[clickAttack.EntityId];all31Client.Published[row.EntityId]=row with{Generation=2};}
  internal void RetireReceive()=>connection.ReceiveGeneration++;
  internal void RetireGeneration()=>generation++;
  internal void DenyAdmission()=>ready=false;
  internal void WriteNotice(string text)=>status.Text=text;
  internal void ReplaceLabel(string text)=>status=new HeaderStatusLabel{Text=text};
  internal void OnNextLabelWrite(Action callback)=>((Godot.Label)status).NextWrite=callback;
  internal void ReplaceIntentWithoutNotice()=>clickAttack.Begin(ClickAttackOwner!,17,1,ClickAttackNow);
  internal void SeedPending()
  {var request=new NewConfiguredAll31Attack(1,7,1,1,1,Entity,1,1);ObserveClickAttackIssued(request);clickAttackGoal=(10,10);}
  internal void AcceptOldResult()=>ObserveClickAttackResult(new(1,7,1,1,1,all31Client.InstanceId,"Committed"));
  internal void WaitForHealth(){all31Client.Ready=true;SeedPending();}
 }
 internal static class NewConfiguredNearestAttack {internal const double Range=.5;}
}
