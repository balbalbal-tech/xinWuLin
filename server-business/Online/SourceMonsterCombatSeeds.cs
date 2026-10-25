using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

/// <summary>Raw numeric field, bounded parsed int32 and native template bit pattern.
/// StoredTemplateBits is not an actor attribute or a runtime value.</summary>
public sealed record SourceMonsterCombatSeed(SourceMonsterFieldConfiguration Field,
    SourceMonsterSkillIntegerStatus ParseStatus, string CopiedText, int? ParsedInteger,
    int TemplateOffset, int TemplateStorageBits, uint? StoredTemplateBits, uint ProducerPc)
{
    public bool RuntimeEnabled => false;
    public string? UnsupportedReason => ParseStatus == SourceMonsterSkillIntegerStatus.Unsupported
        ? "existing_ascii_no_nul_4096_byte_and_int32_atoi_projection_domain" : null;
}

/// <summary>Conditional source-derived bit pattern for a direct constructor store.
/// This does not perform a write or assert current actor contents.</summary>
public sealed record SourceMonsterCombatStoreArgument(int ActorOffset, int StorageBits,
    uint? BitsIfSourceSeedUnchanged, uint PrimaryStorePc, uint? NonpositiveFallbackStorePc,
    string Condition)
{
    public bool RuntimeEnabled => false;
    public bool CurrentActorValueAvailable => false;
}

/// <summary>Argument passed to60abe0, not its return or an effective attribute.
/// Each actual constructor read remains outside this immutable declaration view.</summary>
public sealed record SourceMonsterCombatAttributeArgument(int AttributeIndex, int Mode,
    int? ValueIfSourceSeedUnchanged, uint PrimaryCallPc, uint? NonpositiveFallbackCallPc,
    string Condition)
{
    public bool RuntimeEnabled => false;
    public bool EffectiveAttributeValueAvailable => false;
}

/// <summary>Source-level HP, level and four defense seed cohort only. No native
/// actor, current stats, damage, level scaling, modifiers or transaction authority.</summary>
public sealed class SourceMonsterCombatSeeds
{
    public const string Profile = "source-npc-six-combat-native-seeds-v1";
    public string SourceRevisionSha1 { get; }
    public string SourceRowId { get; }
    public bool ImportedRowOwnershipChecked { get; }
    public IReadOnlyList<SourceMonsterCombatSeed> Fields { get; }
    public SourceMonsterCombatSeed Health => Fields[0];
    public SourceMonsterCombatSeed Level => Fields[1];
    public SourceMonsterCombatSeed PhysicalDefense => Fields[2];
    public SourceMonsterCombatSeed PhysicalDefensePercent => Fields[3];
    public SourceMonsterCombatSeed InternalDefense => Fields[4];
    public SourceMonsterCombatSeed InternalDefensePercent => Fields[5];
    public SourceMonsterCombatStoreArgument HealthStoreArgument { get; }
    public SourceMonsterCombatStoreArgument LevelStoreArgument { get; }
    public IReadOnlyList<SourceMonsterCombatAttributeArgument> HealthAttributeArguments { get; }
    public IReadOnlyList<SourceMonsterCombatAttributeArgument> DefenseAttributeArguments { get; }
    public bool? HealthSeedUsesNonpositiveFallback { get; }
    public bool RuntimeEnabled => false;
    public bool OriginalTemplateLoadingEstablished => false;
    public bool CurrentActorValuesAvailable => false;
    public string InitialArgumentAssumption => "conditional_on_reaching_each_native_window_and_each_template_read_observing_the_retained_seed_not_a_live_state_observation";
    public string Unavailable => "template_manager_selection;initialization_reachability;actual_template_rereads;actor_kind_gate;attribute60abe0_effects;modifiers_and_scaling;current_health_level_defense_and_damage";

    private SourceMonsterCombatSeeds(SourceMonsterBehaviorConfiguration behavior, bool imported)
    {
        if (behavior.Fields.Count != 54) throw new InvalidDataException("source_monster_combat_seed_width");
        SourceRevisionSha1 = behavior.SourceRevisionSha1;
        SourceRowId = behavior.SourceRowId;
        ImportedRowOwnershipChecked = imported;
        Fields = Array.AsReadOnly(new[]
        {
            Seed(4, "生命", 0x48, 32, 0x5f71db),
            Seed(39, "等级", 0x5c, 32, 0x5f78a6),
            Seed(18, "物理防御", 0x72, 16, 0x5f7515),
            Seed(19, "物理防御百分数", 0x74, 16, 0x5f7557),
            Seed(20, "内功防御", 0x76, 16, 0x5f7599),
            Seed(21, "内功防御百分数", 0x78, 16, 0x5f75db)
        });
        int? hp = Health.ParsedInteger;
        HealthSeedUsesNonpositiveFallback = hp.HasValue ? hp.Value <= 0 : null;
        int? hpArgument = hp.HasValue ? hp.Value > 0 ? hp.Value : 1 : null;
        const string healthCondition = "only_if_reached_and_template48_reads_are_unchanged_positive_seed_else_constant1_not_effective_health";
        HealthStoreArgument = new(0x1808, 32, hpArgument.HasValue ? unchecked((uint)hpArgument.Value) : null,
            0x5ad727, 0x5ad77f, healthCondition);
        HealthAttributeArguments = Array.AsReadOnly(new[]
        {
            new SourceMonsterCombatAttributeArgument(1, 0, hpArgument, 0x5ad74e, 0x5ad7a5, healthCondition),
            new SourceMonsterCombatAttributeArgument(2, 0, hpArgument, 0x5ad774, 0x5ad7c6, healthCondition)
        });
        // Loader stores the full DWORD; constructor later truncates to WORD.
        // Do not impose SourceBoundTemplate's separate stationary-planning minimum1.
        LevelStoreArgument = new(0xd6, 16, Level.StoredTemplateBits is uint level ? level & 65535u : null,
            0x5ad5f0, null, "only_if_reached_after_observed_actor15c_not5_and_template5c_seed_unchanged_not_current_level_or_level_scaling");
        var parsed = Fields.Skip(2).Select(f => f.ParsedInteger).ToArray();
        // Existing source-backed arithmetic is reused. Placeholder0 never escapes
        // for an unsupported field: its corresponding argument remains null.
        var defenses = SourceNpcDefenseInitialWrites.Project(parsed[0].GetValueOrDefault(), parsed[1].GetValueOrDefault(),
            parsed[2].GetValueOrDefault(), parsed[3].GetValueOrDefault());
        uint[] calls = [0x5ad7ee, 0x5ad816, 0x5ad851, 0x5ad879];
        DefenseAttributeArguments = Array.AsReadOnly(defenses.Select((write, i) =>
            new SourceMonsterCombatAttributeArgument(write.AttributeIndex, 0, parsed[i].HasValue ? write.Value : null,
                calls[i], null, "only_if_constructor_call_reached_and_corresponding_template_WORD_unchanged_signed_argument_not_effective_defense")).ToArray());

        SourceMonsterCombatSeed Seed(int column, string header, int offset, int bits, uint pc)
        {
            var field = behavior.Fields[column];
            if (field.ColumnIndex != column || field.Header != header)
                throw new InvalidDataException("source_monster_combat_seed_header:" + column);
            // Reuse only the existing bounded getter's PRE-NARROWING int32.
            // Its temporary16-bit projection is deliberately not our storage view.
            var lexical = SourceMonsterSkillReferenceReader.ReadInteger(field, 16);
            uint? stored = lexical.IntegerValue is int value ? bits == 16 ? unchecked((ushort)value) : unchecked((uint)value) : null;
            return new(field, lexical.Status, lexical.CopiedText, lexical.IntegerValue, offset, bits, stored, pc);
        }
    }

    public static SourceMonsterCombatSeeds ReadTemplate(SourceMonsterConfiguration configuration, string sourceRowId)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return new(configuration.ReadBehavior(sourceRowId), true);
    }

    /// <summary>Unauthenticated lexical input; supplied integer annotations are
    /// ignored and exact raw fields are reprojected with the existing getter subset.</summary>
    public static SourceMonsterCombatSeeds ReadLexical(SourceMonsterBehaviorConfiguration behavior)
    {
        ArgumentNullException.ThrowIfNull(behavior);
        return new(behavior, false);
    }
}
