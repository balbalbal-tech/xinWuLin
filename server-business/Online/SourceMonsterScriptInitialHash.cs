using System.Text;

namespace Jianxia2.BusinessHost;

public enum SourceMonsterScriptProducerBranch { EmptyCopiedTextDirectZero, NonemptyCopiedTextHash }
public enum SourceMonsterScriptNamePreludeStatus { EmptyNameSkipped, Over63ByteNameSkipped, PassesNamePreludeOnly }

/// <summary>Authored cell bytes and a conditional loader projection, not a resolved script identity.</summary>
public sealed record SourceMonsterScriptHashField(SourceMonsterFieldConfiguration Field,
    string RawBytesHex, int RawByteCount, string CopiedPayloadBytesHex,
    string CopiedCStringBytesHex, string FoldedHashInputBytesHex, bool WasTruncated,
    SourceMonsterScriptProducerBranch Branch, uint InitialTemplateBitsIfProducerReached)
{
    public string SourceEncoding => "cp936-exception-fallback-byte-identity-checked-by-importer";
    public int NativeOneBasedColumn => 53;
    public int GetterCapacityBytes => 80;
    public int MaximumPayloadBytes => 79;
    public int FirstNullByteOffset => CopiedPayloadBytesHex.Length / 2;
    public int RawCopyBytesBeforeTermination => Math.Min(RawByteCount, 80);
    public int TerminatorWriteOffset => RawByteCount == 0 || RawByteCount >= 80 ? 79 : RawByteCount;
    public bool EmptyDefaultFallback => Branch == SourceMonsterScriptProducerBranch.EmptyCopiedTextDirectZero;
    public string EmptyDefaultBytesHex => "";
    public int GetterResultIfExactCellLoaded => EmptyDefaultFallback ? -1 : 1;
    public bool HashCallIfProducerReached => !EmptyDefaultFallback;
    public uint GetterCallPc => 0x5f7c9b;
    public uint? HashCallPc => HashCallIfProducerReached ? 0x5f7cb2u : null;
    public uint? HashRoutinePc => HashCallIfProducerReached ? 0xf5680bu : null;
    public int TemplateOffset => 0x154;
    public int TemplateStorageBits => 32;
    public uint TemplateStorePc => HashCallIfProducerReached ? 0x5f7cb7u : 0x5f7cbfu;
    public string ProjectionScope => "payload_and_first_NUL_only_not_complete_80byte_buffer_or_actual_loaded_template";
    public bool RuntimeEnabled => false;
}

/// <summary>Two separate actual template reads are required by the native tail.
/// These retained-seed operands neither observe those reads nor supply an actor.</summary>
public sealed record SourceMonsterScriptOnCreateCall(uint HashGateBitsIfSeedUnchanged,
    uint HashArgumentBitsIfSeedUnchanged)
{
    public bool HashGatePassesIfSeedUnchanged => HashGateBitsIfSeedUnchanged != 0;
    public uint GateReadPc => 0x5ae399;
    public uint GateBranchPc => 0x5ae3a1;
    public uint ArgumentRereadPc => 0x5ae3b5;
    public uint CallPc => 0x5ae3d8;
    public uint CalleePc => 0x7edc15;
    public string CallbackLiteral => "OnCreate";
    public string FormatLiteral => "d";
    public int ActorArgumentOffset => 0x0c;
    public int ActorArgumentWidthBits => 32;
    public uint ActorReadHelperPc => 0x4b9edc;
    public uint? ActualActorArgumentBits => null;
    public int R8dConstant => 0;
    public bool ActualTemplateReadsAvailable => false;
    public bool LookupResultAvailable => false;
    public bool RegistrationOrExecutionAvailable => false;
    public bool CallOutcomeAvailable => false;
    public bool RuntimeEnabled => false;
    public string Condition => "only_if_constructor_reaches_tail_and_gate_read_is_nonzero;argument_uses_a_separate_actual_template_reread;retained_values_require_both_reads_unchanged;actor_DWORD_plus_0c_is_unknown_not_template_or_row_ID";
}

/// <summary>Column53 authored bytes -> conditional template DWORD -> conditional
/// call descriptor. It does not resolve files, select AI, bind models or run Lua.</summary>
public sealed class SourceMonsterScriptInitialHash
{
    public const string Profile = "source-npc-authored-script-initial-hash-and-call-v1";
    private static readonly Encoding Gbk = CreateEncoding();
    public string SourceRevisionSha1 { get; }
    public string SourceRowId { get; }
    public bool ImportedRowOwnershipChecked { get; }
    public SourceMonsterFieldConfiguration TemplateNameField { get; }
    public string RawNameBytesHex { get; }
    public SourceMonsterScriptNamePreludeStatus NamePreludeStatus { get; }
    public bool PassesNamePreludeOnly => NamePreludeStatus == SourceMonsterScriptNamePreludeStatus.PassesNamePreludeOnly;
    public SourceMonsterScriptHashField ScriptField { get; }
    public SourceMonsterScriptOnCreateCall OnCreateCall { get; }
    public uint? InitialTemplateBitsIfNamePreludePasses => PassesNamePreludeOnly ? ScriptField.InitialTemplateBitsIfProducerReached : null;
    public bool OriginalTemplateLoadingEstablished => false;
    public bool CurrentActorStateAvailable => false;
    public bool ScriptContentOrResolutionAvailable => false;
    public bool NaturalAiEligibilityEstablished => false;
    public bool ModelMappingAvailable => false;
    public bool RuntimeEnabled => false;
    public string Precondition => "exact_pinned_untransformed_cell_bytes_load;name_prelude_passes;producer_is_reached;this_template_is_selected;constructor_tail_is_reached;no_native_load_selection_or_winner_claim";
    public string Unavailable => "actual_template_reads;actor_DWORD_plus_0c;registry_cache_ownership;lookup_success;Lua_state;callback_existence_registration_execution_or_outcome;natural_AI;current_actor_state;placement_identity;model_binding;live_admission";

    private SourceMonsterScriptInitialHash(SourceMonsterBehaviorConfiguration behavior, bool imported)
    {
        if (behavior.Fields.Count != 54) throw Bad("width");
        TemplateNameField = Require(0, "模板名字");
        var field = Require(52, "行为树脚本");
        SourceRevisionSha1 = behavior.SourceRevisionSha1;
        SourceRowId = behavior.SourceRowId;
        ImportedRowOwnershipChecked = imported;
        byte[] name = Encode(TemplateNameField.RawValue);
        RawNameBytesHex = Hex(name);
        NamePreludeStatus = name.Length == 0 ? SourceMonsterScriptNamePreludeStatus.EmptyNameSkipped
            : name.Length > 63 ? SourceMonsterScriptNamePreludeStatus.Over63ByteNameSkipped
            : SourceMonsterScriptNamePreludeStatus.PassesNamePreludeOnly;
        byte[] raw = Encode(field.RawValue), payload = raw.AsSpan(0, Math.Min(raw.Length, 79)).ToArray();
        byte[] cString = new byte[payload.Length + 1];
        payload.CopyTo(cString, 0);
        byte[] folded = payload.ToArray();
        for (int i = 0; i < folded.Length; i++)
            folded[i] = folded[i] is >= 0x41 and <= 0x5a ? (byte)(folded[i] + 0x20)
                : folded[i] == 0x2f ? (byte)0x5c : folded[i];
        bool empty = payload.Length == 0;
        uint initial = empty ? 0 : HashFoldedBytes(folded);
        // No decoding after byte truncation: the last byte can split a GBK character.
        ScriptField = new(field, Hex(raw), raw.Length, Hex(payload), Hex(cString), Hex(folded), raw.Length >= 80,
            empty ? SourceMonsterScriptProducerBranch.EmptyCopiedTextDirectZero : SourceMonsterScriptProducerBranch.NonemptyCopiedTextHash, initial);
        OnCreateCall = new(initial, initial);

        SourceMonsterFieldConfiguration Require(int index, string header)
        {
            var value = behavior.Fields[index];
            if (value.ColumnIndex != index || value.Header != header) throw Bad("header:" + index);
            return value;
        }
    }

    public static SourceMonsterScriptInitialHash ReadTemplate(SourceMonsterConfiguration configuration, string sourceRowId)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        // Existing authenticated reader preserves exact template row identity and raw cells.
        return new(configuration.ReadBehavior(sourceRowId), true);
    }

    /// <summary>Unauthenticated lexical byte projection; does not certify ownership,
    /// native loading or selection. Ignores caller-supplied numeric annotations.</summary>
    public static SourceMonsterScriptInitialHash ReadLexical(SourceMonsterBehaviorConfiguration behavior)
    {
        ArgumentNullException.ThrowIfNull(behavior);
        return new(behavior, false);
    }

    private static Encoding CreateEncoding()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
    }
    private static byte[] Encode(string value)
    {
        // This is a bounded exact cell domain, not KTabFile parsing or Unicode/path normalization.
        if (value is null || value.Length > 4096 || value.IndexOfAny(['\0', '\t', '\r', '\n']) >= 0) throw Bad("cell_domain");
        try
        {
            byte[] bytes = Gbk.GetBytes(value);
            if (bytes.Length > 4096) throw Bad("byte_budget");
            return bytes;
        }
        catch (EncoderFallbackException error) { throw new InvalidDataException("source_monster_script_initial_hash_encoding", error); }
    }
    // Independently pinned complete f5680b byte algorithm. No item-field API,
    // owner, branch, storage width or script registry semantics are inherited.
    private static uint HashFoldedBytes(ReadOnlySpan<byte> bytes)
    {
        uint state = 0;
        unchecked
        {
            for (int i = 0; i < bytes.Length; i++)
            {
                uint sum = state + (uint)((i + 1) * (sbyte)bytes[i]);
                if (sum >= 0x8000000bu) sum -= 0x8000000bu;
                state = 0u - 17u * sum;
            }
        }
        return state ^ 0x12345678u;
    }
    private static string Hex(ReadOnlySpan<byte> value) => Convert.ToHexString(value).ToLowerInvariant();
    private static InvalidDataException Bad(string reason) => new("source_monster_script_initial_hash_" + reason);
}
