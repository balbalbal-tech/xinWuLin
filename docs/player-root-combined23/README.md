# Combined ordinary player catalog23

This change is based on official publication249,
`9dd434fd04af6a7e4a409aad8d7ee3d98a1980bf`. The published medicine-view
stability change is a dependency, not part of this skill change again.

## What is reachable

The ordinary menu25 character can use the existing K skill list and original
187 request flow. The current direct-attack catalog has20 distinct roots.
Self-target Jinzhong26 remains a separate, already-published support path.
Basic attacks and the Dacheng passive are not counted as additional learned roots.
This does not mean every source skill has been implemented.

- Meihua, GS2374 / Unity11063, uses the real1005 glove. It costs MP1 once,
  without charging Shaolin Gas or AggregatedQi. Its one NPC impact uses the
  source A–E200 factor and a separately named, replay-validated NEW
  `NEW-root-L1-route0-finite-five10-v1` value policy. The underlying strict
  attribute provider still requires all five values; it does not fill defaults.
- Yangyan, GS2458 / Unity11926, keeps its source MP1 and primary damage.
  Its new v2 identity activates the independent AggregatedQi owner on acceptance.
  A committed legal primary hit or miss adds one, once, capped at three.
- Lieyang, GS1056 / Unity11931, requires the real1001 blade and one
  AggregatedQi at acceptance, not MP or Shaolin Gas. Its own journal commits
  GS1056 X100 and GS1069 X120 separately at NEW monotonic333/599ms.
  There is one195 stage and two separately witnessed176 damage commits.
  Cancellation never refunds a committed acceptance cost.

The resource starts at one only on its first named accepted cast. It is durable,
does not regenerate, and cannot be re-granted by reconnecting or deleting its
owner from a save. A cap-limited zero gain still has a committed receipt.
Neither the public state nor observer messages contain the private resource
journal or RNG state.

## Combined identities, not renumbered history

Catalog23 is the negotiated current UI/wire catalog, not a skill count.
`Catalog22All` preserves the19 exact Meihua-proposal definitions, including
the old Yangyan v1. Current23 contains20 definitions: it replaces only that
Yangyan identity and appends Lieyang, retaining Meihua and both stick/spear roots.
Historical19/20/21/22 definitions remain interpretable by exact definition ID
and world-specific digest. They are not rewritten to current definitions.

The old and new Yangyan identities share the same cooldown family. Wuying v1/v2
retain their separate one-/three-impact journals and existing family cooldown.
Meihua's outer value-policy marker, the prior extension markers, and the
AggregatedQi owner remain independent. An old save has no inferred new owner,
and old casts earn no retrospective qi.

Root-mode clients and servers must be updated together. Catalog0/18/19/20/21/22
is rejected with the named upgrade response rather than silently interpreting
a different list. Unrelated profiles retain their previous zero-catalog path.
No original opcode or legacy packet layout was invented.

## Explicit source versus NEW boundaries

These are trial grants through the existing finite-world skill list, not a
restoration of original faction, level or prerequisite learning conditions.

Meihua's source MP1 differs from the Unity display MP0. Its action uses the
original123 tracks/969 keys; source stages0/133/566/0 remain distinct from the
NEW1000ms stop and cooldown. The ordinary finite NPC admission range is
NEW1.2m and one target, not the original approximately0.9m cast distance or
1.5m/120-degree NPC selector. GS2377 aggregated-qi intent and Unity Recovery678
are not executed. Its existing source Hit and wtq sound are confirmed-impact
effects, not channel effects.

AggregatedQi initial1/cap3, no regeneration, hit-or-miss gain timing and
acceptance activation are explicit NEW rules. Original GS Next wait units,
resource ownership and cap are not claimed recovered. Lieyang's source cost1
is present in the GS default attributes as well as Unity career data; an empty
Lua cost table does not make it free. Slow1069, proc1070/1201, missile442 and
Yangyan2465 are not executed by this change.

The original actions and source audio use the existing receipt lifecycle.
No absent blade particle or control effect is replaced with a borrowed effect.
Headless audio probes can report Ogg RefCounted objects at process exit;
successful lifecycle assertions do not establish a leak-free process.

## Verification boundaries

`tests/PlayerRootCombinedCatalog` uses the built production Host and Shared,
checking exact historical lookup, current ordering, both world digests, owner
and observer admission for every current root, family cooldown, and foreign
resource-cost rejection. It is not a network test.

`tests/MeihuaRootPolicy` uses an actual generated prior save read-only.
`tests/AggregatedQiWholeStore` runs the actual disk whole-commit, fault and
cold-validation paths in fresh private copies. Their inputs are not distributed.
`tools/test_player_root_combined23.sh` runs these narrow checks without rebuilding
the production Host. Modern source-built Lua is required for source arithmetic.

Separate real owner/observer TCP runners and native Godot probes must use the
same frozen Host/Shared/Client hashes. A single-owner test is not evidence of
observer closure, and synthetic admitted-event presentation probes are not a
TCP-to-pixel test. Final publication evidence records the exact binaries,
failed iterations, source recovery events and remaining warnings separately.

## Ordinary owner forwarding correction

Review found that AdventureView's older per-skill176 forwarding list omitted
published Wuying42, Indra51 and spear722, as well as this candidate's Meihua2374.
Their controller-only synthetic probes and authority TCP tests did not exercise
that outer presentation dispatch. They therefore did not prove the owner's
ordinary confirmed-hit sound/Meihua Hit path. This is corrected here, not described
as having already worked in the earlier publication.

The owner now routes every exactly admitted root/basic descriptor through one
production forwarding seam. It keeps the existing owner/scope/target gates and
lets the source-aware controller reject duplicates, zero/miss reinterpretation
and wrong ordinals. Unknown descriptors are not routed. The independent observer
path was already forwarding all admitted definitions and is not broadened.
The forwarding probe exercises this production seam for all20 current roots and
checks the previously omitted nonempty effects, rather than calling the dedicated
controller alone. It remains synthetic admitted-event/native verification, not
a claim that a live TCP session was inspected pixel by pixel.

## Retained UI and reproducible joint scenarios

`QA/CombinedRootMenuProbe.tscn` exercises the real retained K panel, original
scroll slider and actual viewport pointer input for all20 rows, Meihua/Yangyan/
Lieyang selection, and separate MP/Gas/AggregatedQi qualification. Its snapshots
are synthetic and it deliberately sends no grant or cast request.

The delivered `tests/MeihuaRootHost` also exercises the same ordinary character
through Meihua, new Yangyan, both Lieyang impacts, and Meihua again, with a real
second client observing the public sequence. `MeihuaRootHostColdTamper` checks
foreign Meihua/Lieyang/Qi fields on that combined save as well as exact source
and producer replay. Run with fresh private output directories and matching
production Host/Shared/Networking files; do not distribute generated accounts,
complete saves, login/session traffic or private resource journals.
