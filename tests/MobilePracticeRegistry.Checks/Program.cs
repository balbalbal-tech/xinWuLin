using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;

// Tests the genuine managed backing registry, not an authenticated Host lease.
// No Host/Store type, socket, heartbeat, movement, skill dispatch or Lua entry.
internal static class Program
{
    private const string NavSha = "ff2144f41bddeb2e9f55f1076893e7d0776a91b9bfab05b5f1fdf8866e6ad293";
    private const string LiveReason = "Exact live registry/root/player/region selection lifetime required.";
    private const string MetricReason = "Metric admission mode/epoch/canonical mirror/resources mismatch.";
    private const string InputReason = "NEW mobile identity/resources/position outside exact idle profile.";
    private static readonly List<string> Checks = [];
    private static readonly NewMobileResourceState Resources = new(100, 100, 100, 100, 100, 100);
    private static readonly MetricFacing Facing = new(1, 0);

    private static void Check(bool value, string label)
    {
        if (!value || Checks.Contains(label)) throw new InvalidOperationException("check_failed_or_duplicate:" + label);
        Checks.Add(label);
    }
    private static void Reject<T>(Action action, string reason, string label, string? parameter = null)
        where T : Exception
    {
        try { action(); }
        catch (Exception error) when (error.GetType() == typeof(T))
        {
            bool message = parameter is null ? error.Message == reason :
                error is ArgumentException a && a.ParamName == parameter &&
                error.Message.StartsWith(reason + " (Parameter '", StringComparison.Ordinal);
            Check(message, label);
            return;
        }
        throw new InvalidOperationException("expected_exact_rejection:" + label);
    }
    private static NewMobileAdmissionInput Input(MetricNavigation navigation, MetricPoint point,
        long generation = 1, long epoch = 1, string peer = "fixture-peer")
    {
        if (!MetricProjection.TryBusinessMirror(point, navigation.Map, out var mirror))
            throw new InvalidOperationException("fixture_mirror");
        return new("fixture-account", "41", generation, peer, epoch, 100, 100, mirror.XQ16, mirror.YQ16);
    }
    private static NewMobileRuntimeHandle Prepare(NewMobileRuntimeRegistry registry, MetricNavigation nav,
        MetricPoint point, long generation = 1, long epoch = 1, string peer = "fixture-peer") =>
        registry.PrepareMetric(Input(nav, point, generation, epoch, peer), point, Facing, 1, Resources);

    private static void LifetimeChecks(MetricNavigation nav, MetricPoint spawn)
    {
        using var registry = new NewMobileRuntimeRegistry(nav, NewMobileAdmissionMode.MetricRepeatedV1);
        var first = Prepare(registry, nav, spawn);
        var original = registry.InspectPlayerBacking(first);
        Check(!registry.IsLive(first), "unpublished_not_live");
        Check(!original.ConnectionRegistered && original.PlayerPoolIndex > 0 && original.NpcPoolIndex > 0,
            "actual_unbound_backing");
        Check(original.RepresentedExtent == NewMobileRuntimeRegistry.NewPlayerRepresentedExtent &&
            original.KnownByteCount > 0, "real_backing_extent_and_known_bytes");
        Check(registry.FindOwnedPlayerBackingAddress(original.PlayerPoolIndex) == original.PlayerAddress,
            "owned_pool_resolves_address");
        object token = new(); // Intentionally opaque: the registry does not authenticate this Peer.
        Reject<InvalidOperationException>(() => registry.IsPlayerConnectionCurrent(first, token, 3),
            LiveReason, "unpublished_current_rejected");
        registry.BindPlayerConnection(first, token, 3);
        Check(registry.InspectPlayerBacking(first).ConnectionRegistered, "bind_sets_actual_registration");
        Check(registry.ReadPlayer32(first, original.PlayerAddress + 0x2fc) == 3, "actual_link_byte_readback");
        Reject<InvalidOperationException>(() => registry.BindPlayerConnection(first, token, 3),
            "NEW connection already bound or outside source-link domain.", "duplicate_bind_rejected");
        registry.Publish(first);
        Check(registry.IsLive(first) && registry.IsPlayerConnectionCurrent(first, token, 3), "published_exact_token_current");
        Check(!registry.IsPlayerConnectionCurrent(first, new object(), 3), "foreign_token_rejected");
        Check(!registry.IsPlayerConnectionCurrent(first, token, 4), "wrong_link_rejected");
        Reject<InvalidOperationException>(() => registry.BindPlayerConnection(first, new object(), 3),
            "NEW bind must precede runtime publication.", "late_bind_rejected");
        Reject<InvalidOperationException>(() => registry.UnbindPlayerConnection(first, new object()),
            "NEW exact connection registration required.", "foreign_unbind_rejected");
        Check(registry.IsPlayerConnectionCurrent(first, token, 3), "foreign_unbind_preserves_owner");
        var snapshot = registry.CaptureMetric(first);
        Check(snapshot.State.Lifetime == new MetricLifetime(41, 1, 1) && snapshot.State.Position == spawn,
            "actual_metric_identity_and_position");
        registry.UnbindPlayerConnection(first, token);
        Check(!registry.InspectPlayerBacking(first).ConnectionRegistered &&
            !registry.IsPlayerConnectionCurrent(first, token, 3), "unbound_not_current");
        Reject<InvalidOperationException>(() => registry.ReadPlayer32(first, original.PlayerAddress + 0x2fc),
            "NEW Player link is unreadable before successful registration.", "unbound_link_not_readable");
        registry.Retire(first);
        Check(!registry.IsLive(first), "retired_not_live");
        Reject<InvalidOperationException>(() => registry.InspectPlayerBacking(first), LiveReason, "retired_backing_rejected");
        var replacement = Prepare(registry, nav, spawn, generation: 2, epoch: 2, peer: "replacement-peer");
        var next = registry.InspectPlayerBacking(replacement);
        Check(next.SlotGeneration > original.SlotGeneration, "slot_generation_increases");
        Check(!ReferenceEquals(next.PlayerLifetime, original.PlayerLifetime) &&
            !ReferenceEquals(next.NpcLifetime, original.NpcLifetime), "replacement_lifetimes_distinct");
        Check(next.PlayerAddress == original.PlayerAddress, "persistent_address_reused_not_identity");
        object replacementToken = new();
        registry.BindPlayerConnection(replacement, replacementToken, 3);
        registry.Publish(replacement);
        Check(registry.IsPlayerConnectionCurrent(replacement, replacementToken, 3), "replacement_exact_token_current");
        Check(!registry.IsPlayerConnectionCurrent(replacement, token, 3), "old_token_cannot_authorize_replacement");
        Reject<InvalidOperationException>(() => registry.IsPlayerConnectionCurrent(first, token, 3),
            LiveReason, "old_handle_cannot_authorize_replacement");
        Check(registry.CaptureMetric(replacement).State.Lifetime == new MetricLifetime(41, 2, 2) &&
            replacement.Input.PeerId == "replacement-peer", "new_caller_generation_epoch_retained_not_authenticated");
        using (var foreign = new NewMobileRuntimeRegistry(nav, NewMobileAdmissionMode.MetricRepeatedV1))
            Reject<InvalidOperationException>(() => foreign.InspectPlayerBacking(replacement),
                "Exact registry slot required.", "foreign_registry_rejected");
        registry.Retire(replacement);
        Check(!registry.IsLive(replacement), "replacement_retired");
        // This lower layer does NOT authenticate or monotonically authorize the
        // caller's business epoch/generation. A new handle may repeat old values.
        var repeated = Prepare(registry, nav, spawn);
        object repeatedToken = new();
        registry.BindPlayerConnection(repeated, repeatedToken, 3);
        registry.Publish(repeated);
        Check(registry.CaptureMetric(repeated).State.Lifetime == new MetricLifetime(41, 1, 1),
            "caller_epoch_regression_not_authenticated_here");
        Check(repeated.SlotGeneration > replacement.SlotGeneration &&
            !registry.IsPlayerConnectionCurrent(repeated, token, 3), "repeated_numbers_still_new_backing_lease");
        registry.Retire(repeated);
        Check(!registry.IsLive(repeated), "repeated_number_handle_retired");
    }

    private static void InvalidInputs(MetricNavigation nav, MetricPoint spawn)
    {
        var good = Input(nav, spawn);
        // A rejected preparation must not strand its reserved real pool slot.
        void Case(string name, Action<NewMobileRuntimeRegistry> reject)
        {
            using var registry = new NewMobileRuntimeRegistry(nav, NewMobileAdmissionMode.MetricRepeatedV1);
            reject(registry);
            var after = Prepare(registry, nav, spawn);
            Check(registry.InspectPlayerBacking(after).PlayerPoolIndex > 0, name + ":pool_reusable");
            registry.Retire(after);
        }
        Case("generation0", r => Reject<ArgumentException>(() =>
            r.PrepareMetric(good with { CharacterGeneration = 0 }, spawn, Facing, 1, Resources),
            InputReason, "generation0:reject", "input"));
        Case("epoch0", r => Reject<ArgumentException>(() =>
            r.PrepareMetric(good with { SelectionEpoch = 0 }, spawn, Facing, 1, Resources),
            InputReason, "epoch0:reject", "input"));
        Case("noncanonical_character", r => Reject<ArgumentException>(() =>
            r.PrepareMetric(good with { CharacterId = "041" }, spawn, Facing, 1, Resources),
            "Canonical nonzero metric character identity required.", "noncanonical_character:reject"));
        Case("speed_epoch0", r => Reject<ArgumentException>(() =>
            r.PrepareMetric(good, spawn, Facing, 0, Resources), MetricReason, "speed_epoch0:reject"));
        Case("mirror_mismatch", r => Reject<ArgumentException>(() =>
            r.PrepareMetric(good with { XQ16 = good.XQ16 + 64 }, spawn, Facing, 1, Resources),
            MetricReason, "mirror_mismatch:reject"));
        Case("nonfinite_position", r => Reject<ArgumentException>(() =>
            r.PrepareMetric(good, new(double.NaN, spawn.Z), Facing, 1, Resources),
            MetricReason, "nonfinite_position:reject"));
        Case("invalid_facing", r => Reject<ArgumentException>(() =>
            r.PrepareMetric(good, spawn, new(0, 0), 1, Resources),
            "invalid_metric_initial_state", "invalid_facing:reject"));
        var outside = new MetricPoint(spawn.X + 1000, spawn.Z);
        Check(!nav.Contains(outside), "actual_nav_outside_fixture");
        var outsideInput = Input(nav, outside);
        Case("outside_navigation", r => Reject<ArgumentException>(() =>
            r.PrepareMetric(outsideInput, outside, Facing, 1, Resources),
            "invalid_metric_initial_state", "outside_navigation:reject"));
        Case("resource_mismatch", r => Reject<ArgumentException>(() =>
            r.PrepareMetric(good, spawn, Facing, 1, Resources with { Hp = 99 }),
            MetricReason, "resource_mismatch:reject"));
        Case("invalid_link", r =>
        {
            var handle = Prepare(r, nav, spawn);
            Reject<InvalidOperationException>(() => r.BindPlayerConnection(handle, new object(), 1800),
                "NEW connection already bound or outside source-link domain.", "invalid_link:reject");
            Check(!r.InspectPlayerBacking(handle).ConnectionRegistered, "invalid_link:no_registration");
            r.Retire(handle);
        });
        var disposed = new NewMobileRuntimeRegistry(nav, NewMobileAdmissionMode.MetricRepeatedV1);
        var retired = Prepare(disposed, nav, spawn);
        disposed.Dispose();
        try { disposed.InspectPlayerBacking(retired); }
        catch (ObjectDisposedException error)
        {
            Check(error.ObjectName == typeof(NewMobileRuntimeRegistry).FullName, "disposed_registry_rejected");
            return;
        }
        throw new InvalidOperationException("disposed_registry_did_not_reject");
    }

    private static int Main(string[] args)
    {
        try
        {
            if (args.Length != 2 || args[0] != "--navigation")
                throw new ArgumentException("usage: --navigation <exact10025-navigation.json.gz>");
            var path = Path.GetFullPath(args[1]);
            if (new FileInfo(path).Length != 77338) throw new InvalidDataException("navigation_source_length");
            byte[] payload = File.ReadAllBytes(path);
            if (Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant() != NavSha)
                throw new InvalidDataException("navigation_source_hash");
            var nav = MetricNavigation.LoadSnapshot(payload, true, MobileMapDefinition.Resolve(25, true));
            var spawn = new MetricPoint(nav.Map.SpawnX, nav.Map.SpawnZ);
            Check(nav.Map.MobileMapId == 25 && nav.Map.AllowsPortalTravel && nav.Contains(spawn), "real_navigation_spawn");
            LifetimeChecks(nav, spawn);
            InvalidInputs(nav, spawn);
            Console.WriteLine(JsonSerializer.Serialize(new { success = true, checks = Checks.Count, labels = Checks,
                scope = "real registry backing; opaque token is not authenticated Peer; no Host/Store/Lua/TCP" }));
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(JsonSerializer.Serialize(new { success = false, checks = Checks.Count,
                exception = error.GetType().FullName, reason = error.Message }));
            return 1;
        }
    }
}
