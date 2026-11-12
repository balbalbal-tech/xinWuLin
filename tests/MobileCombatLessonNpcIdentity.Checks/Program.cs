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
    private static void FreshOffer(Fixture f,New_OrdinaryObject npc)
    {
        f.Main.OpenNpc(npc,39);
        f.Reply(State(true));f.Main.TickLesson();
        f.Reply(State(true) with{CanLearn=true,LearningToken=new string('c',64),OfferedSkillId=39});f.Main.TickLesson();
    }
    private static void CreationChangesWithSameGuid()
    {
        var f=new Fixture(true);f.Offer39();var old=f.Ui.ActionForChecks!;
        var guid=f.Npc.Guid;var identity=f.Npc.CreationIdentity;int sent=f.Owner.Sent.Count;
        f.Npc.CreationIdentity=new();old.PressForChecks();
        Check(f.Npc.Guid==guid&&!ReferenceEquals(identity,f.Npc.CreationIdentity),"creation_changed_same_guid_fixture");
        Check(f.Owner.Sent.Count==sent&&!f.Owner.HasPending,"old_confirm_rejects_new_creation_before_tick");
        f.Main.TickLesson();Check(!f.Ui.MobileCombatLessonOpen,"creation_change_closes_old_selection");
        FreshOffer(f,f.Npc);int fresh=f.Owner.Sent.Count;old.PressForChecks();
        Check(f.Owner.Sent.Count==fresh,"old_creation_button_stays_invalid_after_reopen");
        f.Ui.ActionForChecks!.PressForChecks();
        Check(f.Owner.Sent.Count==fresh+1&&f.Owner.Sent[^1].Request is OrdinaryCombatLearnRequest{LessonSkillId:39,LearningToken.Length:64},"fresh_creation_requires_fresh_offer_then_explicit_learn");
    }
    private static void DeathAndRevivalWithSameGuid()
    {
        var f=new Fixture(true);f.Offer39();var old=f.Ui.ActionForChecks!;
        var guid=f.Npc.Guid;int sent=f.Owner.Sent.Count;f.Npc.Dead=true;f.Npc.DeathIdentity=new();old.PressForChecks();
        Check(f.Npc.Guid==guid&&f.Owner.Sent.Count==sent,"dead_same_guid_rejects_old_confirm");
        f.Main.TickLesson();Check(!f.Ui.MobileCombatLessonOpen,"death_change_closes_old_selection");
        f.Npc.Dead=false;old.PressForChecks();
        Check(f.Owner.Sent.Count==sent&&!f.Owner.HasPending,"revival_does_not_restore_old_confirm");
        FreshOffer(f,f.Npc);int fresh=f.Owner.Sent.Count;old.PressForChecks();
        Check(f.Owner.Sent.Count==fresh&&f.Owner.Sent.All(x=>x.Opcode!=OrdinaryCombatOp.Learn),"new_death_identity_never_auto_learns");
        f.Ui.ActionForChecks!.PressForChecks();
        Check(f.Owner.Sent.Count==fresh+1&&f.Owner.PendingOpcode==OrdinaryCombatOp.Learn,"revival_fresh_offer_allows_one_explicit_learn");
    }
    private static void ReplacedEntryWithSameGuid()
    {
        var f=new Fixture(true);f.Offer39();var old=f.Ui.ActionForChecks!;int sent=f.Owner.Sent.Count;
        var replacement=new New_OrdinaryObject{Guid=f.Npc.Guid};f.Owner.OrdinaryScope.Expected=replacement;old.PressForChecks();
        Check(replacement.Guid==f.Npc.Guid&&f.Owner.Sent.Count==sent,"same_guid_replacement_rejects_old_entry_before_tick");
        f.Main.TickLesson();Check(!f.Ui.MobileCombatLessonOpen,"replaced_scope_entry_closes_old_selection");
        FreshOffer(f,replacement);int fresh=f.Owner.Sent.Count;old.PressForChecks();
        Check(f.Owner.Sent.Count==fresh,"old_entry_callback_cannot_target_replacement");
        f.Ui.ActionForChecks!.PressForChecks();
        Check(f.Owner.Sent.Count==fresh+1&&f.Owner.Sent.Count(x=>x.Opcode==OrdinaryCombatOp.Learn)==1,"replacement_entry_fresh_offer_one_explicit_learn");
        Check(!f.Owner.OwnsForChecks(39)&&!f.Owner.OwnsForChecks(42),"submission_and_identity_change_grant_no_skill_ownership");
    }
    private static void UnchangedIdentityRemainsUsable()
    {
        var f=new Fixture(true);f.Offer39();var button=f.Ui.ActionForChecks!;int sent=f.Owner.Sent.Count;
        f.Main.TickLesson();Check(ReferenceEquals(button,f.Ui.ActionForChecks),"unchanged_owner_does_not_rebuild_confirmation");
        button.PressForChecks();Check(f.Owner.Sent.Count==sent+1,"unchanged_identity_explicit_confirm_sends_once");
        button.PressForChecks();Check(f.Owner.Sent.Count==sent+1,"unchanged_identity_repeat_click_still_blocked");
        Check(f.Owner.HasPending&&f.Owner.PendingOpcode==OrdinaryCombatOp.Learn,"valid_confirm_remains_pending_until_reply");
        Check(!f.Owner.OwnsForChecks(39),"valid_confirm_does_not_optimistically_learn");
    }
    private static int Main()
    {
        CreationChangesWithSameGuid();DeathAndRevivalWithSameGuid();ReplacedEntryWithSameGuid();UnchangedIdentityRemainsUsable();
        if(checks.Count!=20)throw new InvalidOperationException("check_count:"+checks.Count);
        Console.WriteLine("PASS lesson_npc_identity "+checks.Count);return 0;
    }
}
