using Jianxia2.Client.Business;
using System.Text.Json;
internal static class Program
{
 private const string Running="正在接近已点击怪物；到普攻距离后按服务器确认连续普攻。新点击/界面/按键取消。";
 private const string Cancelled="NEW 已取消本次自动接近／连续普攻；已发送的攻击和步行仍由服务器处理。";
 private const string Ended="NEW 本次自动接近／连续普攻已结束；需要攻击时请重新点击怪物。已发送的攻击和步行仍由服务器处理。";
 private static int checks;
 private static void Check(bool value,string name){if(!value)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
 private static NewConfiguredWorldMain Start(){var m=new NewConfiguredWorldMain();m.Request();return m;}
 private static int Main(string[] args)
 {
  try
  {
   if(args.SequenceEqual(new[]{"--before-expected-gap"}))
   {
    var input=Start();int writes=input.NoticeWrites;input.InputOnly();input.Tick();
    Check(input.Clean&&!input.HasNoticeOwner&&input.NoDispatch&&input.Notice==Running&&input.NoticeWrites==writes,"before_input_silently_leaves_owned_running");
    var ground=Start();int gw=ground.NoticeWrites;ground.DispatchGround();ground.Tick();
    Check(ground.Clean&&!ground.HasNoticeOwner&&ground.OneGroundWalk&&ground.Notice==Running&&ground.NoticeWrites==gw,"before_real_input_then_unhandled_move_leaves_running");
    Console.WriteLine(JsonSerializer.Serialize(new{scope="current project before-change source expected gap",checks,native=false,fullMain=false}));return 0;
   }
   if(args.Length!=0)throw new ArgumentException("candidate takes no arguments");
   var own=Start();int ownWrites=own.NoticeWrites;own.InputOnly();
   Check(own.Clean&&!own.HasNoticeOwner&&own.NoDispatch&&own.Notice==Cancelled&&own.NoticeWrites==ownWrites+1,"owned_input_reports_only_local_cancellation");
   own.DispatchGround();own.Tick();
   Check(own.Clean&&own.OneGroundWalk&&own.Notice==Cancelled&&own.NoticeWrites==ownWrites+1,"later_move_does_not_rewrite_or_send_extra_action");
   var direct=Start();direct.GroundOnly();
   Check(direct.Clean&&direct.OneGroundWalk&&direct.Notice==Cancelled,"real_unhandled_move_without_prior_input_also_reports");
   var same=Start();same.WriteNotice(Running);var token=same.CurrentToken;int sw=same.NoticeWrites;same.DispatchGround();same.Tick();
   Check(same.Clean&&same.OneGroundWalk&&same.Notice==Running&&same.NoticeWrites==sw&&same.Owns(token),"newer_identical_header_write_survives_real_input_and_move");
   var other=Start();other.WriteNotice("newer error or task status");int ow=other.NoticeWrites;other.InputOnly();
   Check(other.Clean&&other.NoDispatch&&other.Notice=="newer error or task status"&&other.NoticeWrites==ow,"newer_different_header_write_survives");
   var retired=Start();retired.RetireGeneration();int rw=retired.NoticeWrites;retired.InputOnly();
   Check(retired.Clean&&retired.Notice==Running&&retired.NoticeWrites==rw&&retired.NoDispatch,"retired_local_generation_cannot_publish_cancel");
   var label=Start();label.ReplaceLabel(Running);int lw=label.NoticeWrites;label.InputOnly();
   Check(label.Clean&&label.Notice==Running&&label.NoticeWrites==lw,"replacement_label_is_not_old_display_owner");
   var replaced=Start();replaced.ReplaceIntentWithoutNotice();int iw=replaced.NoticeWrites;replaced.InputOnly();
   Check(replaced.Clean&&replaced.Notice==Running&&replaced.NoticeWrites==iw,"same_value_new_intent_does_not_inherit_old_notice");
   var passive=Start();passive.Expire();passive.Tick();
   Check(passive.Clean&&passive.NoDispatch&&passive.Notice==Ended,"passive_tick_keeps_distinct_ended_notice");
   var silent=Start();int cw=silent.NoticeWrites;silent.SilentCancel();silent.Tick();
   Check(silent.Clean&&silent.NoDispatch&&silent.Notice==Running&&silent.NoticeWrites==cw,"default_lifecycle_cancel_remains_silent");
   var reenter=Start();reenter.OnNextLabelWrite(()=>reenter.Request(17));reenter.InputOnly();
   Check(reenter.Active&&reenter.Entity==17&&reenter.HasNoticeOwner&&reenter.Notice==Running&&reenter.NoDispatch,"input_notice_reentry_preserves_new_same_entity_intent");
   reenter.Expire();reenter.Tick();
   Check(reenter.Clean&&reenter.Notice==Ended,"reentrant_input_intent_keeps_own_end_notice");
   var moved=Start();moved.OnNextLabelWrite(()=>moved.Request(18));moved.GroundOnly();
   Check(moved.Active&&moved.Entity==18&&moved.HasNoticeOwner&&moved.Notice==Running&&moved.OneGroundWalk,"move_notice_reentry_does_not_clobber_new_intent_or_wire");
   moved.Expire();moved.Tick();
   Check(moved.Clean&&moved.Notice==Ended&&moved.OneGroundWalk,"reentrant_move_intent_keeps_own_end_notice");
   var menu=Start();int mw=menu.NoticeWrites;menu.DismissHudMenu();menu.InputOnly();
   Check(menu.Active&&menu.HasNoticeOwner&&menu.Notice==Running&&menu.NoticeWrites==mw&&menu.NoDispatch,"source_hud_consumed_input_keeps_existing_exception");
   if(checks!=15)throw new Exception("candidate count");
   Console.WriteLine(JsonSerializer.Serialize(new{scope="controlled exact Input and UnhandledInput + Move + whole ClickAttack/Intent/HeaderOwnership",checks,native=false,fullMain=false,network=false}));return 0;
  }
  catch(Exception error){Console.Error.WriteLine(error.ToString());return 1;}
 }
}
