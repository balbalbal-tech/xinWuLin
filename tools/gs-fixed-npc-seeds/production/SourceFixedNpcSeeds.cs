using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.Shared.SourceWorld.FixedNpcs;

public sealed class SourceFixedNpcException(string code) : FormatException("source_fixed_npc_" + code);

/// <summary>Source observations only. No authority to create, publish, render or interact with an actor.</summary>
public sealed class SourceFixedNpcCapabilities
{
    internal SourceFixedNpcCapabilities() { }
    public bool Runtime => false;
    public bool Display => false;
    public bool Combat => false;
    public bool Dialogue => false;
    public bool Shop => false;
    public bool ScriptExecution => false;
    public bool AI => false;
    public bool Quest => false;
    public bool Drops => false;
    public bool Respawn => false;
    public bool NativeAttributeWrites => false;
}

public sealed class SourceFixedNpcRawField
{
    public int Column { get; }
    public string Header { get; }
    public string RawValue { get; }
    internal SourceFixedNpcRawField(int column, string header, string raw) { Column = column; Header = header; RawValue = raw; }
}

/// <summary>One recovered loader input. LoaderValue is not a final online state.</summary>
public sealed class SourceFixedNpcLoadedScalar
{
    public int Column { get; }
    public string RawValue { get; }
    public int EmptyDefault { get; }
    public bool UsedEmptyDefault => RawValue.Length == 0;
    public int LoaderValue { get; }
    public string LoaderEvidence { get; }
    public string Conversion => "NEW strict ASCII integer for nonempty cells; original empty-cell default recovered; not general native atoi equivalence";
    internal SourceFixedNpcLoadedScalar(int column, string raw, int emptyDefault, string evidence)
    {
        Column = column; RawValue = raw; EmptyDefault = emptyDefault; LoaderEvidence = evidence;
        LoaderValue = SourceFixedNpcBytes.LoadInteger(raw, emptyDefault);
    }
}

/// <summary>Initial assignments/setter arguments established by the reviewed finite native chain, not mutable vitals.</summary>
public sealed class SourceFixedNpcInitialization
{
    public SourceFixedNpcLoadedScalar Hp { get; }
    public SourceFixedNpcLoadedScalar Level { get; }
    public SourceFixedNpcLoadedScalar RespawnFrames { get; }
    public SourceFixedNpcLoadedScalar HpRecoveryGate { get; }
    public int InitialBaseHpAssignment => Hp.LoaderValue <= 0 ? 1 : Hp.LoaderValue;
    public int InitialMaxHpSetterInput => InitialBaseHpAssignment;
    public int InitialCurrentHpSetterInput => InitialBaseHpAssignment;
    public ushort InitialLevelWordAssignment { get; }
    public string HpInitializationEvidence => "npc-init.asm 0x5ad715..0x5ad7c6; <=0: 0x5ad77f writes NPC+0x1808=1, 0x5ad7a5/0x5ad7c6 pass 1 to attribute 1/2 setters";
    public string LevelInitializationEvidence => "npc-init.asm 0x5ad5e7/0x5ad5f0: Kind6 takes non-Kind5 branch; template+0x5c -> NPC+0xd6 WORD";
    public string IntegerDefaultEvidence => "KTabFile vtable+0x50 -> 0xf5afd8; empty cell 0xf5b778..0xf5b78b returns -1; 0xf5b03f..0xf5b046 writes caller default";
    public string FutureStateKnowledge => "Unknown: later tick/callback/setter effects are not asserted invariant";
    public string Col48Knowledge => "Unknown: BodyRadius header conflicts with ELF string/script consumer; audited 20 cells are empty";
    public int RecoveredAiManagerIndex => 0;
    public string AiBehaviorKnowledge => "Unknown; Kind6 manager slot0 does not prove immunity or attackability";
    internal SourceFixedNpcInitialization(IReadOnlyList<SourceFixedNpcRawField> fields)
    {
        Hp = new(5, fields[4].RawValue, 0, "template-load.asm 0x5f71ce/0x5f71d3 -> template+0x48");
        Level = new(40, fields[39].RawValue, 0, "template-load.asm 0x5f7899/0x5f789e -> template+0x5c");
        RespawnFrames = new(10, fields[9].RawValue, 0, "template-load.asm 0x5f730b/0x5f7310 -> template+0x54");
        HpRecoveryGate = new(46, fields[45].RawValue, 1, "template-load.asm 0x5f7a53/0x5f7a58 -> template+0xf0");
        if (Level.LoaderValue is < 0 or > ushort.MaxValue) throw new SourceFixedNpcException("level_new_strict_word_domain");
        InitialLevelWordAssignment = (ushort)Level.LoaderValue;
    }
}

/// <summary>Immutable full-table-member identity, deliberately unrelated to the old Kind0 SourceBoundTemplate identity.</summary>
public sealed class SourceFixedNpcTemplateSeed
{
    public string SourceRepository => SourceFixedNpcPlanner.SourceRepository;
    public string RevisionSha1 => SourceFixedNpcPlanner.PinnedRevisionSha1;
    public string TablePath => SourceFixedNpcPlanner.TablePath;
    public string TableSha256 => SourceFixedNpcPlanner.PinnedTableSha256;
    public string TableGitBlob => "5e5d855977571fe3d577b615a24ab88ab1d15c57";
    public int TableByteCount => 699994;
    public int PhysicalLine { get; }
    public string RowSha256 { get; }
    public string OriginalRowHex { get; }
    public string SourceTemplateKey { get; }
    public string SourceTemplateKeyRawHex { get; }
    public uint NativeTemplateLookupHash { get; }
    public int SourceKind { get; }
    public IReadOnlyList<SourceFixedNpcRawField> Raw54 { get; }
    public SourceFixedNpcInitialization Initialization { get; }
    public string IdentitySha256 { get; }
    public string? SelectedClientEntry => null;
    public SourceFixedNpcCapabilities Capabilities { get; } = new();
    internal SourceFixedNpcTemplateSeed(int line, byte[] rawRow, string[] headers, string[] cells)
    {
        PhysicalLine = line; RowSha256 = SourceFixedNpcBytes.Sha(rawRow); OriginalRowHex = SourceFixedNpcBytes.Hex(rawRow);
        SourceTemplateKey = cells[0]; byte[] key = SourceFixedNpcBytes.Gbk.GetBytes(cells[0]);
        SourceTemplateKeyRawHex = SourceFixedNpcBytes.Hex(key); NativeTemplateLookupHash = SourceFixedNpcBytes.NativeHash(key);
        SourceKind = SourceFixedNpcBytes.LoadInteger(cells[1], -1);
        if (SourceKind != 6) throw new SourceFixedNpcException("unsupported_kind");
        Raw54 = Array.AsReadOnly(cells.Select((c, i) => new SourceFixedNpcRawField(i + 1, headers[i], c)).ToArray());
        Initialization = new(Raw54);
        IdentitySha256 = SourceFixedNpcBytes.Digest(w => {
            w.Write("source-fixed-template-seed-v1"); w.Write(RevisionSha1); w.Write(TablePath); w.Write(TableSha256);
            w.Write(PhysicalLine); w.Write(RowSha256); w.Write(SourceTemplateKeyRawHex); w.Write(NativeTemplateLookupHash);
            w.Write(SourceKind); w.Write(Initialization.InitialBaseHpAssignment); w.Write(Initialization.InitialLevelWordAssignment);
        });
    }
}

public sealed class SourceFixedNpcSeed
{
    public int SourceGsMapId => 100;
    public string RevisionSha1 => SourceFixedNpcPlanner.PinnedRevisionSha1;
    public string MapStem => SourceFixedNpcPlanner.MapStem;
    public string RegionVirtualPath { get; }
    public string RegionSha256 { get; }
    public string RegionGitBlob { get; }
    public int RegionByteCount { get; }
    public int RegionX { get; }
    public int RegionY { get; }
    public IReadOnlyList<uint> RegionDirectoryWords { get; }
    public IReadOnlyList<uint> FixedSectionHeaderWords { get; }
    public int RecordIndex { get; }
    public int RecordByteOffset { get; }
    public int RecordByteCount { get; }
    public string RecordSha256 { get; }
    public string OriginalRecordHex { get; }
    public SourceFixedNpcTemplateSeed Template { get; }
    public string TemplateSlot32Hex { get; }
    public string InstanceDisplayName { get; }
    public string InstanceDisplayNameRawHex { get; }
    public string InstanceDisplayNameSlot32Hex { get; }
    public uint NativeInstanceDisplayNameHash { get; }
    public int NativeX { get; }
    public int NativeY { get; }
    public int? NativeDirection => null;
    public string NativeDirectionKnowledge => "Unknown; raw72/raw74/raw76 are retained without assigning direction semantics";
    public ushort Raw72 { get; }
    public ushort Raw74 { get; }
    public ushort Raw76 { get; }
    public ushort ScriptLengthWord { get; }
    public string RequestedScript { get; }
    public string RequestedScriptCStringHex { get; }
    public string RequestedScriptPayloadHex { get; }
    public string ScriptRegistryKnowledge => "Unknown; original lookup may clear script; requested bytes are not an effective binding";
    public string ScriptConsumerEvidence => "0x6ce5b0 -> 0x6f654c registry lookup; 0x6ce5be clears failed request; wrapper 0x4ca9a6 resets, 0x4ca9c8 copies path";
    public string DisplayNameConsumerEvidence => "0x4cab1a initializes template first; 0x4ca969 writes instance name to NPC+0xac; 0x4ca98a hashes to +0xcc";
    public int RecoveredKindOverrideSentinel => 16;
    public int? LevelOverrideOperandInAuditedChain => null;
    public int? HpOverrideOperandInAuditedChain => null;
    public string OverrideEvidenceScope => "Finite fixed chain 0x4ca85e..0x4ca9f4, 0x4cb242..0x4cb2f0, 0x4ca9f6..0x4cb240: no level/HP parameter or later direct +d6/+1808 override found; not a whole-program invariant";
    public string OriginIdentitySha256 { get; }
    public string IdentitySha256 { get; }
    public string? SelectedClientEntry => null;
    public SourceFixedNpcCapabilities Capabilities { get; } = new();
    internal SourceFixedNpcSeed(Gs100FixedNpcEvidence.FilePin pin, int regionX, int regionY, uint[] directory, uint[] header,
        int index, int offset, byte[] record, SourceFixedNpcTemplateSeed template, SourceFixedNpcBytes.RecordData parsed)
    {
        RegionVirtualPath = pin.Path; RegionSha256 = pin.Sha256; RegionGitBlob = pin.GitBlob; RegionByteCount = pin.Bytes;
        RegionX = regionX; RegionY = regionY; RegionDirectoryWords = Array.AsReadOnly((uint[])directory.Clone());
        FixedSectionHeaderWords = Array.AsReadOnly((uint[])header.Clone()); RecordIndex = index; RecordByteOffset = offset;
        RecordByteCount = record.Length; RecordSha256 = SourceFixedNpcBytes.Sha(record); OriginalRecordHex = SourceFixedNpcBytes.Hex(record);
        Template = template; TemplateSlot32Hex = SourceFixedNpcBytes.Hex(record.AsSpan(0, 32));
        InstanceDisplayName = parsed.Name; InstanceDisplayNameRawHex = parsed.NameHex;
        InstanceDisplayNameSlot32Hex = SourceFixedNpcBytes.Hex(record.AsSpan(32, 32)); NativeInstanceDisplayNameHash = parsed.NameHash;
        NativeX = parsed.X; NativeY = parsed.Y; Raw72 = parsed.Raw72; Raw74 = parsed.Raw74; Raw76 = parsed.Raw76;
        ScriptLengthWord = parsed.ScriptLength; RequestedScript = parsed.Script; RequestedScriptCStringHex = parsed.ScriptHex;
        RequestedScriptPayloadHex = SourceFixedNpcBytes.Hex(record.AsSpan(80));
        OriginIdentitySha256 = SourceFixedNpcBytes.Digest(w => { w.Write("source-fixed-origin-v1"); w.Write(RevisionSha1); w.Write(SourceGsMapId);
            w.Write(MapStem); w.Write(RegionVirtualPath); w.Write(RegionSha256); w.Write(index); w.Write(offset); w.Write(RecordByteCount); w.Write(RecordSha256); });
        IdentitySha256 = SourceFixedNpcBytes.Digest(w => { w.Write(SourceFixedNpcPlanner.ContractVersion); w.Write(OriginIdentitySha256); w.Write(template.IdentitySha256);
            w.Write(InstanceDisplayNameRawHex); w.Write(RequestedScriptPayloadHex); w.Write(NativeX); w.Write(NativeY); w.Write("direction=Unknown;capabilities=false;selected=null"); });
    }
}

public sealed class SourceFixedNpcPlan
{
    public string ContractVersion => SourceFixedNpcPlanner.ContractVersion;
    public string RevisionSha1 => SourceFixedNpcPlanner.PinnedRevisionSha1;
    public int SourceGsMapId => 100;
    public string MapStem => SourceFixedNpcPlanner.MapStem;
    public IReadOnlyList<SourceFixedNpcTemplateSeed> Templates { get; }
    public IReadOnlyList<SourceFixedNpcSeed> Seeds { get; }
    public SourceFixedNpcCapabilities Capabilities { get; } = new();
    public string? SelectedClientEntry => null;
    public string RegionScope => "36 byte-pinned positive region members / 38 fixed records; omitted regions not asserted absent";
    public string OrderPolicy => "NEW deterministic region path ordinal then source record index; not native global creation order";
    public string CoordinatePolicy => "Exact signed native XY; no meter conversion, projection, navigation, movement or clamping";
    public string RuntimeWorldSlotKnowledge => "Unknown; source map ID100 is not native worldField08";
    public string EvidenceElfSha256 => "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf";
    public string IdentitySha256 { get; }
    internal SourceFixedNpcPlan(SourceFixedNpcTemplateSeed[] templates, SourceFixedNpcSeed[] seeds)
    {
        Templates = Array.AsReadOnly((SourceFixedNpcTemplateSeed[])templates.Clone()); Seeds = Array.AsReadOnly((SourceFixedNpcSeed[])seeds.Clone());
        IdentitySha256 = SourceFixedNpcBytes.Digest(w => { w.Write(ContractVersion); w.Write(RevisionSha1); w.Write(SourceGsMapId); w.Write(MapStem);
            w.Write(templates.Length); foreach (var t in templates) w.Write(t.IdentitySha256);
            w.Write(seeds.Length); foreach (var s in seeds) w.Write(s.IdentitySha256); });
    }
}
