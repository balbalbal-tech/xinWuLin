using Jianxia2.Client.Business;
using System.Text.Json;
internal static class Program
{
 private const string Running="正在接近已点击怪物；到普攻距离后按服务器确认连续普攻。新点击/界面/按键取消。";
 private const string Ended="NEW 本次自动接近／连续普攻已结束；需要攻击时请重新点击怪物。已发送的攻击和步行仍由服务器处理。";
 private static int checks;
 private static void Check(bool condition,string name)
 {if(!condition)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
 private static NewConfiguredWorldMain Start(){var main=new NewConfiguredWorldMain();main.Request();return main;}
 private static void Retired(string name,Action<NewConfiguredWorldMain> mutate)
 {var main=Start();mutate(main);main.Tick();Check(main.Clean&&main.NoDispatch&&main.Notice==Ended,name);}
 private static int Main(string[] args)
 {
  try
  {
   if(args.SequenceEqual(new[]{"--baseline-expected-gap"}))
   {
    var before=Start();before.Expire();before.Tick();
    Check(before.Clean&&before.NoDispatch&&before.Notice==Running,"before_change_expected_gap_stale_running_notice");
    Console.WriteLine(JsonSerializer.Serialize(new{scope="fixed eb348 before-change source expected-gap",checks,engine=false,fullMain=false}));return 0;
   }
   if(args.Length!=0)throw new ArgumentException("no candidate arguments");
   var idle=new NewConfiguredWorldMain();idle.WriteNotice("newer");int idleWrites=idle.NoticeWrites;idle.Tick();
   Check(idle.Notice=="newer"&&idle.NoticeWrites==idleWrites&&idle.NoDispatch,"inactive_tick_does_not_write");
   var live=Start();int liveWrites=live.NoticeWrites;live.Tick();
   Check(live.Active&&live.Notice==Running&&live.NoticeWrites==liveWrites&&live.NoDispatch,"live_wait_keeps_owned_notice");
   Retired("expired_local_intent_displays_ended",m=>m.Expire());
   Retired("missing_life_displays_ended",m=>m.RemoveLife());
   Retired("dead_life_displays_ended",m=>m.KillLife());
   Retired("new_life_generation_displays_ended",m=>m.ReplaceLife());
   Retired("retired_receive_owner_displays_ended",m=>m.RetireReceive());
   Retired("admission_lost_displays_ended",m=>m.DenyAdmission());
   Retired("pending_refs_clear_without_resending",m=>{m.SeedPending();m.Expire();});
   var newer=Start();newer.WriteNotice("newer task status");int newerWrites=newer.NoticeWrites;newer.Expire();newer.Tick();
   Check(newer.Clean&&newer.Notice=="newer task status"&&newer.NoticeWrites==newerWrites&&newer.NoDispatch,"different_newer_write_preserved");
   var same=Start();same.WriteNotice(Running);int sameWrites=same.NoticeWrites;same.Expire();same.Tick();
   Check(same.Clean&&same.Notice==Running&&same.NoticeWrites==sameWrites&&same.NoDispatch,"same_text_newer_write_preserved_by_token");
   var label=Start();label.ReplaceLabel(Running);int labelWrites=label.NoticeWrites;label.Expire();label.Tick();
   Check(label.Clean&&label.Notice==Running&&label.NoticeWrites==labelWrites,"same_text_replacement_label_preserved");
   var generation=Start();generation.RetireGeneration();generation.Tick();
   Check(generation.Clean&&generation.Notice==Running&&generation.NoDispatch,"retired_local_generation_cannot_write_old_notice");
   var owner=Start();owner.ReplaceIntentWithoutNotice();owner.Expire();owner.Tick();
   Check(owner.Clean&&owner.Notice==Running&&owner.NoDispatch,"new_intent_identity_does_not_inherit_old_notice");
   var repeated=Start();repeated.Expire();repeated.Tick();int endedWrites=repeated.NoticeWrites;repeated.Tick();
   Check(repeated.Notice==Ended&&repeated.NoticeWrites==endedWrites&&repeated.NoDispatch,"repeated_retired_tick_does_not_rewrite");
   var replace=Start();replace.SeedPending();replace.Request(18);replace.AcceptOldResult();replace.Tick();
   Check(replace.Active&&replace.Entity==18&&replace.Notice==Running&&replace.NoDispatch,"new_click_and_old_reply_keep_new_intent_notice");
   replace.Expire();replace.Tick();
   Check(replace.Clean&&replace.Notice==Ended&&replace.NoDispatch,"replacement_intent_owns_its_own_end_notice");
   var waiting=Start();waiting.WaitForHealth();int waitingWrites=waiting.NoticeWrites;waiting.Tick();
   Check(waiting.Active&&waiting.Notice==Running&&waiting.NoticeWrites==waitingWrites&&waiting.NoDispatch,"pending_complete_health_wait_is_not_retirement");
   var reentrant=new NewConfiguredWorldMain();reentrant.OnNextLabelWrite(()=>reentrant.WriteNotice(Running));reentrant.Request();int reentrantWrites=reentrant.NoticeWrites;reentrant.Expire();reentrant.Tick();
   Check(reentrant.Clean&&reentrant.Notice==Running&&reentrant.NoticeWrites==reentrantWrites,"write_return_token_does_not_claim_reentrant_same_text_write");
   var replacement=new NewConfiguredWorldMain();replacement.OnNextLabelWrite(()=>replacement.Request(18));replacement.Request();
   Check(replacement.Active&&replacement.Entity==18&&replacement.Notice==Running&&replacement.NoDispatch,"reentrant_new_request_preserves_new_intent");
   replacement.Expire();replacement.Tick();
   Check(replacement.Clean&&replacement.Notice==Ended&&replacement.NoDispatch,"outer_request_does_not_replace_reentrant_notice_owner");
   var sameEntity=new NewConfiguredWorldMain();sameEntity.OnNextLabelWrite(()=>sameEntity.Request(17));sameEntity.Request();bool sameEntityLive=sameEntity.Active&&sameEntity.Entity==17;sameEntity.Expire();sameEntity.Tick();
   Check(sameEntityLive&&sameEntity.Clean&&sameEntity.Notice==Ended&&sameEntity.NoDispatch,"same_entity_reentrant_new_intent_keeps_distinct_owner");
   Console.WriteLine(JsonSerializer.Serialize(new{scope="controlled whole ClickAttack + real Intent + header-write partial",checks,engine=false,fullMain=false,network=false}));return 0;
  }
  catch(Exception error){Console.Error.WriteLine(error.ToString());return 1;}
 }
}
