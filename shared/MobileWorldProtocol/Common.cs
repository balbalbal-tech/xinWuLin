using System.Buffers.Binary;
using System.Text;

namespace Jianxia2.MobileWorldProtocol;

public readonly record struct ObjGuid(ulong Raw)
{
    public uint Uid => (uint)(Raw & uint.MaxValue);
    public ushort TypeId => (ushort)((Raw >> 32) & ushort.MaxValue);
    public ushort ServerId => (ushort)(Raw >> 48);
    public static ObjGuid Create(uint uid, ushort typeId, ushort serverId = 0) =>
        new(uid | ((ulong)typeId << 32) | ((ulong)serverId << 48));
}
public readonly record struct InstGuid(ulong Raw)
{
    public uint Uid => (uint)(Raw & uint.MaxValue);
    public ushort MapId => (ushort)((Raw >> 32) & ushort.MaxValue);
    public ushort TypeId => (ushort)(Raw >> 48);
    public static InstGuid Create(uint uid, ushort mapId, ushort typeId) =>
        new(uid | ((ulong)mapId << 32) | ((ulong)typeId << 48));
}
public readonly record struct Vector3f(float X, float Y, float Z);
public readonly record struct Vector4f(float X, float Y, float Z, float W);
public sealed record Packet(ushort Opcode, byte[] Payload);
public sealed class ProtocolException(string message) : FormatException(message);

/// <summary>Explicit reconstruction safety limits, not inferred original-server limits.</summary>
public sealed record ProtocolLimits(int MaxPayloadBytes = 65531, int MaxCollectionCount = 4096, int MaxStringBytes = 65531)
{
    public static ProtocolLimits Default { get; } = new();
    internal void Validate()
    {
        if (MaxPayloadBytes < 0 || MaxPayloadBytes > 65531 || MaxCollectionCount < 0 || MaxStringBytes < 0 || MaxStringBytes > 65535)
            throw new ProtocolException("Invalid protocol safety limits.");
    }
}

/// <summary>Little-endian supported-target profile. No native LZ4 stream handling.</summary>
public sealed class PacketReader
{
    private readonly ReadOnlyMemory<byte> data;
    private readonly ProtocolLimits limits;
    public int Position { get; private set; }
    public int Remaining => data.Length - Position;
    public PacketReader(ReadOnlyMemory<byte> payload, ProtocolLimits? limits = null)
    {
        this.limits = limits ?? ProtocolLimits.Default;
        this.limits.Validate();
        if (payload.Length > this.limits.MaxPayloadBytes) throw new ProtocolException("Payload exceeds configured plain-frame limit.");
        data = payload;
    }
    private ReadOnlySpan<byte> Take(int count)
    {
        if (count < 0 || count > Remaining) throw new ProtocolException($"Truncated packet at {Position}; need {count}, have {Remaining}.");
        var result = data.Span.Slice(Position, count); Position += count; return result;
    }
    public byte[] Raw(int count) => Take(count).ToArray();
    public byte U8() => Take(1)[0];
    public sbyte I8() => unchecked((sbyte)U8());
    public ushort U16() => BinaryPrimitives.ReadUInt16LittleEndian(Take(2));
    public short I16() => BinaryPrimitives.ReadInt16LittleEndian(Take(2));
    public uint U32() => BinaryPrimitives.ReadUInt32LittleEndian(Take(4));
    public int I32() => BinaryPrimitives.ReadInt32LittleEndian(Take(4));
    public ulong U64() => BinaryPrimitives.ReadUInt64LittleEndian(Take(8));
    public long I64() => BinaryPrimitives.ReadInt64LittleEndian(Take(8));
    public float F32() => BitConverter.UInt32BitsToSingle(U32());
    public double F64() => BitConverter.UInt64BitsToDouble(U64());
    public bool Bool() => U8() != 0; // Source accepts all nonzero values.
    public ObjGuid Guid() => new(U64());
    public InstGuid Instance() => new(U64());
    public Vector3f Vec3() => new(F32(), F32(), F32());
    public Vector4f Vec4() => new(F32(), F32(), F32(), F32());
    private int StringLength(uint length)
    {
        if (length > limits.MaxStringBytes || length > Remaining) throw new ProtocolException("String/byte sequence exceeds bounds.");
        return (int)length;
    }
    public string? String16()
    {
        int length = StringLength(U16());
        return length == 0 ? null : Encoding.UTF8.GetString(Take(length));
    }
    public byte[]? Bytes16()
    {
        int length = StringLength(U16());
        return length == 0 ? null : Raw(length);
    }
    public uint VarU32()
    {
        uint value = 0;
        for (int i = 0; i < 5; i++)
        {
            byte b = U8();
            if (i == 4 && (b & 0xf0) != 0) throw new ProtocolException("7-bit integer overflow.");
            value |= (uint)(b & 0x7f) << (7 * i);
            if ((b & 0x80) == 0) return value;
        }
        throw new ProtocolException("Unterminated 7-bit integer.");
    }
    public string? String7()
    {
        int length = StringLength(VarU32());
        return length == 0 ? null : Encoding.UTF8.GetString(Take(length));
    }
    public int Count(uint count, int minimumElementBytes = 0)
    {
        if (count > limits.MaxCollectionCount || minimumElementBytes < 0 || (long)count * minimumElementBytes > Remaining)
            throw new ProtocolException("Collection count exceeds configured/remaining bounds.");
        return (int)count;
    }
    public void EnsureEnd()
    {
        if (Remaining != 0) throw new ProtocolException($"Unexpected trailing payload: {Remaining} bytes.");
    }
}

public sealed class PacketWriter
{
    private readonly MemoryStream data = new();
    private readonly ProtocolLimits limits;
    public int Length => checked((int)data.Length);
    public PacketWriter(ProtocolLimits? limits = null) { this.limits = limits ?? ProtocolLimits.Default; this.limits.Validate(); }
    public void Raw(ReadOnlySpan<byte> value)
    {
        if (value.Length > limits.MaxPayloadBytes - Length) throw new ProtocolException("Payload exceeds configured plain-frame limit.");
        data.Write(value);
    }
    public void U8(byte value) { Span<byte> b = stackalloc byte[1]; b[0] = value; Raw(b); }
    public void I8(sbyte value) => U8(unchecked((byte)value));
    public void U16(ushort value) { Span<byte> b = stackalloc byte[2]; BinaryPrimitives.WriteUInt16LittleEndian(b, value); Raw(b); }
    public void I16(short value) { Span<byte> b = stackalloc byte[2]; BinaryPrimitives.WriteInt16LittleEndian(b, value); Raw(b); }
    public void U32(uint value) { Span<byte> b = stackalloc byte[4]; BinaryPrimitives.WriteUInt32LittleEndian(b, value); Raw(b); }
    public void I32(int value) { Span<byte> b = stackalloc byte[4]; BinaryPrimitives.WriteInt32LittleEndian(b, value); Raw(b); }
    public void U64(ulong value) { Span<byte> b = stackalloc byte[8]; BinaryPrimitives.WriteUInt64LittleEndian(b, value); Raw(b); }
    public void I64(long value) { Span<byte> b = stackalloc byte[8]; BinaryPrimitives.WriteInt64LittleEndian(b, value); Raw(b); }
    public void F32(float value) => U32(BitConverter.SingleToUInt32Bits(value));
    public void F64(double value) => U64(BitConverter.DoubleToUInt64Bits(value));
    public void Bool(bool value) => U8(value ? (byte)1 : (byte)0);
    public void Guid(ObjGuid value) => U64(value.Raw);
    public void Instance(InstGuid value) => U64(value.Raw);
    public void Vec3(Vector3f value) { F32(value.X); F32(value.Y); F32(value.Z); }
    public void Vec4(Vector4f value) { F32(value.X); F32(value.Y); F32(value.Z); F32(value.W); }
    private byte[] StringBytes(string? value)
    {
        int n = value is null ? 0 : Encoding.UTF8.GetByteCount(value);
        if (n > limits.MaxStringBytes) throw new ProtocolException("String exceeds configured limit.");
        return value is null ? [] : Encoding.UTF8.GetBytes(value);
    }
    public void String16(string? value) { byte[] b = StringBytes(value); U16(checked((ushort)b.Length)); Raw(b); }
    public void Bytes16(byte[]? value)
    {
        int n = value?.Length ?? 0;
        if (n > limits.MaxStringBytes || n > ushort.MaxValue) throw new ProtocolException("Byte sequence exceeds configured limit.");
        U16((ushort)n); if (value is not null) Raw(value);
    }
    public void VarU32(uint value)
    {
        while (value >= 0x80) { U8((byte)((value & 0x7f) | 0x80)); value >>= 7; }
        U8((byte)value);
    }
    public void String7(string? value) { byte[] b = StringBytes(value); VarU32((uint)b.Length); Raw(b); }
    public void CheckCount(int count, uint wireMaximum = uint.MaxValue)
    {
        if (count < 0 || count > limits.MaxCollectionCount || (uint)count > wireMaximum) throw new ProtocolException("Collection count exceeds configured/wire limit.");
    }
    public byte[] ToArray() => data.ToArray();
}
