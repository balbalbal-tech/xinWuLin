# Reached Type27 association-state branch

Original source table Type27 contains exactly IDs865,866,867,868,869. Their actual original dispatch-table entries target6a1402. The branch rejects with caller return0 if the previously captured association is null OR its unsigned BYTE+144 is zero. A nonzero byte writes zero to caller local bytes rbp-1A2 then rbp-1A1 and continues6a143c. These are caller locals initialized1 at6a0aec/6a0af3, not persistent NPC/player fields. Failure/exception leaves those local bytes unchanged.

This component accepts the reader for the association ALREADY captured at6a0ae5. It does not look it up again. Unknown/missing data must throw, not become zero or a fabricated association. No meaning such as login, death, equipment or readiness is assigned to BYTE144 without producer evidence. In particular a separate NEW player initialization storing0 does not prove that the original live source field is always0 or that Type27 can be enabled by changing it.

## Existing association resolution reused

The fixture directly links the unchanged RelatedObjectCore.cs from docs/reverse/gs-ai/related-validation-composition/reused. It already implements5ffb94→4b9eee actorFlags138&200→actor13C→global player pool+12A9E0→4d4f3c. This is not a new resolver; it is not the NPC pool+12A9E8, a target-owner recursion or a Unity prototype join.

Using one sparse backing, tests resolve the actual supplied actor's association, then read+144 on that same captured object. Changing a pool entry afterward does not force a new lookup in this reached branch; the captured object's storage remains present in this synthetic case. This is NOT permission to ignore lifetime invalidation, reuse stale production pointers or skip held-owner provenance. No production bridge is provided. Absent memory throws through the existing dictionary-backed fixture, never defaults.

## Boundaries

True means only continue6a143c, not full6a0776 admission. The original earlier association/type-dispatch work and later consumers of the local bytes must be established by a future caller. The test's standalone resolver→branch sequence is not a total cast API. No frozen701 code, old stop, lifecycle gate or runtime entry changed. Other type branches and common/window gates are not automatically invoked. No Host/Client/VM or source script/binary execution.

## Evidence and validation

Fixed ELF and decoded original470245-byte skills-table hashes verified; source-rows.json pins54-byte branch,76-byte association function,36-byte capture/local initialization slice, five source rows and the reused resolver source SHA.314 nonquarantined published heads/2095 unique relevant C# blobs yielded no branch-address hits. This remains a bounded snapshot/path scan.

2352 checks pass with the unchanged shared lock and120s/1024MiB group/768MiB process guard,3.01seconds, peak299556KiB. Coverage includes all256 byte states, retained local values on null/zero/exception, ordered successful zeroing, actual five-row dispatch observations and same-backing existing resolver composition. It is not full gameplay verification.

The shared lock was available after the cache worker; actual verification still acquired it normally. No cache deletion or unrelated worktree modification. Predicted increment<0.4MiB; fixture including build output221168bytes plus small evidence. Available before2422145024bytes, after2421800960bytes, both>2GiB. Publication remains paused and no push was attempted.
