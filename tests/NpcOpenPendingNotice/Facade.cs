global using System;
global using System.Linq;
global using System.Threading;
global using System.Threading.Tasks;
global using System.Collections.Generic;
global using Godot;
global using Jianxia2.Client.Networking;
global using Jianxia2.Shared.ConfiguredWorld;

// Explicit seams only. No Godot/native lifecycle, real transport, catalog or real NPC state.
namespace Godot
{
 public class GodotObject
 {
  public bool Invalid {get;set;}
  public bool Queued {get;set;}
  public static bool IsInstanceValid(GodotObject? value)=>value is not null&&!value.Invalid;
  public bool IsQueuedForDeletion()=>Queued;
 }
 public class Label:GodotObject
 {
  private string text="";
  public Action<string>? AfterSet {get;set;}
  public string Text {get=>text;set {text=value;var hook=AfterSet;AfterSet=null;hook?.Invoke(value);}}
 }
}
namespace Jianxia2.Client.Networking
{
 public sealed class GameConnection
 {
  public bool Connected {get;set;}=true;
  public int ReceiveGeneration {get;set;}=4;
  public int SendCount {get;private set;}
  public object? LastSent {get;private set;}
  public Func<ushort,object,Task>? SendHook {get;set;}
  public sealed record Lease(int Generation);
  public Lease CaptureReceiveLease()=>new(ReceiveGeneration);
  public bool IsReceiveGeneration(int value)=>value==ReceiveGeneration;
  public Task SendAsync<T>(ushort opcode,T value) where T:notnull
  {SendCount++;LastSent=value;return SendHook?.Invoke(opcode,value)??Task.CompletedTask;}
 }
}
namespace Jianxia2.Client.Business
{
 public partial class NewConfiguredWorldMain
 {
  private partial class HeaderStatusLabel:Label {}
  private sealed record Position(long MapEpoch,long Revision,uint ClientMapId);
  private sealed record Entity(uint EntityId,bool IsNpc,uint SourceId,uint PrototypeId);
  private sealed record EntityState(Entity Entity,bool Alive,long Generation);
  private sealed class ClientDouble
  {
   private long sequence;
   public NewConfiguredNpcReadRequest? Pending {get;set;}
   public Action? OpenHook {get;set;}
   public NewConfiguredNpcReadRequest Open(Position p,EntityState s)
   {
    OpenHook?.Invoke();
    return Pending=new(++sequence,p.MapEpoch,p.Revision,p.ClientMapId,s.Entity.EntityId,s.Entity.SourceId,s.Entity.PrototypeId,s.Generation);
   }
   public void Cancel()=>Pending=null;
  }
  private sealed class Options
  {
   public bool All31CombatEnabled {get;set;}
   public bool GuideEnabled {get;set;}
   public bool CombatEnabled {get;set;}
   public object? QuestPolicy {get;set;}
  }
  private readonly ClientDouble npcClient=new();
  private HeaderStatusLabel status=new();
  private GameConnection connection=new();
  private Position? position=new(9,3,1);
  private readonly List<EntityState> roster=[new(new(7,true,11,13),true,2)];
  private object? npcSource=new();
  private Options? options=new();
  private bool PlayerHealthAllowsAction=true,ready=true,travelSent=false,defaultGenericNegotiated=false,SourceTalkFamilyEnabled=false;
  private bool gracefulExitStarted=false,exiting=false;
  private int generation=6;
  private long? commandRevision=null;
  private object? pendingPortal=null,queuedMove=null;
  private int closeCalls=0;
  private void CloseNpc(){closeCalls++;npcClient.Cancel();}
 }
}
