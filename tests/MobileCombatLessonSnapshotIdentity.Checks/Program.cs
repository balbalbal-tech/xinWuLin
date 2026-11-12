using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Packet=Jianxia2.Shared.Packet;
internal static class Program
{
    private static readonly HashSet<string> checks=[];
    private static void Check(bool ok,string label)
    {if(!ok||!checks.Add(label))throw new InvalidOperationException("check_failed_or_duplicate:"+label);Console.WriteLine("CHECK "+label);}
    private static Packet Wire<T>(ushort opcode,T value) where T:Versioned
    {using var stream=new MemoryStream(FrameCodec.EncodeJson(opcode,value));return FrameCodec.ReadAsync(stream).GetAwaiter().GetResult()??throw new InvalidOperationException("fixture_eof");}
    private static OrdinaryCombatState State(long serverTime=1000,int gas=8)=>new()
    {
        CharacterId=701,Generation=1,ActorRevision=3,PlayerRevision=3,Enabled=true,Saved=true,
        PolicyId="new-mobile-l2-practice-gs35-v1",CombatNamespace="new-mobile-practice/gs35-v1",ContactKey="yesou",
        MovementSession=new string('a',32),PositionRevision=7,Provenance="controlled Changed snapshot identity fixture",
        CanSupply=gas<10,LearningToken=new string('b',64),Learned=[new(35,1,1)],
        Combat=new(){CharacterId=701,Generation=1,SkillId=35,SkillLevel=1,Gas=gas,MaxGas=10,Saved=true,Enabled=true,ServerTimeMs=serverTime}
    };
    private sealed class Fixture
    {
        internal readonly MobileBootstrapClient Owner=new();internal readonly GameUi Ui=new();internal readonly BusinessMain Main;
        internal readonly New_OrdinaryObject Npc=new();
        internal Fixture(){Owner.OrdinaryScope.Expected=Npc;Main=new(Owner,Ui);}
        internal void Reply(OrdinaryCombatState state)
        {
            string id=Owner.PendingId;ushort request=Owner.PendingOpcode;
            if(request==OrdinaryCombatOp.StateRequest)Owner.Feed(Wire(OrdinaryCombatOp.State,state with{RequestId=id}));
            else Owner.Feed(Wire(OrdinaryCombatOp.Reply,new OrdinaryCombatReply{RequestId=id,RequestOpcode=request,Accepted=true,Saved=true,State=state}));
        }
        internal void SupplyOffer()
        {
            if(!Owner.TryRequestCombatPracticeState())throw new InvalidOperationException("fixture_request_rejected");
            Reply(State());Main.Tick();Main.OpenNpc(Npc);Reply(State());Main.TickLesson();Reply(State());Main.TickLesson();
        }
        internal void Changed(long serverTime)=>Owner.Feed(Wire(OrdinaryCombatOp.Changed,State(serverTime)));
    }
    private static void ForceCallback(Button button)
    {bool disabled=button.Disabled;button.Disabled=false;button.PressForChecks();button.Disabled=disabled;}
    private static void MainFlow()
    {
        var f=new Fixture();f.SupplyOffer();var old=f.Ui.ActionForChecks!;var oldLesson=f.Owner.CombatPractice.Lesson;
        string signature=f.Main.SignatureForSnapshotChecks;string text=f.Ui.TextForChecks;int sent=f.Owner.Sent.Count,panels=f.Ui.PanelCreates;
        Check(old is {Disabled:false}&&oldLesson is {CanSupply:true,Combat.Gas:8}&&!f.Owner.HasPendingCombatPracticeRequest,"server_offer_enables_real_supply_view");
        f.Main.TickLesson();f.Main.TickLesson();
        Check(ReferenceEquals(old,f.Ui.ActionForChecks)&&f.Ui.PanelCreates==panels,"unchanged_lesson_reference_does_not_rebuild_each_tick");
        // Controlled, protocol-valid Changed packet. No claim this is a live map25 Daxumi expiry.
        f.Changed(1001);
        Check(!ReferenceEquals(oldLesson,f.Owner.CombatPractice.Lesson)&&f.Owner.CombatPractice.Lesson is {ActorRevision:3,PlayerRevision:3,Combat.ServerTimeMs:1001}&&f.Owner.Sent.Count==sent,"real_receive_installs_new_lesson_at_equal_owner_revisions");
        ForceCallback(old);
        Check(f.Owner.Sent.Count==sent&&!f.Owner.HasPendingCombatPracticeRequest,"pre_tick_old_lesson_callback_remains_rejected");
        f.Main.TickLesson();var current=f.Ui.ActionForChecks!;
        Check(f.Main.SignatureForSnapshotChecks==signature&&f.Ui.TextForChecks==text&&!ReferenceEquals(old,current)&&f.Ui.PanelCreates==panels+1&&current is {Disabled:false},"same_signature_new_lesson_rebinds_visible_callback");
        ForceCallback(old);
        Check(f.Owner.Sent.Count==sent&&!f.Owner.HasPendingCombatPracticeRequest,"replaced_view_old_callback_cannot_submit");
        f.Main.TickLesson();
        Check(ReferenceEquals(current,f.Ui.ActionForChecks)&&f.Ui.PanelCreates==panels+1,"new_current_reference_remains_stable_between_packets");
        current.PressForChecks();string id=f.Owner.PendingId;
        Check(f.Owner.Sent.Count==sent+1&&f.Owner.PendingOpcode==OrdinaryCombatOp.Supply&&f.Owner.RegisteredPendingForChecks==1&&f.Owner.Sent[^1].Request is OrdinaryCombatSupplyRequest{LearningToken.Length:64,ExpectedActorRevision:3,ExpectedPlayerRevision:3},"explicit_current_callback_sends_one_real_supply");
        ForceCallback(current);
        Check(f.Owner.Sent.Count==sent+1&&f.Owner.PendingId==id&&f.Owner.CombatPractice.Lesson?.Combat?.Gas==8,"repeat_callback_preserves_pending_and_no_optimistic_gas");
        f.Main.CloseLesson();f.Reply(State(1002,10));f.Main.TickLesson();ForceCallback(current);ForceCallback(old);
        Check(!f.Ui.MobileCombatLessonOpen&&!f.Owner.HasPendingCombatPracticeRequest&&f.Owner.DeadlineCompletedForChecks(id)&&f.Owner.Sent.Count==sent+1,"close_then_late_reply_does_not_restore_old_callbacks_or_view");
    }
    private static int Main()
    {
        MainFlow();if(checks.Count!=10)throw new InvalidOperationException("check_count:"+checks.Count);
        Console.WriteLine("PASS lesson_snapshot_identity "+checks.Count);return 0;
    }
}
namespace Jianxia2.Client.Business
{
    public partial class BusinessMain
    {
        // Observes the actual production render signature; no alternate implementation.
        internal string SignatureForSnapshotChecks=>_mobileCombatLessonSignature;
    }
}
