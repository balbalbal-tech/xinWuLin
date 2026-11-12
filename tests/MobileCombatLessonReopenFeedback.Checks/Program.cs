using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Packet=Jianxia2.Shared.Packet;
internal static class Program
{
    private static readonly HashSet<string> checks=[];
    private static void Check(bool ok,string label)
    {if(!ok||!checks.Add(label))throw new InvalidOperationException("check_failed_or_duplicate:"+label);Console.WriteLine("CHECK "+label);}
    private static Packet Wire<T>(ushort opcode,T value) where T:Versioned
    {using var stream=new MemoryStream(FrameCodec.EncodeJson(opcode,value));return FrameCodec.ReadAsync(stream).GetAwaiter().GetResult()??throw new InvalidOperationException("fixture_eof");}
    private static OrdinaryCombatState State(bool learned39=false)=>new()
    {
        CharacterId=701,Generation=1,ActorRevision=3,PlayerRevision=3,Enabled=true,Saved=true,
        PolicyId="new-mobile-l2-practice-gs35-v1",CombatNamespace="new-mobile-practice/gs35-v1",ContactKey="yesou",
        MovementSession=new string('a',32),PositionRevision=7,Provenance="new reopen-feedback timing fixture",
        Learned=learned39?[new(35,1,1),new(39,1,1)]:[new(35,1,1)],
        Combat=new(){CharacterId=701,Generation=1,SkillId=35,SkillLevel=1,Gas=10,MaxGas=10,Saved=true,Enabled=true}
    };
    private static OrdinaryCombatState Offer()=>State() with{CanLearn=true,LearningToken=new string('b',64),OfferedSkillId=39};
    private sealed class Fixture
    {
        internal readonly MobileBootstrapClient Owner=new(true);
        internal readonly GameUi Ui=new();internal readonly BusinessMain Main;
        internal readonly New_OrdinaryObject Npc=new();
        internal Fixture(){Owner.OrdinaryScope.Expected=Npc;Main=new(Owner,Ui);}
        internal void Reply(OrdinaryCombatState state,bool accepted=true,string code="")
        {
            string id=Owner.PendingId;ushort request=Owner.PendingOpcode;
            if(request==OrdinaryCombatOp.StateRequest)Owner.Feed(Wire(OrdinaryCombatOp.State,state with{RequestId=id}));
            else Owner.Feed(Wire(OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId=id,RequestOpcode=request,Accepted=accepted,Saved=accepted,Code=code,State=state}));
        }
        internal void Offer39()
        {
            if(!Owner.TryRequestCombatPracticeState())throw new InvalidOperationException("fixture_request_rejected");
            Reply(State());Main.Tick();FreshOffer();
        }
        internal void FreshOffer()
        {
            Main.OpenNpc(Npc,39);Reply(State());Main.TickLesson();Reply(Offer());Main.TickLesson();
        }
    }
    // Deliberately bypass only the doubled Button.Disabled flag to exercise real stale/current callback guards.
    private static void InvokeEvenIfDisabled(Button? button)
    {if(button is null)throw new InvalidOperationException("fixture_missing_action");bool old=button.Disabled;button.Disabled=false;button.PressForChecks();button.Disabled=old;}
    private static void LateReply(bool accepted)
    {
        string p=accepted?"accepted_":"rejected_";
        var f=new Fixture();f.Offer39();var original=f.Ui.ActionForChecks!;original.PressForChecks();
        string id=f.Owner.PendingId;int sent=f.Owner.Sent.Count;
        Check(f.Owner.HasPendingCombatPracticeRequest&&f.Owner.RegisteredPendingForChecks==1&&f.Owner.PendingOpcode==OrdinaryCombatOp.Learn&&!f.Owner.OwnsForChecks(39),p+"real_learn_waits_without_optimistic_ownership");
        bool preserved=true,waiting=true;var stale=new List<Button>{original};
        for(int i=0;i<3;i++)
        {
            f.Main.CloseLesson();f.Main.OpenNpc(f.Npc,39);f.Main.TickLesson();
            preserved&=f.Owner.HasPendingCombatPracticeRequest&&f.Owner.PendingId==id&&f.Owner.PendingOpcode==OrdinaryCombatOp.Learn&&f.Owner.RegisteredPendingForChecks==1&&f.Owner.Sent.Count==sent;
            waiting&=f.Ui.TextForChecks==MobileCombatLessonReopenFeedback.Message(true,true)&&f.Ui.ActionForChecks is {Disabled:true};
            stale.Add(f.Ui.ActionForChecks!);
        }
        Check(preserved,p+"three_early_close_reopens_preserve_id_and_send_nothing");
        Check(waiting,p+"every_blocked_reopen_displays_waiting");
        foreach(var button in stale)InvokeEvenIfDisabled(button);
        Check(f.Owner.Sent.Count==sent&&f.Owner.PendingId==id,p+"stale_and_current_callbacks_cannot_repeat_learn");
        // Warning is a doubled visible state, NOT a real timer, timeout or cancellation test.
        f.Owner.InjectWarningForChecks();f.Main.TickLesson();
        Check(f.Owner.PendingId==id&&f.Owner.HasPendingCombatPracticeRequest&&f.Owner.RegisteredPendingForChecks==1&&f.Ui.TextForChecks==MobileCombatLessonReopenFeedback.Message(true,true),p+"warning_keeps_pending_and_waiting_text");
        f.Owner.Feed(Wire(OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId="unrelated_request",RequestOpcode=OrdinaryCombatOp.Learn,Accepted=true,State=State(true)}));f.Main.TickLesson();
        Check(f.Owner.PendingId==id&&f.Owner.RegisteredPendingForChecks==1&&!f.Owner.DeadlineCompletedForChecks(id)&&!f.Owner.OwnsForChecks(39),p+"unrelated_reply_cannot_complete_current_request");
        // Rejection deliberately keeps every old render-signature field equal to the warning view.
        // The new reopen notice must itself trigger rendering after real Receive/Correlate ends pending.
        f.Reply(accepted?State(true) with{OfferedSkillId=39}:Offer(),accepted,accepted?"":"combat_response_waiting_for_completion");
        Check(!f.Owner.HasPendingCombatPracticeRequest&&f.Owner.RegisteredPendingForChecks==0&&f.Owner.DeadlineCompletedForChecks(id)&&f.Owner.OwnsForChecks(39)==accepted&&f.Owner.CombatPractice.State==(accepted?MobileCombatPracticeLoadState.Ready:MobileCombatPracticeLoadState.Error),p+"correlated_reply_completes_registry_and_preserves_outcome");
        f.Main.TickLesson();f.Main.TickLesson();
        Check(f.Ui.TextForChecks==MobileCombatLessonReopenFeedback.Message(true,false)&&f.Ui.ActionForChecks is {Disabled:true}&&f.Owner.Sent.Count==sent&&f.Owner.Sent.Count(x=>x.Opcode==OrdinaryCombatOp.Learn)==1,p+"reply_shows_neutral_refresh_without_auto_query_or_learn");
        foreach(var button in stale)InvokeEvenIfDisabled(button);InvokeEvenIfDisabled(f.Ui.ActionForChecks);
        Check(f.Owner.Sent.Count==sent&&!f.Owner.HasPendingCombatPracticeRequest,p+"completed_blocked_view_cannot_learn_or_supply");
        f.Main.CloseLesson();f.Main.OpenNpc(f.Npc,39);f.Main.TickLesson();
        foreach(var button in stale)InvokeEvenIfDisabled(button);
        Check(f.Owner.Sent.Count==sent+1&&f.Owner.PendingOpcode==OrdinaryCombatOp.StateRequest&&f.Owner.PendingId!=id&&f.Ui.TextForChecks!=MobileCombatLessonReopenFeedback.Message(true,false)&&f.Ui.TextForChecks!=MobileCombatLessonReopenFeedback.Message(true,true),p+"explicit_later_reopen_only_queries_state_and_clears_notice");
    }
    private static void CreationIdentityStillRequiresFreshOffer()
    {
        var f=new Fixture();f.Offer39();var stale=f.Ui.ActionForChecks!;int sent=f.Owner.Sent.Count;var guid=f.Npc.Guid;
        f.Npc.CreationIdentity=new();InvokeEvenIfDisabled(stale);
        Check(f.Npc.Guid==guid&&f.Owner.Sent.Count==sent&&!f.Owner.HasPendingCombatPracticeRequest,"creation_change_rejects_stale_callback_before_tick");
        f.Main.TickLesson();
        Check(!f.Ui.MobileCombatLessonOpen&&f.Owner.Sent.Count==sent,"creation_change_closes_old_lesson");
        f.FreshOffer();int fresh=f.Owner.Sent.Count;InvokeEvenIfDisabled(stale);
        Check(fresh==sent+2&&f.Owner.Sent.Count==fresh&&f.Owner.Sent.All(x=>x.Opcode!=OrdinaryCombatOp.Learn)&&f.Ui.ActionForChecks is {Disabled:false}&&MobileCombatLessonReopenFeedback.Message(false,true)==""&&MobileCombatLessonReopenFeedback.Message(false,false)=="","fresh_identity_offer_has_no_auto_learn_or_reopen_notice");
        f.Ui.ActionForChecks!.PressForChecks();f.Ui.ActionForChecks!.PressForChecks();
        Check(f.Owner.Sent.Count==fresh+1&&f.Owner.PendingOpcode==OrdinaryCombatOp.Learn&&f.Owner.RegisteredPendingForChecks==1&&!f.Owner.OwnsForChecks(39)&&f.Owner.Sent[^1].Request is OrdinaryCombatLearnRequest{LessonSkillId:39,LearningToken.Length:64},"fresh_identity_requires_one_explicit_learn");
    }
    private static int Main()
    {
        LateReply(true);LateReply(false);CreationIdentityStillRequiresFreshOffer();
        if(checks.Count!=24)throw new InvalidOperationException("check_count:"+checks.Count);
        Console.WriteLine("PASS lesson_reopen_feedback "+checks.Count);return 0;
    }
}
