using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace ChanyuanCrossCandidate.Tests;

// SOURCE-ONLY. Not compiled or executed in this review. No production references,
// network writes, state injection, credentials, saves or gameplay implementation.
// Callers must supply actual observations from the independently pinned Host.
public static class ChanyuanCrossCandidateAssertions
{
    public const string ExpectedPolicy = "NEW-mobile-chanyuan45-standing-mana40-rebuild-v10";
    public const string ExpectedRuleSha = "4c9726c83fcaedd1ce32d9e7d0a7e2f12ac2889d98be9e7da4cc4c36d6ff71c5";
    public const string ExpectedCapabilitySha = "b40938079f50dacdd98531d1e212f5abce8d941c1fb2e44acdfd552678143eb2";
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    private static void Need(bool yes, string code)
    { if (!yes) throw new InvalidDataException("cross45_" + code); }
    private static object? Member(object owner, string name)
    {
        var type = owner.GetType();
        var field = type.GetField(name, Flags);
        if (field is not null) return field.GetValue(owner);
        var property = type.GetProperty(name, Flags);
        if (property is not null && property.GetIndexParameters().Length == 0) return property.GetValue(owner);
        throw new MissingMemberException(type.FullName, name);
    }
    private static object Required(object owner, string name) => Member(owner, name)
        ?? throw new InvalidDataException("cross45_missing_" + name);
    private static long Long(object owner, string name) => Convert.ToInt64(Required(owner, name));
    private static string Text(object owner, string name) => (string)Required(owner, name);
    private static string Json(object value, JsonSerializerOptions options) => JsonSerializer.Serialize(value, value.GetType(), options);

    public sealed record WindowObservation(uint Character, long PeerId, string Identity, long Started, long UnixBase,
        object ScopeReference, object RuntimeReference, long InterruptionEpoch, string DisplayStatus,
        string? BindingJson, string[] SampleJson, long? FirstMs, long? LastMs);

    // Raw records from the exact current Host. Binding and sample objects are
    // immutable production records; only the bounded array of references is copied.
    public sealed record WindowCapture(object HostGate, uint Character, long PeerId, string Identity,
        long Started, long UnixBase, object ScopeReference, object RuntimeReference, long InterruptionEpoch,
        string DisplayStatus, object? BindingReference, object[] SampleReferences, long? FirstMs, long? LastMs);

    // Resolve the actual selected peer, character, scope and runtime, not Values.Single(): observers may also
    // own sessions. Fails if the caller is not holding this exact Host's _gate.
    public static WindowCapture? CaptureWindowUnderHostGate(object host, object gate, uint character)
    {
        Need(ReferenceEquals(Required(host, "_gate"), gate) && Monitor.IsEntered(gate), "exact_host_gate_required");
        var sessions = (IDictionary)Required(host, "_mobileChanyuanSessions");
        var selected = (IDictionary)Required(host, "_selected");
        var peers = (IDictionary)Required(host, "_peers");
        var matched = new List<object>();
        foreach (object? item in sessions.Values)
        {
            if (item is null) throw new InvalidDataException("cross45_null_session");
            if (Convert.ToUInt32(Required(Required(item, "Scope"), "Character")) == character) matched.Add(item);
        }
        Need(matched.Count <= 1, "multiple_sessions_for_character");
        if (!selected.Contains(character))
        { Need(matched.Count == 0, "orphan_session_after_selection_retirement"); return null; }
        long peerId = Convert.ToInt64(selected[character]);
        Need(peers.Contains(peerId), "selected_peer_missing");
        object peer = peers[peerId] ?? throw new InvalidDataException("cross45_null_selected_peer");
        Need(Long(peer, "Id") == peerId && Long(peer, "Character") == character, "selected_peer_identity");
        if (!sessions.Contains(peerId))
        { Need(matched.Count == 0, "foreign_peer_owns_character_session"); return null; }
        object session = sessions[peerId] ?? throw new InvalidDataException("cross45_null_owned_session");
        Need(matched.Count == 1 && ReferenceEquals(matched[0], session), "selected_session_owner");
        object scope = Required(session, "Scope"), runtime = Required(session, "Runtime");
        Need(ReferenceEquals(Required(peer, "MobileWorld"), scope) &&
            ReferenceEquals(Required(scope, "Runtime"), runtime), "peer_scope_runtime_drift");
        object live = Required(session, "Live"); object? window = Member(live, "Window");
        object? binding = null; object[] samples = Array.Empty<object>();
        if (window is not null)
        {
            binding = Required(window, "Binding");
            Need(binding.GetType().Assembly == host.GetType().Assembly &&
                binding.GetType().FullName == "Jianxia2.BusinessHost.ChanyuanBinding", "immutable_binding_type");
            object sequence = Required(window, "Samples");
            int count = sequence is ICollection collection ? collection.Count : checked((int)Long(sequence, "Count"));
            Need(count > 0 && count <= 1024, "sample_bound");
            // Even a mismatched collection cannot enumerate without this bound.
            samples = ((IEnumerable)sequence).Cast<object>().Take(count + 1).ToArray();
            Need(samples.Length == count, "sample_count_changed");
            foreach (object sample in samples)
                Need(sample.GetType().Assembly == host.GetType().Assembly &&
                    sample.GetType().FullName == "Jianxia2.BusinessHost.ChanyuanSample", "immutable_sample_type");
        }
        return new(gate, character, peerId, Text(session, "Identity"), Long(session, "Started"), Long(session, "UnixBase"),
            scope, runtime, Long(live, "InterruptionEpoch"), Text(session, "DisplayStatus"), binding, samples,
            samples.Length == 0 ? null : Long(samples[0], "NowMs"),
            samples.Length == 0 ? null : Long(samples[^1], "NowMs"));
    }

    // All serialization is outside the exact Host gate. This does not recapture
    // later live state, so the binding/prefix remains the original finite capture.
    public static WindowObservation? MaterializeCapturedWindow(WindowCapture? capture, JsonSerializerOptions storeJson)
    {
        if (capture is null) return null;
        Need(!Monitor.IsEntered(capture.HostGate), "materialization_inside_host_gate");
        Need(capture.SampleReferences.Length <= 1024 &&
            (capture.BindingReference is null) == (capture.SampleReferences.Length == 0), "materialization_sample_bound");
        return new(capture.Character, capture.PeerId, capture.Identity, capture.Started, capture.UnixBase,
            capture.ScopeReference, capture.RuntimeReference, capture.InterruptionEpoch, capture.DisplayStatus,
            capture.BindingReference is null ? null : Json(capture.BindingReference, storeJson),
            capture.SampleReferences.Select(sample => Json(sample, storeJson)).ToArray(), capture.FirstMs, capture.LastMs);
    }

    public static void RequireCapability(string actualPolicy, int actualVersion, string actualRuleSha,
        string completeRules, string actualCapability)
    {
        string digest = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(actualRuleSha + "|" + completeRules))).ToLowerInvariant();
        Need(actualPolicy == ExpectedPolicy && actualVersion == 1 && actualRuleSha == ExpectedRuleSha,
            "independent_policy_drift");
        Need(completeRules.Length == 398 && digest == ExpectedCapabilitySha && actualCapability == digest,
            "complete_rules_capability");
    }

    // Values must be from actual AuthResult, not a synthesized successful tuple.
    // Login/Register share one production function; Resume is a second assignment.
    public static void RequireAuthTuple(bool expectedEnabled, string? policy, int version, string? sha)
    {
        Need(expectedEnabled
            ? policy == ExpectedPolicy && version == 1 && sha == ExpectedCapabilitySha
            : policy is null && version == 0 && sha is null, "auth_tuple");
    }

    public static void RequirePartial(WindowObservation before)
    {
        Need(before.FirstMs.HasValue && before.LastMs.HasValue &&
            before.LastMs.Value - before.FirstMs.Value >= 3000 &&
            before.LastMs.Value - before.FirstMs.Value < 9000, "actual_partial_required");
    }

    // acceptedActionMs must come from the real accepted action receipt/observed
    // event. A late fixture clock read after target readiness is not a boundary.
    public static void RequireSameRuntimeInterrupted(WindowObservation before, WindowObservation after,
        long acceptedActionMs, bool requireWrongWeaponEmpty)
    {
        RequirePartial(before);
        Need(before.Character == after.Character && before.PeerId == after.PeerId && before.Identity == after.Identity &&
            ReferenceEquals(before.ScopeReference, after.ScopeReference) &&
            ReferenceEquals(before.RuntimeReference, after.RuntimeReference), "interruption_owner");
        Need(after.InterruptionEpoch > before.InterruptionEpoch, "interruption_epoch");
        Need(after.FirstMs is null || after.FirstMs.Value >= acceptedActionMs, "old_partial_survived");
        if (requireWrongWeaponEmpty)
            Need(after.FirstMs is null && after.DisplayStatus == "weapon_required", "wrong_weapon_not_empty");
    }

    public static void RequireReselection(WindowObservation retired, WindowObservation fresh)
    {
        Need(retired.Character == fresh.Character && retired.Identity != fresh.Identity &&
            !ReferenceEquals(retired.ScopeReference, fresh.ScopeReference) &&
            !ReferenceEquals(retired.RuntimeReference, fresh.RuntimeReference), "new_runtime_required");
        Need(fresh.UnixBase > 0 && fresh.Started >= 0, "actual_creation_clock");
        if (fresh.FirstMs.HasValue) Need(fresh.FirstMs.Value >= fresh.UnixBase, "before_session_creation");
    }

    // Pass the real immutable tick object and the captured live prefix from the
    // same runtime. No late local freshStart comparison and no inferred samples.
    public static void RequireTickFromObservedPrefix(WindowObservation captured, WindowObservation current,
        object actualTick, long expectedSequence, JsonSerializerOptions storeJson)
    {
        Need(captured.SampleJson.Length > 0 && captured.BindingJson is not null, "actual_prefix_required");
        Need(captured.Character == current.Character && captured.PeerId == current.PeerId && captured.Identity == current.Identity &&
            captured.Started == current.Started && captured.UnixBase == current.UnixBase &&
            captured.InterruptionEpoch == current.InterruptionEpoch &&
            ReferenceEquals(captured.ScopeReference, current.ScopeReference) &&
            ReferenceEquals(captured.RuntimeReference, current.RuntimeReference), "runtime_changed_before_tick");
        object binding = Required(actualTick, "Binding");
        Need(Json(binding, storeJson) == captured.BindingJson && Text(binding, "Runtime") == captured.Identity &&
            Long(binding, "Character") == captured.Character && Long(binding, "WeaponType") == 1010 &&
            Long(binding, "InterruptionEpoch") == captured.InterruptionEpoch, "tick_binding");
        object[] samples = ((IEnumerable)Required(actualTick, "Samples")).Cast<object>().ToArray();
        Need(samples.Length >= captured.SampleJson.Length && samples.Length >= 2, "tick_sample_count");
        for (int i = 0; i < captured.SampleJson.Length; i++)
            Need(Json(samples[i], storeJson) == captured.SampleJson[i], "captured_prefix_changed");
        long first = Long(samples[0], "NowMs"), last = Long(samples[^1], "NowMs");
        Need(first >= captured.UnixBase && last - first >= 10000 &&
            Long(samples[^2], "NowMs") - first < 10000, "first_complete_10s");
        for (int i = 0; i < samples.Length; i++)
        {
            object sample = samples[i];
            Need(Long(sample, "Hp") > 0 && (bool)Required(sample, "AtRest") &&
                Convert.ToInt32(Required(sample, "Busy")) == 0 &&
                Long(sample, "Mp") >= 0 && Long(sample, "Mp") < Long(sample, "MaxMp"), "sample_eligibility");
            if (i == 0) continue;
            object prior = samples[i - 1]; long gap = Long(sample, "NowMs") - Long(prior, "NowMs");
            Need(gap > 0 && gap <= 1000 && Long(sample, "RootRevision") >= Long(prior, "RootRevision") &&
                Long(sample, "MetricRevision") >= Long(prior, "MetricRevision"), "sample_gap_or_revision");
            foreach (string field in new[] { "X", "Z", "FacingX", "FacingZ", "MaxMp" })
                Need(Equals(Required(sample, field), Required(prior, field)), "sample_stationary_" + field);
        }
        long mp = Long(actualTick, "MpBefore"), max = Long(actualTick, "MaxMp");
        Need(Text(actualTick, "PolicySha256") == ExpectedRuleSha && Long(actualTick, "Sequence") == expectedSequence &&
            mp == Long(samples[^1], "Mp") && max == Long(samples[^1], "MaxMp") &&
            Long(actualTick, "MpAfter") == mp + Math.Min(40, max - mp), "tick_exact_gain");
        Need(Long(actualTick, "MetricRevisionAfter") == Long(actualTick, "MetricRevisionBefore") + 1 &&
            Long(actualTick, "RootRevisionAfter") == Long(actualTick, "RootRevisionBefore") + 1 &&
            Long(actualTick, "MetricRevisionBefore") == Long(samples[^1], "MetricRevision") &&
            Long(actualTick, "RootRevisionBefore") == Long(samples[^1], "RootRevision"), "tick_separate_revision_domains");
    }

    // caller sums only observed original SourceReturned credits, real named
    // skill debits and actual committed tick deltas; never hardcode idle+1.
    public static void RequireManaConservation(long before, long after, long observedSourceIdleCredits,
        long acceptedNamedSkillCost, long actualCommitted45Gain, long maxMp)
    {
        Need(before >= 0 && after >= 0 && before <= maxMp && after <= maxMp && maxMp > 0 &&
            observedSourceIdleCredits >= 0 && acceptedNamedSkillCost >= 0 && actualCommitted45Gain >= 0,
            "mana_arguments");
        Need(after == checked(before + observedSourceIdleCredits - acceptedNamedSkillCost + actualCommitted45Gain),
            "mana_conservation");
    }

    // Each value is the exact serialization from the same pinned Store options.
    // For casts/ticks use the explicitly selected old prefix, not live full-state
    // equality across legitimate source idle, HP ticks or new root activation.
    public static void RequireUnchangedProjections(IReadOnlyDictionary<string, string> before,
        IReadOnlyDictionary<string, string> after, params string[] requiredKeys)
    {
        Need(requiredKeys.Length > 0 && requiredKeys.Distinct().Count() == requiredKeys.Length, "projection_keys");
        foreach (string key in requiredKeys)
            Need(before.TryGetValue(key, out var oldValue) && after.TryGetValue(key, out var newValue) &&
                oldValue == newValue, "history_changed_" + key);
    }
}
