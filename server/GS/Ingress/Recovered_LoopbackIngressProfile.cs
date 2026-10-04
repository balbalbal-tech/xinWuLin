namespace Jianxia2.Server.GS;

/// <summary>NEW finite probe policy, not original GS deployment/socket capacity.</summary>
public sealed record Recovered_LoopbackIngressProfile
{
    public const int NewMaximumConnections = 32;
    public const int SourceRejectedLinkSentinel = 999999;
    public int ConnectionLimit { get; }
    public int EnvelopeCapacity { get; }
    public int QueuedEnvelopeLimit { get; }
    public int MaximumQueuedBytesPerConnection => checked(EnvelopeCapacity * QueuedEnvelopeLimit);
    // Parser + receive scratch + at most queue-limit independently copied envelopes.
    // Excludes socket/OS buffers, CLR/object overhead and outputs retained by callers.
    public int MaximumOwnedByteArrayPayload => checked(ConnectionLimit * EnvelopeCapacity * (QueuedEnvelopeLimit + 2));

    public Recovered_LoopbackIngressProfile(int connectionLimit, int envelopeCapacity, int queuedEnvelopeLimit)
    {
        // Validate before a pool, parser, array or socket is created.
        if (connectionLimit < 1 || connectionLimit > NewMaximumConnections || connectionLimit > SourceRejectedLinkSentinel)
            throw new ArgumentOutOfRangeException(nameof(connectionLimit));
        if (envelopeCapacity < 6 || envelopeCapacity > 65536)
            throw new ArgumentOutOfRangeException(nameof(envelopeCapacity));
        if (queuedEnvelopeLimit < 1 || queuedEnvelopeLimit > 8)
            throw new ArgumentOutOfRangeException(nameof(queuedEnvelopeLimit));
        ConnectionLimit = connectionLimit;
        EnvelopeCapacity = envelopeCapacity;
        QueuedEnvelopeLimit = queuedEnvelopeLimit;
    }
}
