using System.Buffers.Binary;

namespace Jianxia2.Server.GS.Actors;

/// <summary>Nullable values are NEW unknown-observation markers, never implicit original zero initialization.</summary>
public readonly record struct Recovered_CharacterScalarObservations(
    int? IndexAt0c, byte? FirstByteAtAc, uint? DwordAtCc, ushort? WordAtD6,
    uint? FlagsAt138, int? RelatedPlayerIndexAt13c,
    ulong? QwordAtD8, ulong? QwordAtE0, uint? DwordAtE8, uint? DwordAtEc);

/// <summary>These are outside 0x5ffada's write set. No initial/default values are inferred for them.</summary>
public readonly record struct Recovered_UntouchedActorObservations(
    uint? IdentityAt08, int? NpcKindAt15c, uint? NpcHeartbeatStampAt18e8);

/// <summary>
/// Owned read-only observation of the already proved queue's 30 words and two cursor bytes.
/// This is not a queue initializer, active command list or executable command source.
/// Unknown slots/cursors and arbitrary cursor byte patterns are preserved as observations.
/// </summary>
public sealed class Recovered_CommandQueueObservation
{
    private readonly int[]? _rawSlotWords;
    public sbyte? CountByteAt78 { get; }
    public sbyte? HeadByteAt79 { get; }
    public bool HasKnownSlotWords => _rawSlotWords is not null;
    public Recovered_CommandQueueObservation(int[]? rawSlotWords, sbyte? countByteAt78, sbyte? headByteAt79)
    {
        if (rawSlotWords is not null && rawSlotWords.Length != 30)
            throw new ArgumentException("Observed queue slots require exactly 5 times 6 raw words.", nameof(rawSlotWords));
        _rawSlotWords = rawSlotWords?.ToArray(); CountByteAt78 = countByteAt78; HeadByteAt79 = headByteAt79;
    }
    public int[]? Recovered_CopyRawSlotWords() => _rawSlotWords?.ToArray();
}

/// <summary>
/// A finite state fragment for direct reset helper 0x5ffada, not KCharacter/KNpc's full layout.
/// No constructor, attribute setup, template, identity allocation, registration or heartbeat is performed.
/// Single owner; external synchronization is required. Caller observations are not verified entity authority.
/// </summary>
public sealed class Recovered_CharacterResetFragment
{
    public const int LocationBlockNativeStart = 0x70;
    public const int LocationBlockByteCount = 0x3c;
    private byte[]? _locationBlock;
    public Recovered_CharacterScalarObservations Scalars { get; private set; }
    public Recovered_UntouchedActorObservations Untouched { get; }
    public Recovered_CommandQueueObservation? ObservedQueue { get; }
    public bool HasKnownLocationBlock => _locationBlock is not null;

    public Recovered_CharacterResetFragment(Recovered_CharacterScalarObservations scalarObservations,
        byte[]? observedLocationBlock70ToAb, Recovered_UntouchedActorObservations untouchedObservations,
        Recovered_CommandQueueObservation? observedQueue)
    {
        if (observedLocationBlock70ToAb is not null && observedLocationBlock70ToAb.Length != LocationBlockByteCount)
            throw new ArgumentException("Exactly the observed 60-byte location block is required.", nameof(observedLocationBlock70ToAb));
        Scalars = scalarObservations; _locationBlock = observedLocationBlock70ToAb?.ToArray();
        Untouched = untouchedObservations; ObservedQueue = observedQueue; // immutable, owns its own slot array
    }

    /// <summary>
    /// Exact independent reset write set. This operation does not complete NPC reset or any constructor.
    /// +8 identity, +15c kind, +18e8 frame stamp and the entire observed queue remain untouched.
    /// </summary>
    public void Recovered_ApplyResetAt5ffada()
    {
        // NEW managed allocation before commit; source memset writes existing native storage in place.
        byte[] location = new byte[LocationBlockByteCount];
        location[0x94 - LocationBlockNativeStart] = 0x20; // source overwrite AFTER memset
        Scalars = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
        _locationBlock = location;
    }

    public byte[]? Recovered_CopyLocationBlock() => _locationBlock?.ToArray();
    public byte? Recovered_ReadLocationByte(int nativeOffset)
    {
        if (nativeOffset < LocationBlockNativeStart || nativeOffset >= LocationBlockNativeStart + LocationBlockByteCount)
            throw new ArgumentOutOfRangeException(nameof(nativeOffset));
        return _locationBlock is null ? null : _locationBlock[nativeOffset - LocationBlockNativeStart];
    }
    public int? Recovered_ReadLocationInt32(int nativeOffset)
    {
        if (nativeOffset < LocationBlockNativeStart || nativeOffset > LocationBlockNativeStart + LocationBlockByteCount - 4
            || (nativeOffset - LocationBlockNativeStart) % 4 != 0)
            throw new ArgumentOutOfRangeException(nameof(nativeOffset));
        return _locationBlock is null ? null : BinaryPrimitives.ReadInt32LittleEndian(_locationBlock.AsSpan(nativeOffset - LocationBlockNativeStart, 4));
    }
}
