using Jianxia2.Client;
using Jianxia2.Shared;

var cases = new List<string>();
void Check(bool value, string name)
{
    if (!value) throw new InvalidOperationException(name);
    cases.Add(name);
}

var hit = new NativeCombatEvent
{
    Sequence = 1, Kind = "hit", ActorKind = "player", ActorId = 10, ActorGeneration = 2,
    TargetKind = "monster", TargetId = 20, TargetGeneration = 4, Damage = 30,
    AtUnixMs = 100, ImpactAtUnixMs = 200, EndsAtUnixMs = 700
};
bool Admits(NativeCombatEvent value, long after = 0, uint actorGeneration = 2, uint targetGeneration = 4) =>
    NativeCombatEventDisplayAdmission.CanDisplay(value, after, actorGeneration, targetGeneration);

Check(Admits(hit), "authoritative_positive_hit_is_renderable");
Check(!Admits(hit, after: 1), "duplicate_or_stale_sequence_is_not_rendered");
Check(!Admits(hit, actorGeneration: 3), "replaced_actor_life_is_not_rendered");
Check(!Admits(hit, targetGeneration: 5), "respawned_target_life_rejects_old_receipt");
Check(Admits(hit with { Kind = "miss", Damage = 0 }), "confirmed_miss_is_renderable");
Check(!Admits(hit with { Kind = "miss", Damage = 1 }), "miss_cannot_carry_damage");
Check(!Admits(hit with { Kind = "cast", Damage = 0 }), "cast_event_does_not_create_damage_number");
Check(!Admits(hit with { Damage = 0 }), "zero_damage_hit_does_not_create_number");
Check(!Admits(hit with { Damage = 1_000_001 }), "out_of_contract_damage_is_rejected");
Check(!Admits(hit with { Sequence = 0 }), "zero_sequence_is_rejected");
Check(!Admits(hit with { ActorKind = "unknown" }), "unknown_actor_kind_is_rejected");
Check(!Admits(hit with { TargetGeneration = 0 }), "zero_target_generation_is_rejected");
Check(!Admits(hit with { ImpactAtUnixMs = 99 }), "impact_before_event_is_rejected");

Console.WriteLine($"PASS {cases.Count} NativeCombat event display checks");
foreach (var item in cases) Console.WriteLine(item);
