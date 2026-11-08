# Equipment-to-potion whole-stack bag swapping

This NEW bounded gameplay extension allows the existing equipment drag to land
on a potion-occupied bag cell. The two owned instances exchange cells; the
potion stack is not merged, split or consumed. The drag source must still be
equipment. Direct potion dragging, storage movement and equipment-slot changes
are not enabled. This is not a claim that all original bag rules are restored.

The existing GameUi.CombatTestBagMove handler already binds every authored bag
cell as a drop target and calls CombatTestBagMoveGate.TryIntent with exact panel,
epoch, instance, generation and cells. No UI change is needed for this source-
equipment gesture. The client gate and server MoveBag policy now admit a target
with genre 0 or 1; source, target identity, generation, cell-range and ownership
checks are retained. Other target types are rejected. Client and server need the
paired change; old peers may reject this action, without any new wire fields or
save-schema migration.

## Actual targeted validation

    dotnet run --project tests/CombatTestEquipmentPotionSwap/CombatTestEquipmentPotionSwap.csproj -p:UseSharedCompilation=false -p:BuildInParallel=false -p:HostAssemblyDirectory=<existing-matching-host-output> -- <CombatTestItems/Resources directory>

The overlay compiles the **entire modified production CombatTestItemPolicy**,
modified client move gate and production inventory gate. It uses the real Host
internal types through the existing friend test assembly, not substituted
inventory or ledger classes. Only CS0436 is suppressed for the intentional
local policy type overlay. Dependency Host SHA256:
`9a563c34657eff7dd46b8fcf36e5cb5bad6f617175cbc5270f2550f69d3060be`.

All **41 checks passed** on 2026-11-08. A synthetic item-domain owner receives
items through actual source-verified Grant operations, then runs actual Apply
and ValidatePlayer for equipment/potion swapping, reversal and using the moved
potion. Tests verify:

- Exact source and target instance/generation binding.
- Only the two bag positions change; old inventory remains unchanged and the
  accepted result uses the policy's private clone.
- Instance IDs, quantities, issuance/use/cooldown ledger, worn equipment,
  HP/resources, weight and free-cell count are unchanged by swapping.
- Stale source/target, mismatched fields, dead actors, same/out-of-range cells
  and potion-origin moves are rejected without adopting a changed inventory.
- Existing empty-cell admission and unsupported-target rejection remain.
- A subsequent real potion Use consumes exactly one dose, applies the original
  healing and closes the original inventory/issuance/use validation afterward.

The unchanged guard completed in 7.02s: exit 0, no bounded failure, peak group
RSS 767964 KiB and process RSS 601960 KiB. Limits remained 180s, 2048 MiB group,
1536 MiB process and the derived 1152 MiB GC heap ceiling. Compiler output had
no warnings/errors beyond the specified duplicate-type overlay suppression.
`git diff --check` passed.

Two setup attempts failed before assertions: an extraneous `-m:1` reached the
console application's arguments, then the repository root was supplied where
the policy requires its item-resource directory. These were corrected without
changing any guard limit; neither is counted as a passing run. A 31-check
intermediate run passed before the additional use-after-swap cases were added.

## Limits and dependencies

The fixture is valid for the real item policy, not a fabricated claim of an
authenticated character or globally valid saved world. This test does not run
the network command handler, durable save/publication failure injection, restart
replay, Godot drag events or rendered UI. No full Client/Host rebuild or broad
scene suite ran. The existing service's durable transaction envelope is
unchanged but has not been newly exercised here. The slice follows
9bcb5688b (item-description navigation) and its preceding inventory branches.
It neither changes nor retries the frozen bulk-unequip candidate.

## Reload and exhaustion regression (2026-11-08)

This test-only slice stacks on `56f6bcba29bb4b11bcb234b9274a5aeedf50ba20`.
It adds no gameplay feature and changes no runtime policy. The tested reachable
path is equipment/potion swap, actual potion use, real OnlineState JSON codec
round-trip with BusinessStore.Json, further uses until the moved stack is empty,
rejection of an old instance request, and another codec round-trip. Each accepted
use is followed by the original ValidatePlayer. The stack releases exactly its
cell and consumed weight, retains its issuance/consumption history, leaves worn
equipment unchanged, and does not reappear after deserialization. HP is reduced
between uses to model independent combat damage; original cooldown intervals
are observed. All actual production definitions and policy sources are reused.

147 checks passed under the unchanged 180-second, 2048-MiB group, 1536-MiB process
guard: exit 0, bounded_failure null, 7.52 seconds; group peak 758288 KiB,
process peak 589336 KiB. The same project/command above was used with existing
real Host Release dependencies. No fake host, reduced production limits or
modified guard was used. This is actual item-policy/codec regression coverage,
NOT durable file save, Store rollback, authenticated service restart, TCP,
native UI, full Host/Client build, or full-scene acceptance. The fixture is a
valid item-domain owner, not a globally validated player world.
