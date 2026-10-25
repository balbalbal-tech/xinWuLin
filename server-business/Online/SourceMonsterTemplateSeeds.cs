namespace Jianxia2.BusinessHost;

/// <summary>Native template storage and a conditional initial copy operand only.
/// It is not a current actor field, faction, enemy classification or activation grant.</summary>
public sealed record SourceMonsterTemplateSeed(SourceMonsterSkillInteger Integer,
    int TemplateOffset, int? InitialConsumerOperand, int? ActorDestinationOffset,
    uint ProducerPc, uint ConsumerPc, string Condition)
{
    public bool RuntimeEnabled => false;
    public bool CurrentActorValueAvailable => false;
}

/// <summary>Five immutable source seeds adjacent to the published selector/caller.
/// In particular AI interval (+f14) is NOT attack interval seed (+f18).</summary>
public sealed class SourceMonsterTemplateSeeds
{
    public const string Profile = "source-npc-template-five-native-seeds-v1";
    public string SourceRevisionSha1 { get; }
    public string SourceRowId { get; }
    public bool ImportedRowOwnershipChecked { get; }
    public IReadOnlyList<SourceMonsterTemplateSeed> Fields { get; }
    public SourceMonsterTemplateSeed NpcKind => Fields[0];
    public SourceMonsterTemplateSeed Vision => Fields[1];
    public SourceMonsterTemplateSeed TableAi => Fields[2];
    public SourceMonsterTemplateSeed AiProcessingInterval => Fields[3];
    public SourceMonsterTemplateSeed AttackSpeed => Fields[4];
    public bool RuntimeEnabled => false;
    public bool CurrentActorValuesAvailable => false;
    public bool OriginalTemplateLoadingEstablished => false;
    public string Unavailable => "native_template_selection_and_initialization_reachability;current_actor_fields;registry_objects_and_AI_ownership;live_invocation";

    private SourceMonsterTemplateSeeds(SourceMonsterBehaviorConfiguration source, bool imported)
    {
        if (source.Fields.Count != 54) throw new InvalidDataException("source_monster_template_seed_width");
        SourceRevisionSha1 = source.SourceRevisionSha1;
        SourceRowId = source.SourceRowId;
        ImportedRowOwnershipChecked = imported;
        Fields = Array.AsReadOnly(new[]
        {
            Seed(1, "Npc类型", 8, 0x44, 0x15c, 0x5f711c, 0x5ad588,
                "only_if_initialization_reaches_5ad579_and_observed_actor_1840_is_negative", false),
            Seed(22, "视野", 16, 0x7a, 0xf10, 0x5f761d, 0x5adafc,
                "only_if_initialization_reaches_5adaed", true),
            Seed(23, "AI类型", 16, 0x7c, null, 0x5f765f, 0x5add90,
                "signed_switch_operand_only_if_table_AI_dispatch_is_reached_not_an_actor_write", true),
            Seed(24, "AI处理时间间隔(游戏祯数)", 16, 0x7e, 0xf14, 0x5f76a1, 0x5adb11,
                "only_if_initialization_reaches_5adb02_not_actor_f18", true),
            Seed(42, "攻击速度", 16, 0x58, 0xf18, 0x5f795b, 0x5ae059,
                "only_if_initialization_reaches_5ae04a_not_actor_f14_or_a_current_timer", true)
        });

        SourceMonsterTemplateSeed Seed(int index, string header, int bits, int template, int? actor,
            uint producer, uint consumer, string condition, bool signed)
        {
            var field = source.Fields[index];
            if (field.ColumnIndex != index || field.Header != header)
                throw new InvalidDataException("source_monster_template_seed_header:" + index);
            // Reuse the source-pinned numeric-column getter subset, not lexical IntegerValue.
            var parsed = SourceMonsterSkillReferenceReader.ReadInteger(field, bits);
            int? operand = parsed.StoredValue is int value ? signed ? unchecked((short)value) : value : null;
            return new(parsed, template, operand, actor, producer, consumer, condition);
        }
    }

    public static SourceMonsterTemplateSeeds ReadTemplate(SourceMonsterConfiguration configuration, string sourceRowId)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return new(configuration.ReadBehavior(sourceRowId), true);
    }

    /// <summary>Does not authenticate caller-supplied source identity. Raw values are
    /// reprojected; no caller-provided IntegerValue is trusted.</summary>
    public static SourceMonsterTemplateSeeds ReadLexical(SourceMonsterBehaviorConfiguration behavior)
    {
        ArgumentNullException.ThrowIfNull(behavior);
        return new(behavior, false);
    }
}

public enum SourceMonsterAiInitializationDisposition
{
    Unavailable, NotEntered, SkipBinding, RegistryLookupBoundary, NullBindingBoundary, AllocationBoundary
}

/// <summary>Address-local branch evidence, not a strategy instance or successful attachment.
/// Table-AI8 stops BEFORE allocation; its later registry22 lookup is documentary only.</summary>
public sealed record SourceMonsterAiInitializationDecision(SourceMonsterAiInitializationDisposition Disposition,
    uint BoundaryPc, int? RegistryIndex, int? LaterRegistryIndexAfterAllocation, string Detail)
{
    public bool RuntimeEnabled => false;
    public bool InvocationOrAdmissionEstablished => false;
}

public static class SourceMonsterAiInitializationPolicy
{
    /// <summary>Independent table switch descriptor. Does NOT establish that actor
    /// +1840/+15c gates passed, nor read/construct/register/attach any AI object.</summary>
    public static SourceMonsterAiInitializationDecision InspectTableAi(short? signedTableAi)
    {
        if (signedTableAi is null) return Unknown(0x5add8c, "signed WORD template +7c");
        return signedTableAi.Value switch
        {
            1 => Registry(1, 0x5addd1),
            2 => Registry(5, 0x5ade09),
            3 => Registry(6, 0x5ade41),
            4 => Registry(4, 0x5ade79),
            5 => Registry(3, 0x5adeb1),
            6 => Registry(7, 0x5adee9),
            7 => Registry(10, 0x5adf2c),
            8 => new(SourceMonsterAiInitializationDisposition.AllocationBoundary, 0x5adf56, null, 22,
                "source requests 0x88-byte allocation then constructor5d7716, actor+1a28 write, registry22 lookup; all unexecuted"),
            _ => new(SourceMonsterAiInitializationDisposition.NullBindingBoundary, 0x5adfe1, null, null,
                "table0 or unsigned-out-of-range signed WORD reaches58b1bc with null pointer; binding not executed")
        };
    }

    /// <summary>Only the scalar branch chain beginning5add51. Separate actor+15c
    /// reads are explicit; the template kind seed is NOT substituted for any read.</summary>
    public static SourceMonsterAiInitializationDecision InspectLocalDispatch(bool? localWindowReached,
        int? actor1840, int? actorKindLowerRead, int? actorKindUpperRead, int? actorKindSixRead, short? signedTableAi)
    {
        if (localWindowReached is null) return Unknown(0x5add51, "local-window reachability");
        if (!localWindowReached.Value) return new(SourceMonsterAiInitializationDisposition.NotEntered, 0x5add51, null, null, "local window not observed as reached");
        if (actor1840 is null) return Unknown(0x5add55, "actor +1840");
        if (actor1840.Value >= 0) return new(SourceMonsterAiInitializationDisposition.SkipBinding, 0x5add5d, null, null, "nonnegative +1840 skips this binding block, not the rest of initialization");
        if (actorKindLowerRead is null) return Unknown(0x5add67, "first actor +15c read");
        if (actorKindLowerRead.Value >= 0)
        {
            if (actorKindUpperRead is null) return Unknown(0x5add79, "second actor +15c read");
            if (actorKindUpperRead.Value <= 4) return InspectTableAi(signedTableAi);
        }
        if (actorKindSixRead is null) return Unknown(0x5adfee, "separate actor +15c read for kind6");
        return actorKindSixRead.Value == 6 ? Registry(0, 0x5ae00c)
            : new(SourceMonsterAiInitializationDisposition.NullBindingBoundary, 0x5ae045, null, null,
                "non-table branch kind not6 reaches58b1bc with null pointer; no binding executed");
    }

    private static SourceMonsterAiInitializationDecision Registry(int index, uint pc) =>
        new(SourceMonsterAiInitializationDisposition.RegistryLookupBoundary, pc, index, null,
            "4f2eee reads registry[index]; pointer availability, ownership and subsequent58b1bc binding unknown");
    private static SourceMonsterAiInitializationDecision Unknown(uint pc, string value) =>
        new(SourceMonsterAiInitializationDisposition.Unavailable, pc, null, null, "Unavailable: " + value);
}
