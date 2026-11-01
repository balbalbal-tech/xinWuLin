using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private IReadOnlyList<NewConfiguredNpcTestEntry>? CreateNpcTestEntries(NewConfiguredNpcReadResult menu)
 {
  // The current ordinary CharacterDirectory domain only; old MobileRoot and Field profiles are not adapters.
  if(options is not {All31CombatEnabled:true,FieldAiEnabled:false}||lobbyAdmittedCharacter is not{} character||
     !NewConfiguredNpcTestEntryPolicy.Supports(menu)||!ReferenceEquals(npcClient.Menu,menu)||
     position is not{} contact||CurrentNpcApproachOwner() is not{} owner)return null;
  // Identity comes from the admitted directory/life owner, not an old position-specific ledger.
  string characterId=character.CharacterId;
  bool Current()
  {
   if(exiting||!connection.Connected||!ready||!combatJoined||!NpcApproachAdmitted||!OrdinaryPlayerLifeAllowsAction||
      !PlayerHealthAllowsAction||PlayerHealthHeroDead||travelSent||pendingPortal is not null||queuedMove is not null||commandRevision is not null||
      TrainingEquipmentOpen||CharacterOpen||InventoryOpen||worldMap.IsOpen||manualLevel.IsOpen||questClient.IsOpen||quest1202.IsOpen||guide1203.IsOpen||GenericTalkOpen||
      !npcView.IsOpen||npcClient.Pending is not null||npcClient.IsExpired||!ReferenceEquals(npcClient.Menu,menu)||
      !LobbyCurrent||lobbyWire?.EnteredWorld!=true||!ReferenceEquals(lobbyAdmittedCharacter,character)||ordinaryLifeCharacter!=characterId||
      CurrentNpcApproachOwner()!=owner||position!=contact)return false;
   var npc=roster.SingleOrDefault(row=>row.Alive&&row.Generation==menu.Generation&&row.Entity.EntityId==menu.EntityId&&
    row.Entity.SourceId==menu.SourceSpawnId&&row.Entity.PrototypeId==menu.PrototypeId&&row.Entity.ClientMapId==25&&
    row.Entity.IsNpc&&row.Entity.SourceTable=="creature_spawn"&&row.Entity.SourceRecordSha256==menu.SourceRecordSha256);
   return npc is not null&&NewConfiguredNpcTestEntryPolicy.InContact(contact.X,contact.Z,npc.Entity.X,npc.Entity.Z);
  }
  List<NewConfiguredNpcTestEntry> entries=[];
  if(options.ManualLevelEnabled)
  {
   // Last accepted same-owner display can predate approach movement; it is not upgrade authority.
   bool LevelCurrent()=>Current()&&manualLevel.DisplayState?.Scope.CharacterId==characterId&&ManualContext is not null;
   entries.Add(new("NewNpcTestDerivedLevel","NEW · 手动逐级升级（服务器核验）",LevelCurrent,()=>
   {
    if(!LevelCurrent())return;
    // Retire read-only menu first. The original HUD path obtains its own fresh server prompt; never Confirm here.
    CloseReadOnlyNpc();if(ManualOpenAllowed())manualLevel.OpenFromSourceHud();
   }));
  }
  if(options.InventoryReadEnabled)
  {
   bool InventoryCurrent()=>Current()&&InventoryOwner is not null;
   entries.Add(new("NewNpcTestInventoryRead","NEW · 查看当前库存（只读，不领取）",InventoryCurrent,()=>
   {
    if(!InventoryCurrent())return;
    CloseReadOnlyNpc();OpenInventory(); // Existing entry rechecks SourceHudVisible and concrete InventoryOwner.
   }));
  }
  if(options.ManualLevelEnabled)
  {
   // Same already-admitted read model as the existing character HUD. No state query or reward is issued.
   bool CharacterCurrent()=>Current()&&CurrentCharacterSnapshot is{Valid:true} snapshot&&snapshot.Owner.CharacterId==characterId;
   entries.Add(new("NewNpcTestCharacterRead","NEW · 查看人物状态（只读）",CharacterCurrent,()=>
   {
    if(!CharacterCurrent())return;
    CloseReadOnlyNpc();OpenCharacter(); // Existing entry rechecks SourceHudVisible and current ledger/life owner.
   }));
  }
  if(trainingEquipmentNegotiated)
  {
   bool TrainingCurrent()=>Current()&&trainingEquipmentAuthenticated&&TrainingEquipmentContext is not null&&!trainingEquipment.OutcomeUnknown;
   entries.Add(new("NewNpcTestTrainingEquipment","NEW · 训练水火棍（一次领取 / 武器登记）",TrainingCurrent,()=>
   {
    if(!TrainingCurrent())return;
    CloseReadOnlyNpc();OpenTrainingEquipment(menu.Generation); // New independent Read, never source MenuToken as a mutation capability.
   }));
  }
  return entries.Count==0?null:entries;
 }
}
