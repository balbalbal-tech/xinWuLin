namespace Jianxia2.BusinessHost;

public enum SourceMonsterLifecycleIntegerStatus { EmptyCellUsesFieldDefault, ParsedBoundedAtoi, Unsupported }

/// <summary>One source DWORD declaration and its conditional initial actor store.
/// Empty-cell defaults are explicit; a parsed nonempty zero is not a default.</summary>
public sealed record SourceMonsterLifecycleSeed(SourceMonsterFieldConfiguration Field,
    SourceMonsterLifecycleIntegerStatus Status, string CopiedText, int EmptyCellDefault,
    bool DefaultApplied, int? ParsedNonemptyInteger, int? GetterInteger,
    int TemplateOffset, uint? StoredTemplateBits, int ActorOffset,
    uint GetterCallPc, uint? TemplateStorePc, uint ActorReadPc, uint ActorStorePc)
{
    public int TemplateStorageBits => 32;
    public int ActorStorageBits => 32;
    public uint? ActorBitsIfSeedUnchanged => StoredTemplateBits;
    public bool RuntimeEnabled => false;
    public bool CurrentActorValueAvailable => false;
    public bool EffectiveBehaviorAvailable => false;
    public string Condition => "only_if_initialization_reaches_this_store_and_its_actual_template_DWORD_read_observes_the_retained_seed_not_current_actor_state";
    public string? UnsupportedReason => Status == SourceMonsterLifecycleIntegerStatus.Unsupported
        ? "existing_ascii_no_nul_4096_byte_and_int32_atoi_projection_domain" : null;
}

/// <summary>Immutable respawn/recovery source declarations, not timers, Boolean
/// gates, regeneration amounts, scheduler actions or current actor observations.</summary>
public sealed class SourceMonsterLifecycleSeeds
{
    public const string Profile = "source-npc-two-lifecycle-native-seeds-v1";
    public string SourceRevisionSha1 { get; }
    public string SourceRowId { get; }
    public bool ImportedRowOwnershipChecked { get; }
    public IReadOnlyList<SourceMonsterLifecycleSeed> Fields { get; }
    public SourceMonsterLifecycleSeed RespawnDuration => Fields[0];
    public SourceMonsterLifecycleSeed HpRegenerationSetting => Fields[1];
    public bool RuntimeEnabled => false;
    public bool OriginalTemplateLoadingEstablished => false;
    public bool CurrentActorValuesAvailable => false;
    public bool RegenerationBehaviorAvailable => false;
    public bool RespawnScheduleAvailable => false;
    public bool TimingConversionAvailable => false;
    public string Unavailable => "template_loading_and_selection;initialization_reachability;actual_template_reads;current_actor_lifecycle_and_HP;regeneration_calculation;death_respawn_order;script_or_modifier_changes;scheduler_and_clock_units;live_admission";

    private SourceMonsterLifecycleSeeds(SourceMonsterBehaviorConfiguration behavior, bool imported)
    {
        if (behavior.Fields.Count != 54) throw new InvalidDataException("source_monster_lifecycle_seed_width");
        SourceRevisionSha1 = behavior.SourceRevisionSha1;
        SourceRowId = behavior.SourceRowId;
        ImportedRowOwnershipChecked = imported;
        Fields = Array.AsReadOnly(new[]
        {
            Seed(9, "重生时间(游戏桢数)", 0, 0x54, 0x18c0, 0x5f7318, null, 0x5adb1b, 0x5adb22),
            Seed(45, "是否回血(0:否;1:是;默认:是)", 1, 0xf0, 0x14d0, 0x5f7a60, 0x5f7a68, 0x5ad592, 0x5ad59c)
        });

        SourceMonsterLifecycleSeed Seed(int column, string header, int emptyDefault, int template, int actor,
            uint getter, uint? templateStore, uint read, uint store)
        {
            var field = behavior.Fields[column];
            if (field.ColumnIndex != column || field.Header != header)
                throw new InvalidDataException("source_monster_lifecycle_seed_header:" + column);
            // Reuse the existing bounded int32 parser, never its temporary WORD
            // projection. Preserve its default0 contract for every existing user.
            var lexical = SourceMonsterSkillReferenceReader.ReadInteger(field, 16);
            bool empty = field.RawValue.Length == 0;
            var status = empty ? SourceMonsterLifecycleIntegerStatus.EmptyCellUsesFieldDefault
                : lexical.Status == SourceMonsterSkillIntegerStatus.Unsupported
                ? SourceMonsterLifecycleIntegerStatus.Unsupported : SourceMonsterLifecycleIntegerStatus.ParsedBoundedAtoi;
            int? parsed = empty ? null : lexical.IntegerValue;
            // Native getter uses its supplied default only for a missing/empty
            // cell. This authenticated 54-cell view applies it only to exact empty
            // text, not whitespace, nonnumeric text or unsupported parsing.
            int? value = empty ? emptyDefault : parsed;
            uint? bits = value is int known ? unchecked((uint)known) : null;
            return new(field, status, lexical.CopiedText, emptyDefault, empty, parsed, value,
                template, bits, actor, getter, templateStore, read, store);
        }
    }

    public static SourceMonsterLifecycleSeeds ReadTemplate(SourceMonsterConfiguration configuration, string sourceRowId)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return new(configuration.ReadBehavior(sourceRowId), true);
    }

    /// <summary>Unauthenticated lexical projection; recomputes raw text and does
    /// not trust caller-supplied integer annotations or certify row ownership.</summary>
    public static SourceMonsterLifecycleSeeds ReadLexical(SourceMonsterBehaviorConfiguration behavior)
    {
        ArgumentNullException.ThrowIfNull(behavior);
        return new(behavior, false);
    }
}
