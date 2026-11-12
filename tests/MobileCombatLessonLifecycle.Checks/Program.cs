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
    private static void Reject(Action action,string reason,string label)
    {try{action();}catch(InvalidDataException e)when(e.Message==reason){Check(true,label);return;}throw new InvalidOperationException("expected_reason:"+reason);}
    private static Packet Wire<T>(ushort opcode,T value) where T:Versioned
    {using var stream=new MemoryStream(FrameCodec.EncodeJson(opcode,value));return FrameCodec.ReadAsync(stream).GetAwaiter().GetResult()??throw new InvalidOperationException("fixture_eof");}
    private static OrdinaryCombatState State(bool support39=false,bool learned39=false)=>new()
    {
        CharacterId=701,Generation=1,ActorRevision=3,PlayerRevision=3,Enabled=true,Saved=true,
        PolicyId="new-mobile-l2-practice-gs35-v1",CombatNamespace="new-mobile-practice/gs35-v1",ContactKey="yesou",
        MovementSession=new string('a',32),PositionRevision=7,Provenance="current-main lifecycle fixture",
        Learned=learned39?[new(35,1,1),new(39,1,1)]:[new(35,1,1)],
        Combat=new(){CharacterId=701,Generation=1,SkillId=35,SkillLevel=1,Gas=10,MaxGas=10,Saved=true,Enabled=true}
    };
    private sealed class Fixture
    {
        internal readonly MobileBootstrapClient Owner;internal readonly GameUi Ui=new();internal readonly BusinessMain Main;
        internal readonly New_OrdinaryObject Npc=new();
        internal Fixture(bool support39=false){Owner=new(support39);Owner.OrdinaryScope.Expected=Npc;Main=new(Owner,Ui);}
        internal void Install(OrdinaryCombatState state)
        {if(!Owner.TryRequestCombatPracticeState())throw new InvalidOperationException("fixture_request_rejected");Reply(state);}
        internal void Reply(OrdinaryCombatState state,bool accepted=true)
        {
            string id=Owner.PendingId;ushort request=Owner.PendingOpcode;
            if(request==OrdinaryCombatOp.StateRequest)Owner.Feed(Wire(OrdinaryCombatOp.State,state with{RequestId=id}));
            else Owner.Feed(Wire(OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId=id,RequestOpcode=request,Accepted=accepted,Saved=accepted,Code=accepted?"":"fixture_rejected",State=state}));
        }
        internal void Changed(OrdinaryCombatState state)=>Owner.Feed(Wire(OrdinaryCombatOp.Changed,state));
        internal void Offer39()
        {
            Install(State(true));Main.Tick();Main.OpenNpc(Npc,39);
            Reply(State(true));Main.TickLesson();
            Reply(State(true) with{CanLearn=true,LearningToken=new string('b',64),OfferedSkillId=39});Main.TickLesson();
        }
    }
    private static void CloseAndLateLearningReply()
    {
        var f=new Fixture(true);f.Offer39();var oldButton=f.Ui.ActionForChecks!;
        oldButton.PressForChecks();string id=f.Owner.PendingId;int sent=f.Owner.Sent.Count;
        f.Main.CloseLesson();
        Check(f.Owner.HasPending&&f.Owner.RegisteredPendingForChecks==1,"close_preserves_learning_correlation");
        Check(!f.Ui.MobileCombatLessonOpen,"close_retires_lesson_view_only");
        oldButton.PressForChecks();Check(f.Owner.Sent.Count==sent,"closed_view_cannot_repeat_learn");
        f.Reply(State(true,true) with{OfferedSkillId=39});f.Main.TickLesson();
        Check(!f.Owner.HasPending&&f.Owner.RegisteredPendingForChecks==0&&f.Owner.DeadlineCompletedForChecks(id),"late_reply_completes_real_correlation");
        Check(f.Owner.OwnsForChecks(39)&&!f.Ui.MobileCombatLessonOpen,"late_accepted_state_updates_book_without_reopen");
        f.Main.OpenNpc(f.Npc,39);
        Check(f.Owner.PendingOpcode==OrdinaryCombatOp.StateRequest&&f.Owner.Sent.Count==sent+1,"explicit_reopen_requests_fresh_state");
        Check(f.Owner.Sent.Count(x=>x.Opcode==OrdinaryCombatOp.Learn)==1,"no_automatic_learning_resend");
    }
    private static void PrematureReopen()
    {
        var f=new Fixture(true);f.Offer39();f.Ui.ActionForChecks!.PressForChecks();string oldId=f.Owner.PendingId;int sent=f.Owner.Sent.Count;
        f.Main.CloseLesson();f.Main.OpenNpc(f.Npc,39);
        Check(f.Owner.PendingId==oldId&&f.Owner.Sent.Count==sent,"early_reopen_keeps_pending_and_sends_nothing");
        f.Reply(State(true,true) with{OfferedSkillId=39});f.Main.TickLesson();
        Check(!f.Owner.HasPending&&f.Owner.OwnsForChecks(39),"old_request_reply_settles_after_early_reopen");
        Check(f.Owner.Sent.Count==sent,"early_reopen_does_not_queue_hidden_open");
        f.Ui.ActionForChecks?.PressForChecks();
        Check(f.Owner.Sent.Count==sent,"early_reopen_view_does_not_relearn");
        f.Main.CloseLesson();f.Main.OpenNpc(f.Npc,39);
        Check(f.Owner.Sent.Count==sent+1&&f.Owner.PendingOpcode==OrdinaryCombatOp.StateRequest,"after_terminal_explicit_reopen_can_query");
    }
    private static void RetirementAndLatePacket()
    {
        var f=new Fixture(true);f.Offer39();var button=f.Ui.ActionForChecks!;button.PressForChecks();
        string id=f.Owner.PendingId;int sent=f.Owner.Sent.Count;
        var late=Wire(OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId=id,RequestOpcode=OrdinaryCombatOp.Learn,Accepted=true,Saved=true,State=State(true,true)});
        f.Owner.RetirePracticeForChecks();
        Check(!f.Owner.HasPending&&f.Owner.RegisteredPendingForChecks==0&&f.Owner.DeadlineCompletedForChecks(id),"retirement_clears_pending_and_deadline");
        Check(f.Owner.CombatPractice.Lesson is null&&f.Owner.CombatPractice.State==MobileCombatPracticeLoadState.Unknown,"retirement_clears_cached_learning_snapshot");
        f.Owner.OrdinaryScope.Live=false;f.Main.TickLesson();button.PressForChecks();
        Check(!f.Ui.MobileCombatLessonOpen&&f.Owner.Sent.Count==sent,"retired_scope_retires_ui_and_callback");
        f.Owner.Feed(late);
        Check(f.Owner.CombatPractice.Lesson is null&&!f.Owner.OwnsForChecks(39),"late_retired_request_cannot_reinstall_book");
        f.Owner.OrdinaryScope=new(){Expected=f.Npc};f.Main.OpenNpc(f.Npc,39);string freshId=f.Owner.PendingId;
        f.Owner.Feed(late);
        Check(freshId!=id&&f.Owner.PendingId==freshId&&f.Owner.CombatPractice.Lesson is null,"old_reply_cannot_consume_new_scope_query");
        f.Reply(State(true));f.Main.TickLesson();
        Check(f.Owner.PendingOpcode==OrdinaryCombatOp.Open,"fresh_scope_state_precedes_new_open");
        Check(f.Owner.Sent.Count(x=>x.Opcode==OrdinaryCombatOp.Learn)==1,"retirement_does_not_auto_resend_learn");
    }
    private static int Main()
    {
        CloseAndLateLearningReply();PrematureReopen();RetirementAndLatePacket();
        if(checks.Count!=19)throw new InvalidOperationException("check_count:"+checks.Count);
        Console.WriteLine("PASS lesson_lifecycle "+checks.Count);return 0;
    }
}
