using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Container/transport/state fixture only; all Main gate expressions and caller methods
// are exact production extraction/candidate. No actual socket or server is started.
public partial class NewConfiguredWorldMain
{
 private sealed class Connection {internal bool Connected=true;internal int Receive=1;internal bool Drain=true;internal bool IsReceiveGeneration(int n)=>Receive==n;internal Lease CaptureReceiveLease()=>new(Receive,Drain);}
 private sealed record Lease(int Generation,bool CanDrain);
 private sealed record Options(bool OrdinaryLobbyEnabled,string? QuestPolicy);
 private sealed class Wire {internal bool EnteredWorld=true;}
 private sealed class Window {internal bool IsOpen=false;internal object? Pending=null;internal string? AuthenticatedCharacterId="character";}
 private sealed class AllClient {internal bool HasPublished=true,Ready=true;internal string InstanceId="instance";}
 private sealed record Scope(int ConnectionGeneration,uint MapId,long MapEpoch);
 private sealed class Life
 {
  internal bool CanAct=true,OwnerMatches=true;internal NewOrdinaryPlayerLifeState? State;
  internal bool Matches(int generation,object transport,int receive)=>OwnerMatches;
 }
 private bool gracefulExitStarted=false,exiting=false,ready=true,combatJoined=true,travelSent=false;
 private Options? options=new(true,"policy");private object? lobbyLease=new();private Connection connection=new();private object lobbyTransport;
 private int generation=1,lobbyGeneration=1,lobbyReceiveGeneration=1;private Wire? lobbyWire=new();private NewCharacterDirectoryRow? lobbyAdmittedCharacter;
 private string ordinaryLifeCharacter="character";private long guideServerGeneration=1,mountedEpoch=1,ordinaryLifeAckEpoch=1;
 private int ordinaryLifeAckCount=1;private HashSet<int> ordinaryLifeAckPages=[0];
 private bool PlayerHealthAllowsAction=true,defaultGenericNegotiated=true,DefaultGenericMutationUnknown=false;
 private bool RecordedQuestJournalOpen=false,TrainingEquipmentOpen=false,CharacterOpen=false,InventoryOpen=false,GenericTalkOpen=false;
 private object? commandRevision=null,queuedMove=null;
 private Window npcView=new(),manualLevel=new(),questClient=new(),quest1202=new(),guide1203=new(),npcClient=new();
 private Window? genericTalk=null,talkFamilyView=null,killTaskView=null;
 private Life ordinaryLife=new();private AllClient all31Client=new();private Scope? all31Scope=new(1,2,1);
 private NewConfiguredWorldPosition? position=new(2,1000002,1,1,50,50);
 private NewTalkFamilyBindingInput? defaultGenericBinding;
 private ConfiguredWorldMapView worldMap;private WorldMapCatalog? worldMapRuntimeCatalog;
 public int Cancels,Closes;private void CancelClickAttack()=>Cancels++;private void CloseNpc()=>Closes++;
 public NewConfiguredWorldMain(ConfiguredWorldMapView map,WorldMapCatalog catalog,NewTalkFamilyBindingInput binding,int career,CanvasLayer canvas)
 {
  worldMap=map;worldMapRuntimeCatalog=catalog;defaultGenericBinding=binding;lobbyTransport=connection;
  lobbyAdmittedCharacter=new("slot","character","fixture",career,"policy");
  ordinaryLife.State=new(new("character",1,2,1000002,1,"instance"),1,1,new string('a',64),1,1,100,100,"alive","");
  CreateFirstTaskSource(canvas);RefreshFirstTaskSource();
 }
 public void Present()=>RefreshFirstTaskSource();
 public bool InitialOwner=>CurrentFirstTaskSourceOwner() is not null;
 public bool OriginalClosedMapGates=>SourceHudVisible&&DefaultGenericContext?.CanInteract==true;
 public void Fault(string key)
 {
  switch(key)
  {
   case "transport":connection=new();break;case "receive":connection.Receive++;break;case "local":generation++;break;case "server":guideServerGeneration++;break;
   case "character":lobbyAdmittedCharacter=lobbyAdmittedCharacter! with{CharacterId="other"};break;case "career":lobbyAdmittedCharacter=lobbyAdmittedCharacter! with{Career=3};break;
   case "binding":defaultGenericBinding=null;break;case "catalog":worldMapRuntimeCatalog=new("replaced",worldMapRuntimeCatalog!.Maps,[],worldMapRuntimeCatalog.Npcs);break;
   case "map":position=position! with{ClientMapId=1};break;case "epoch":position=position! with{MapEpoch=2};break;
   case "life":ordinaryLife.State=ordinaryLife.State! with{LifeSequence=2};break;case "dead":ordinaryLife.CanAct=false;break;case "lifeowner":ordinaryLife.OwnerMatches=false;break;
   case "unknown":DefaultGenericMutationUnknown=true;break;case "move":queuedMove=new();break;case "command":commandRevision=new();break;case "travel":travelSent=true;break;case "ready":ready=false;break;
   case "journal":RecordedQuestJournalOpen=true;break;case "training":TrainingEquipmentOpen=true;break;case "character-ui":CharacterOpen=true;break;case "inventory":InventoryOpen=true;break;
   case "npc":npcView.IsOpen=true;break;case "npcpending":npcClient.Pending=new();break;case "manual":manualLevel.IsOpen=true;break;case "quest":questClient.IsOpen=true;break;
   case "quest1202":quest1202.IsOpen=true;break;case "guide":guide1203.IsOpen=true;break;case "talk":genericTalk=new(){IsOpen=true};break;case "family":talkFamilyView=new(){IsOpen=true};break;case "kill":killTaskView=new(){IsOpen=true};break;
   case "published":all31Client.HasPublished=false;break;case "ack":ordinaryLifeAckCount=2;break;case "lease":connection.Drain=false;break;case "hp":PlayerHealthAllowsAction=false;break;
   default:throw new Exception("unknown fixture "+key);
  }
 }
}
