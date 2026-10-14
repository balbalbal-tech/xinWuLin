# Actual Metric Player backing and connection leases

Status: bounded candidate validated, not yet a Git publication. Eleven source/project/test files change: seven existing files and four additions. The existing Entry.Player remains the only Player authority.

## Implemented boundary

- MetricV1 and MetricRepeatedV1 lazily allocate one 0x92e90 byte backing plus a knownness bitset per actual selected Player. Physical zero initialization never establishes source-known bytes. Opaque addresses identify the real managed lifetime and are never recycled.
- P+0c/5f60/5fb8 store the actual Player pool index; P+178/P+180 reference the actual owned NPC pool index/address. These are explicitly NEW admission mappings. Existing Metric fields6008/6010/8720c/8721c/5b20/5b24 read this same backing. Initially48 bytes are known; successful link registration adds4. Other bytes, including task/checker/counter/92978 regions, remain unknown.
- The NEW Host link table has1800 entries, separate from long Peer.Id and Player/NPC indices. Registration binds exact Host, Peer, selection, character generation, selection epoch, runtime handle/slot generation and Player object/address. P+2fc is readable only after successful registration. No native16-byte identity or successful6487b8 call is invented.
- Prepare→register→Publish, sender validation and enqueue use the existing selection gate. Capacity, reentry and real Publish failure refuse/clean up. Normal retirement, Metric save failure and Dispose fallback revoke leases before runtime disposal. Numeric link reuse cannot upgrade an old sender into a new selection or Peer.
- Ready/sample routing now uses the registered link rather than narrowing long Peer.Id. The synchronous sample callback validates the current scope/lease and actual Peer before existing SendMobile. This is not permission to replay delayed samples.
- Exact identity/backing invariant violations still throw. Only an otherwise validated current Peer whose Stop is cancelled returns false: Ready is handled without publication, and a sample is skipped. Explicit sender callers still receive a closing-owner refusal. Later cancellation remains covered by existing enqueue/writer gates; normal return is not a delivery acknowledgment.
- Idle retains its existing finite projection and refuses new raw interfaces. Its private legacy flag fault seam is preserved solely for Idle; Metric never falls back to that field. Existing Idle fault/retirement assertions remain.

No full native Player constructor/reset/load, Player task initialization, checker reset/scheduling, automatic attribute producer, new packet permission, old-save migration or combat is installed. Metric85 remains refused; the existing owner-HP path is still a fixture.

## Evidence and interpretation

Original GS was read statically only. Twelve pinned instruction windows,2163 raw bytes, independently re-read from the fixed ELF, establish the pool stride, index/NPC association leaves and original connection/lifecycle constraints. The complete frozen initialization plan and windows are included as evidence. These observations justify field locations, not a claim that original allocation/reset/load has executed in the Host.

The implementation is based on five fresh official production preimages at4b4ecfa5017a1c2a1fb0a67a328f14a3fce47a4f, plus official7460246832a8100bf2bd2fad5d513769e49c72c4 Stop49 bytes and two official existing-test preimages. The assembled validation tree is not described as a complete main checkout. One frozen GameConnection dependency, SHA25637d287d3d804328a8c1390a579182dc64d8669e5c7f636c1645eb500c0bb0a35, was explicitly approved as a combination candidate before these final runs. It was not yet published when combined; no other JSON candidate files were copied. Publication must reconcile current official dependency/preimage bytes.

446 build/runtime inputs cover49 actual restored projects, portable-PDB source documents and12 resource/config files.422 reuse prior sealed byte bindings;13 are this source scope or the two approved dependency changes;11 additional non-compiled resources were freshly read back from official746 bytes. NuGet.Config is validation-only. Original maps/native-runtime/SDK identities are separately recorded. No hundreds of input source files are copied into the publish overlay.

## Final execution

All listed final builds completed with zero warnings/errors. New suite after all mutations was restored and rebuilt/rerun in both configurations.

| Project | Debug | Release |
| --- | ---: | ---: |
| MobilePlayerBacking |221 assertions /4 groups |221 assertions /4 groups |
| MobileRuntimeAdmission |87182 assertions /10 groups |87182 assertions /10 groups |
| MobileMetricTransaction |66577 assertions /11 groups |66577 assertions /11 groups |
| MobileRepeatedProfile |70 checks |70 checks |
| MobileAttributeAdmissionServer |33 passed,0 failed |33 passed,0 failed |

New coverage includes real authenticated TCP selection, long Peer IDs above int.MaxValue, actual Ready and sampled creature82, registered sender49, links0/1799, reuse by the same and a different Peer, capacity/refused Publish/reentry cleanup, direct Metric failure and unfinished-finally shutdown fallback. Capacity testing is explicit table fault injection, not1800 simultaneous Players.

The closing-window tests run the actual production System PeriodicTimer/MobileBootstrapLoop. Its gate blocks Unselect while another thread sets Stop before an unknown creature sample is validated. Another real Peer then completes Ready, receives creature82 over TCP and observes continuing ticks. Actual Ready cancellation and non-Stop identity corruption are also checked. Default-null internal hooks have no network/configuration surface.

Five negative controls all compiled successfully and failed the intended target: unknown bytes treated as zero; NPC source ID substituted for pool index; old sender upgraded to a current lease; failed Publish leaking registration; and ordinary closing promoted to a source fault. The fifth requires both actual server-cancellation FAIL_TARGET and the exact injected source-fault identity; timeout alone is not detection. All eleven pinned source/project/test files were restored before final Debug/Release221 reruns.

Read-only normal-output audit verifies98 unique PE/PDB pairs,352 identical copies and679 unique source/generated documents. Separate executed diagnostic outputs verify46 unique pairs,44 copies and512 documents. These audits bind CodeView IDs, embedded PDB checksums and every portable-PDB document checksum to retained bytes.

## Historical failures remain disclosed

1. Initial Debug exposed checked negative-int conversion in link range checking. Actual signed bounds were corrected; invalid MinValue/-1/1800/MaxValue remain rejected.
2. Next Debug passed79 registry checks then exposed the original long-Peer Ready narrowing. Actual Metric Ready/sample wiring was corrected; no early partial pass is reported as full acceptance.
3. An earlier MetricTransaction Release run failed its immediate retirement assertion after client closure. The later instrumented run passed all66572 original assertions and did not reproduce that occurrence. Its exact original case/cause remains unknown.
4. Independent review found a distinct real new sample risk: Stop could throw through the new validator and terminate the Host tick loop. The bounded closing-owner classification above corrects that risk and is checked by real-loop tests plus the fifth negative control.

A single controlled real Close diagnostic proved a separate observation fact: while the test holds the Host gate, the client is already disconnected and Stop is set, yet the exact runtime/lease remain live; the original single Poll does not create a retirement barrier. Releasing the gate permits actual Unselect/Peer removal and retirement. This does not establish the cause of item3. The old BoundaryTests now preserves the immediate client-closed fact and original Poll/retirement/reconnect assertions, while boundedly waiting for actual Host-gated runtime death, lease retirement, scope clear and Peer removal. No arbitrary sleep, larger timeout or weakened input rejection was introduced.

## Remaining integration prerequisites

Actual same-lifetime Player task construction/storage, owner binding, full load completion, checker owner-reset/slot0 and the qualified live attribute-write/producer path remain separate unresolved Host work. In particular, task3097 origin alone would not prove complete load or N+19d8 initialization. No unknown field is defaulted to zero to bridge those gaps. The frozen earlier checker-binding candidate is unchanged.
