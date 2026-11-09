# Distinct STATE AF0 production and DAMAGE30 target adjustment

This component preserves two separate source paths. STATE390..394 (`state_damage0_add` through `state_damage4_add`) dispatch via five66-byte wrappers to719ec4 with channel3 and source record index0..4. DAMAGE30 (`damage_add_enmity_p`) is NOT one of those handlers: its receiver case overwrites local2EC with the processedraw308, independently of the damage bucket.

## Live gates and retained count

`Execute390To394` reads target attribute12A, resolves that index in the supplied pool, then separately reads127/128 and requires6c0140. Even zero incoming value reaches this lookup; only afterwards it exits. It reads the newly resolved source GUID after that manager callback, so it does not cache an earlier activation identity. This reproduces719ec4's gates, not the earlier70f8ae/710bfe context writes or STATE admission.

Mode0 updates only the value of an existing key, retaining its consumption count. Missing keys start(value,1). Any nonzero mode requires targetB80==0 and removes the key if present; it does not subtract or compare the stored value. Incoming0 prevents removal. Only channel3/AF0 is implemented here.

`ReadReached5c63ca` skips source GUID resolution for empty AF0, otherwise finds the exact(sourceGUID,skillID,sourceRecordIndex) key, adds wrapping value*count to raw308, then increments wrapping count. `DamageEnmityAdjustment` starts0 per receiver and explicit reachedDAMAGE30 assignment overwrites it. Other receiver gates and the dispatch jump are not fabricated by calling these APIs.

## Managed storage boundary

The container is an explicitly complete isolated observation with exact12-byte key equality represented by three DWORD bit patterns. Native5d6db0 orders with memcmp12>0, not numeric tuple comparison. This component exposes no ordering/traversal and does not claim to reproduce red-black allocation, insertion failure, erase deallocation or iterator lifetime. The managed dictionary's allocation/failure domain is a NEW implementation boundary, not native equivalence. No rollback or automatic retry is added.

## Composition boundary

Tests combine the actual STATE gate/map mutation, actual receiver AF0 arithmetic, a reachedDAMAGE30 assignment and the existing reached5e15ca three-slot writer/5e1f5c selector on the same finite owners. HP60abe0, positive bucket gates and earlier5e0a46 attribution/string/contribution-map work must already have occurred before that last entry; the test does not simulate their success or invoke the tail as a full damage method. It demonstrates an arithmetic/storage seam, not an unbroken live combat entry.

Original frozen scripts/constructors/Host entry were not executed or imported. A fixed original skill actually installing390..394 on695/blue monsters is still unproved. Final STATE values, source/target pool contents, manager and activation context remain explicit dependencies.

## Source evidence

Fixed gs5988037 original ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Independently checked complete719ec4(1286bytes), five wrapper bodies(330bytes total), nativeAF0 lookup/key leaves and existing complete5c5d52. Original receiver segment5c63ca..5c64c2 reads value then count then rereads/increments count. Original5cc5a5 copiesraw308; jump-table decimal30 points there. No files from the frozen evidence commit chain are imported.

The complete719ec4 range `[0x719ec4,0x71a3ca)` is pinned by SHA256 `aa77e40280b78b3d5c99a4dcb61658e239ed15fe0eaf9a4079a3ab86ae69445c`. Binding initializer709ed0 is20,336bytes with SHA256 `ce01ccc6c438828c0bb47d327c79f05e8b5be8a7bca9ec092dc5f1766835a253`; its verified handler slots are390→719ae6,391→719b28,392→719b6a,393→719bac,394→719bee, each passing index0..4 and channel3.

## Validation

211checks passed, exit0 in3.26seconds under the unchanged120-second/1024MiB/768MiB shared-lock guard, no trigger. Cases cover all fiveSTATE wrappers, repeat activation retainingcount, zero-input removal refusal, B80 removal gate, live source identity read after manager callback, empty-map callback skipping, signed wrapping count/value arithmetic, independentDAMAGE30 overwrite, and target-priority changes through the reached writer. Exact command/resource metrics are saved. This is component validation, not a real695/blue-monster STATE installation witness.
