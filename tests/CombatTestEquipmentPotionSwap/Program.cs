using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
if(args.Length!=1)throw new ArgumentException("ITEM_RESOURCE_ROOT required");
int checks=0;long sequence=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
string Nonce()=>(++sequence).ToString("x32");
var policy=new CombatTestItemPolicy(Path.GetFullPath(args[0]));
var p=new StoredAdventurePlayer{CharacterId=1,CharacterGeneration=1,Gender="male",AppearanceId=AdventureInitialPolicy.AppearanceId,PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version,PolicySha256=AdventureInitialPolicy.Sha256,CreatedUtc=DateTimeOffset.UnixEpoch,Hp=50,MaxHp=100,
 Inventory=new(){Width=8,Height=8,MaximumWeight=AdventureInitialPolicy.MaximumWeight,BagSlots=Enumerable.Repeat(0L,64).ToList()}};
var test=new StoredCombatTestPlayer{CharacterId=1,Generation=1,Resources=new(){Mana=50,MaxMana=100,Stamina=100,MaxStamina=100}};
var state=new OnlineState{CombatTestWorld=new(){Players=new(){[1]=test}}};state.AdventurePlayers.Add(1,p);state.Gameplay.Actors.Add(1,new(){Id=1,Generation=1,Level=60});
void Grant(string action){string op=Nonce();Check(policy.Apply(state,1,action,0,0,0,op,1000)==null,action);test.Receipts.Add(new(){OperationId=op,Action=action,AcceptedUnixMs=1000});CombatTestItemPolicy.ValidatePlayer(p,test,60);}
Grant("grant-potions");Grant("grant-equipment");
var equipment=p.Inventory.Items.Values.First(i=>i.Genre==0&&p.Inventory.BagSlots.Contains(i.InstanceId));
var potion=p.Inventory.Items.Values.First(i=>i.Genre==1&&p.Inventory.BagSlots.Contains(i.InstanceId));
CombatTestState View()=>new(){Enabled=true,CharacterId=1,Generation=1,Hp=p.Hp,MaxHp=p.MaxHp,Level=60,InventoryFreeCells=p.Inventory.FreeCells,
 Items=p.Inventory.Items.Values.Select(i=>new CombatTestItemSnapshot{InstanceId=i.InstanceId,Generation=i.Generation,Genre=i.Genre,Detail=i.Detail,Particular=i.Particular,Name=i.Name,Quantity=i.Quantity,MaximumStack=i.Genre==1?99:1,BagCell=p.Inventory.BagSlots.IndexOf(i.InstanceId),EquipmentSlot=p.Inventory.Equipment.SingleOrDefault(x=>x.Value==i.InstanceId).Key,AllowedEquipmentSlot=i.EquipmentSlot}).ToArray()};
int source=p.Inventory.BagSlots.IndexOf(equipment.InstanceId),target=p.Inventory.BagSlots.IndexOf(potion.InstanceId);
Check(CombatTestBagMoveGate.TryIntent(View(),equipment.InstanceId,equipment.Generation,source,target,out var request),"client_allows_existing_equipment_drag_onto_potion");
Check(request.BagMove is{ } m&&m.TargetInstanceId==potion.InstanceId&&m.TargetGeneration==potion.Generation,"exact_target_stack_identity");
string beforeItems=Json(p.Inventory.Items),beforeLedger=Json(test.Items),beforeEquipment=Json(p.Inventory.Equipment),beforeResources=Json(test.Resources);long beforeWeight=p.Inventory.CurrentWeight;int beforeFree=p.Inventory.FreeCells;
var oldInventory=p.Inventory;string oldBytes=Json(oldInventory);
Check(policy.Apply(state,1,CombatTestBagMove.Action,equipment.InstanceId,equipment.Generation,0,Nonce(),1000,request.BagMove)==null,"actual_policy_accepts_equipment_potion_swap");
Check(!ReferenceEquals(oldInventory,p.Inventory)&&Json(oldInventory)==oldBytes,"private_clone_does_not_mutate_old_inventory");
Check(p.Inventory.BagSlots[source]==potion.InstanceId&&p.Inventory.BagSlots[target]==equipment.InstanceId,"whole_stack_and_equipment_exchange_cells");
Check(Json(p.Inventory.Items)==beforeItems&&Json(test.Items)==beforeLedger,"quantity_instances_and_issuance_use_cooldown_ledger_unchanged");
Check(Json(p.Inventory.Equipment)==beforeEquipment&&Json(test.Resources)==beforeResources&&p.Hp==50,"worn_equipment_hp_and_resources_unchanged");
Check(p.Inventory.CurrentWeight==beforeWeight&&p.Inventory.FreeCells==beforeFree,"weight_and_capacity_unchanged");
CombatTestItemPolicy.ValidatePlayer(p,test,60);Check(true,"post_swap_original_inventory_ledger_validation");
void Reject(CombatTestBagMoveRequest move,long id,int generation,int slot,string name)
{
 var before=p.Inventory;string bytes=Json(p.Inventory),ledger=Json(test.Items);
 Check(policy.Apply(state,1,CombatTestBagMove.Action,id,generation,slot,Nonce(),1000,move)!=null,name);
 Check(ReferenceEquals(before,p.Inventory)&&Json(p.Inventory)==bytes&&Json(test.Items)==ledger,name+"_no_adoption_or_mutation");
}
Reject(request.BagMove!,equipment.InstanceId,equipment.Generation,0,"old_source_request_rejected_after_swap");
Reject(new(target,source,potion.InstanceId,potion.Generation+1),equipment.InstanceId,equipment.Generation,0,"stale_target_generation");
Reject(new(target,source,999,potion.Generation),equipment.InstanceId,equipment.Generation,0,"wrong_target_instance");
Reject(new(target,source,potion.InstanceId,potion.Generation),equipment.InstanceId,equipment.Generation+1,0,"stale_source_generation");
Reject(new(target,source,potion.InstanceId,potion.Generation),equipment.InstanceId,equipment.Generation,2,"equipment_slot_field_rejected");
Reject(new(target,target,equipment.InstanceId,equipment.Generation),equipment.InstanceId,equipment.Generation,0,"same_cell_rejected");
Reject(new(target,64,0,0),equipment.InstanceId,equipment.Generation,0,"outside_capacity_rejected");
Reject(new(source,target,equipment.InstanceId,equipment.Generation),potion.InstanceId,potion.Generation,0,"potion_cannot_initiate_drag");
Check(!CombatTestBagMoveGate.TryIntent(View(),potion.InstanceId,potion.Generation,source,target,out _),"client_keeps_potion_source_disabled");
Check(CombatTestBagMoveGate.TryIntent(View(),equipment.InstanceId,equipment.Generation,target,source,out var reverse)&&policy.Apply(state,1,CombatTestBagMove.Action,equipment.InstanceId,equipment.Generation,0,Nonce(),1000,reverse.BagMove)==null,"reverse_swap_uses_fresh_positions");
Check(p.Inventory.BagSlots[source]==equipment.InstanceId&&p.Inventory.BagSlots[target]==potion.InstanceId&&Json(p.Inventory.Items)==beforeItems&&Json(test.Items)==beforeLedger,"reverse_restores_only_positions");
CombatTestItemPolicy.ValidatePlayer(p,test,60);Check(true,"post_reverse_validation");
int freeCell=p.Inventory.BagSlots.FindIndex(id=>id==0);
Check(CombatTestBagMoveGate.TryIntent(View(),equipment.InstanceId,equipment.Generation,source,freeCell,out _),"existing_empty_cell_move_stays_allowed");
var wrongView=View();wrongView=wrongView with{Items=wrongView.Items.Select(i=>i.InstanceId==potion.InstanceId?i with{Genre=2}:i).ToArray()};
Check(!CombatTestBagMoveGate.TryIntent(wrongView,equipment.InstanceId,equipment.Generation,source,target,out _),"unsupported_target_genre_rejected");
Check(!CombatTestBagMoveGate.TryIntent(View() with{Hp=0},equipment.InstanceId,equipment.Generation,source,target,out _),"dead_client_cannot_move");
p.Hp=0;Reject(new(source,target,potion.InstanceId,potion.Generation),equipment.InstanceId,equipment.Generation,0,"dead_server_cannot_move");p.Hp=50;
Check(CombatTestBagMoveGate.TryIntent(View(),equipment.InstanceId,equipment.Generation,source,target,out var again)&&policy.Apply(state,1,CombatTestBagMove.Action,equipment.InstanceId,equipment.Generation,0,Nonce(),1000,again.BagMove)==null,"swap_again_before_using_moved_potion");
int quantity=p.Inventory.Items[potion.InstanceId].Quantity,uses=test.Items!.Uses.Count;string slots=Json(p.Inventory.BagSlots);string useOp=Nonce();
Check(policy.Apply(state,1,"use-potion",potion.InstanceId,potion.Generation,0,useOp,2000)==null,"actual_use_of_relocated_potion_still_works");
test.Receipts.Add(new(){OperationId=useOp,Action="use-potion",AcceptedUnixMs=2000});
Check(p.Inventory.Items[potion.InstanceId].Quantity==quantity-1&&test.Items!.Uses.Count==uses+1&&test.Items.Issued[potion.InstanceId].TotalConsumed==1,"only_actual_use_consumes_one_dose");
Check(Json(p.Inventory.BagSlots)==slots&&p.Hp==100,"use_preserves_swapped_positions_and_applies_original_healing");
CombatTestItemPolicy.ValidatePlayer(p,test,60);Check(true,"source_grant_swap_use_ledger_closes");
// Actual stored-model codec round trip, not a durable Store transaction.
string saved=Json(state),savedInventory=Json(p.Inventory),savedLedger=Json(test.Items);
state=JsonSerializer.Deserialize<OnlineState>(saved,BusinessStore.Json)!;
p=state.AdventurePlayers[1];test=state.CombatTestWorld!.Players[1];
Check(Json(p.Inventory)==savedInventory&&Json(test.Items)==savedLedger,"real_storage_codec_preserves_swapped_inventory_and_ledger");
CombatTestItemPolicy.ValidatePlayer(p,test,60);Check(true,"reloaded_item_domain_validates");
int movedCell=p.Inventory.BagSlots.IndexOf(potion.InstanceId),remaining=p.Inventory.Items[potion.InstanceId].Quantity;
int cellsBeforeDrain=p.Inventory.FreeCells,consumedBeforeDrain=test.Items!.Issued[potion.InstanceId].TotalConsumed;
long weightBeforeDrain=p.Inventory.CurrentWeight,itemWeight=p.Inventory.Items[potion.InstanceId].Weight;
string wornBeforeDrain=Json(p.Inventory.Equipment);
for(int dose=0;dose<remaining;dose++)
{
    p.Hp=50; // Independent combat damage between accepted uses, not inventory authority.
    long now=2000L+(dose+1L)*CombatTestItemPolicy.PotionCooldownMs;
    string operation=Nonce();
    Check(policy.Apply(state,1,"use-potion",potion.InstanceId,potion.Generation,0,operation,now)==null,"reloaded_stack_next_dose_accepted");
    test.Receipts.Add(new(){OperationId=operation,Action="use-potion",AcceptedUnixMs=now});
    CombatTestItemPolicy.ValidatePlayer(p,test,60);
}
Check(!p.Inventory.Items.ContainsKey(potion.InstanceId)&&p.Inventory.BagSlots[movedCell]==0,"last_dose_removes_moved_stack_and_releases_exact_cell");
Check(p.Inventory.FreeCells==cellsBeforeDrain+1&&p.Inventory.CurrentWeight==weightBeforeDrain-itemWeight*remaining,"last_dose_releases_one_cell_and_exact_consumed_weight");
Check(test.Items!.Issued[potion.InstanceId].TotalConsumed==consumedBeforeDrain+remaining&&Json(p.Inventory.Equipment)==wornBeforeDrain,"draining_stack_preserves_issuance_and_worn_equipment");
string exhaustedInventory=Json(p.Inventory),exhaustedLedger=Json(test.Items);
long afterDrain=2000L+(remaining+1L)*CombatTestItemPolicy.PotionCooldownMs;
p.Hp=50;
Check(policy.Apply(state,1,"use-potion",potion.InstanceId,potion.Generation,0,Nonce(),afterDrain)=="combat_test_item_not_in_bag","stale_consumed_stack_cannot_be_used_again");
Check(Json(p.Inventory)==exhaustedInventory&&Json(test.Items)==exhaustedLedger,"stale_use_preserves_exhausted_inventory_and_accounting");
string exhausted=Json(state);
var restored=JsonSerializer.Deserialize<OnlineState>(exhausted,BusinessStore.Json)!;
CombatTestItemPolicy.ValidatePlayer(restored.AdventurePlayers[1],restored.CombatTestWorld!.Players[1],60);
Check(!restored.AdventurePlayers[1].Inventory.Items.ContainsKey(potion.InstanceId)&&restored.AdventurePlayers[1].Inventory.BagSlots[movedCell]==0,"reload_does_not_resurrect_consumed_stack");
Console.WriteLine($"COMBAT_TEST_EQUIPMENT_POTION_SWAP PASS {checks}");
