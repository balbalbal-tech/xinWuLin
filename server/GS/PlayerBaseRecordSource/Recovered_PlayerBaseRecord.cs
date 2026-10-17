using System.Buffers.Binary;
using GsFoundation.PlayerBaseAttributes;

namespace GsFoundation.PlayerBaseRecordSource;

/// <summary>Loaded NPC scalar and cap extension, not projected current attributes.</summary>
public readonly record struct LoadedBaseStat(int NpcBase,int NpcCapExtension);

/// <summary>Physical record order is Strength,Dexterity,Vitalty,Energy,Observe.</summary>
public readonly record struct LoadedPackedFive(LoadedBaseStat Strength,LoadedBaseStat Dexterity,
    LoadedBaseStat Vitalty,LoadedBaseStat Energy,LoadedBaseStat Observe);

public readonly record struct OriginalStatAdjustment(KnownSourceInt Flat,KnownSourceInt Percent);
public sealed record OriginalFiveStatAdjustments(OriginalStatAdjustment Strength,
    OriginalStatAdjustment Dexterity,OriginalStatAdjustment Energy,
    OriginalStatAdjustment Vitalty,OriginalStatAdjustment Observe);

/// <summary>
/// Original 51ff05..51ffeb reads and 5237ab..523887 writes. These functions
/// describe bytes, not the historical provenance or validity of a caller's data.
/// </summary>
public static class PlayerPackedFiveCodec
{
    public const int ByteCount=20;
    public static LoadedPackedFive Decode(ReadOnlySpan<byte> bytes)
    {
        if(bytes.Length!=ByteCount)throw new InvalidDataException("original_packed_five_length");
        return new(Read(bytes[0..4],false),Read(bytes[4..8],true),
            Read(bytes[8..12],true),Read(bytes[12..16],false),Read(bytes[16..20],true));
    }
    private static LoadedBaseStat Read(ReadOnlySpan<byte> bytes,bool signedLow)
    {
        uint value=BinaryPrimitives.ReadUInt32LittleEndian(bytes);
        int raw=signedLow ? unchecked((short)(ushort)value) : (int)(value&0xffff);
        return new(raw,(int)(value>>16));
    }
    /// <summary>
    /// Faithful native masking, deliberately lossy outside each 16-bit field.
    /// This is not a range-validating NEW profile authoring API.
    /// </summary>
    public static byte[] EncodeNative(LoadedPackedFive values)
    {
        byte[] result=new byte[ByteCount];
        // Native writer's physical instruction order, final layout unchanged.
        Write(result.AsSpan(16,4),values.Observe);
        Write(result.AsSpan(8,4),values.Vitalty);
        Write(result.AsSpan(0,4),values.Strength);
        Write(result.AsSpan(12,4),values.Energy);
        Write(result.AsSpan(4,4),values.Dexterity);
        return result;
    }
    private static void Write(Span<byte> destination,LoadedBaseStat value)
    {
        uint packed=unchecked(((uint)value.NpcCapExtension<<16)|((uint)value.NpcBase&0xffff));
        BinaryPrimitives.WriteUInt32LittleEndian(destination,packed);
    }
}

/// <summary>
/// Narrow managed view of an already-extracted original 0x1aa-byte base block.
/// It does not parse the envelope, verify CRC, create a role, or commit a DB save.
/// </summary>
public sealed class OriginalPlayerBaseBlock
{
    public const int ByteCount=0x1aa;
    public const int PackedFiveOffset=0xba;
    private readonly byte[] bytes;
    private OriginalPlayerBaseBlock(byte[] value)=>bytes=value;
    public static OriginalPlayerBaseBlock Load(ReadOnlySpan<byte> source)
    {
        if(source.Length!=ByteCount)throw new InvalidDataException("original_player_base_block_length");
        return new(source.ToArray());
    }
    public LoadedPackedFive ReadFive()=>PlayerPackedFiveCodec.Decode(bytes.AsSpan(PackedFiveOffset,20));
    public int ReadLevel()=>BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(0xb2,2));
    public int ReadRoute()=>unchecked((sbyte)bytes[0x69]);
    public int ReadAttribute003()=>BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(0xee,4));
    public int ReadAttribute004()=>BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(0xea,4));
    public byte[] CopyBytes()=>(byte[])bytes.Clone();
    /// <summary>
    /// Managed patch convenience: only packed20 is changed and all opaque bytes
    /// are preserved. Native full writer zeroes/populates its entire block instead.
    /// </summary>
    public OriginalPlayerBaseBlock WithNativePackedFive(LoadedPackedFive values)
    {
        byte[] copy=CopyBytes();
        PlayerPackedFiveCodec.EncodeNative(values).CopyTo(copy,PackedFiveOffset);
        return new(copy);
    }
    /// <summary>
    /// Source loader assigns kind5. Flat/percent owner attributes are NOT in
    /// packed20 and must be explicitly supplied; default KnownSourceInt stays unknown.
    /// Prefix projection enforces loaded level/route and known-input domains.
    /// </summary>
    public OriginalPlayerBaseInputs ReadProjectionInputs(OriginalFiveStatAdjustments adjustments)
    {
        ArgumentNullException.ThrowIfNull(adjustments);
        LoadedPackedFive values=ReadFive();
        return new(K(5),K(ReadLevel()),K(ReadRoute()),K(ReadAttribute003()),K(ReadAttribute004()),
            Stat(values.Strength,adjustments.Strength),Stat(values.Dexterity,adjustments.Dexterity),
            Stat(values.Energy,adjustments.Energy),Stat(values.Vitalty,adjustments.Vitalty),
            Stat(values.Observe,adjustments.Observe));
    }
    private static KnownSourceInt K(int value)=>KnownSourceInt.FromOriginal(value);
    private static OriginalBaseStat Stat(LoadedBaseStat value,OriginalStatAdjustment adjustment)=>
        new(K(value.NpcBase),K(value.NpcCapExtension),adjustment.Flat,adjustment.Percent);
}
