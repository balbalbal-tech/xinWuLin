# Ordinary RuntimeHit durable Generic death replay

One production file: RootDeathHistory.cs, SHA256 6884fd018ba7027e007927fe7dd30260a88eadbdee797a425fbd0bc70c0bd58c. Stage and overlay identical.

The shared durable owner/source/instance/generation/zero-crossing/death-id/floor checks remain. Only physical ordinary schema12 takes a separate runtime branch: validate historical predecessor pose partition, call existing ValidateOrdinaryHitHistory to bind observation to exact predecessor owner position/target pose/revisions, then ValidateReceiptShape ordinary=true for runtime policy/target/range/leash. Static profiles still reject RuntimeHit and use original source-position range validation. No schema migration, no event DTO trust, no reward injection. Composite deployment requires new save identity. Existing global DeathId first-matching-active-task behavior remains, not multi-task fan-out.

## Actual Store source1204/1205 pure fixture
Boundary/build4: exit0/0W0E/3.51s. Boundary/run2: exit0/6.77s/**26 PASS**.
- Normal fresh Career2 and actual source1204 Accept/Talk/Submit70.
- Real Core four-hit moved-pose lethal death before1205 acceptance is durable but uncredited.
- Actual1205 Accept floor equals before-root revision. First new moved-target death credited once; immediate repeat reconcile publishes nothing.
- Two more real lethal deaths commit without reconciliation, then close. Cold Open retains one credit and two pending; new connection Attach replays exactly two, never pre-accept death.
- Source1205 Submit rewards200 exactly once; total270, HP100, completed replay unchanged, final cold dual-history open succeeds.
- Reflection test invokes actual private historical/receipt validators on copies of actual persisted pair/mutation: unchanged pair accepts; altered pose revision, target coordinate, dead attacker, differing owner position, missing runtime evidence and foreign policy reject. Legacy static receipt validator still rejects runtime evidence. These negative cases do not rewrite production save files or forge credited events.

Pure fixture uses permissive geometry/contact and advanced logical combat clock. This is not true TCP or Godot Main proof. The first two build failures were test-source syntax/API mistakes and are retained; production was not weakened. No original GS binary execution.

## Extended generation/dead pending replay
Boundary/build5 exit0/0W0E3.76s; run3 exit0/6.77s, 31 PASS. Same entity actual Core respawn after fake-clock30001ms yields generation2 distinct death, while duplicate old generation remains uncredited. After two new durable pending deaths, actual Store Damage100 makes owner dead; Reconcile rejects without new root. Cold dead reconnect Attach rejects; legitimate dead map-entry then ReviveOrdinaryPlayer life2 enables Attach to replay exactly two missing credits, single200 reward and final cold history270. Pure geometry/clock and direct Store damage, NOT natural live combat/30-second timing proof.
