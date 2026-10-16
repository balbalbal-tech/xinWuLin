# Actual oldSys Step3 on the existing center

This continuation adopts one completely prepared `New_IsolateExternalVmTargets` owner (eight real root VMs, nine captured functions) into the existing `IsolatePreExportScope`. It requires the original four Step2 receipts and first-three Step3 completion. It does not replay earlier phases or create another center.

The unchanged fixed original IsolateBase dispatcher executes:
1. system batch: login `[1]`;
2. user batch: enter-map `[8899,1]`, leave-map `[8899,2]`;
3. oldSys `on_add_watches`: nine external watches in original order.

These are twelve actual center insertions. Initial registration had nine watches across four modules; the first-three completion adds six; oldSys adds twelve, for twenty-seven in the same center. The oldSys VM alone owns three initial and twelve new watches. `Counts` exposes the original virtual count: empty talk events deliberately publish one. Its sum is therefore not the actual registration count; the fixture checks the twelve-watch delta and typed records separately.

The dedicated native id4 capability preserves the ordinary id1–3 gate. Local function references remain in that original VM. Native inspection validates both actual batch containers, the original user table and its two empty data-table identities, business function identities, appended integer indices, and hidden user-list global. External routes are resolved through `Require(actualScopeIdentity,path,function)` before each center insertion, retained, and revalidated by both scope inspections. The two YP routes share their original prepared target VM.

## Lifecycle and failure

Binding rejects incomplete, disposed, reused or differently bound target owners before registration. Once adopted, normal scope disposal closes all target VMs. Registration is incremental. A failure after adoption closes the entire scope, center, module VMs, phase host and target owner; partial rows cannot be retried. This is a NEW fail-closed host policy, not a claim of transactional rollback. An open-time file successfully saved before a later log failure remains saved, as in the source mutation-before-save ordering.

## Native deployment

Rebuild `business_lua` together with these managed files. The new required continuation export is `isolate_init_oldsys_phase3_callback`. An old DLL is explicitly rejected with `oldsys_completion_native_rebuild_required`; it cannot produce a completed receipt. The official Windows builder already compiles `isolate_init_lua.c` and invokes `probe_native.py --require-optional`. That probe discovers all current managed `isolate_init_*` imports, including the new export, and rejects an incomplete DLL. No Windows execution is claimed by Linux fixture results.

## Boundaries

`ModulesCompleted` reports all four real construction/registration Step3 receipts. It does not enable Host WatchersLoaded, positive-Player execution, login/logout business handlers, PC0x50 synchronization, or the full native logout sequence. No handler is invoked by this continuation or its fixture.

Source identities/order are recorded in the earlier same-center registration study; original GS scripts are fixed at `5988037fa7f800370581c30c23d3b12a37655a9c`. Production preimages were verified against main `a31ee350f8a7b37140349364cdfbab061e316aa0`. Test construction also depends on the separately approved final login/Count/Open/autoexec batches; their resources are not silently treated as an earlier main tree.
