namespace Jianxia2.Server.GS.Actors;

/// <summary>Maintained state from the complete proved normal Core/Character constructor closure.
/// Unmodelled native fields retain unknown status. This does not construct KNpc or KPlayer,
/// assign identity, materialize a pool block or register an entity with the world.</summary>
public sealed class Recovered_CoreCharacterConstruction
{
    private readonly List<Recovered_SourceVirtualType> typeTransitions = [];
    private readonly Recovered_CharacterResetFragment characterFields;
    private Recovered_OwnerSubobject<Recovered_CoreCharacterConstruction>? ownerChild;

    private Recovered_CoreCharacterConstruction(uint? priorIdentityObservation, int? priorIndexObservation)
    {
        characterFields = new(new(priorIndexObservation, null, null, null, null, null, null, null, null, null),
            null, new(priorIdentityObservation, null, null), null);
    }
    public Recovered_SourceVirtualType SourceVirtualType { get; private set; }
    public Recovered_FreshCoreChild CoreChildAt10 { get; private set; } = null!;
    /// <summary>Null means this represented child was not constructed by the Core-only operation,
    /// not that the native embedded object is a null pointer.</summary>
    public Recovered_FreshIndexNode? IndexNodeAtF0 { get; private set; }
    public Recovered_OwnerSubobjectObservations<Recovered_CoreCharacterConstruction>? OwnerChildAt118 => ownerChild?.State;
    public Recovered_CharacterScalarObservations ScalarFields => characterFields.Scalars;
    public Recovered_UntouchedActorObservations UnwrittenActorFields => characterFields.Untouched;
    public byte[]? Recovered_CopyLocationBlock70ToAb() => characterFields.Recovered_CopyLocationBlock();
    public Recovered_SourceVirtualType[] Recovered_CopyVirtualTypeTransitions() => typeTransitions.ToArray();

    private void ConstructCoreAt4f3376()
    {
        SourceVirtualType = Recovered_SourceVirtualType.KCoreObject; typeTransitions.Add(SourceVirtualType);
        CoreChildAt10 = Recovered_FreshCoreChild.Recovered_ConstructAtD854ce();
    }

    /// <summary>Optional prior scalar observations are preserved, never granted or verified identities.
    /// Omitted observations mean unknown native contents, not zero.</summary>
    public static Recovered_CoreCharacterConstruction Recovered_ConstructCoreAt4f3376(
        uint? priorIdentityObservation = null, int? priorIndexObservation = null)
    {
        var state = new Recovered_CoreCharacterConstruction(priorIdentityObservation, priorIndexObservation);
        state.ConstructCoreAt4f3376(); return state;
    }

    public static Recovered_CoreCharacterConstruction Recovered_ConstructCharacterAt5ff9f8(
        uint? priorIdentityObservation = null, int? priorIndexObservation = null)
    {
        var state = Recovered_ConstructCoreAt4f3376(priorIdentityObservation, priorIndexObservation);
        state.SourceVirtualType = Recovered_SourceVirtualType.KCharacter; state.typeTransitions.Add(state.SourceVirtualType);
        state.IndexNodeAtF0 = Recovered_FreshIndexNode.Recovered_ConstructKIndexNodeAt4f24a4();
        state.ownerChild = new(default);
        state.ownerChild.Recovered_InitializeNullOwnerAt5e9e28();
        state.characterFields.Recovered_ApplyResetAt5ffada();
        return state;
    }
}
