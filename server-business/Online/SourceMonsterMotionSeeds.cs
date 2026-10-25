namespace Jianxia2.BusinessHost;

/// <summary>Native BYTE source seed and conditional initial actor store only.
/// A sign-extended WORD bit pattern is not a current duration or a unit conversion.</summary>
public sealed record SourceMonsterMotionSeed(SourceMonsterSkillInteger Integer,
    int TemplateOffset, int ActorOffset, int ActorStorageBits, int? SignedSourceByte,
    uint? ActorBitsIfCopyReached, uint ProducerPc, uint StorePc, string Condition)
{
    public bool RuntimeEnabled => false;
    public bool CurrentActorValueAvailable => false;
}

/// <summary>Source-derived attribute-call argument under an explicit unchanged
/// actor+d5 assumption. Native calls read actor+d5 separately, not the template.</summary>
public sealed record SourceMonsterMotionAttributeArgument(int AttributeIndex, int Mode,
    int? ValueIfNonFiveKindAndCopiedByteUnchanged, uint ActorByteReadPc, uint CallPc)
{
    public bool RuntimeEnabled => false;
    public bool EffectiveAttributeValueAvailable => false;
    public string Condition => "only_if_observed_actor15c_not5_and_each_actual_actor_d5_read_still_equals_the_copied_template4e_BYTE";
}

/// <summary>The actor-kind5 branch reads globals rather than this template's
/// movement field. Offsets are evidence, never values or readable pointers.</summary>
public sealed record SourceMonsterMotionGlobalBoundary(int AttributeIndex, int Mode,
    int GlobalVariableOffset, uint ReadPc, uint CallPc)
{
    public int? Value => null;
    public bool RuntimeEnabled => false;
    public string Unavailable => "actual_g_GlobalVariable_value_and_actor_kind5_branch_reachability_not_observed";
}

/// <summary>Immutable full-template movement/action source descriptors. No actor,
/// movement plan, animation, timer, kind classification or runtime activation.</summary>
public sealed class SourceMonsterMotionSeeds
{
    public const string Profile = "source-npc-four-motion-action-native-seeds-v1";
    public string SourceRevisionSha1 { get; }
    public string SourceRowId { get; }
    public bool ImportedRowOwnershipChecked { get; }
    public IReadOnlyList<SourceMonsterMotionSeed> Fields { get; }
    public SourceMonsterMotionSeed MovementSpeed => Fields[0];
    public SourceMonsterMotionSeed HurtDuration => Fields[1];
    public SourceMonsterMotionSeed DodgeDuration => Fields[2];
    public SourceMonsterMotionSeed DefenseDuration => Fields[3];
    public IReadOnlyList<SourceMonsterMotionAttributeArgument> NonFiveKindMovementArguments { get; }
    public IReadOnlyList<SourceMonsterMotionGlobalBoundary> KindFiveGlobalBoundaries { get; }
    public bool RuntimeEnabled => false;
    public bool OriginalTemplateLoadingEstablished => false;
    public bool CurrentActorValuesAvailable => false;
    public bool CurrentActorKindAvailable => false;
    public bool KindFiveGlobalValuesAvailable => false;
    public bool TimingConversionAvailable => false;
    public bool AnimationBindingAvailable => false;
    public string Unavailable => "template_loading_and_initialization_reachability;actual_actor_kind_and_d5_rereads;global_kind5_values;attribute60abe0_effects;current_command_speed;movement_units;action_state_machine;animation_clip_mapping;clock_or_time_conversion";

    private SourceMonsterMotionSeeds(SourceMonsterBehaviorConfiguration behavior, bool imported)
    {
        if (behavior.Fields.Count != 54) throw new InvalidDataException("source_monster_motion_seed_width");
        SourceRevisionSha1 = behavior.SourceRevisionSha1;
        SourceRowId = behavior.SourceRowId;
        ImportedRowOwnershipChecked = imported;
        Fields = Array.AsReadOnly(new[]
        {
            Seed(5, "移动速度", 0x4e, 0xd5, 8, 0x5f7218, 0x5ad603,
                "only_if_initialization_reaches_copy_after_observed_actor15c_not5_and_template4e_BYTE_unchanged_not_the_template_kind"),
            Seed(6, "受伤动作持续时间(游戏桢数)", 0x4f, 0x18ba, 16, 0x5f7259, 0x5ae22f,
                "only_if_initialization_reaches_store_and_template4f_BYTE_is_unchanged_no_timing_conversion"),
            Seed(7, "闪避动作持续时间(游戏桢数)", 0x50, 0x18be, 16, 0x5f729a, 0x5ae25d,
                "only_if_initialization_reaches_store_and_template50_BYTE_is_unchanged_no_timing_conversion"),
            Seed(8, "防御动作持续时间(游戏桢数)", 0x51, 0x18bc, 16, 0x5f72db, 0x5ae246,
                "only_if_initialization_reaches_store_and_template51_BYTE_is_unchanged_no_timing_conversion")
        });
        // These values are not observations of either actor read. Preserve the
        // separate read/call sites and the conditional assumption on each result.
        NonFiveKindMovementArguments = Array.AsReadOnly(new[]
        {
            new SourceMonsterMotionAttributeArgument(0x99, 0, MovementSpeed.SignedSourceByte, 0x5ad60d, 0x5ad631),
            new SourceMonsterMotionAttributeArgument(0x9a, 0, MovementSpeed.SignedSourceByte, 0x5ad63a, 0x5ad65e)
        });
        KindFiveGlobalBoundaries = Array.AsReadOnly(new[]
        {
            new SourceMonsterMotionGlobalBoundary(0x99, 0, 0x639f0, 0x5ad66c, 0x5ad68c),
            new SourceMonsterMotionGlobalBoundary(0x9a, 0, 0x639f4, 0x5ad698, 0x5ad6b8)
        });

        SourceMonsterMotionSeed Seed(int column, string header, int template, int actor, int actorBits,
            uint producerPc, uint storePc, string condition)
        {
            var field = behavior.Fields[column];
            if (field.ColumnIndex != column || field.Header != header)
                throw new InvalidDataException("source_monster_motion_seed_header:" + column);
            var integer = SourceMonsterSkillReferenceReader.ReadInteger(field, 8);
            int? signed = integer.StoredValue is int value ? unchecked((sbyte)value) : null;
            uint? stored = integer.StoredValue is int bits ? actorBits == 8 ? (uint)bits
                : unchecked((ushort)(short)signed!.Value) : null;
            return new(integer, template, actor, actorBits, signed, stored, producerPc, storePc, condition);
        }
    }

    public static SourceMonsterMotionSeeds ReadTemplate(SourceMonsterConfiguration configuration, string sourceRowId)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return new(configuration.ReadBehavior(sourceRowId), true);
    }

    /// <summary>Uncertified lexical input; no source identity authentication.
    /// The existing numeric reader recomputes from raw text, not integer annotations.</summary>
    public static SourceMonsterMotionSeeds ReadLexical(SourceMonsterBehaviorConfiguration behavior)
    {
        ArgumentNullException.ThrowIfNull(behavior);
        return new(behavior, false);
    }
}
