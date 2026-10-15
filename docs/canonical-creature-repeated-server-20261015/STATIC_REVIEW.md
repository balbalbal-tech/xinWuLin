# Combined ordinary Creature + repeated Hero: server static review

Status: PASS_STATIC_BOUNDED; SDK/runtime/final artifact review remains pending.

Snapshot: canonical-creature-repeated-candidate/review-server-v1/MANIFEST.json
SHA256 4ce8b49790fd3171974a9a9fd29460e2e8735c21dc77a81ca937cbcc4dce8e89.
Six source/test pins and thirteen dependency pins were independently checked.

The three production edits are limited to the appended audience, explicit ordinary/repeated capability predicates, exact authentication/launch/save marker and startup capability text. The old static ordinary profile remains stationary. Old repeated behavior is retained while its misleading disabled startup text is corrected. No canonical Creature state, sampler, command algorithm or writer implementation changes are introduced.

The combined audience selects MetricRepeatedV1 for both registry and durable enrollment. Existing exact policy checks reject mismatched MetricV1 records and fresh-only repeated enrollment rejects idle migration. CLI save admission uses a separate exact marker; cross-profile rejection preserves existing marker bytes.

Ready retains same-gate subject add, lease/Stop revalidation, receiver attach and membership commit. It emits existing42/Hero82/56 before a later accepted visit. Movement47/49/57 enters the existing scoped repeated handler, including speed/ack checks, bounded segment admission, FIFO and refusal cleanup. ContinueMetric saves authoritative state before scope mirrors; repeated mode suppresses ordinary owner correction notifications. This introduces no ACK or clock conversion.

The stable sampler retains Creature ordinal0 then admitted Player ordinal1. In the tested initial cursor0 domain, first accepted visit updates Player without NPC sample; cursor1 next visit samples Creature before the Player callback. Samples do not consume the Hero command queue. NPC82 enqueue and the subsequent Hero update/save are distinct prefixes, not one atomic transaction. Recovery/selection writer fences remain unchanged.

The compact actual TCP test plan covers initial ordering, replacement/stale completion, local49 followed by47 FIFO, unchanged stationary NPC during Hero movement, no revision-triggered82/84/85, duplicate45, leave/reselect authority restoration and scope retirement, residual18 unready visits, and83 followed by continued Hero movement. Its inert TestClock invokes production Poll/Breathe; it does not claim actual PeriodicTimer or Godot rendering. Existing algorithm negatives/save-failure matrices need not be mechanically duplicated for this predicate-only composition; old static/Repeated focused regressions and actual engine integration remain planned.

No static/API blocker identified. This is not a final runtime PASS, publication authority or proof of client/server prediction convergence. The preceding75-file union and this incremental combined profile require their separate authorized publication workflow. No SDK/Git operation was performed by this reviewer.
