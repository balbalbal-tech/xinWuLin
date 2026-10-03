namespace Jianxia2.Server.GS.Actors;

/// <summary>NEW managed observation: unknown differs from a witnessed null owner.
/// This is a local object association, never a native pointer, actor ID, authentication or lifetime token.</summary>
public readonly struct Recovered_OwnerObservation<TOwner> where TOwner : class
{
    private Recovered_OwnerObservation(TOwner? value) { IsKnown = true; Value = value; }
    public bool IsKnown { get; }
    public TOwner? Value { get; }
    public static Recovered_OwnerObservation<TOwner> Unknown => default;
    public static Recovered_OwnerObservation<TOwner> Known(TOwner? value) => new(value);
}

/// <summary>Offsets are relative to the child at KCharacter +0x118.
/// No original type or method symbol has been established for the child.</summary>
public readonly record struct Recovered_OwnerSubobjectObservations<TOwner>(
    Recovered_OwnerObservation<TOwner> OwnerAt00,
    int? DwordAt08, int? DwordAt0c, int? DwordAt10,
    int? DwordAt14, int? DwordAt18, int? DwordAt1c) where TOwner : class;

/// <summary>Entire write set of 0x5e9e48 and its null-owner wrapper 0x5e9e28.
/// Single-owner managed state; does not dereference, validate or take ownership of the referenced object.</summary>
public sealed class Recovered_OwnerSubobject<TOwner> where TOwner : class
{
    public Recovered_OwnerSubobject(Recovered_OwnerSubobjectObservations<TOwner> observations) => State = observations;
    public Recovered_OwnerSubobjectObservations<TOwner> State { get; private set; }

    public void Recovered_InitializeAt5e9e48(TOwner? owner)
    {
        // Source order: QWORD owner, then six DWORD zeros. NEW immutable snapshot publication
        // exposes before/after values, not the individual native stores or thread safety.
        State = new(Recovered_OwnerObservation<TOwner>.Known(owner), 0, 0, 0, 0, 0, 0);
    }

    public void Recovered_InitializeNullOwnerAt5e9e28() => Recovered_InitializeAt5e9e48(null);
}
