namespace Jianxia2.Server.GS;

/// <summary>NEW immutable metadata wrapper for a verified original member-function binding.</summary>
public sealed record Recovered_HandlerMetadata(
    byte Opcode,
    ulong OriginalAddress,
    string OriginalMangledSymbol,
    string OriginalSignature,
    ulong ConstructorStoreAddress,
    ulong GotAddress,
    long ThisAdjustment);

public static partial class Recovered_ProtocolCatalog
{
    public const string SourceElfSha256 = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf";
    public const ulong OriginalSizeTableAddress = 0x1e98620;
    public const ulong OriginalProcessGlobalAddress = 0x2669340;
    public const int OriginalProcessSize = 0x740;
    public const ulong Recovered_InitializerAddress = 0x663124;
    public const ulong Recovered_DispatcherAddress = 0x663a7a;
    public static ReadOnlySpan<Recovered_HandlerMetadata> Recovered_Handlers => Entries;

    public static Recovered_HandlerMetadata? Recovered_FindHandler(byte opcode)
    {
        foreach (var entry in Entries)
            if (entry.Opcode == opcode) return entry;
        return null;
    }
}

public enum Recovered_DispatchStatus
{
    InvalidFrame,
    NoOriginalGameplayBinding,
    HandlerUnimplemented
}

public readonly record struct Recovered_DispatchInspection(
    Recovered_DispatchStatus Status,
    Recovered_FrameValidation Frame,
    Recovered_HandlerMetadata? Handler)
{
    // Metadata is never a bound or executed gameplay handler.
    public bool Executed => false;
}

/// <summary>
/// KProtocolProcess is an original GS class name, established by 71 dynamic
/// handler symbols. This managed shell only exposes their immutable directory.
/// The native dispatcher at 0x663a7a has no recovered method symbol; consequently
/// this NEW inspection API uses Recovered_ rather than inventing an original name.
/// No handler, original member pointer, arbiter gate, entity or session is invoked.
/// </summary>
public sealed class KProtocolProcess
{
    public Recovered_DispatchInspection Recovered_InspectDispatch(ReadOnlySpan<byte> packet)
    {
        var frame = Recovered_ApplicationFrameValidator.Recovered_Validate(packet);
        if (!frame.IsValid) return new(Recovered_DispatchStatus.InvalidFrame, frame, null);
        var handler = Recovered_ProtocolCatalog.Recovered_FindHandler(packet[0]);
        return new(handler is null ? Recovered_DispatchStatus.NoOriginalGameplayBinding : Recovered_DispatchStatus.HandlerUnimplemented, frame, handler);
    }
}
