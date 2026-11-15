using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.BusinessHost.OrdinaryBandageUse;
using Jianxia2.BusinessHost.OrdinaryLoafDiscard;
static class Checks {
 static int groups;
 static void Check(bool ok,string label){if(!ok)throw new Exception(label);groups++;Console.WriteLine("PASS "+label);}
 static StorageReceipt T(long cut,bool deposit,long id,int cell)=>new("t"+cut,1,cut,cut,id,1,deposit,cell,0);
 static StoredAdventurePlayer Known(){var p=new StoredAdventurePlayer{Revision=5};p.Inventory.Items[1]=new(){InstanceId=1};p.Inventory.Items[2]=new(){InstanceId=2};p.Inventory.BagSlots[0]=1;p.Inventory.BagSlots[1]=2;p.OrdinaryStorage!.Receipts=[T(1,true,1,0),T(2,false,1,0),T(3,true,2,1),T(4,false,2,1)];return p;}
 static void Use(StoredAdventurePlayer p,long pc=5,long ac=5,int cell=0){var item=p.Inventory.Items[1];p.Inventory.Items.Remove(1);p.Inventory.BagSlots[0]=0;p.LoafDiscards=new(){Receipts=[new("loaf1",new(1,pc,ac,0,1,1,cell),item)]};p.Revision=pc+1;}
 static void Empty(StoredAdventurePlayer p,long cut=6,int source=1,int target=0){p.OrdinaryStorage!.EmptyMoves??=new();p.OrdinaryStorage.EmptyMoves.Receipts.Add(new("m"+cut,new(1,cut,cut,p.OrdinaryStorage.EmptyMoves.Receipts.Count,source,target,2,1)));p.Inventory.BagSlots[source]=0;p.Inventory.BagSlots[target]=2;p.Revision=Math.Max(p.Revision,cut+1);}
 static bool Reject(StoredAdventurePlayer p,string reason){try{OrdinaryBagMoveReplay.Validate(p);return false;}catch(InvalidDataException e){return e.Message.Contains(reason,StringComparison.Ordinal);}}
 static void Main(){
  var p=Known();Use(p);var proof=OrdinaryBagMoveReplay.ConsumptionVacancies(p);bool known=proof.Count==1&&proof[0].RequestId=="loaf1"&&proof[0].InstanceId==1&&proof[0].PlayerAfter==6&&proof[0].ActorAfter==6&&proof[0].Cell==0&&OrdinaryBagEmptyMovePolicy.Vacancies(p,6).SequenceEqual(new[]{0});Empty(p);OrdinaryBagMoveReplay.Validate(p);Check(known,"known withdrawal loaf disposal and adjacent empty move");
  p=Known();p.OrdinaryStorage!.Receipts.RemoveRange(0,2);Use(p);Check(OrdinaryBagMoveReplay.ConsumptionVacancies(p).Count==0&&!OrdinaryBagEmptyMovePolicy.VacancyAt(p,6,6,0),"unknown consumed position is not a witness");
  p=Known();Use(p,cell:3);bool wrong=Reject(p,"consume_preimage");p=Known();Use(p);var bad=p.LoafDiscards!.Receipts[0];p.LoafDiscards.Receipts[0]=bad with{Command=bad.Command with{Generation=2}};Check(wrong&&Reject(p,"loaf_vacancy_identity"),"wrong loaf cell or owner generation rejected");
  p=Known();Use(p,8,8);Empty(p);Check(Reject(p,"unwitnessed_empty_cell"),"future loaf disposal cannot witness earlier move");
  p=Known();Use(p,5,6);Check(!OrdinaryBagEmptyMovePolicy.VacancyAt(p,6,6,0)&&!OrdinaryBagEmptyMovePolicy.VacancyAt(p,7,7,0),"both cuts must be immediately adjacent");
  p=Known();Use(p);var u=p.LoafDiscards!.Receipts[0];p.NoviceHunting!.Completions[1]=new(){Task=1,Revision=7,Consumed=[u.Consumed]};p.Revision=7;Check(Reject(p,"consume_preimage"),"duplicate consumption rejected");
  p=Known();Use(p);p.OrdinaryStorage!.Receipts.Add(T(5,true,2,1));Check(Reject(p,"event_revision"),"different producers at same revision rejected");
  p=Known();p.OrdinaryStorage!.Receipts.Add(T(5,true,1,0));p.Inventory.BagSlots[0]=0;p.Inventory.StorageSlots![0]=1;p.Revision=6;bool legacy=OrdinaryBagEmptyMovePolicy.VacancyAt(p,6,6,0);Empty(p);OrdinaryBagMoveReplay.Validate(p);
  p=Known();var item=p.Inventory.Items[1];p.Inventory.Items.Remove(1);p.Inventory.BagSlots[0]=0;p.BandageDiscards=new(){Receipts=[new("d",new(1,5,5,0,0,1,1),item)]};p.Revision=6;legacy&=OrdinaryBagEmptyMovePolicy.VacancyAt(p,6,6,0);Empty(p);OrdinaryBagMoveReplay.Validate(p);legacy&=OrdinaryBagEmptyMovePolicy.VacancyAt(p,7,7,1);Empty(p,7,0,1);OrdinaryBagMoveReplay.Validate(p);p=Known();var used=p.Inventory.Items[1];p.Inventory.Items.Remove(1);p.Inventory.BagSlots[0]=0;p.BandageUses=new(){Receipts=[new("use1",new(1,"session",5,5,1,0,1,1,0,80,100),used)]};p.Revision=6;legacy&=OrdinaryBagEmptyMovePolicy.VacancyAt(p,6,6,0);Empty(p);OrdinaryBagMoveReplay.Validate(p);Check(legacy,"legacy deposit discard empty-move and bandage-use witnesses retained");
  Console.WriteLine(groups+" groups; actual replay/policy value methods with explicit structural and admission doubles; no full-root validation");
 }
}
