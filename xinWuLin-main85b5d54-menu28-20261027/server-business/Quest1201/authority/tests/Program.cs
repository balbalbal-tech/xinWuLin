using System.Collections.Immutable;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewQuest1201.Authority;

if (args.Length != 2) { Console.Error.WriteLine("Usage: QuestAuthority.Tests <frozen-policy.json> <new-isolated-fixtures-directory>"); return 64; }
var policy = PinnedPolicy.Load(File.ReadAllBytes(args[0]));
var checks = new List<object>(); int failed = 0;
void Assert(bool ok, string message = "assertion failed") { if (!ok) throw new Exception(message); }
void Throws(Action body) { try { body(); } catch (Exception e) when (e is JsonException or InvalidDataException or ArgumentException) { return; } throw new Exception("Expected strict parse failure"); }
void Test(string name, Action body) { try { body(); checks.Add(new { name, status = "PASS" }); } catch (Exception e) { failed++; checks.Add(new { name, status = "FAIL", error = e.GetType().Name + ": " + e.Message }); } }
Harness H() => new(policy);
void RejectedUnchanged(Harness h, Func<AuthorityReply> action, AuthorityDenial? reason = null)
{
    var before = h.Store.Current; var r = action(); Assert(r.Status == AuthorityStatus.Rejected, $"expected rejected, got {r.Status}/{r.Denial}");
    if (reason is not null) Assert(r.Denial == reason, $"expected {reason}, got {r.Denial}");
    Assert(ReferenceEquals(before, h.Store.Current)); Assert(r.Commit is null && r.Page is null);
}

Test("auth_accept_talk_submit_persists70_only_once", () => { var h=H(); h.Accept(); h.MoveVerifier(); var page=h.Begin(); Assert(h.Store.Current.Quest.Phase==QuestPhase.Active); var ack=h.Ack(page); Assert(ack.Status==AuthorityStatus.Committed && h.Store.Current.Quest.Phase==QuestPhase.Ready); var result=h.Service.ApplyIntent(h.Handle,h.Intent(QuestAction.Submit,"submit")); Assert(result.Status==AuthorityStatus.Committed && result.Commit!.PersistenceAcknowledged && result.Commit.Experience==70); var before=h.Store.Current; var again=h.Service.ApplyIntent(h.Handle,h.Intent(QuestAction.Submit,"submit_new")); Assert(again.Status==AuthorityStatus.Rejected && ReferenceEquals(before,h.Store.Current) && h.Store.Current.Quest.Experience==70); });
Test("begin_source_page_is_exact_pinned_content_not_progress",()=> {var h=H();h.Accept();h.MoveVerifier();var before=h.Store.Current;var p=h.Begin();Assert(p.SourceGroupId==1201200 && p.SourceDialogueId==1201200 && p.PageIndex==0 && p.PageCount==1);Assert(p.SourceText==policy.TalkDialogue[0] && Codec.Hash(Encoding.UTF8.GetBytes(p.SourceText))==QuestAuthority.TalkTextSha256);Assert(!p.EnginePresentationVerified && ReferenceEquals(before,h.Store.Current));Assert(p.PolicySha256==PinnedPolicy.RequiredSha256);});
Test("direct_client_Talk_intent_is_forbidden",()=>{var h=H();h.Accept();h.MoveVerifier();RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,h.Intent(QuestAction.Talk,"fake_client_talk")),AuthorityDenial.ClientTalkForbidden);});
Test("nonce_replay_is_rejected_not_model_replay",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();Assert(h.Ack(p).Status==AuthorityStatus.Committed);RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.UnknownDelivery);});
Test("random_unissued_delivery_is_rejected",()=>{var h=H();RejectedUnchanged(h,()=>h.Service.AcknowledgeLastPage(h.Handle,new(){SchemaVersion=1,DeliveryId=new string('a',32),PageIndex=0,CompletionNonce=new string('A',43)}),AuthorityDenial.UnknownDelivery);});
Test("incorrect_nonce_does_not_consume_legitimate_challenge",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();RejectedUnchanged(h,()=>h.Service.AcknowledgeLastPage(h.Handle,h.AckIntent(p) with {CompletionNonce=new string('A',43)}),AuthorityDenial.InvalidNonce);Assert(h.Ack(p).Status==AuthorityStatus.Committed);});
Test("expiry_at_exact30seconds_rejected",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Clock.Advance(TimeSpan.FromSeconds(30));RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.ExpiredDelivery);RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.UnknownDelivery);});
Test("29seconds_still_valid",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Clock.Advance(TimeSpan.FromSeconds(29));Assert(h.Ack(p).Status==AuthorityStatus.Committed);});
Test("clock_regression_rejected",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Clock.Advance(TimeSpan.FromSeconds(-1));RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.ExpiredDelivery);});
Test("wrong_page_consumes_bound_nonce_without_progress",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();RejectedUnchanged(h,()=>h.Service.AcknowledgeLastPage(h.Handle,h.AckIntent(p) with {PageIndex=1}),AuthorityDenial.WrongPage);RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.UnknownDelivery);});
Test("negative_page_rejected",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();RejectedUnchanged(h,()=>h.Service.AcknowledgeLastPage(h.Handle,h.AckIntent(p) with {PageIndex=-1}),AuthorityDenial.WrongPage);});
Test("new_begin_invalidates_previous_delivery",()=>{var h=H();h.Accept();h.MoveVerifier();var first=h.Begin();var second=h.Begin();Assert(first.DeliveryId!=second.DeliveryId && first.CompletionNonce!=second.CompletionNonce);RejectedUnchanged(h,()=>h.Ack(first),AuthorityDenial.UnknownDelivery);Assert(h.Ack(second).Status==AuthorityStatus.Committed);});
Test("service_restart_invalidates_inflight_nonce",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Service=new(policy,h.Store,h.Boundary,h.Clock);RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.UnknownDelivery);});
Test("auth_disconnect_hook_invalidates_nonce",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Service.OnDisconnected(h.Boundary.Session.SessionId,h.Boundary.Session.ConnectionGeneration);RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.UnknownDelivery);});
Test("disconnected_transport_rejected_without_hook",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Boundary.Session=h.Boundary.Session with {IsConnected=false};RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.SessionUnavailable);});
Test("connection_generation_change_rejects_old_nonce",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Boundary.Session=h.Boundary.Session with {ConnectionGeneration=2};RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.WrongSession);});
Test("other_authenticated_session_cannot_use_nonce",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();var original=h.Boundary.Session;h.Boundary.Session=original with {SessionId="other_authenticated_session"};RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.WrongSession);h.Boundary.Session=original;Assert(h.Ack(p).Status==AuthorityStatus.Committed);});
Test("wrong_character_binding_rejects",()=>{var h=H();h.Boundary.Session=h.Boundary.Session with {CharacterId="other_character"};RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,h.Intent(QuestAction.Accept,"accept")),AuthorityDenial.CharacterMismatch);});
Test("unauthenticated_transport_rejects",()=>{var h=H();h.Boundary.Session=h.Boundary.Session with {IsAuthenticated=false};RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,h.Intent(QuestAction.Accept,"accept")),AuthorityDenial.SessionUnavailable);});
Test("unknown_transport_handle_rejects",()=>{var h=H();RejectedUnchanged(h,()=>h.Service.ApplyIntent(new("unrecognized"),h.Intent(QuestAction.Accept,"accept")),AuthorityDenial.SessionUnavailable);});
Test("map_epoch_change_rejects_nonce",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.TrustedWorldUpdate(h.Store.Current.Position with {MapEpoch=10});RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.StaleWorld);});
Test("map_change_rejects_even_old_client_page",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.TrustedWorldUpdate(h.Store.Current.Position with {MapId=168,MapEpoch=10});RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.WorldFenceMismatch);});
Test("NPC_generation_change_rejects_nonce",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Boundary.EntityGeneration++;RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.StaleWorld);});
Test("NPC_source_changed_rejects_nonce",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Boundary.Npc=policy.Verifier with {SourceRecordSha256=new string('0',64)};RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.StaleWorld);});
Test("out_of_range_begin_does_not_issue_page",()=>{var h=H();h.Accept();h.MoveVerifier();h.TrustedWorldUpdate(h.Store.Current.Position with {X=9999});RejectedUnchanged(h,()=>h.Service.BeginTalk(h.Handle,h.Fence()),AuthorityDenial.ModelRejected);});
Test("walk_away_before_last_ack_rejected_nonce_consumed",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.TrustedWorldUpdate(h.Store.Current.Position with {X=9999});RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.ModelRejected);h.MoveVerifier();RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.UnknownDelivery);});
Test("move_within_range_then_ack_uses_current_store_position",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.TrustedWorldUpdate(h.Store.Current.Position with {X=policy.Verifier.Position.X+1});Assert(h.Ack(p).Status==AuthorityStatus.Committed);Assert(h.Store.Current.Quest.Receipts[^1].Context.PlayerPosition.X==policy.Verifier.Position.X+1);});
Test("provider_position_not_store_position_rejected",()=>{var h=H();h.Boundary.OverridePosition=h.Store.Current.Position with {X=9999};RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,h.Intent(QuestAction.Accept,"accept")),AuthorityDenial.WorldFenceMismatch);});
Test("begin_before_accept_rejected",()=>{var h=H();h.MoveVerifier();RejectedUnchanged(h,()=>h.Service.BeginTalk(h.Handle,h.Fence()),AuthorityDenial.WrongPhase);});
Test("begin_after_ready_rejected",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Ack(p);RejectedUnchanged(h,()=>h.Service.BeginTalk(h.Handle,h.Fence()),AuthorityDenial.WrongPhase);});
Test("wrong_source_target_accept_rejected",()=>{var h=H();h.MoveVerifier();RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,h.Intent(QuestAction.Accept,"accept")),AuthorityDenial.ModelRejected);});
Test("wrong_policy_failclosed",()=>{var h=H();var x=h.Intent(QuestAction.Accept,"accept");RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,x with {Fence=x.Fence with {PolicySha256=new string('0',64)}}),AuthorityDenial.WrongPolicyOrQuest);});
Test("other_quest_failclosed",()=>{var h=H();var x=h.Intent(QuestAction.Accept,"accept");RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,x with {Fence=x.Fence with {QuestId=1204}}),AuthorityDenial.WrongPolicyOrQuest);});
Test("stale_quest_revision_failclosed",()=>{var h=H();var x=h.Intent(QuestAction.Accept,"accept");RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,x with {Fence=x.Fence with {ExpectedQuestRevision=1}}),AuthorityDenial.StaleJournal);});
Test("stale_quest_checkpoint_failclosed",()=>{var h=H();var x=h.Intent(QuestAction.Accept,"accept");RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,x with {Fence=x.Fence with {ExpectedQuestCheckpoint=new string('0',64)}}),AuthorityDenial.StaleJournal);});
Test("stale_intent_epoch_failclosed",()=>{var h=H();var x=h.Intent(QuestAction.Accept,"accept");RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,x with {Fence=x.Fence with {MapEpoch=8}}),AuthorityDenial.StaleWorld);});
Test("client_cancel_unknown_action_failclosed",()=>{var h=H();RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,h.Intent((QuestAction)99,"cancel")),AuthorityDenial.InvalidIntent);});
Test("current_inventory_fills_before_submit_no_reward",()=>{var h=H();h.Accept();h.MoveVerifier();h.Ack(h.Begin());h.TrustedInventoryUpdate(Enumerable.Range(0,4096).ToImmutableSortedDictionary(i=>"item"+i,_=>1,StringComparer.Ordinal));RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,h.Intent(QuestAction.Submit,"submit")),AuthorityDenial.ModelRejected);Assert(h.Store.Current.Quest.Experience==0 && h.Store.Current.Inventory.Count==4096);});
Test("inventory_at_ack_uses_store_not_client_or_seed",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.TrustedInventoryUpdate(h.Store.Current.Inventory.Add("server_item",2));Assert(h.Ack(p).Status==AuthorityStatus.Committed);Assert(h.Store.Current.Quest.Receipts[^1].Context.Inventory["server_item"]==2 && h.Store.Current.Quest.Genesis.Inventory.Count==0);});
Test("store_CAS_conflict_consumes_nonce_without_reuse",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Store.Fault=FaultMode.Conflict;RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.CommitConflict);h.Store.Fault=FaultMode.None;RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.UnknownDelivery);Assert(h.Ack(h.Begin()).Status==AuthorityStatus.Committed);});
Test("fault_before_commit_latched_unknown_not_false_rollback",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Store.Fault=FaultMode.BeforeFaultLatch;var r=h.Ack(p);Assert(r.Status==AuthorityStatus.CommitOutcomeUnknown && r.Commit is null && h.Store.Current.Quest.Phase==QuestPhase.Active);});
Test("fault_after_commit_latched_unknown_not_false_failure",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Store.Fault=FaultMode.AfterFaultLatch;var r=h.Ack(p);Assert(r.Status==AuthorityStatus.CommitOutcomeUnknown && r.Commit is null && h.Store.Current.Quest.Phase==QuestPhase.Ready);});
Test("readable_after_commit_fault_reconciles_real_commit",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Store.Fault=FaultMode.AfterReadable;var r=h.Ack(p);Assert(r.Status==AuthorityStatus.Committed && r.Commit!.PersistenceAcknowledged && r.Commit.ReconciledAfterStoreError);});
Test("store_faulted_Read_no_success_UI",()=>{var h=H();h.Store.Latched=true;var r=h.Service.ApplyIntent(h.Handle,h.Intent(QuestAction.Accept,"accept"));Assert(r.Status==AuthorityStatus.CommitOutcomeUnknown && r.Commit is null);});
Test("world_and_auth_fence_is_held_through_every_commit",()=>{var h=H();h.Accept();h.MoveVerifier();h.Ack(h.Begin());h.Service.ApplyIntent(h.Handle,h.Intent(QuestAction.Submit,"submit"));Assert(h.Store.FencedCommitCount==3 && h.Boundary.EnterCount>=4);});
Test("two_simultaneous_ack_only_one_commit",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();var results=new AuthorityReply[2];Parallel.Invoke(()=>results[0]=h.Ack(p),()=>results[1]=h.Ack(p));Assert(results.Count(x=>x.Status==AuthorityStatus.Committed)==1 && results.Count(x=>x.Status==AuthorityStatus.Rejected)==1);Assert(h.Store.Current.Quest.Phase==QuestPhase.Ready && h.Store.Current.Quest.Receipts.Length==2);});
Test("malformed_nonce_schema_rejected",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();RejectedUnchanged(h,()=>h.Service.AcknowledgeLastPage(h.Handle,h.AckIntent(p) with {SchemaVersion=2}),AuthorityDenial.InvalidIntent);});
Test("short_nonce_rejected",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();RejectedUnchanged(h,()=>h.Service.AcknowledgeLastPage(h.Handle,h.AckIntent(p) with {CompletionNonce="short"}),AuthorityDenial.InvalidIntent);});
Test("wire_exact_intent_roundtrip",()=>{var h=H();var r=h.Intent(QuestAction.Accept,"accept");Assert(AuthorityWire.ParseIntent(AuthorityWire.EncodeForTests(r))==r);});
Test("wire_client_context_field_rejected",()=>{var h=H();var n=JsonNode.Parse(AuthorityWire.EncodeForTests(h.Intent(QuestAction.Accept,"accept")))!.AsObject();n["trustedContext"]=new JsonObject();Throws(()=>AuthorityWire.ParseIntent(Encoding.UTF8.GetBytes(n.ToJsonString())));});
Test("wire_fake_displayed_boolean_rejected",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();var n=JsonNode.Parse(AuthorityWire.EncodeForTests(h.AckIntent(p)))!.AsObject();n["actuallyDisplayed"]=true;Throws(()=>AuthorityWire.ParseLastPageAck(Encoding.UTF8.GetBytes(n.ToJsonString())));});
Test("wire_arbitrary_dialogue_group_rejected",()=>{var h=H();h.Accept();h.MoveVerifier();var n=JsonNode.Parse(AuthorityWire.EncodeForTests(h.Fence()))!.AsObject();n["groupId"]=9999;Throws(()=>AuthorityWire.ParseBeginTalk(Encoding.UTF8.GetBytes(n.ToJsonString())));});
Test("wire_missing_page_index_rejected",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();var n=JsonNode.Parse(AuthorityWire.EncodeForTests(h.AckIntent(p)))!.AsObject();n.Remove("pageIndex");Throws(()=>AuthorityWire.ParseLastPageAck(Encoding.UTF8.GetBytes(n.ToJsonString())));});
Test("wire_duplicate_field_rejected",()=>{var h=H();h.Accept();h.MoveVerifier();var text=Encoding.UTF8.GetString(AuthorityWire.EncodeForTests(h.Fence()));Throws(()=>AuthorityWire.ParseBeginTalk(Encoding.UTF8.GetBytes(text[..^1]+",\"questId\":1201}")));});
Test("wire_numeric_action_rejected",()=>{var h=H();var n=JsonNode.Parse(AuthorityWire.EncodeForTests(h.Intent(QuestAction.Accept,"accept")))!.AsObject();n["action"]=1;Throws(()=>AuthorityWire.ParseIntent(Encoding.UTF8.GetBytes(n.ToJsonString())));});
Test("wire_16KiB_bound_rejected",()=>Throws(()=>AuthorityWire.ParseIntent(new byte[16385])));
Test("fixed_validation_op_id_no_client_collision_DOS",()=>{var h=H();h.Accept("delivery_validation");h.MoveVerifier();Assert(h.Ack(h.Begin()).Status==AuthorityStatus.Committed);});

Test("source_page_response_contains_exact_request_and_scope",()=>{var h=H();h.Accept();h.MoveVerifier();var f=h.Fence();var result=h.Service.BeginTalk(h.Handle,f);var p=result.Page!;Assert(p.Scope.RequestId==f.RequestId && p.Scope.CharacterId==h.Store.Current.CharacterId && p.Scope.ConnectionGeneration==1 && p.Scope.MapEpoch==9 && p.Scope.EntityGeneration==5 && p.Scope.EntityId==policy.Verifier.EntityId && p.Scope.SpawnId==13420 && p.Scope.PrototypeId==1002 && p.Scope.SourceRecordSha256==policy.Verifier.SourceRecordSha256 && p.Scope.QuestRevision==1 && p.Scope.QuestCheckpoint==h.Store.Current.Quest.CheckpointSha256);});
Test("close_cancel_delivery_revokes_nonce_no_progress",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();var before=h.Store.Current;var r=h.Service.CancelDelivery(h.Handle,new(){SchemaVersion=1,DeliveryId=p.DeliveryId});Assert(r.Status==AuthorityStatus.Cancelled && ReferenceEquals(before,h.Store.Current));RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.UnknownDelivery);});
Test("other_session_cannot_cancel_delivery",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();var original=h.Boundary.Session;h.Boundary.Session=original with {SessionId="other_session"};RejectedUnchanged(h,()=>h.Service.CancelDelivery(h.Handle,new(){SchemaVersion=1,DeliveryId=p.DeliveryId}),AuthorityDenial.WrongSession);h.Boundary.Session=original;Assert(h.Ack(p).Status==AuthorityStatus.Committed);});
Test("trusted_world_invalidation_revokes_nonce",()=>{var h=H();h.Accept();h.MoveVerifier();var p=h.Begin();h.Service.OnWorldInvalidated(h.Boundary.Session.SessionId,1);RejectedUnchanged(h,()=>h.Ack(p),AuthorityDenial.UnknownDelivery);});
Test("empty_request_correlation_id_rejected",()=>{var h=H();var x=h.Intent(QuestAction.Accept,"accept");RejectedUnchanged(h,()=>h.Service.ApplyIntent(h.Handle,x with {Fence=x.Fence with {RequestId=""}}),AuthorityDenial.InvalidIntent);});
Test("wire_missing_request_correlation_rejected",()=>{var h=H();var n=JsonNode.Parse(AuthorityWire.EncodeForTests(h.Fence()))!.AsObject();n.Remove("requestId");Throws(()=>AuthorityWire.ParseBeginTalk(Encoding.UTF8.GetBytes(n.ToJsonString())));});
Test("cancel_wire_unknown_boolean_not_accepted",()=>{Throws(()=>AuthorityWire.ParseCancelDelivery(Encoding.UTF8.GetBytes("{\"schemaVersion\":1,\"deliveryId\":\"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa\",\"markCompleted\":true}")));});

FilesystemScenarios.Run(policy, args[1], Test);

Console.WriteLine(JsonSerializer.Serialize(new {schemaVersion=1,status=failed==0?"PASS":"FAIL",total=checks.Count,passed=checks.Count-failed,failed,policySha256=policy.Sha256,
    scope="authority fake fenced store + real FreshQuestStateStore filesystem seam; no engine", realFilesystemScenarios=4, fixturesRetained=true,nonceTtlSeconds=30,uiCapabilityMinted=false,actualEnginePresentationVerified=false,hostIntegrated=false,
    realAccountOrSaveRead=false,transientNonceValuesLogged=false,checks},new JsonSerializerOptions{WriteIndented=true}));
return failed==0?0:1;

sealed class ManualClock:TimeProvider
{
    private DateTimeOffset utc=new(2026,10,26,16,0,0,TimeSpan.Zero);private long ticks=TimeSpan.TicksPerSecond*1000;
    public override DateTimeOffset GetUtcNow()=>utc;
    public override long GetTimestamp()=>ticks;
    public override long TimestampFrequency=>TimeSpan.TicksPerSecond;
    public void Advance(TimeSpan delta){utc+=delta;ticks+=delta.Ticks;}
}
enum FaultMode{None,Conflict,BeforeFaultLatch,AfterFaultLatch,AfterReadable}
sealed class FakeStore:IQuestStateStore
{
    public QuestStoreSnapshot Current {get;private set;}
    public FaultMode Fault;public bool Latched;public Func<bool> FenceHeld=()=>false;public int FencedCommitCount;
    public FakeStore(PinnedPolicy policy){var q=QuestModel.CreateFreshSeed(policy);var n=policy.Publisher;Current=new(0,new string('0',64),"fresh_character_1",q.Genesis.Name,new(1,9,0,n.Position.X,n.Position.Y,n.Position.Z),q.Genesis.Inventory,q,QuestModel.InventorySha256(q.Genesis.Inventory));Current=Current with{AggregateSha256=Digest(Current)};}
    public QuestStoreSnapshot Read(){if(Latched)throw new QuestStoreFaultedException("fake latch");return Current;}
    public QuestStoreSnapshot CommitQuest(QuestStoreSnapshot expected,ApplyResult proposal)
    {
        if(!FenceHeld())throw new Exception("Auth/world fence missing during commit");FencedCommitCount++;
        if(Latched)throw new QuestStoreFaultedException("fake latch");
        if(Fault==FaultMode.Conflict||expected.StoreRevision!=Current.StoreRevision||expected.AggregateSha256!=Current.AggregateSha256||proposal.ExpectedCheckpointSha256!=Current.Quest.CheckpointSha256||proposal.ExpectedInventorySha256!=Current.InventorySha256)throw new QuestStoreConflictException("fake CAS conflict");
        if(Fault==FaultMode.BeforeFaultLatch){Latched=true;throw new QuestStoreFaultedException("fake precommit fault");}
        Current=Current with{StoreRevision=Current.StoreRevision+1,Quest=proposal.State};Current=Current with{AggregateSha256=Digest(Current)};
        if(Fault==FaultMode.AfterFaultLatch){Latched=true;throw new QuestStoreFaultedException("fake postcommit fault");}
        if(Fault==FaultMode.AfterReadable)throw new QuestStoreFaultedException("fake readable postcommit error");
        return Current;
    }
    public void TrustedUpdate(QuestWorldPosition position,ImmutableSortedDictionary<string,int> inventory){Current=Current with{StoreRevision=Current.StoreRevision+1,Position=position,Inventory=inventory,InventorySha256=QuestModel.InventorySha256(inventory)};Current=Current with{AggregateSha256=Digest(Current)};}
    private static string Digest(QuestStoreSnapshot s)=>Codec.Hash(JsonSerializer.SerializeToUtf8Bytes(new{s.StoreRevision,s.CharacterId,s.Name,s.Position,s.InventorySha256,Quest=s.Quest.CheckpointSha256}));
}
sealed class FakeBoundary:ITrustedAuthorityBoundary
{
    public readonly object Sync=new();public AuthenticatedSession Session=new("test_session","fresh_character_1",1,true,true);public NpcIdentity Npc;
    public long EntityGeneration=5;public QuestWorldPosition? OverridePosition;public int EnterCount;private readonly FakeStore store;
    public FakeBoundary(FakeStore store,NpcIdentity npc){this.store=store;Npc=npc;}
    public AuthorityReply WithCurrent(TransportHandle handle,long targetEntityId,Func<TrustedAuthorityContext,AuthorityReply> body)
    {lock(Sync){EnterCount++;if(handle.OpaqueServerConnectionHandle!="test_transport"||!Session.IsAuthenticated||!Session.IsConnected)return AuthorityReply.Reject(AuthorityDenial.SessionUnavailable);if(targetEntityId!=Npc.EntityId)return AuthorityReply.Reject(AuthorityDenial.WrongNpc);return body(new(Session,OverridePosition??store.Current.Position,EntityGeneration,Npc));}}
}
sealed class Harness
{
    public FakeStore Store;public FakeBoundary Boundary;public ManualClock Clock=new();public QuestAuthority Service;public readonly TransportHandle Handle=new("test_transport");private readonly PinnedPolicy policy;
    public Harness(PinnedPolicy policy){this.policy=policy;Store=new(policy);Boundary=new(Store,policy.Publisher);Store.FenceHeld=()=>Monitor.IsEntered(Boundary.Sync);Service=new(policy,Store,Boundary,Clock);}
    private int requestSequence;
    public IntentFence Fence()=>new(){RequestId="request_"+Interlocked.Increment(ref requestSequence),SchemaVersion=1,PolicySha256=policy.Sha256,QuestId=1201,ExpectedQuestRevision=Store.Current.Quest.Revision,ExpectedQuestCheckpoint=Store.Current.Quest.CheckpointSha256,MapId=Store.Current.Position.MapId,MapEpoch=Store.Current.Position.MapEpoch,EntityGeneration=Boundary.EntityGeneration,TargetEntityId=Boundary.Npc.EntityId};
    public QuestIntent Intent(QuestAction action,string operation)=>new(){Fence=Fence(),Action=action,OperationId=operation};
    public void Accept(string op="accept"){var r=Service.ApplyIntent(Handle,Intent(QuestAction.Accept,op));if(r.Status!=AuthorityStatus.Committed)throw new Exception("Accept failed: "+r.Denial);}
    public void MoveVerifier(){Boundary.Npc=policy.Verifier;TrustedWorldUpdate(new(1,9,Store.Current.Position.Revision+1,policy.Verifier.Position.X,policy.Verifier.Position.Y,policy.Verifier.Position.Z));}
    public void TrustedWorldUpdate(QuestWorldPosition p){lock(Boundary.Sync){Store.TrustedUpdate(p,Store.Current.Inventory);}}
    public void TrustedInventoryUpdate(ImmutableSortedDictionary<string,int> inventory){lock(Boundary.Sync){Store.TrustedUpdate(Store.Current.Position,inventory);}}
    public DialoguePage Begin(){var r=Service.BeginTalk(Handle,Fence());if(r.Status!=AuthorityStatus.PageIssued)throw new Exception("Begin failed: "+r.Denial+"/"+r.ModelFailure);return r.Page!;}
    public LastPageAck AckIntent(DialoguePage page)=>new(){SchemaVersion=1,DeliveryId=page.DeliveryId,PageIndex=page.PageIndex,CompletionNonce=page.CompletionNonce};
    public AuthorityReply Ack(DialoguePage page)=>Service.AcknowledgeLastPage(Handle,AckIntent(page));
}
