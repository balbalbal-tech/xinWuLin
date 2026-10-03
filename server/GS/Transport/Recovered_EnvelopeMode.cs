namespace Jianxia2.Server.GS;

/// <summary>
/// Caller-selected envelope shape, not a negotiated/authenticated session mode.
/// The recovered portion of KG_AsyncSocketStream at 0x4aab84 accepts width 2 or 4.
/// Optional identify presence is a structural byte only; this module cannot verify it.
/// All names here are NEW maintained API names, not recovered native symbols.
/// </summary>
public sealed record Recovered_EnvelopeMode
{
    public int LengthFieldBytes { get; }
    public bool HasIdentifyByte { get; }
    public int HeaderBytes => LengthFieldBytes + (HasIdentifyByte ? 1 : 0);

    public Recovered_EnvelopeMode(int lengthFieldBytes, bool hasIdentifyByte)
    {
        if (lengthFieldBytes is not (2 or 4))
            throw new ArgumentOutOfRangeException(nameof(lengthFieldBytes), "Only the observed 2- and 4-byte length fields are supported.");
        LengthFieldBytes = lengthFieldBytes;
        HasIdentifyByte = hasIdentifyByte;
    }
}

/// <summary>NEW parser outcomes; these are not the original Recv return codes.</summary>
public enum Recovered_EnvelopeReadStatus
{
    NeedMoreBytes,
    UnverifiedRawEnvelopeReady,
    InvalidLength
}

/// <summary>NEW sticky fault labels for the two recovered unsigned length checks.</summary>
public enum Recovered_EnvelopeFault
{
    None,
    TotalNotGreaterThanHeader,
    TotalExceedsCapacity
}
