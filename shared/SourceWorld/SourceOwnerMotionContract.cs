using System.Buffers.Binary;
using System.Security.Cryptography;

namespace Jianxia2.Shared.SourceWorld;

// NEW adapter protocol, never a reinterpretation of original 47/49.
// No opcode is allocated here. Both peers must negotiate Version before using it.
// This decoder validates only the envelope. Host must decode and validate the
// original 47/49 shape, speed and domain BEFORE calling the operation ledger.
public readonly record struct SourceOwnerMotionScope(Guid Lease, ulong Hero, ulong Instance, long Selection, uint SpeedEpoch)
{
    public bool IsValid => Lease != Guid.Empty && Hero != 0 && Instance != 0 && Selection > 0 && SpeedEpoch != 0;
}
public enum SourceOwnerMotionKind : byte { Start = 1, Stop = 2 }
public enum SourceOwnerTerminalReason : byte { ExplicitStopCommandConsumed = 1, WalkCommandCompletedCauseUnknown = 2 }
public readonly record struct SourceOwnerPoint(double X, double Z)
{
    public bool IsValid => double.IsFinite(X) && double.IsFinite(Z) && Math.Abs(X) <= 100000 && Math.Abs(Z) <= 100000;
}
public sealed class SourceOwnerMotionCommand
{
    private readonly byte[] _payload;
    public SourceOwnerMotionScope Scope { get; }
    public ulong Operation { get; }
    public SourceOwnerMotionKind Kind { get; }
    public ushort OriginalOpcode => Kind == SourceOwnerMotionKind.Start ? (ushort)47 : (ushort)49;
    public byte[] CopyOriginalPayload() => (byte[])_payload.Clone();
    public string Digest { get; }
    public SourceOwnerMotionCommand(SourceOwnerMotionScope scope, ulong operation, SourceOwnerMotionKind kind, ReadOnlySpan<byte> originalPayload)
    {
        if (!scope.IsValid || operation == 0 || kind is not (SourceOwnerMotionKind.Start or SourceOwnerMotionKind.Stop) ||
            originalPayload.Length is < 1 or > SourceOwnerMotionCodec.MaximumOriginalPayload)
            throw new InvalidDataException("owner_motion_command");
        Scope = scope; Operation = operation; Kind = kind; _payload = originalPayload.ToArray();
        byte[] hashInput = new byte[_payload.Length + 1]; hashInput[0] = (byte)kind; _payload.CopyTo(hashInput, 1);
        Digest = Convert.ToHexString(SHA256.HashData(hashInput));
    }
}
public sealed record SourceOwnerMotionTerminal(SourceOwnerMotionScope Scope, ulong Operation,
    SourceOwnerTerminalReason Reason, SourceOwnerPoint Position, ulong RuntimeRevision, ulong DurableRevision)
{
    public bool IsValid => Scope.IsValid && Operation != 0 && Position.IsValid && RuntimeRevision != 0 && DurableRevision != 0 &&
        Reason is SourceOwnerTerminalReason.ExplicitStopCommandConsumed or SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown;
}
public static class SourceOwnerMotionWire
{
    public const ushort Scope = 2973, Command = 2974, Terminal = 2975;
}
public static class SourceOwnerMotionCodec
{
    public const byte Version = 1;
    public const int MaximumOriginalPayload = 8192;
    private const int ScopeSize = 44, CommandHeader = 1 + ScopeSize + 8 + 1 + 4;
    public static byte[] EncodeScope(SourceOwnerMotionScope scope)
    {
        if(!scope.IsValid)throw new InvalidDataException("owner_motion_scope");
        byte[] bytes=new byte[45];bytes[0]=Version;WriteScope(bytes.AsSpan(1),scope);return bytes;
    }
    public static SourceOwnerMotionScope DecodeScope(ReadOnlySpan<byte> bytes)
    {
        if(bytes.Length!=45||bytes[0]!=Version)throw new InvalidDataException("owner_motion_scope_frame");
        var scope=ReadScope(bytes[1..]);if(!scope.IsValid)throw new InvalidDataException("owner_motion_scope");return scope;
    }
    public static byte[] Encode(SourceOwnerMotionCommand value)
    {
        ArgumentNullException.ThrowIfNull(value); byte[] payload = value.CopyOriginalPayload();
        byte[] result = new byte[CommandHeader + payload.Length]; result[0] = Version; WriteScope(result.AsSpan(1), value.Scope);
        BinaryPrimitives.WriteUInt64LittleEndian(result.AsSpan(45), value.Operation); result[53] = (byte)value.Kind;
        BinaryPrimitives.WriteInt32LittleEndian(result.AsSpan(54), payload.Length); payload.CopyTo(result, CommandHeader); return result;
    }
    public static SourceOwnerMotionCommand Decode(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length < CommandHeader + 1 || bytes.Length > CommandHeader + MaximumOriginalPayload || bytes[0] != Version)
            throw new InvalidDataException("owner_motion_frame");
        int length = BinaryPrimitives.ReadInt32LittleEndian(bytes[54..]);
        if (length < 1 || length > MaximumOriginalPayload || length != bytes.Length - CommandHeader)
            throw new InvalidDataException("owner_motion_length");
        return new(ReadScope(bytes[1..]), BinaryPrimitives.ReadUInt64LittleEndian(bytes[45..]),
            (SourceOwnerMotionKind)bytes[53], bytes[CommandHeader..]);
    }
    public static byte[] EncodeTerminal(SourceOwnerMotionTerminal value)
    {
        if (!value.IsValid) throw new InvalidDataException("owner_motion_terminal");
        byte[] result = new byte[86]; result[0] = Version; WriteScope(result.AsSpan(1), value.Scope);
        BinaryPrimitives.WriteUInt64LittleEndian(result.AsSpan(45), value.Operation); result[53] = (byte)value.Reason;
        BinaryPrimitives.WriteDoubleLittleEndian(result.AsSpan(54), value.Position.X);
        BinaryPrimitives.WriteDoubleLittleEndian(result.AsSpan(62), value.Position.Z);
        BinaryPrimitives.WriteUInt64LittleEndian(result.AsSpan(70), value.RuntimeRevision);
        BinaryPrimitives.WriteUInt64LittleEndian(result.AsSpan(78), value.DurableRevision); return result;
    }
    public static SourceOwnerMotionTerminal DecodeTerminal(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length != 86 || bytes[0] != Version) throw new InvalidDataException("owner_motion_terminal_frame");
        var value = new SourceOwnerMotionTerminal(ReadScope(bytes[1..]), BinaryPrimitives.ReadUInt64LittleEndian(bytes[45..]),
            (SourceOwnerTerminalReason)bytes[53], new(BinaryPrimitives.ReadDoubleLittleEndian(bytes[54..]), BinaryPrimitives.ReadDoubleLittleEndian(bytes[62..])),
            BinaryPrimitives.ReadUInt64LittleEndian(bytes[70..]), BinaryPrimitives.ReadUInt64LittleEndian(bytes[78..]));
        if (!value.IsValid) throw new InvalidDataException("owner_motion_terminal"); return value;
    }
    private static void WriteScope(Span<byte> bytes, SourceOwnerMotionScope scope)
    {
        scope.Lease.TryWriteBytes(bytes); BinaryPrimitives.WriteUInt64LittleEndian(bytes[16..], scope.Hero);
        BinaryPrimitives.WriteUInt64LittleEndian(bytes[24..], scope.Instance); BinaryPrimitives.WriteInt64LittleEndian(bytes[32..], scope.Selection);
        BinaryPrimitives.WriteUInt32LittleEndian(bytes[40..], scope.SpeedEpoch);
    }
    private static SourceOwnerMotionScope ReadScope(ReadOnlySpan<byte> bytes) => new(new Guid(bytes[..16]),
        BinaryPrimitives.ReadUInt64LittleEndian(bytes[16..]), BinaryPrimitives.ReadUInt64LittleEndian(bytes[24..]),
        BinaryPrimitives.ReadInt64LittleEndian(bytes[32..]), BinaryPrimitives.ReadUInt32LittleEndian(bytes[40..]));
}

// Explicit NEW v2 extension. Existing v1 codec constants, packet bytes and semantics remain unchanged.
public sealed record SourceOwnerMotionProgress(SourceOwnerMotionScope Scope,ulong Operation,ulong Sequence,ulong Frame,
    long ServerElapsedMilliseconds,SourceOwnerPoint Position,SourceOwnerPoint Facing,ulong RuntimeRevision,ulong DurableRevision)
{
    public bool IsValid=>Scope.IsValid&&Operation>0&&Sequence>0&&Frame>0&&ServerElapsedMilliseconds>=0&&Position.IsValid&&Facing.IsValid&&
        Facing.X*Facing.X+Facing.Z*Facing.Z is >= .9999 and <= 1.0001&&RuntimeRevision>0&&DurableRevision>0;
}
public static class SourceOwnerProgressCodec
{
    public const byte Version=2;
    public const ushort Opcode=2976;
    public const int Size=125;
    public static byte[] Encode(SourceOwnerMotionProgress value)
    {
        if(!value.IsValid)throw new InvalidDataException("owner_progress_value");
        byte[] b=new byte[Size];b[0]=Version;SourceOwnerMotionCodec.EncodeScope(value.Scope).AsSpan(1).CopyTo(b.AsSpan(1));
        void U(int o,ulong v)=>BinaryPrimitives.WriteUInt64LittleEndian(b.AsSpan(o),v);
        void D(int o,double v)=>BinaryPrimitives.WriteInt64LittleEndian(b.AsSpan(o),BitConverter.DoubleToInt64Bits(v));
        U(45,value.Operation);U(53,value.Sequence);U(61,value.Frame);BinaryPrimitives.WriteInt64LittleEndian(b.AsSpan(69),value.ServerElapsedMilliseconds);
        D(77,value.Position.X);D(85,value.Position.Z);D(93,value.Facing.X);D(101,value.Facing.Z);U(109,value.RuntimeRevision);U(117,value.DurableRevision);return b;
    }
    public static SourceOwnerMotionProgress Decode(ReadOnlySpan<byte> b)
    {
        if(b.Length!=Size||b[0]!=Version)throw new InvalidDataException("owner_progress_frame");
        byte[] scope=new byte[45];scope[0]=SourceOwnerMotionCodec.Version;b.Slice(1,44).CopyTo(scope.AsSpan(1));
        var value=new SourceOwnerMotionProgress(SourceOwnerMotionCodec.DecodeScope(scope),BinaryPrimitives.ReadUInt64LittleEndian(b[45..]),
            BinaryPrimitives.ReadUInt64LittleEndian(b[53..]),BinaryPrimitives.ReadUInt64LittleEndian(b[61..]),BinaryPrimitives.ReadInt64LittleEndian(b[69..]),
            new(BitConverter.Int64BitsToDouble(BinaryPrimitives.ReadInt64LittleEndian(b[77..])),BitConverter.Int64BitsToDouble(BinaryPrimitives.ReadInt64LittleEndian(b[85..]))),
            new(BitConverter.Int64BitsToDouble(BinaryPrimitives.ReadInt64LittleEndian(b[93..])),BitConverter.Int64BitsToDouble(BinaryPrimitives.ReadInt64LittleEndian(b[101..]))),
            BinaryPrimitives.ReadUInt64LittleEndian(b[109..]),BinaryPrimitives.ReadUInt64LittleEndian(b[117..]));
        if(!value.IsValid)throw new InvalidDataException("owner_progress_value");return value;
    }
}
