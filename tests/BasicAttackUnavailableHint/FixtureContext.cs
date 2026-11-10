using Godot;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.Client.Business;
// Full production BasicAttack partial, with explicitly peripheral owner/transport/panel spies.
public partial class NewConfiguredWorldMain:Node
{
 private sealed record Options(bool All31CombatEnabled);
 private sealed class Transport{internal bool Connected=true;}
 private sealed class View{internal bool IsOpen=false;internal void SelectNewCombatTarget(uint id){}}
 private sealed class Npc{internal object? Pending=null;}
 private sealed class Hud{internal bool NavigationMenuOpen=false;}
 private sealed record Position(uint ClientMapId,long MapEpoch,long Revision);
 private Options? options=new(true);private readonly Transport connection=new();private Hud? sourceHud=new();
 private bool ready=true,PlayerHealthAllowsAction=true,PlayerHealthHeroDead=false,RecordedQuestJournalOpen=false,TrainingEquipmentOpen=false,CharacterOpen=false,InventoryOpen=false,GenericTalkOpen=false;
 private readonly View worldMap=new(),npcView=new(),questClient=new(),quest1202=new(),guide1203=new(),manualLevel=new();private readonly Npc npcClient=new();private View presentation=new();
 private bool travelSent=false;private object? commandRevision=null,queuedMove=null;private long generation=1;private Position? position=new(3,1,1);private NewAll31ClientScope? all31Scope;
 private readonly NewAll31CombatClientState all31Client=new();private NewAll31ClientMapRegistry? all31MapRegistry;private readonly Label status=new();private bool poseCurrent=true;internal int Sent;private uint entity;
 public override void _Ready(){AddChild(status);}
 internal void Initialize()
 {
  SourceIdentity.Verify();all31MapRegistry=new(All31Registry.LoadFile("/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/config/new-configured-world/all31-monster-registry.v1.json"),3);
  string instance=new('a',32);all31Scope=new(1,3,1000003,1,1,instance);var rows=all31MapRegistry.Candidates.Values.OrderBy(r=>r.EntityId).Select(r=>new NewConfiguredAll31HealthRow(r.EntityId,1,$"{instance}:{r.EntityId}:1",1,100,100)).ToArray();entity=rows[0].EntityId;
  all31Client.Bind(all31Scope,all31MapRegistry,rows.Select(r=>new NewAll31InitialLife(r.EntityId,1,true)));var snapshot=new NewConfiguredAll31HealthSnapshot(1,3,1000003,1,1,instance,0,NewConfiguredAll31CombatProtocol.RegistrySha256,all31MapRegistry.SubsetSha256,new string('b',64),rows);int pages=(rows.Length+31)/32;
  for(int i=0;i<pages;i++)all31Client.AcceptHealth(all31Scope,new(1,3,1000003,1,1,instance,0,NewConfiguredAll31CombatProtocol.RegistrySha256,all31MapRegistry.SubsetSha256,new string('b',64),NewConfiguredAll31CombatProtocol.Hash(snapshot),i,pages,rows.Length,rows.Skip(i*32).Take(32).ToArray()));
  var canvas=new CanvasLayer();AddChild(canvas);CreateBasicAttackBar(canvas,null);Select();
 }
 internal void Select(){if(!basicAttackSelection.TryCaptureSelection(all31Scope,all31Client.InstanceId,all31Client.Published,entity,1))throw new Exception("selection fixture");RefreshBasicAttackBar();}
 private bool RuntimeAttackPose(uint id,out long? revision){revision=poseCurrent?1:null;return poseCurrent;}
 private void CancelClickAttack(){}
 private void AttackAll31Monster(uint id){Sent++;} // Only observes reaching final entry. No real socket/complete final gate claimed.
 internal Button Button=>basicAttackButton!;internal string Notice=>basicAttackNotice!.Text;internal string Message=>status.Text;
 internal void Refresh()=>RefreshBasicAttackBar();internal Action CaptureCallback()=>AttackSelectedBasicTarget;
 internal void Move(bool value){commandRevision=value?new object():null;Refresh();}
 internal void NpcWait(bool value){npcClient.Pending=value?new object():null;Refresh();}
 internal void Pose(bool value){poseCurrent=value;Refresh();}
 internal void Modal(bool value){InventoryOpen=value;Refresh();}
 internal void ReadyState(bool value){ready=value;Refresh();}
 internal void RetireOwner(){generation++;Refresh();}
 internal void CombatPending(){_=all31Client.TryAttack(all31Scope!,entity,position!.Revision,true);Refresh();}
}
