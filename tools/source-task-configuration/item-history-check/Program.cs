using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
var catalog=SourceItemCatalog.Shipping;string hash=new('a',64);
StoredAdventurePlayer Empty()=>new(){CharacterId=1,CharacterGeneration=1,Revision=1,Inventory=new(){Width=8,Height=8,MaximumWeight=1000000,NextInstanceId=10,BagSlots=Enumerable.Repeat(0L,64).ToList()}};
foreach(var d in catalog.Grants.Values)
{
 var player=Empty();Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(catalog,player,[],[],d.Key).Count==0);
 string raw=string.Join(',',new[]{d.Key.Genre,d.Key.Detail,d.Key.Particular,d.Quantity}.Concat(d.NativeArgumentTail));
 var context=new SourceItemGrantContext(1,263,1,hash,hash,hash,1,1,1,2,1);
 var authority=AuthorizedTaskItemGrant.FromCompiledFinish(catalog,context,raw,d.Name);
 // Pure grant proposal and synthetic contract fixture, never task/game execution.
 var proposal=SourceItemInventoryHostAdapter.StageTaskGrant(catalog,player,authority,[],0,0);
 player.Inventory=proposal.Inventory;player.Revision=proposal.PlayerRevision;var receipt=proposal.Receipt;
 SourceItemGrantReceipt[] grants=[receipt];SourceItemLocationReceipt[] locations=[];
 Check(GsTaskItemHistoryAvailability.CountVerifiedPrefix(catalog,[],[],1,1,1,d.Key).Count==0);
 Check(GsTaskItemHistoryAvailability.CountVerifiedPrefix(catalog,grants,[],1,1,1,d.Key).Count is null); // Future grant not zero-filtered.
 Check(GsTaskItemHistoryAvailability.CountVerifiedPrefix(catalog,grants,[],1,1,2,d.Key).Count==1);
 Check(GsTaskItemHistoryAvailability.CountVerifiedPrefix(catalog,grants,[],2,1,2,d.Key).Count is null);
 Check(GsTaskItemHistoryAvailability.CountVerifiedPrefix(catalog,[receipt with{DefinitionIdentity=new string('c',64)}],[],1,1,2,d.Key).Count is null);

 Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(catalog,player,grants,locations,d.Key).Count==1);
 Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(catalog,player,[],[],d.Key).Count is null);
 player.Inventory.Items[receipt.InstanceId].Quantity=40000;Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(catalog,player,grants,locations,d.Key).Count is null);player.Inventory.Items[receipt.InstanceId].Quantity=1;
 player.Inventory.StorageSlots=[];Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(catalog,player,grants,locations,d.Key).Count is null);player.Inventory.StorageSlots=null;
 player.Inventory.BagSlots[1]=receipt.InstanceId;Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(catalog,player,grants,locations,d.Key).Count is null);player.Inventory.BagSlots[1]=0;
 player.Inventory.Items[receipt.InstanceId].Genre+=256;Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(catalog,player,grants,locations,d.Key).Count is null);player.Inventory.Items[receipt.InstanceId].Genre-=256;
 if(d.Equipment is {} equip)
 {
  var move=new SourceItemLocationReceipt(1,1,1,catalog.Identity,d.PolicyIdentity,new string('b',64),hash,2,3,2,99,true,receipt.InstanceId,1,d.Identity,0,equip.InventorySlot,0,0,"");move=move with{ReceiptIdentity=SourceItemLocationContract.ReceiptIdentity(move)};
  player.Inventory.BagSlots[0]=0;player.Inventory.Equipment[equip.InventorySlot]=receipt.InstanceId;player.Revision=3;
  Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(catalog,player,grants,[],d.Key).Count is null);
  Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(catalog,player,grants,[move],d.Key).Count==0);
  Check(player.Inventory.Equipment[equip.InventorySlot]==receipt.InstanceId);
  Check(GsTaskItemHistoryAvailability.CountVerifiedPrefix(catalog,grants,[],1,1,2,d.Key).Count==1); // Current equipped state irrelevant to past.
  Check(GsTaskItemHistoryAvailability.CountVerifiedPrefix(catalog,grants,[move],1,1,2,d.Key).Count is null); // Future event rejected.
  Check(GsTaskItemHistoryAvailability.CountVerifiedPrefix(catalog,grants,[move],1,1,3,d.Key).Count==0);
  Check(GsTaskItemHistoryAvailability.CountVerifiedPrefix(catalog,[],[move],1,1,3,d.Key).Count is null);

 }
}
Check(GsTaskItemRoomAdapter.CountVerifiedTaskOnly(catalog,Empty(),[],[],new(999,999,999)).Count is null);
using(var itemRows=JsonDocument.Parse("[{\"cells\":[\"1\",\"Item\",\"0\",\"0\",\"10015\",\"1\",\"name\",\"\",\"\",\"\"]}]"))
 foreach(bool expressions in new[]{false,true})foreach(bool finish in new[]{false,true})
 {try{StarterStoryConditionRules.Compile(finish?"":"1",finish?"1":"",itemRows.RootElement,expressions);throw new Exception("Item unexpectedly admitted");}catch(InvalidDataException){checks++;}}
Console.WriteLine(JsonSerializer.Serialize(new{checks,definitions=catalog.Grants.Count,gameplayExecuted=false,taskAdmissionChanged=false}));
