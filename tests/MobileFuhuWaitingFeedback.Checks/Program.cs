using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Business;
internal static class Program
{
    private static int checks;
    private static void Need(bool v,string message){if(!v)throw new InvalidOperationException(message);}
    private static void Check(string name,Action body){body();Console.WriteLine("CHECK:"+name);checks++;}
    private static void Reject(Action body,string error){try{body();}catch(InvalidDataException e){Need(e.Message==error,"wrong rejection "+e.Message);return;}throw new InvalidOperationException("expected "+error);}
    private static MobileBootstrapClient Expired(){var c=new MobileBootstrapClient();c.ReceiveStage(193);c.Now+=633;return c;}
    public static int Main(string[] args)
    {
        if(args.Length!=1)throw new ArgumentException("loaded identity output required");
        Check("no193_has_no_waiting_text",()=>{using var c=new MobileBootstrapClient();Need(c.CombatFuhuCastbar==default&&BusinessMain.Explain(c.CombatFuhuCastbar)=="","default");});
        Check("actual193_on_controlled_local_owner_starts_chant",()=>{using var c=new MobileBootstrapClient();c.ReceiveStage(193);var s=c.CombatFuhuCastbar;Need(s.Active&&!s.AwaitingStage&&s.DurationMs==633&&s.RemainingMs==633&&c.Events.Single().Kind==MobileCombatPracticeEventKind.Chant,"real193");});
        Check("one_ms_before_expiry_still_active",()=>{using var c=new MobileBootstrapClient();c.ReceiveStage(193);c.Now+=632;var s=c.CombatFuhuCastbar;Need(s.Active&&s.RemainingMs==1&&!s.AwaitingStage&&BusinessMain.Explain(s)=="","before");});
        Check("expiry_waits_without_advancing_or_releasing",()=>{using var c=Expired();var target=c.Target;var s=c.CombatFuhuCastbar;Need(!s.Active&&s.AwaitingStage&&s.RemainingMs==0&&c.Pending==7&&c.Instance==55&&ReferenceEquals(c.Target,target)&&c.Events.Count==1,"expiry is not ack");});
        Check("ready_nonroot_surface_gets_exact_new_text",()=>{using var c=Expired();Need(BusinessMain.Explain(c.CombatFuhuCastbar)=="\n伏虎气功：读条计时结束，等待服务器阶段确认。","text");});
        Check("error_priority_suppresses_text_without_cancel",()=>{using var c=Expired();c.Now+=5000;Need(c.CombatFuhuCastbar.AwaitingStage&&BusinessMain.Explain(c.CombatFuhuCastbar,ready:false)==""&&c.Pending==7&&c.Events.Count==1,"controlled not-ready suppresses; actual5s warning is unchanged external path");});
        Check("unknown_loading_not_ready_have_no_waiting_claim",()=>{using var c=Expired();foreach(var state in new[]{MobileCombatPracticeLoadState.Unknown,MobileCombatPracticeLoadState.Loading})Need(BusinessMain.Explain(c.CombatFuhuCastbar,ready:state==MobileCombatPracticeLoadState.Ready)=="","not ready");});
        Check("active_root_chant_keeps_priority",()=>{using var c=Expired();Need(BusinessMain.Explain(c.CombatFuhuCastbar,root:true)==""&&c.CombatFuhuCastbar.AwaitingStage,"root surface priority only");});
        Check("real194_removes_waiting_without_synthetic_completion",()=>{using var c=Expired();c.ReceiveStage(194);Need(c.CombatFuhuCastbar==default&&BusinessMain.Explain(c.CombatFuhuCastbar)==""&&c.Pending==7&&c.Events.Last().Kind==MobileCombatPracticeEventKind.Channel,"194");});
        Check("real195_after194_keeps_waiting_absent",()=>{using var c=Expired();c.ReceiveStage(194);c.ReceiveStage(195);Need(c.CombatFuhuCastbar==default&&BusinessMain.Explain(c.CombatFuhuCastbar)==""&&c.Events.Last().Kind==MobileCombatPracticeEventKind.Cast,"195");});
        Check("existing_unnegotiated_terminal_clears_timing",()=>{using var c=Expired();c.Terminal();Need(c.CombatFuhuCastbar==default&&BusinessMain.Explain(c.CombatFuhuCastbar)==""&&c.Events.Last().Kind==MobileCombatPracticeEventKind.ChantCancelled,"real terminal observer; not full2435");});
        Check("negotiated_stop_does_not_treat_empty_state_as197",()=>{using var c=Expired();c.StopEnabled=true;c.Terminal();Need(c.CombatFuhuCastbar.AwaitingStage&&c.Events.Count==1,"keep original197 requirement");});
        Check("actual_clear_timing_has_no_residual_feedback",()=>{using var c=Expired();c.ClearTiming();Need(c.CombatFuhuCastbar==default&&BusinessMain.Explain(c.CombatFuhuCastbar)==""&&c.Pending==7,"clear helper only; no invented197");});
        Check("real_scope_retirement_drops_waiting",()=>{using var c=Expired();var t=c.Target;c.OrdinaryScope.Retire();Need(c.CombatFuhuCastbar==default&&BusinessMain.Explain(c.CombatFuhuCastbar)==""&&c.Pending==7&&!t!.Alive,"scope retire");});
        Check("real83_recreation_does_not_transfer_waiting",()=>{using var c=Expired();var t=c.Target;c.Remove(28732);c.CreateOrRefresh(28732);Need(!ReferenceEquals(t,c.Find(28732))&&c.CombatFuhuCastbar==default&&BusinessMain.Explain(c.CombatFuhuCastbar)=="","no replacement");});
        Check("capability_or_life_revocation_hides_projection",()=>{using var c=Expired();c.Capability=false;Need(c.CombatFuhuCastbar==default,"capability");c.Capability=true;c.Living=false;Need(c.CombatFuhuCastbar==default&&BusinessMain.Explain(c.CombatFuhuCastbar)=="","life");});
        Check("stale_serial193_rejected_before_any_wait",()=>{using var c=new MobileBootstrapClient();Reject(()=>c.ReceiveStage(193,c.Stage(193) with{SpellSerial=6}),"mobile_combat_fuhu_timing_stage");Need(c.Events.Count==0&&c.CombatFuhuCastbar==default,"stale");});
        Check("zero_duration_is_not_expired_chant",()=>{using var c=new MobileBootstrapClient();var s=new MobileCombatFuhuCastbarSnapshot(false,7,55,0,0);Need(!s.AwaitingStage&&BusinessMain.Explain(s)=="","zero not timer expiry");Reject(()=>c.ReceiveStage(193,c.Stage(193) with{AnimationTime=0}),"mobile_combat_fuhu_timing_stage");});
        Check("missing_identity_or_inconsistent_snapshot_no_wait",()=>{foreach(var s in new MobileCombatFuhuCastbarSnapshot[]{new(false,0,55,633,0),new(false,7,0,633,0),new(true,7,55,633,0),new(false,7,55,633,-1)})Need(!s.AwaitingStage&&BusinessMain.Explain(s)=="","snapshot gates");});
        Check("repeated_projection_and_clear_leave_no_cached_text",()=>{using var c=Expired();var first=c.CombatFuhuCastbar;for(int i=0;i<4;i++){c.Now++;Need(c.CombatFuhuCastbar==first&&BusinessMain.Explain(first)!="","stable wait");}c.ClearTiming();Need(BusinessMain.Explain(c.CombatFuhuCastbar)==""&&c.Events.Count==1&&c.Pending==7,"no cache or extra events");});
        Need(checks==20,"exact count");LoadedIdentity.Write(args[0]);Console.WriteLine("PASS20");return 0;
    }
}
