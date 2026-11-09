using System.Net.Security;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
internal static class RebindLevelEarnedChecks
{
 sealed class Clock:G.IMonotonicClock{public long Milliseconds=>Environment.TickCount64;}
 internal static async Task<(int Checks,byte[] Bytes)> Run(SslStream server,SslStream peer,NewRebindTaskTlsSelection selection,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding binding)
 {
  int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"EARNED LEVEL PASS {++checks} {n}");}
  using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(35));
  var serving=RebindUnifiedFrameRoute.AcceptAsync(server,selection,catalog,population,binding,new Clock(),stop.Token,enableLevel:true);
  using var client=await NewRebindUnifiedSelectedClient.OpenAsync(peer,RebindUnifiedFrameRoute.LevelIdentity(binding),NewRebindGuideFrameRoute.Identity(binding),RebindMovementFrameRoute.IdentitySha256,selection.Authorization.Result.SelectionId,()=>true,stop.Token,RebindLevelFrameHandler.IdentitySha256);
  using var route=await serving;var store=selection.Game.WorldSave.Aggregate;var lease=selection.Game.WorldSave.OwnerLease!;
  var config=Path.Combine(Directory.GetCurrentDirectory(),"config/new-configured-world");var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var world=new World(catalog);world.Refresh(store.Read());store.AttachGeneric(lease,store.Read(),world,new Clock());
  async Task<NewRebindLevelReply> Level(NewRebindLevelOperation op){var pending=route.ProcessNextAsync(stop.Token);var result=await client.LevelAsync(client.Current,op,stop.Token);Check(await pending,"level_reply_owner_live");return result;}
  async Task Refresh(){var pending=route.ProcessNextAsync(stop.Token);var result=await client.TaskAsync(client.Current,NewRebindGuideOperation.Cancel,0,stop.Token);Check(await pending&&result.RootSha256==store.Read().AggregateSha256,"explicit_refresh_no_retry");}
  async Task Move(double x,double z)
  {
   var pending=route.ProcessNextAsync(stop.Token);var result=await client.MoveAsync(client.Current,NewRebindMovementOperation.Destination,x,z,stop.Token);Check(await pending&&result.State!.Moving,"actual_wire_source_destination");
   while(result.State!.Moving){await Task.Delay(200,stop.Token);pending=route.ProcessNextAsync(stop.Token);result=await client.MoveAsync(client.Current,NewRebindMovementOperation.Advance,0,0,stop.Token);if(!await pending)throw new Exception("move_retired");}
   world.Refresh(store.Read());Check(Math.Abs(store.Read().Position.X-x)<.001&&Math.Abs(store.Read().Position.Z-z)<.001,"actual_server_timed_arrival");
  }
  void Normal(G.ActionKind action,G.NpcIdentity npc){world.Refresh(store.Read());var cap=store.PrepareGeneric(lease,store.Read(),1207,action,npc);world.Refresh(store.Read());Check(store.ConfirmGeneric(lease,store.Read(),cap).Status=="Applied","original1207_"+action);}
  await Refresh();var talk=startup.Binding.Get(1207);world.Set(talk.Publisher.Identity,talk.Publisher.X,talk.Publisher.Y,talk.Publisher.Z);await Move(talk.Publisher.X,talk.Publisher.Z);Normal(G.ActionKind.Accept,talk.Publisher.Identity);await Refresh();
  await Move(talk.Verifier.X,talk.Verifier.Z);world.Set(talk.Verifier.Identity,talk.Verifier.X,talk.Verifier.Y,talk.Verifier.Z);Normal(G.ActionKind.Talk,talk.Verifier.Identity);Normal(G.ActionKind.Submit,talk.Verifier.Identity);await Refresh();Check(store.Read().TotalExperience==70,"original_earned70_not_injected");
  var prepared=await Level(NewRebindLevelOperation.Prepare);Check(prepared.Code==NewRebindLevelCode.Prepared&&prepared.Level==1,"actual_wire_prepares_earned_level");
  await Refresh();bool retired=false;try{await client.LevelAsync(client.Current,NewRebindLevelOperation.Confirm,stop.Token);}catch(NewRebindUnifiedSelectedClient.InvalidIntentException){retired=true;}Check(retired,"same_root_task_read_invalidates_prepared_client_intent");
  var ui=new NewRebindLevelController(client);var showing=route.ProcessNextAsync(stop.Token);Check(await ui.PrepareAsync(stop.Token)&&await showing,"quote_display_prepares_same_real_reader");var closedDisplay=ui.Current!;Check(closedDisplay.ExperienceCost==10&&closedDisplay.AvailableExperience==70&&closedDisplay.Text.Contains("消耗经验 10"),"quote_displays_actual_source_cost_and_available_xp");var closing=route.ProcessNextAsync(stop.Token);await ui.CloseAsync(stop.Token);Check(await closing&&ui.Current is null&&!await ui.ConfirmAsync(closedDisplay,stop.Token),"closed_quote_cannot_confirm");
  var latePrepare=ui.PrepareAsync(stop.Token);await ui.CloseAsync(stop.Token);var lateServing=route.ProcessNextAsync(stop.Token);Check(!await latePrepare&&await lateServing&&ui.Current is null,"close_during_prepare_never_reopens_display");
  for(int level=2;level<=3;level++)
  {
   var before=store.Read();var preparingUi=route.ProcessNextAsync(stop.Token);Check(await ui.PrepareAsync(stop.Token)&&await preparingUi,"explicit_prepare_"+level);var shown=ui.Current!;Check(!await ui.ConfirmAsync(shown with{},stop.Token),"copied_display_cannot_confirm_"+level);Check(shown.FromLevel==level-1&&shown.ToLevel==level&&shown.ExperienceCost==(level==2?10:20)&&shown.AvailableExperience==before.AvailableExperience,"exact_source_quote_"+level);
   var confirmingUi=route.ProcessNextAsync(stop.Token);Check(await ui.ConfirmAsync(shown,stop.Token)&&await confirmingUi,"explicit_ui_confirm_"+level);Check(!await ui.ConfirmAsync(shown,stop.Token)&&ui.Current is null,"double_click_is_not_sent_"+level);var reply=ui.LastOutcome!;var after=store.Read();Check(reply.Code==NewRebindLevelCode.Confirmed&&reply.Level==level&&reply.Receipt==after.LevelProgress.Receipts[^1].Sha256&&after.StoreRevision==before.StoreRevision+1&&after.Position==before.Position&&after.TotalExperience==70,"wire_single_source_upgrade_"+level);
   Check(after.LevelProgress.Receipts[^1].Cost==(level==2?10:20),"original_durable_cost_"+level);
   bool duplicate=false;try{await client.LevelAsync(client.Current,NewRebindLevelOperation.Confirm,stop.Token);}catch(NewRebindUnifiedSelectedClient.InvalidIntentException){duplicate=true;}Check(duplicate,"confirmed_client_intent_cannot_repeat_"+level);
  }
  Check(store.Read().AvailableExperience==40,"earned70_spent30_available40");store.VerifyHistoryBytes();var bytes=store.ReadCommittedBytes();client.Dispose();Check(!await route.ProcessNextAsync(stop.Token),"client_eof_retires_owner");Check(ui.Current is null,"retired_owner_hides_display");return(checks,bytes);
 }
 sealed class World(NewConfiguredWorldCatalog catalog):G.ITrustedWorld
 {
  CombatQuestSnapshot current=null!;G.NpcIdentity? npc;double x,y,z;
  internal void Refresh(CombatQuestSnapshot s)=>current=s;internal void Set(G.NpcIdentity n,double a,double b,double c){npc=n;x=a;y=b;z=c;}
  public G.WorldContext Read()=>new(current.CharacterId,current.ConnectionGeneration,(uint)current.Position.MapId,current.Position.MapEpoch,current.Position.Revision,current.DerivedLevel,current.Quest.Genesis.CareerEnum,current.Quest.Genesis.Sect,0,0,current.PlayerLife!.Hp>0);
  public bool IsContact(G.NpcIdentity n){var p=current.Position;return n==npc&&n.MapId==p.MapId&&Math.Pow(p.X-x,2)+Math.Pow(p.Y-y,2)+Math.Pow(p.Z-z,2)<=2.25&&catalog.ContainsSegment((uint)p.MapId,p.X,p.Z,x,z);}
 }
}
