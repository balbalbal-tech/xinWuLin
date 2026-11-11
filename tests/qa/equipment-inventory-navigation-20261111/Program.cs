using System.Collections.Immutable;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;
internal static class Program
{
 private static int cases,assertions;
 private static void A(bool value,string name){assertions++;if(!value)throw new InvalidDataException("navigation:"+name);}
 private static int Writes(NavigationController c)=>c.GearRequests.Count(q=>q.Operation is NewTrainingEquipmentOperation.Prepare or NewTrainingEquipmentOperation.Confirm);
 private static void Case(string name,Action test){test();cases++;Console.WriteLine("CASE "+name+" PASS");}
 private static void Invalid(Action test,string name){bool rejected=false;try{test();}catch(Exception e)when(e is InvalidDataException or System.Text.Json.JsonException){rejected=true;}A(rejected,name);}
 internal static void Run(string[] args)
 {
  RuntimeIdentity.Verify(args,"InventoryNavigationDriver",typeof(NewConfiguredInventoryReadClientState),typeof(NewTrainingEquipmentClientState),typeof(NewTrainingInventoryRootReadout),typeof(NewTrainingEquipmentInventoryEntry));
  var golden=Golden14.Build();Golden14.Compare(Golden14.Read(args[3]),golden);Golden14.DecodeEvery(golden,"navigation-real-shared");
  Case("bag_to_equipment",()=>{
   var c=new NavigationController();c.OpenBag();A(c.BagRequests.Count==1,"fresh bag");c.SettleBag();A(c.Bag.Status=="Confirmed"&&c.GearRequests.Count==1,"confirmed bag background read");
   c.BagView.BagCallback()();A(!c.Bag.IsOpen&&c.Gear.IsOpen&&c.View.Visible,"modal close before open");A(c.GearRequests.Count==2&&c.GearRequests.All(q=>q.Operation==NewTrainingEquipmentOperation.Read),"one fresh read no equip");
   A(c.Order.IndexOf("bag:Closed")<c.Order.LastIndexOf("gear:Read"),"observable close ordering");
   foreach(int quantity in new[]{2,3}){var x=new NavigationController();x.OpenBag();foreach(var r in x.BagReplies(x.BagRequests.Last(),rows:NavigationController.Rows(quantity)))x.DeliverBag(r);x.BagView.BagCallback()();A(!x.Gear.IsOpen&&Writes(x)==0,"quantity gate");}
  });
  Case("replace_background_read",()=>{
   var c=new NavigationController();c.OpenBag();c.SettleBag();var old=c.GearRequests.Last();c.BagView.BagCallback()();var fresh=c.GearRequests.Last();
   c.DeliverGear(c.GearReply(old));A(c.Gear.Pending&&c.Gear.Last is null&&!c.Gear.OutcomeUnknown,"retired background cannot settle fresh view");
   c.DeliverGear(c.GearReply(fresh));A(!c.Gear.Pending&&c.View.CanReturn&&!c.Gear.OutcomeUnknown,"fresh read settles");
  });
  Case("return_to_bag",()=>{
   var c=new NavigationController();c.ReadyGear();A(c.View.CanReturn&&c.View.Back is not null,"real callback presented");var back=c.View.Back!;int before=c.BagRequests.Count;
   back();A(!c.Gear.IsOpen&&c.Bag.IsOpen&&!c.View.Visible&&c.BagRequests.Count==before+1,"callback opens fresh bag");A(c.GearRequests.Last().Operation==NewTrainingEquipmentOperation.Cancel&&Writes(c)==0,"close only cancel");
   A(c.Order.LastIndexOf("gear:Cancel")<c.Order.LastIndexOf("bag:Read"),"equipment retirement before inventory read");back();A(c.BagRequests.Count==before+1,"stale back not replayed");
  });
  Case("confirmed_commit_then_return",()=>{
   foreach(var action in new[]{NewTrainingEquipmentAction.Equip,NewTrainingEquipmentAction.Unequip}){
    var c=new NavigationController();c.ReadyGear(action==NewTrainingEquipmentAction.Unequip);var q=c.Confirm(action);
    c.DeliverGear(c.GearReply(q,"committed",c.Snapshot(action==NewTrainingEquipmentAction.Equip,8,'d','a')));
    A(c.View.CanReturn&&Writes(c)==2,"committed return available");c.View.Back!();c.SettleBag(8,'d');c.SettleGear(action==NewTrainingEquipmentAction.Equip,8,'d','a');
    var joined=c.Readout();A(joined is not null&&joined.Equipped==(action==NewTrainingEquipmentAction.Equip)&&joined.StoreRevision==8,"new same root join");A(Writes(c)==2,"return did not replay mutation");
   }
  });
  Case("return_pending_read",()=>{var c=new NavigationController();c.ReadyGear();var held=c.View.Back!;int n=c.BagRequests.Count;c.View.Read!();c.Refresh();A(!c.View.CanReturn,"read holds return");held();A(c.BagRequests.Count==n&&c.Gear.IsOpen,"callback rechecks reducer");});
  Case("return_prepare_or_confirm",()=>{
   foreach(bool confirm in new[]{false,true}){var c=new NavigationController();c.ReadyGear();var held=c.View.Back!;var q=confirm?c.Confirm(NewTrainingEquipmentAction.Equip):c.Prepare(NewTrainingEquipmentAction.Equip);c.Refresh();held();A(!c.View.CanReturn&&!c.Bag.IsOpen&&c.Gear.MutationPending,"mutation blocks back");
    c.Boundary(7);c.Refresh();A(!c.Gear.IsOpen&&c.Gear.MutationPending,"death hides but preserves flight");c.DeliverGear(new(1,q.Mode,q.RequestId,false,"Rejected:player_dead"));A(!c.Gear.MutationPending&&!c.Gear.OutcomeUnknown,"correlated rejection settles dead flight");}
  });
  Case("return_prompt",()=>{var c=new NavigationController();c.ReadyGear();var held=c.View.Back!;c.Prompt(NewTrainingEquipmentAction.Equip);A(c.Gear.CanConfirm(c.Context)&&!c.View.CanReturn,"prompt holds return");held();A(!c.Bag.IsOpen&&Writes(c)==1,"back never confirms");c.View.Close!();A(!c.Gear.IsOpen&&!c.Gear.OutcomeUnknown&&c.GearRequests.Last().Operation==NewTrainingEquipmentOperation.Cancel,"explicit cancel nonmutation");});
  Case("return_unknown",()=>{
   for(int cause=0;cause<3;cause++){var c=new NavigationController();c.ReadyGear();var back=c.View.Back!;var q=c.Confirm(NewTrainingEquipmentAction.Equip);var late=c.GearReply(q,"committed",c.Snapshot(true,8,'d','a'));
    if(cause==0){c.Clock.Milliseconds=30000;c.Refresh();}else if(cause==1)c.Gear.TransportFailed(q.RequestId);else c.DeliverGear(new(1,q.Mode,q.RequestId,false,"Rejected:outcome_unknown"));
    c.DeliverGear(late);c.Refresh();A(c.Gear.OutcomeUnknown&&!c.Gear.CanReturnToInventory(c.Context),"sticky real unknown");int n=c.BagRequests.Count,m=c.GearRequests.Count;back();c.ExplicitRefresh();c.OpenGear();A(c.BagRequests.Count==n&&c.GearRequests.Count==m,"navigation cannot unlock");
    c.CloseGear();c.OpenBag();c.SettleBag(8,'d');c.BagView.BagCallback()();A(c.Bag.IsOpen&&!c.Gear.IsOpen&&Writes(c)==2&&c.Readout() is null,"bag remains read only unknown");}
  });
  Case("stale_equipment_callback",()=>{var c=new NavigationController();c.ReadyGear();var old=c.View.Back!;c.CloseGear();c.OpenGear();c.SettleGear();int n=c.BagRequests.Count;old();A(c.Gear.IsOpen&&c.BagRequests.Count==n,"old generation ignored");c.View.Back!();A(c.BagRequests.Count==n+1,"new callback usable");});
  Case("death_before_callback",()=>{
   var c=new NavigationController();c.ReadyGear();var back=c.View.Back!;c.Boundary(7);c.Refresh();int n=c.BagRequests.Count,m=c.GearRequests.Count;back();A(c.BagRequests.Count==n&&c.GearRequests.Count==m&&!c.Gear.IsOpen,"dead return held");
   var b=new NavigationController();b.OpenBag();b.SettleBag();var entry=b.BagView.BagCallback();b.Boundary(7);b.Refresh();m=b.GearRequests.Count;entry();A(!b.Bag.IsOpen&&!b.Gear.IsOpen&&b.GearRequests.Count==m,"dead bag held");
  });
  Case("owner_boundaries",()=>{
   for(int kind=0;kind<10;kind++){var c=new NavigationController();c.ReadyGear();var old=c.View.Back!;int n=c.BagRequests.Count,m=c.GearRequests.Count;c.Boundary(kind);old();c.Refresh();A(c.BagRequests.Count==n&&c.GearRequests.Count==m,"held back owner "+kind);
    var b=new NavigationController();b.OpenBag();b.SettleBag();var entry=b.BagView.BagCallback();m=b.GearRequests.Count;b.Boundary(kind);b.Refresh();entry();
    // Inventory has no life-sequence field; same-life resurrection semantics are not inferred from this bag callback.
    if(kind!=9)A(b.GearRequests.Count==m&&!b.Gear.IsOpen,"bag owner "+kind);}
  });
  Case("world_revision",()=>{var c=new NavigationController();c.OpenBag();c.SettleBag();c.SettleGear();A(c.Readout() is not null,"initial root");c.AdvanceWorld(32);A(c.Bag.Display(c.Owner) is not null&&c.Gear.Display(c.Context) is null,"older bag read only different equipment fence");A(c.Readout() is null,"older snapshot not action join");c.BagView.BagCallback()();A(c.Gear.IsOpen&&c.GearRequests.Last().Owner.WorldRevision==32,"navigation re-reads exact current owner");});
  Case("inventory_multipart",()=>{
   var rows=Enumerable.Range(0,64).Select(i=>new NewInventoryReadRow("synthetic-"+i.ToString("D3"),1)).Append(new(NewTrainingEquipmentProtocol.RawKey,1)).OrderBy(r=>r.RawKey,StringComparer.Ordinal).ToImmutableArray();
   for(int kind=0;kind<4;kind++){var c=new NavigationController();c.OpenBag();var p=c.BagReplies(c.BagRequests.Last(),rows:rows);c.DeliverBag(p[0]);A(c.Bag.Loading&&c.Bag.ReceivedPages==1&&c.GearRequests.Count==0,"partial no background");
    if(kind==0){c.DeliverBag(p[1]);A(c.Bag.Status=="Confirmed"&&c.GearRequests.Count==1,"complete one background");}
    if(kind==1){Invalid(()=>c.DeliverBag(p[0]),"duplicate actual decode");A(c.Bag.Status=="Faulted"&&c.GearRequests.Count==0,"duplicate no background");}
    if(kind==2){Invalid(()=>c.DeliverBag(p[1] with{Scope=p[1].Scope! with{AggregateSha256=Checks.H('a')}}),"mixed roots");A(c.GearRequests.Count==0,"mixed no background");}
    if(kind==3){c.Clock.Milliseconds=10000;c.Refresh();c.DeliverBag(p[1]);A(c.Bag.Status=="TimedOut"&&c.GearRequests.Count==0,"expired no background");}
   }
  });
  Case("stale_inventory_reader",()=>{
   var c=new NavigationController();c.OpenBag();var lease=c.Lease;c.Boundary(2);c.DeliverRaw([0xff],lease);A(c.Bag.Status=="Unknown","retired ingress ignored before malformed decode");
   var b=new NavigationController();b.OpenBag();var q=b.BagRequests.Last();var stale=b.BagReplies(q with{RequestId=q.RequestId+1})[0];b.DeliverBag(stale);A(b.Bag.Loading&&b.GearRequests.Count==0,"wellformed wrong id ignored AFTER decode");Invalid(()=>b.DeliverRaw([0xff]),"current malformed body faults");A(b.Bag.Status=="Faulted","fault retained");
  });
  Case("same_root_readout",()=>{
   var c=new NavigationController();c.OpenBag();c.SettleBag();c.SettleGear();var bag=c.Bag.Display(c.Owner)!;var gear=c.Gear.Display(c.Context)!;
   NewTrainingInventoryRootReadout? Join(NewTrainingEquipmentSnapshot s,bool u=false,bool f=false,bool m=false)=>NewTrainingInventoryRootReadout.Join("Confirmed",bag,s,NewTrainingEquipmentProtocol.RawKey,u,f,m);
   A(Join(gear) is not null,"same root accepts");A(Join(gear,true) is null&&Join(gear,false,true) is null&&Join(gear,false,false,true) is null,"locks suppress");
   foreach(var s in new[]{gear with{Owner=gear.Owner with{CharacterId="other"}},gear with{Owner=gear.Owner with{Connection=12}},gear with{Owner=gear.Owner with{Map=3}},gear with{Owner=gear.Owner with{Epoch=22}},gear with{Owner=gear.Owner with{WorldRevision=32}},gear with{StoreRevision=8},gear with{AggregateSha256=Checks.H('d')},gear with{InventorySha256=Checks.H('d')}})A(Join(s) is null,"mismatched join");
  });
  Case("cross_request_root_change",()=>{
   var c=new NavigationController();c.OpenBag();c.SettleBag();c.SettleGear(false,8,'d','a');A(c.Readout() is null,"independent roots not atomic");int n=c.BagRequests.Count,m=c.GearRequests.Count;c.Refresh();A(c.BagRequests.Count==n&&c.GearRequests.Count==m,"no auto refresh retry");
   c.ExplicitRefresh();A(c.BagRequests.Count==n+1&&c.GearRequests.Count==m,"explicit bag first");c.SettleBag(8,'d');A(c.GearRequests.Count==m+1,"then equipment");c.SettleGear(false,8,'d','a');A(c.Readout() is not null&&Writes(c)==0,"later matching read only join");
  });
  Case("detail_action_refresh",()=>{
   var c=new NavigationController();c.OpenBag();c.SettleBag();c.SettleGear(false,8,'d','a');var action=c.BagView.OpenDetail();int n=c.BagRequests.Count;action();A(!c.BagView.DetailOpen&&c.BagRequests.Count==n+1&&!c.Gear.IsOpen,"detail retired before explicit refresh");action();A(c.BagRequests.Count==n+1&&Writes(c)==0,"held detail cannot replay refresh");
  });
  Case("detail_action_navigation",()=>{
   var c=new NavigationController();c.OpenBag();c.SettleBag();c.SettleGear();var action=c.BagView.OpenDetail();action();A(c.Gear.IsOpen&&!c.Bag.IsOpen&&c.Gear.Pending&&Writes(c)==0,"current detail opens fresh read");
   for(int kind=0;kind<7;kind++){var b=new NavigationController();b.OpenBag();b.SettleBag();b.SettleGear();var old=b.BagView.OpenDetail();int n=b.GearRequests.Count;b.BagView.MutateDetail(kind);old();A(b.GearRequests.Count==n&&!b.Gear.IsOpen,"detail boundary "+kind);}
  });
  Case("awaiting_world_order",()=>{
   var c=new NavigationController();c.OpenBag();foreach(var r in c.BagReplies(c.BagRequests.Last(),world:32))c.DeliverBag(r);A(c.Bag.Status=="AwaitingWorld"&&c.GearRequests.Count==0,"synthetic ahead-of-world");c.AdvanceWorld(32);c.Refresh();A(c.Bag.Status=="Confirmed"&&c.GearRequests.Count==0,"Observe confirms without Receive callback");c.ExplicitRefresh();c.SettleBag();A(c.GearRequests.Count==1,"explicit admitted receive schedules background");
   // Synthetic reducer sequence only; no real Host dispatch ordering defect is asserted.
  });
  Case("no_player_runtime_claim",()=>{A(args[2]=="navigation"&&args[4]=="none","explicit limited scope argv");A(cases==19,"all nineteen behavioral cases completed");var c=new NavigationController();c.ReadyGear();A(c.Context!.Default1267 is null&&c.GearRequests.All(q=>q.Default1267 is null)&&c.Gear.Last!.Default1267 is null,"published optional22 APIs preserve actual default14 navigation");});
  A(cases==20,"exact matrix cases");Console.WriteLine($"PASS inventory navigation: {cases} cases, {assertions} assertions; real reducers/codecs and exact callbacks, explicit doubles; no full Main/Host/Store/game proof.");
  Console.WriteLine($"PASS default14 Golden v2: {Checks.Count} real wire assertions; current main03107259 reducers, default14 agreement null.");
 }
}
