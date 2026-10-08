using Jianxia2.Server.GS.PassiveRegeneration1228;
namespace Jianxia2.Server.GS.PassiveAdmission1228;

/// <summary>Observed native state of an already-owned ordinary player. Values
/// are not defaults and are not imported from a client. Producer/loaded-state
/// ownership must establish every supplied native fact at the current revision.
/// This supported profile is unarmed with no relevant callbacks or modifiers;
/// unsupported equipment is NOT a claim that GS requires unequipping.</summary>
public sealed record NativeSelfProfile
{
    public Known<string>? SourceCatalogBinding { get; init; }
    public Known<int>? CurrentHpSlot2 { get; init; }
    public Known<int>? ActorIndex { get; init; }
    public Known<int>? ActorPoolCapacity { get; init; }
    public Known<int>? ActorUniqueId { get; init; }
    public Known<int>? PlayerIndex { get; init; }
    public Known<int>? RegionAt74 { get; init; }
    public Known<bool>? SameActorPlayerBinding { get; init; }
    public Known<int>? KindAt15c { get; init; }
    public Known<int>? ActionAt140 { get; init; }
    public Known<int>? Flags1448 { get; init; }
    public Known<int>? LevelFlags1 { get; init; } // Only read for action5/6.
    public Known<int>? DenyGroupSlot1e6 { get; init; }
    public Known<int>? AllowGroupSlot1e7 { get; init; }
    // Observed complete lookup results for the selected group, including a
    // known empty result. Source positive allow-group + no IDs rejects.
    public Known<int[]>? DeniedSkillsInSelectedGroup { get; init; }
    public Known<int[]>? AllowedSkillsInSelectedGroup { get; init; }
    public Known<int>? EquippedItemType2 { get; init; }
    public Known<int>? EquippedItemType11 { get; init; }
    public Known<int>? TriggerRecordCount52d8 { get; init; }
    public Known<int>? StateModifierEntryCount1228 { get; init; }
    public Known<int>? StackingHistoryCountB20 { get; init; }
    public Known<int>? SkillComboCountB84 { get; init; }
    public Known<int>? AttackLowerSlot1e { get; init; }
    public Known<int>? AttackUpperSlot1f { get; init; }
    public Known<int>? ForceMaximumAttackSlotB6 { get; init; }
    public Known<int>? MaximumAttackProbabilitySlotDb { get; init; }
    public Known<int>? AverageAttackProbabilitySlotD8 { get; init; }
    public Known<NativeIntLookup>? SkillLevelModifier1228 { get; init; }
}

public interface ISelfAdmissionActorPort
{
    // Source 8695c8 ->8707f8 resets the existing trigger iterator even when empty.
    void ResetTriggerIterator();
    // Source5b5e88 stores source actor unique ID before state processing.
    void SetLastSourceUniqueId1240(int uniqueId);
}

public enum ReceiverDisposition { Admitted, NativeRejected }
public sealed record SelfAdmissionResult(ReceiverDisposition Disposition, string Reason,
    LevelResolution Levels, ActivationInputs? Activation, IReadOnlyList<RandomDraw> RandomDraws,
    IReadOnlyList<string> OrderedEffects);

public static class New_FiniteSelfAdmission
{
    private const int Skill = 1228;

    /// <summary>NEW preflight excludes unclosed branches before side effects.
    /// Once admitted to this finite profile, native rejection/write/random order
    /// is retained. A port exception keeps its completed prefix and global RNG;
    /// no rollback/retry/persistence policy is invented here.</summary>
    public static SelfAdmissionResult Evaluate(Pinned1228Catalog catalog, NativeSelfProfile profile, int baseLevel,
        Recovered_GlobalLcg random, ISelfAdmissionActorPort actor, ExecutionPurpose purpose)
    {
        ArgumentNullException.ThrowIfNull(catalog); ArgumentNullException.ThrowIfNull(profile); ArgumentNullException.ThrowIfNull(random);
        ArgumentNullException.ThrowIfNull(actor);
        random.RequirePurpose(purpose);
        if (NativeFact.Read(profile.SourceCatalogBinding, purpose, "source_catalog_binding") != catalog.Binding)
            throw new Unsupported1228Input("current_native_profile_catalog_mismatch");
        if (profile.CurrentHpSlot2 is not { } hp || string.IsNullOrWhiteSpace(hp.Evidence) ||
            !Enum.IsDefined(hp.Origin) || purpose == ExecutionPurpose.SourceFaithfulHost && hp.Origin == InputOrigin.OracleFixture)
            throw new Unsupported1228Input("unknown_current_hp_slot2");
        if (hp.Value <= 0) throw new Unsupported1228Input("source_post_state_death_callbacks_unclosed");
        int index = N(profile.ActorIndex, "actor_index"), capacity = N(profile.ActorPoolCapacity, "actor_pool_capacity");
        int unique = N(profile.ActorUniqueId, "actor_unique_id"), region = N(profile.RegionAt74, "region74");
        bool bound = NativeFact.Read(profile.SameActorPlayerBinding, purpose, "same_actor_player_binding");
        int kind = N(profile.KindAt15c, "kind15c"), action = N(profile.ActionAt140, "action140");
        int flags = N(profile.Flags1448, "flags1448");
        int actionFlags = action is 5 or 6 ? N(profile.LevelFlags1, "skill_level_flags1") : 0;
        int deny = N(profile.DenyGroupSlot1e6, "deny_slot1e6"), allow = N(profile.AllowGroupSlot1e7, "allow_slot1e7");
        int[] denied = deny > 0 ? CopyIds(profile.DeniedSkillsInSelectedGroup, "deny_group_lookup") : [];
        int[] allowed = allow > 0 ? CopyIds(profile.AllowedSkillsInSelectedGroup, "allow_group_lookup") : [];
        var levels = Recovered_Level1228.Resolve(baseLevel, profile.SkillLevelModifier1228, purpose);
        if (!levels.SupportedByFrozenKernel) throw new Unsupported1228Input("resolved_levels_outside_frozen_kernel_domain");
        // Native rejections11/6/8 are supported; proxy or state-exempt actors
        //3/4/7/13/14 need different chains and remain outside this first player profile.
        if (kind is not (0 or 1 or 2 or 5 or 6 or 8 or 9 or 10 or 11 or 12))
            throw new Unsupported1228Input("unsupported_proxy_or_special_actor_kind");
        if (!bound) throw new Unsupported1228Input("player_binding_not_established");
        if (index <= 0 || index >= capacity || region < 0)
            throw new Unsupported1228Input("actor_registry_or_region_not_admitted");
        RequireZero(profile.EquippedItemType2, "equipment_type2_outside_unarmed_profile");
        RequireZero(profile.EquippedItemType11, "equipment_type11_callbacks_unclosed");
        RequireZero(profile.TriggerRecordCount52d8, "trigger_records_unclosed");
        RequireZero(profile.StateModifierEntryCount1228, "state_modifiers1228_unclosed");
        RequireZero(profile.StackingHistoryCountB20, "stacking_history_unclosed");
        RequireZero(profile.SkillComboCountB84, "skill_combo_callbacks_unclosed");
        int lower = N(profile.AttackLowerSlot1e, "attack_lower1e"), upper = N(profile.AttackUpperSlot1f, "attack_upper1f");
        // Equal endpoints avoid libc rand(); they must be real observed values.
        // NEW bounded domain avoids signed sum overflow and leaves that source
        // diagnostic separate from the admitted ordinary player adapter.
        if (lower != upper || lower is < 0 or > 1_000_000)
            throw new Unsupported1228Input("attack_range_requires_unclosed_libc_random_or_numeric_domain");
        int force = lower > 0 ? N(profile.ForceMaximumAttackSlotB6, "force_maximum_b6") : 0;
        int maximumProbability = lower > 0 && force == 0 ? N(profile.MaximumAttackProbabilitySlotDb, "maximum_probability_db") : 0;
        int averageProbability = lower > 0 && force == 0 ? N(profile.AverageAttackProbabilitySlotD8, "average_probability_d8") : 0;

        List<RandomDraw> draws = []; List<string> effects = [];
        actor.ResetTriggerIterator(); effects.Add("8695c8: reset empty trigger iterator");
        // Both equipment-proc entries are skipped by observed item-type11=0.
        if (kind == 11) return Reject("kind11_at_5b44d0");
        if (action is 5 or 6 && (actionFlags & 0x30) == 0) return Reject("action5_or6_flags_at_5b45a8");
        if ((flags & 0x200) != 0) return Reject("flag200_at_5b45c8");
        if (deny > 0 && denied.Contains(Skill)) return Reject("blacklisted1228_at_cd341f");
        if (allow > 0 && !allowed.Contains(Skill)) return Reject("not_whitelisted1228_at_cd34ec");

        // Type3 bypasses the80000/C1 branch. Source still draws for slot11d;
        // whichever threshold/result it has, the later Type3 test skips rejection.
        Draw("5b4682: slot11d probability outcome irrelevant to Type3");
        if (kind is 6 or 8) return Reject("kind6_or8_at_5b484d");
        actor.SetLastSourceUniqueId1240(unique); effects.Add("5b5e88: store source unique ID1240");

        //5b5fd3 calls base attack evaluation even though skill1228 uses only Z.
        // With observed equal endpoints, no libc call. Positive attack still
        // consumes the native max/average probability draws as the source does.
        if (lower > 0 && force == 0)
        {
            var maximum = Draw("5c3894: maximum attack DB");
            if ((long)maximum.Value >= maximumProbability)
                _ = Draw("5c38d1: average attack D8 (outcome irrelevant for equal endpoints)");
        }
        // Reading D8's actual threshold above is required for native observation
        // completeness, although equal endpoints make either value identical.
        _ = averageProbability;
        // Pinned skillfunctions.lua supplies chance D=100,X=100 and every other
        // chance factor0; source skill state order is percent ID6 then point ID4.
        Draw("5c4e57: percent ID6 probability100");
        Draw("5c4e57: point ID4 probability100");
        // Source attenuation config has only seven other state names. No4/6
        // entries, so710f22 leaves their amounts unchanged and returns true.
        effects.Add("5c58ee: persistent duration minus1; evaluated state IDs6 then4");
        var activation = new ActivationInputs(
            NativeFact.Derived(true, "Audited ordinary Type3 self path; observed empty equipment2/11 and trigger lists; no direct WeaponLimit read in this path", purpose),
            NativeFact.Derived(true, "5b4484 ordinary self receiver predicates evaluated from current native facts", purpose),
            NativeFact.Derived(true, "Pinned1228 coefficients; absent per-skill modifiers/stacking; pinned magic_attenuation excludes4/6; native probability draws consumed", purpose),
            NativeFact.Derived(levels.ReturnedEffective, "6b57ee + cb5912 +6c3fbc current native modifier lookup and pinned cap8", purpose),
            NativeFact.Derived(levels.SourceMaximum, "6c3fbc cap8 plus native modifier, signed32", purpose));
        return new(ReceiverDisposition.Admitted, "admitted_finite_self_profile", levels, activation, draws.AsReadOnly(), effects.AsReadOnly());

        int N(Known<int>? value, string name) => NativeFact.Read(value, purpose, name);
        void RequireZero(Known<int>? value, string name)
        { if (N(value, name) != 0) throw new Unsupported1228Input(name); }
        int[] CopyIds(Known<int[]>? value, string name)
        {
            var ids = NativeFact.Read(value, purpose, name);
            if (ids is null || ids.Length > 100_000) throw new Unsupported1228Input("invalid_" + name);
            return (int[])ids.Clone();
        }
        RandomDraw Draw(string site)
        { var draw = random.Next(100, site); draws.Add(draw); effects.Add(site); return draw; }
        SelfAdmissionResult Reject(string reason)
            => new(ReceiverDisposition.NativeRejected, reason, levels, null, draws.AsReadOnly(), effects.AsReadOnly());
    }
}
