using System;
using System.IO;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;

if (args.Length != 2 || args[0] is not ("baseline" or "fixed")) throw new ArgumentException("baseline|fixed fresh-identity-output");
bool baseline = args[0] == "baseline";
int count = 0;
void Must(bool value) { if (!value) throw new Exception("assertion_failed"); }
void Check(string label, Action action) { action(); count++; Console.WriteLine((baseline ? "BASELINE " : "CHECK ") + "missile_correlation " + label); }
void Reject(Action action)
{
    try { action(); }
    catch (InvalidDataException e) when (e.Message == "mobile_combat_cast_response") { return; }
    throw new Exception("expected_exact_mobile_combat_cast_response");
}
int Display(int root) => root switch {35=>11069,36=>11070,38=>11072,39=>11073,41=>11075,46=>11046,_=>root};
MobileSpellCastRequest Request(int root, uint serial = 7) => new(Display(root), serial, ObjGuid.Create(28732,10), new(0,0,0), 1, new(0,0,0), new(0,0,1));
OrdinaryCombatState EmptyState() => new() { Enabled = true, Saved = true, Code = "",
    Combat = new() { PendingCastId = "" } };
OrdinaryCombatState PendingState() => EmptyState() with { Combat = new() { PendingCastId = "controlled-committed-root" } };
void Reply(MobileBootstrapClient c, uint sn, ulong instance, int error) =>
    c.World(MobileWorldCodec.EncodeSpellCastResponse(new(sn, instance, error)));

if (baseline)
{
    foreach (int root in new[] {38,39,41})
    {
        var client = new MobileBootstrapClient(); var target = new object(); client.Begin(root, 7, target);
        Check(root + "_old_empty2435_erases_unanswered_SN_and_target", () =>
        { client.Changed(EmptyState()); Must(client.Pending == 0 && client.Target is null); });
        Check(root + "_following_legitimate188_fails_correlation", () => Reject(() => Reply(client,7,77,0)));
    }
    Check("old_server_fragment_omits_all_three_missile_rejections", () =>
    { foreach (int root in new[] {38,39,41}) Must(!ServerRejectionExcerpt.TryEncode(false,Request(root),out _)); });
    Check("old_committed_missile_is_mislabelled_not_executed", () =>
    {
        var server = new ServerOutcomeFixture(); server.Route(true,11072);
        Must(!server.PeerClosed && !server.GlobalRecovery && server.ChangedCount == 1 && server.Output.Count == 1);
        Must(MobileWorldCodec.DecodeSystemAnnouncement(server.Output[0]).StartsWith("练习施招未执行：",StringComparison.Ordinal));
    });
    Must(count == 8);
    LoadedIdentity.Write(args[1]);
    Console.WriteLine("REPRODUCED missile_correlation 8 expected_old_defect_checks");
    return;
}

foreach (int root in new[] {38,39,41})
{
    var client = new MobileBootstrapClient(); var target = new object(); client.Begin(root,7,target);
    Check(root + "_old_empty2435_preserves_unanswered_SN_and_target", () =>
    { client.Changed(EmptyState()); Must(client.Pending == 7 && client.Instance == 0 && ReferenceEquals(client.Target,target)); });
    Check(root + "_warning_and_repeated_empty_state_do_not_cancel", () =>
    {
        client.Tick(5000); Must(client.State == MobileCombatPracticeLoadState.Error && client.Error == "combat_response_waiting_for_completion");
        client.Changed(EmptyState()); client.Changed(EmptyState());
        Must(client.Pending == 7 && client.Instance == 0 && ReferenceEquals(client.Target,target));
    });
    Check(root + "_matching188_binds_once_and_cannot_be_rejected_or_replaced", () =>
    {
        Reply(client,7,77,0); Must(client.Pending == 7 && client.Instance == 77 && ReferenceEquals(client.Target,target));
        Reject(() => Reply(client,7,0,1)); Reject(() => Reply(client,7,78,0));
        Must(client.Pending == 7 && client.Instance == 77 && ReferenceEquals(client.Target,target));
        // Real normal sender order:188,195,Changed(pending).195 owner/event
        // validation is deliberately outside this local correlation fixture.
        client.Changed(PendingState());
        Must(client.Pending == 7 && client.Instance == 77 && client.Lesson?.Combat?.PendingCastId == "controlled-committed-root");
    });
    Check(root + "_actual_sender_pending_then_terminal_state_completes_existing_fence", () =>
    { client.Changed(EmptyState()); Must(client.Pending == 0 && client.Instance == 77 && ReferenceEquals(client.Target,target)); });
    var nextTarget = new object(); client.Begin(root,8,nextTarget);
    Check(root + "_late_issued188_cannot_bind_or_clear_new_SN", () =>
    { Reply(client,7,77,0); Reply(client,7,0,1); Must(client.Pending == 8 && client.Instance == 0 && ReferenceEquals(client.Target,nextTarget)); });
    Check(root + "_server_fragment_encodes_matching_failure_and_client_wait_is_released", () =>
    {
        Must(ServerRejectionExcerpt.TryEncode(false,Request(root,8),out var packet));
        var reply = MobileWorldCodec.DecodeSpellCastResponse(packet!); Must(reply.SpellSerial == 8 && reply.InstanceId == 0 && reply.Error == 1);
        client.World(packet!); Must(client.Pending == 0 && client.Target is null && client.Instance == 0 && client.State == MobileCombatPracticeLoadState.Error && client.Error == "mobile_practice_request_rejected");
        client.Changed(EmptyState()); Must(client.State == MobileCombatPracticeLoadState.Ready && client.Error == "");
    });
    Check(root + "_local_retirement_closes_pre_and_post188_wait_without_reusing_SN", () =>
    {
        foreach (bool accepted in new[] {false,true})
        {
            var retired = new MobileBootstrapClient();retired.Begin(root,7,new object());
            retired.Changed(EmptyState());if (accepted) {Reply(retired,7,77,0);retired.Changed(PendingState());}
            retired.RetireLocalCombat();Must(retired.LocalRetired && retired.Issued == 7);
            var current = new object();retired.Begin(root,8,current);
            Reply(retired,7,77,0);Reply(retired,7,0,1);
            Must(retired.Pending == 8 && retired.Instance == 0 && ReferenceEquals(retired.Target,current));
        }
    });
}
foreach (int root in new[] {35,36,46})
{
    Check(root + "_existing_nonstop_correlation_semantics_unchanged", () =>
    {
        var c = new MobileBootstrapClient(); var target = new object(); c.Begin(root,7,target);
        c.Changed(EmptyState()); Must(c.Pending == 7 && ReferenceEquals(c.Target,target));
        Reply(c,7,77,0); c.Changed(EmptyState()); Must(c.Pending == 0);
        c.Begin(root,8,target); Reply(c,7,77,0); Must(c.Pending == 8);
        Must(ServerRejectionExcerpt.TryEncode(false,Request(root,8),out var packet));c.World(packet!);
        Must(c.Pending == 0 && c.State == MobileCombatPracticeLoadState.Error);
    });
}
Check("server_middle_predicate_rejects_already_committed_roots", () =>
{ foreach (int root in new[] {35,36,38,39,41,46}) Must(!ServerRejectionExcerpt.TryEncode(true,Request(root),out _)); });
Check("server_middle_predicate_requires_decoded_nonzero_SN", () =>
{ Must(!ServerRejectionExcerpt.TryEncode(false,null,out _)); Must(!ServerRejectionExcerpt.TryEncode(false,Request(38,0),out _)); });
Check("server_middle_predicate_preserves_basic_exclusion_and_unknown_rejection", () =>
{ Must(!ServerRejectionExcerpt.TryEncode(false,Request(11001),out _)); Must(ServerRejectionExcerpt.TryEncode(false,Request(19999),out _)); });
Check("client_invalid_error_instance_preserves_unanswered_fence", () =>
{
    var c = new MobileBootstrapClient(); var target = new object(); c.Begin(38,7,target);
    Reject(() => Reply(c,7,0,2)); Reject(() => Reply(c,7,1,1)); Reject(() => Reply(c,7,0,0));
    Must(c.Pending == 7 && c.Instance == 0 && ReferenceEquals(c.Target,target));
});
Check("existing_stop_wait_is_not_bypassed_by_empty_state", () =>
{
    var c = new MobileBootstrapClient(); c.Begin(35,7,new object()); Reply(c,7,77,0); c.HoldExistingStop(true);
    c.Changed(EmptyState()); Must(c.Pending == 7); c.HoldExistingStop(false);c.Changed(EmptyState());Must(c.Pending == 0);
});
Check("client_future_and_zero_SN_remain_invalid", () =>
{
    var c = new MobileBootstrapClient(); var target = new object(); c.Begin(38,7,target);
    Reject(() => Reply(c,8,0,1)); Reject(() => Reply(c,0,0,1)); Must(c.Pending == 7 && ReferenceEquals(c.Target,target));
});
Check("completed_issued_SN_replies_are_inert", () =>
{
    var c = new MobileBootstrapClient(); c.Begin(38,7,new object());Reply(c,7,77,0);c.Changed(EmptyState());
    Reply(c,7,77,0);Reply(c,7,0,1);Must(c.Pending == 0 && c.Instance == 77);
});
Check("actual_error_route_treats_uncertain_replace_as_global_recovery", () =>
{
    foreach (var flags in new[] {(true,false,false),(false,true,false),(false,false,true)})
    {
        var server = new ServerOutcomeFixture();server.Route(false,11072,flags.Item1,flags.Item2,flags.Item3);
        Must(server.GlobalRecovery && server.Output.Count == 0 && server.ChangedCount == 0);
    }
});
Check("actual_committed_missile_error_retires_peer_without_failure188_or_false_notice", () =>
{
    foreach (int display in new[] {11072,11073,11075})
    {
        var server = new ServerOutcomeFixture();server.Route(true,display);
        Must(server.PeerRecovery && server.PeerClosed && !server.GlobalRecovery && server.Output.Count == 0 && server.ChangedCount == 0);
    }
});
Check("actual_committed_legacy_error_keeps_state_path_but_notice_is_neutral", () =>
{
    foreach (int display in new[] {11069,11070,11046})
    {
        var server = new ServerOutcomeFixture();server.Route(true,display);
        Must(!server.PeerClosed && !server.GlobalRecovery && server.Output.Count == 1 && server.ChangedCount == 1);
        Must(MobileWorldCodec.DecodeSystemAnnouncement(server.Output[0]).StartsWith("练习施招结果待同步：",StringComparison.Ordinal));
    }
});
Check("full_uncommitted_error_route_cannot_fake_authority_success", () =>
{
    var server = new ServerOutcomeFixture();bool blocked = false;
    try { server.Route(false,11072); }
    catch (NotSupportedException e) when (e.Message == "actual_authority_not_executed") { blocked = true; }
    Must(blocked && server.Output.Count == 0 && !server.PeerClosed);
});
Must(count == 35);
LoadedIdentity.Write(args[1]);
Console.WriteLine("PASS missile_correlation 35");
