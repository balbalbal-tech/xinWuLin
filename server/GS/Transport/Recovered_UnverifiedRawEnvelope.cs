namespace Jianxia2.Server.GS;

/// <summary>
/// Copied raw transport bytes only. NOT an application frame, decoded data, verified
/// identify result, authenticated input, or dispatch authorization. No conversion or
/// callback into an application validator/handler is provided.
/// </summary>
public sealed class Recovered_UnverifiedRawEnvelope
{
    private readonly byte[] _ownedBytes;

    internal Recovered_UnverifiedRawEnvelope(Recovered_EnvelopeMode mode, byte[] ownedBytes)
    {
        Mode = mode;
        _ownedBytes = ownedBytes;
    }

    public Recovered_EnvelopeMode Mode { get; }
    public int TotalLength => _ownedBytes.Length;
    public int PayloadLength => TotalLength - Mode.HeaderBytes;
    public byte? UnverifiedIdentifyByte => Mode.HasIdentifyByte ? _ownedBytes[Mode.LengthFieldBytes] : null;

    // The parser's output copy is never reused, pooled, or changed. Read-only spans
    // stay valid across parser reads, compaction, reset and mode changes. This is
    // not zero-copy from either caller input or parser storage. No disposal needed.
    public ReadOnlySpan<byte> UnverifiedEnvelopeBytes => _ownedBytes;
    public ReadOnlySpan<byte> UnverifiedPayloadBytes => _ownedBytes.AsSpan(Mode.HeaderBytes);
    public byte[] Recovered_CopyUnverifiedEnvelopeBytes() => (byte[])_ownedBytes.Clone();
    public byte[] Recovered_CopyUnverifiedPayloadBytes() => UnverifiedPayloadBytes.ToArray();

    public bool IsIdentifyVerified => false;
    public bool IsPayloadDecoded => false;
    public bool IsApplicationDispatchAllowed => false;
}
