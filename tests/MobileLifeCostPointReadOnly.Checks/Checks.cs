using System.Buffers.Binary;
using System.Linq;
using System.Text.Json;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;

internal static class Checks
{
    private static int assertions;
    private static readonly List<object> groups = new();
    private static void Check(bool condition, string name)
    { assertions++; if (!condition) throw new InvalidOperationException(name); }
    private static void Group(string name, Action action)
    { int start = assertions; action(); groups.Add(new { name, assertions = assertions - start }); Console.WriteLine("PASS " + name); }
    private static byte[] Body(uint first = 10, ulong opaque = ulong.MaxValue)
    {
        byte[] b = new byte[24];
        BinaryPrimitives.WriteUInt32LittleEndian(b, first);
        BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(4), uint.MaxValue);
        BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(8), 30);
        BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(12), 40);
        BinaryPrimitives.WriteUInt64LittleEndian(b.AsSpan(16), opaque); return b;
    }
    private static RpcResponse Reply(ulong sequence, byte[]? body = null, int error = 0, bool eof = true) =>
        MobileWorldCodec.DecodeRpcResponse(MobileWorldCodec.EncodeRpcResponse(new(body ?? Body(), sequence, error, eof)));
    private static MobileBootstrapClient Confirmed()
    {
        var c = new MobileBootstrapClient();
        c.SetLifeCostPointServerCapabilityConfirmed(true); // test-only supported peer
        return c;
    }
    private static ulong Start(MobileBootstrapClient c)
    { Check(c.TryRequestLifeCostPoints(out ulong sequence), "query starts"); return sequence; }
    private static void Invalid(Action action, string name)
    {
        bool rejected = false;
        try { action(); } catch (Exception e) when (e is ProtocolException or InvalidDataException) { rejected = true; }
        Check(rejected, name);
    }
    public static int Main()
    {
        Group("owner_sequence_duplicate", () =>
        {
            var c = Confirmed(); c.SeedSharedSequence(7);
            Check(c.Connection.Sent.Count == 0 && c.LifeCostPoints.State == MobileLifeCostPointLoadState.Unknown, "no automatic query");
            ulong q = Start(c); Check(q == 8, "shared allocator not reset or stolen");
            var sent = c.Connection.Sent.Single().Packet;
            Check(sent.Opcode == 603 && BinaryPrimitives.ReadUInt32LittleEndian(sent.Payload) == 2 &&
                MobileWorldCodec.DecodeLifeSkillCostPointRequest(sent).Sequence == q, "real CostPoint2 wire");
            Check(!c.TryRequestLifeCostPoints(out _) && c.Connection.Sent.Count == 1, "pending does not resend");
            Check(!c.Handle(Reply(7)) && c.LifeCostPoints.State == MobileLifeCostPointLoadState.Loading, "unknown sequence falls through");
            Check(c.Handle(Reply(q)), "owned response handled");
            var loaded = c.LifeCostPoints.Info;
            Check(loaded is { DailyAddedJingLi: 10, DailyAddedQiLi: uint.MaxValue, ItemAddedJingLi: 30, ItemAddedQiLi: 40, NextRecoverTime: ulong.MaxValue }, "all raw fields preserved");
            Check(c.Handle(Reply(q, Body(99))) && c.LifeCostPoints.Info == loaded, "duplicate cannot replace result");
            ulong next = Start(c); Check(next == 9 && c.LifeCostPoints.Info is null, "new explicit read clears old result");
            Check(c.Handle(Reply(q)) && c.LifeCostPoints.PendingSequence == next && c.LifeCostPoints.Info is null, "old response cannot cover new pending");
            c.ScopeEpoch++; Check(c.Handle(Reply(next)) && c.LifeCostPoints.State == MobileLifeCostPointLoadState.Unknown, "map owner change retires response");
            ulong auth = Start(c); c.AuthenticationGeneration++;
            Check(c.Handle(Reply(auth)) && c.LifeCostPoints.Info is null, "auth owner change cannot adopt");
            ulong character = Start(c); c.Character++;
            Check(c.Handle(Reply(character)) && c.LifeCostPoints.State == MobileLifeCostPointLoadState.Unknown, "character owner change cannot adopt");
        });
        Group("timeout_close_manual_retry", () =>
        {
            var c = Confirmed(); ulong first = Start(c);
            c.Now = 4999; Check(c.LifeCostPoints.State == MobileLifeCostPointLoadState.Loading, "before timeout");
            c.Now = 5000; Check(c.LifeCostPoints is { State: MobileLifeCostPointLoadState.Error, Error: "timeout", Info: null, PendingSequence: null }, "timeout is not zero balance");
            Check(c.Connection.Sent[0].Token.IsCancellationRequested, "expired queued write cancelled");
            Check(c.Connection.Sent.Count == 1, "timeout does not auto retry");
            ulong next = Start(c);
            Check(c.Handle(Reply(first, Array.Empty<byte>(), 17)) && c.LifeCostPoints.PendingSequence == next, "late error does not cover retry");
            Check(c.Handle(Reply(next, Body(22))) && c.LifeCostPoints.Info?.DailyAddedJingLi == 22, "manual retry succeeds");
            ulong closing = Start(c); c.CancelLifeCostPointQuery();
            Check(c.LifeCostPoints.State == MobileLifeCostPointLoadState.Unknown && c.Connection.Sent.Count == 3, "close only retires");
            ulong reopen = Start(c);
            Check(c.Handle(Reply(closing)) && c.LifeCostPoints.PendingSequence == reopen && c.LifeCostPoints.Info is null, "old panel response cannot cover reopened query");
            Invalid(() => c.Handle(Reply(closing, new byte[23])), "known stale malformed body still rejected");
            Check(c.LifeCostPoints.PendingSequence == reopen, "malformed stale never publishes values");
        });
        Group("send_and_rpc_failure", () =>
        {
            var c = Confirmed(); c.Connection.Mode = SendMode.SynchronousFailure; Start(c);
            Check(c.LifeCostPoints is { State: MobileLifeCostPointLoadState.Error, Error: "send_failed", Info: null }, "sync failure is explicit");
            c.Connection.Mode = SendMode.TaskFailure; Start(c);
            Check(c.LifeCostPoints is { State: MobileLifeCostPointLoadState.Error, Error: "send_failed", Info: null }, "Task failure is explicit");
            c.Connection.Mode = SendMode.TaskCancelled; Start(c);
            Check(c.LifeCostPoints is { State: MobileLifeCostPointLoadState.Error, Error: "send_failed", Info: null }, "Task cancellation is not data");
            c.Connection.Mode = SendMode.Complete; ulong pending = Start(c);
            Check(c.LifeCostPoints.State == MobileLifeCostPointLoadState.Loading, "completed send Task is not a response");
            Invalid(() => c.Handle(Reply(pending, eof: false)), "nonfinal response rejects");
            Invalid(() => c.Handle(Reply(pending, new byte[1], 2)), "error body rejects");
            Check(c.Handle(Reply(pending, Array.Empty<byte>(), 2)) && c.LifeCostPoints is { State: MobileLifeCostPointLoadState.Error, Error: "rpc_2", Info: null }, "server error remains unavailable");
            c.Connection.Mode = SendMode.DisconnectedCompletion; Start(c);
            Check(c.LifeCostPoints is { State: MobileLifeCostPointLoadState.Unknown, Info: null, CanQuery: false }, "disconnected completed Task retires owner");
        });
        Group("bounded_tombstones_and_connection_reset", () =>
        {
            var c = Confirmed();
            for (uint i = 1; i <= 64; i++)
            {
                ulong q = Start(c); Check(q == i && c.Handle(Reply(q, Body(i))), "owned bounded read completes");
            }
            Check(c.LifeCostPoints is { CanQuery: false, LocalQueryLimitReached: true }, "NEW local history cap visible");
            Check(!c.TryRequestLifeCostPoints(out _) && c.Connection.Sent.Count == 64, "65th query blocked locally");
            Check(c.Handle(Reply(1, Body(1))) && c.LifeCostPoints.Info?.DailyAddedJingLi == 64, "oldest duplicate retains ownership but not current value");
            c.CancelLifeCostPointQuery(); Check(c.LifeCostPoints.LocalQueryLimitReached && !c.TryRequestLifeCostPoints(out _), "close does not bypass history cap");
            c.ResetConnectionForCheck(); Check(!c.LifeCostPoints.LocalQueryLimitReached && c.LifeCostPoints.State == MobileLifeCostPointLoadState.Unknown, "new connection clears query records");
            c.SetLifeCostPointServerCapabilityConfirmed(true);
            ulong next = Start(c); Check(next == 65, "global sequence never reset by CostPoint reset");
            Check(!c.Handle(Reply(1)) && c.LifeCostPoints.PendingSequence == next, "previous connection sequence not adopted");
            Check(c.Handle(Reply(next, Body(65))) && c.LifeCostPoints.Info?.DailyAddedJingLi == 65, "new connection explicit response accepted");
        });
        Group("unconfirmed_capability_never_sends", () =>
        {
            var c = new MobileBootstrapClient(); c.SeedSharedSequence(7);
            Check(c.LifeCostPoints is { ServerCapabilityConfirmed: false, CanQuery: false, Info: null }, "default unconfirmed");
            Check(!c.TryRequestLifeCostPoints(out var none) && none == 0 && c.Connection.Sent.Count == 0, "default sends nothing");
            c.CancelLifeCostPointQuery();
            Check(!c.TryRequestLifeCostPoints(out _) && c.Connection.Sent.Count == 0, "close does not enable");
            Check(!c.Handle(Reply(99)) && !c.LifeCostPointServerCapabilityConfirmed, "unknown reply does not enable");
            c.SetLifeCostPointServerCapabilityConfirmed(true);
            Check(c.LifeCostPoints.CanQuery, "explicit test confirmation enables");
            ulong first = Start(c); Check(first == 8, "blocked requests consumed no sequence");
            c.SetLifeCostPointServerCapabilityConfirmed(false);
            Check(c.LifeCostPoints is { ServerCapabilityConfirmed: false, CanQuery: false, PendingSequence: null, Info: null }, "revoke retires pending");
            Check(c.Connection.Sent[0].Token.IsCancellationRequested, "revoke cancels queued write");
            Check(c.Handle(Reply(first)) && c.LifeCostPoints.Info is null, "tombstone retained and late result ignored");
            Check(!c.TryRequestLifeCostPoints(out _) && c.Connection.Sent.Count == 1, "revoked query blocked");
            c.SetLifeCostPointServerCapabilityConfirmed(true); ulong second = Start(c);
            Check(second == 9, "shared sequence preserved");
            Check(c.Handle(Reply(first)) && c.LifeCostPoints.PendingSequence == second, "old reply cannot cover new request");
            c.ConnectionGeneration++;
            Check(c.LifeCostPoints is { ServerCapabilityConfirmed: false, CanQuery: false, PendingSequence: null, Info: null }, "generation mismatch revokes use");
            Check(c.Connection.Sent[1].Token.IsCancellationRequested, "generation mismatch cancels write");
            Check(!c.TryRequestLifeCostPoints(out _) && c.Connection.Sent.Count == 2, "replacement needs confirmation");
            c.ResetConnectionForCheck();
            Check(!c.LifeCostPointServerCapabilityConfirmed && !c.Handle(Reply(first)), "reset clears capability and old tombstones");
            c.SetLifeCostPointServerCapabilityConfirmed(true); ulong third = Start(c);
            Check(third == 10 && c.Handle(Reply(third)) && c.LifeCostPoints.Info is not null, "confirmed replacement works in fake peer");
        });
        Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", group_count = groups.Count, assertions, groups }));
        return 0;
    }
}
