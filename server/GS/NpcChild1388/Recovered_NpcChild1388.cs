namespace Jianxia2.Server.GS.Actors;

public readonly record struct Recovered_Child1388Write(int SourceSite, int Offset, int Width, byte Value);
public readonly record struct Recovered_Child1388Call(int SourceSite, int TargetEntry, int ThisOffset);

/// <summary>Complete normal local constructor 0x5d7bbe: 0x5d758e(this+b8)
/// writes two BYTEs only. Bounded represented prefix, not native sizeof or whole NPC state.</summary>
public sealed class Recovered_NpcChild1388
{
    public const int RepresentedExtent = 0xbd;
    private readonly byte?[] observations = new byte?[RepresentedExtent];
    private Recovered_NpcChild1388() { observations[0xb9] = 0; observations[0xbc] = 0; }
    public static Recovered_NpcChild1388 Recovered_ConstructAt5d7bbe() => new();
    public byte? Recovered_ReadByteObservation(int offset)
    {
        if (offset < 0 || offset >= RepresentedExtent) throw new ArgumentOutOfRangeException(nameof(offset));
        return observations[offset];
    }
    public byte?[] Recovered_CopyByteObservations() => (byte?[])observations.Clone();
    public Recovered_Child1388Write[] Recovered_CopySourceWrites() => [new(0x5d759a,0xb9,1,0),new(0x5d75a2,0xbc,1,0)];
    public Recovered_Child1388Call[] Recovered_CopySourceCalls() => [new(0x5d7bd7,0x5d758e,0xb8)];
}

/// <summary>Holds the existing real raw FIFO adapter plus a distinct immutable SOURCE
/// CONSTRUCTOR snapshot. Native 0x5da9e8 writes only two cursor bytes; the adapter's
/// inactive CLR slots are NEW zero-filled storage, never evidence of source initialization.</summary>
public sealed class Recovered_NpcQueue144cConstruction
{
    public const int ConstructorRepresentedExtent = 0x7a;
    private readonly byte?[] constructorObservations = new byte?[ConstructorRepresentedExtent];
    public Recovered_RawNpcCommandQueue OwnedRawQueue { get; }
    private Recovered_NpcQueue144cConstruction()
    {
        OwnedRawQueue = new Recovered_RawNpcCommandQueue();
        // Match the source ctor's clear-cursor call using the proved managed queue. No
        // external mutation window or existing queue supplied. This does not clear slot words.
        OwnedRawQueue.Recovered_ClearCursors();
        constructorObservations[0x78] = 0;
        constructorObservations[0x79] = 0;
    }
    public static Recovered_NpcQueue144cConstruction Recovered_ConstructAt5da9e8() => new();
    /// <summary>Historical constructor snapshot, deliberately not current queue memory.
    /// Remains unchanged after stores/pops/clear. All first 120 bytes are source-unknown.</summary>
    public byte?[] Recovered_CopyConstructorByteObservations() => (byte?[])constructorObservations.Clone();
    public Recovered_Child1388Write[] Recovered_CopySourceConstructorWrites() => [new(0x5dab36,0x78,1,0),new(0x5dab3e,0x79,1,0)];
    public Recovered_Child1388Call[] Recovered_CopySourceConstructorCalls() => [new(0x5da9fb,0x5dab2a,0)];
}

/// <summary>The next two consecutive prerequisites only; not a completed NPC constructor,
/// admission/execution API, authentication bridge, pool grant or heartbeat registration.</summary>
public sealed class Recovered_NpcChildren1388And144c
{
    public Recovered_NpcChild1388 ChildAt1388 { get; }
    public Recovered_NpcQueue144cConstruction QueueAt144c { get; }
    private Recovered_NpcChildren1388And144c()
    {
        ChildAt1388 = Recovered_NpcChild1388.Recovered_ConstructAt5d7bbe();
        QueueAt144c = Recovered_NpcQueue144cConstruction.Recovered_ConstructAt5da9e8();
    }
    public static Recovered_NpcChildren1388And144c Recovered_ConstructSourceOrder() => new();
    public Recovered_Child1388Call[] Recovered_CopySourceOrder() => [new(0x5a9030,0x5d7bbe,0x1388),new(0x5a9042,0x5da9e8,0x144c)];
}
