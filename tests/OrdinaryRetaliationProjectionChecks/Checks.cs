using System;
using Jianxia2.Shared;
using Jianxia2.Client.Business;

// Compile with the real Shared assembly and actual OrdinarySparringEnvelope/AdventureEnvelope.
// Pure value checks only: no GameUi, Host, Store, networking or engine instances.
internal static class SparringHealthProjectionChecks
{
    private static int checks;
    private static void Check(bool value, string name)
    { if (!value) throw new InvalidOperationException(name); checks++; }
    private static OrdinarySparringState State(int hits, int hp, int? sparring = null, int? retaliation = null, long revision = 10) => new()
    {
        CharacterId = 1, Generation = 1, ActorRevision = revision,
        PlayerRevision = revision, PositionRevision = revision,
        MovementSession = new string('a', 32), Saved = true, Enrolled = true,
        HitCount = hits, Completed = hits == 5, PlayerHp = hp, PlayerMaxHp = 100,
        SparringCounterDamageTotal = sparring, RetaliationDamageTotal = retaliation,
        Target = new OrdinarySparringTarget(new string('b', 32), 1, new Vec3(0, 0, 0), 50 - hits * 10, 50)
    };
    public static void Main()
    {
        var legacy = State(1, 95);
        Check(OrdinarySparringEnvelope.Valid(legacy), "legacy exact HP remains valid");
        Check(!OrdinarySparringEnvelope.Valid(legacy with { PlayerHp = 94 }), "legacy arbitrary HP rejected");
        Check(!OrdinarySparringEnvelope.Valid(State(1, 95, 5, null)), "missing retaliation total rejected");
        Check(!OrdinarySparringEnvelope.Valid(State(1, 95, null, 0)), "missing sparring total rejected");
        var hurt = State(0, 3, 0, 97);
        var counterTwo = State(1, 1, 2, 97, 11);
        var counterZero = State(2, 1, 2, 97, 12);
        Check(OrdinarySparringEnvelope.Follows(counterTwo, hurt), "HP3 permits actual nonlethal counter2");
        Check(OrdinarySparringEnvelope.Follows(counterZero, counterTwo), "HP1 permits actual nonlethal counter0");
        Check(!OrdinarySparringEnvelope.Follows(State(2, 1, 1, 98, 13), counterZero), "family exchange cannot conceal sparring rollback");
        Check(!OrdinarySparringEnvelope.Follows(State(2, 1, 3, 96, 13), counterZero), "family exchange cannot conceal retaliation rollback");
        Check(!OrdinarySparringEnvelope.Follows(State(0, 2, 0, 98), hurt), "damage at unchanged cuts rejected");
        Check(!OrdinarySparringEnvelope.Follows(State(0, 2, 0, 98, 11) with { ActorRevision = 10 }, hurt), "damage requires both cuts advance");
        Check(OrdinarySparringEnvelope.Follows(State(1, 95, 5, 0), legacy), "legacy to explicit equal totals needs no artificial cut");
        Check(!OrdinarySparringEnvelope.Follows(legacy, State(1, 95, 5, 0)), "explicit totals cannot disappear");
        Console.WriteLine($"Sparring health projection: {checks} checks passed.");
    }
}
