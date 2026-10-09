using Jianxia2.Client.Business;

int checks = 0;
void Check(bool good, string name)
{ if (!good) throw new InvalidOperationException(name); checks++; Console.WriteLine("PASS COMBAT_LIFE_FENCE " + name); }
var fence = new OrdinaryCombatLifeFence();
var owner = new OrdinaryCombatLifeFence.Owner(7, 1, new('a', 32));
Check(!fence.Blocks(owner) && fence.AllowsSnapshot(owner, 1), "new_owner_no_local_death_invention");
fence.ObserveWorld(owner, 1, 100);
Check(!fence.Blocks(owner), "live_world_allows");
fence.ObserveWorld(owner, 2, 0);
Check(fence.Blocks(owner) && !fence.AllowsSnapshot(owner, 2), "authoritative_death_blocks_current_revision");
Check(!fence.AllowsSnapshot(owner, 999), "future_skill_projection_alone_cannot_revive");
fence.ObserveWorld(owner, 1, 100);
Check(fence.Blocks(owner), "older_live_world_cannot_revive");
fence.ObserveWorld(owner, 2, 100);
Check(fence.Blocks(owner), "same_revision_hp_conflict_fails_closed");
fence.ObserveWorld(owner, 3, 100);
Check(!fence.Blocks(owner) && fence.AllowsSnapshot(owner, 3), "strictly_newer_live_world_allows_new_snapshot");
Check(!fence.AllowsSnapshot(owner, 1) && !fence.AllowsSnapshot(owner, 2), "death_watermark_survives_revival");
fence.ObserveDeath(owner, 2);
Check(!fence.Blocks(owner), "stale_skill_death_cannot_defeat_newer_live_world");
fence.ObserveDeath(owner, 3);
Check(fence.Blocks(owner), "same_revision_conflicting_death_fails_closed");
fence.ObserveWorld(owner, 4, 100);
fence.ObserveDeath(owner, 5);
Check(fence.Blocks(owner), "skill_death_ahead_of_world_blocks");
fence.ObserveWorld(owner, 4, 100);
Check(fence.Blocks(owner), "delayed_live_world_cannot_release_skill_death");
fence.ObserveWorld(owner, 6, 1);
Check(!fence.Blocks(owner), "positive_hp_not_full_hp_is_sufficient_authority");
foreach (var next in new[] { owner with { Character = 8 }, owner with { Generation = 2 }, owner with { MovementSession = new('b', 32) } })
{
 fence.ObserveDeath(owner, 50);
 Check(!fence.Blocks(next), "foreign_owner_has_no_inherited_tombstone_" + checks);
 fence.ObserveWorld(next, 1, 100);
 Check(!fence.Blocks(next) && fence.AllowsSnapshot(next, 1), "new_owner_revision_namespace_" + checks);
}
fence.ObserveDeath(owner, 100); fence.Reset();
Check(!fence.Blocks(owner) && fence.AllowsSnapshot(owner, 1), "connection_retirement_resets_local_life_namespace");
Console.WriteLine($"COMBAT_LIFE_FENCE_PASS checks={checks}");
