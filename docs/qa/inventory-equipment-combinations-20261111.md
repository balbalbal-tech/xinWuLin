# Inventory/equipment combination evidence

Tests: [two-suite entry](../../tests/qa/inventory-equipment-combinations-20261111/README.md). Exact source provenance and historical byte identities are recorded beside that entry.

- **Pure combination:**19 explicit C# sources,13 cases,202 assertions plus397 Golden. Real inventory/equipment reducers and exact Main async/return methods; a controlled GameConnection/TCS substitute. Covers identity, death, independent deadlines, close/reopen and readonly return behavior.
- **Owned memory stream:**25 explicit C# sources,14 cases,147 assertions plus397 Golden. Replaces the connection substitute with the unchanged complete GameConnection3partial, using its existing AttachOwnedStream seam. Real frames, writer semaphore, reader queue/stamps and old-generation protection are exercised. The stream itself and UI/server/admission/owner scheduling remain controlled test doubles.

Each historical compile/fixture/outer process exited0. Each compiler retained9 fixture warnings:8 CS0649 and1 CS0414, with0 errors and0 information diagnostics. Actual PE/PDB/embed identities and Shared271/11 were independently checked. No production defect was found or production file changed for these combinations.

The real transport test confirms that a write failure retires its generation. Inventory's finally Render observes the null owner and closes the old read. An equipment mutation remains non-retryable and its deadline preserves Unknown. A replacement reader or facade cannot be poisoned by an old writer. Typed death rejection and a late valid commit retain their distinct correlation/Unknown behavior.

No claim is made for complete Main compilation, Godot scheduling, actual authentication, Host, persisted Store, TCP sockets, FIN, successful graceful TCP close, schema22 UI or generic multipart claim dispatch. The45 missing Content inputs remain unresolved. Matching readonly roots are not an atomic transaction. A late client receipt is not server acceptance of an expired capability.

The repository candidate retains the executed C# bytes but adds a relocated Python recipe. Only Python mapping/provenance and pure recipe checks were performed for that entry. Its full prepare→compile→finalize→run sequence has not been executed. Older passes therefore do not certify a new wrapper run, and historical PE/PDB hashes are not expected to survive path relocation unchanged.

## Follow-up: published entry completed end to end

A later run on the published source bytes completed both suites through the actual Python prepare CLI, direct C# compiler, actual Python finalize CLI and fixture entry. All eight stages and the outer process exited 0. The earlier statements above remain the historical record of the packaging-only checkpoint; this follow-up closes that wrapper-run gap without changing those earlier results or replacing tested-bytes.json.

The source/helper blobs were checked at commit 68fe13bdd9b0305edf6c7e7c8c1bfd6dc2b3324c. This documentation append is based on dfa07bbc57e6612e22d17b91361165ea884216b0; both target documents still had their original published blobs. Production and test sources are unchanged. The new ordinary-file source locations produce distinct PE/PDB identities from the original runs.

### Actual stages, diagnostics and identities

- flow: prepare, compile, finalize and run all exited 0; 13 ordered CASE passes, 202 assertions and 397 Golden assertions; 19 explicit PDB documents and their embedded bytes matched.
- stream: prepare, compile, finalize and run all exited 0; 14 ordered CASE passes, 147 assertions and 397 Golden assertions; 25 explicit PDB documents and their embedded bytes matched.
- Each compiler log contains 8 CS0649 and 1 CS0414 fixture-field warnings, with 0 errors and 0 information diagnostics. These warnings were retained, not suppressed.
- Both loaded-identity receipts matched the fresh harness PE/PDB and the same real Shared assembly, its 271 source documents and 11 resources. Runtime 8.0.34 was forced with roll-forward disabled.

flow fresh output identities:

- PE SHA256: `ab8c8d83775fe45a7313883996870a965228d4c357da35d2ee0826e8463ed696`
- PDB SHA256: `abb878d81d9b2badf575a0d5f243e40b1c17de6095492069c3ae79a63357d259`
- MVID: `5cefe5da-0ca0-4eb5-bf75-df21f6ebea09`
- PDB GUID: `d107aecd-4754-419c-9ce4-8232336c0f22`

stream fresh output identities:

- PE SHA256: `dd652006e737d953c0b6e86e11c2694035c2ec8cf7115453ed36cc8c57c903bc`
- PDB SHA256: `d32044e3fc0239837aacda68fb0c68627e80a60edb705b657af9707e90899557`
- MVID: `710ad833-9b4c-4e7b-a5a8-acdfbe609262`
- PDB GUID: `528e0dae-1740-4358-9c49-78508cb9bd89`

The actual fixture log endings were:

```text
PASS inventory equipment cross-request flow: 13 cases, 202 assertions; real reducers and exact Main async/return excerpts, FIFO successful-write/TCS and UI/owner/pump doubles; no complete Main/Host/Store/Godot/TCP proof.
PASS default14 Golden v2: 397 real wire assertions; no gameplay runtime.
```

```text
PASS inventory equipment actual stream: 14 cases, 147 assertions; real GameConnection frame/write/reader paths and Main excerpts; controlled memory Stream and UI/owner/admission/server doubles; no TCP/Godot/full Main/Host/Store/schema22 proof.
PASS default14 Golden v2: 397 real wire assertions; no gameplay runtime.
```

### Ordered case boundaries

The flow cases use real reducers and exact Main method excerpts with the controlled GameConnection/TCS transport, FIFO successful writes, and UI/owner/pump doubles. The ordered CASE names below are the actual passing log names, not additional full-client scenarios:

- `bag_equip_confirm_return_fresh_root`
- `background_read_superseded_before_send_continuations`
- `committed_reply_then_return_before_send_continuation`
- `prepared_prompt_requires_close_not_return`
- `close_inflight_confirm_then_readonly_bag`
- `timeout_unknown_survives_returned_bag_and_late_commit`
- `death_rejection_settles_closed_confirm_without_unknown`
- `death_during_return_read_retires_bag_without_background`
- `close_reopen_bag_before_old_send_continuation`
- `owner_boundaries_retire_return_read_before_continuation`
- `multipart_bag_only_starts_equipment_read_after_completion`
- `background_pending_blocks_refresh_but_open_supersedes`
- `receive_checks_independent_bag_and_mutation_deadlines`

The stream cases replace that transport double with the complete real GameConnection 3-partial and its existing owned-stream seam. They exercise actual frames, writer admission/semaphore, reader queue/stamps, generation retirement and per-case cleanup. The memory Stream, scripted server replies, admission, UI and owner scheduler remain doubles:

- `real_frames_inventory_equip_return_readonly_join`
- `actual_send_lock_queues_cancel_before_return_inventory`
- `partial_frame_and_inventory_pages_require_complete_read`
- `actual_confirm_write_failure_retires_reader_and_keeps_mutation`
- `actual_inventory_write_failure_retires_in_final_render`
- `close_reopen_inventory_uses_real_queued_writes`
- `retired_writer_cannot_poison_new_reader_same_connection`
- `retired_connection_writer_does_not_touch_replacement_owner`
- `local_owner_change_before_real_send_continuation`
- `typed_death_rejection_traverses_actual_read_loop`
- `late_commit_frame_does_not_clear_real_unknown`
- `actual_read_io_error_closes_admission_of_queued_reply`
- `actual_replacement_discards_old_reader_queue`
- `owned_stream_graceful_is_unsupported_not_fake_fin`

The final owned-stream graceful-close case expects Unsupported. It does not establish TCP Closing, FIN or clean-peer EOF. Inventory page assembly is not proof of the generic multipart dispatcher. A readonly return joins matching observations, not an atomic cross-request transaction. A late commit case delivers a timely server commit late to the client; it does not authorize server acceptance after capability expiry. Unknown remains non-retryable.

### Resource and completion accounting

The complete eight-stage window finished in 6.603 seconds. Final runtime allocation was 2355200 bytes, including 774144 bytes for the ordinary-file source mirror. Separate external execution evidence occupied 24576 bytes; its outer-tool record accounts for 4096 of those bytes. Thus runtime plus that external evidence occupied 2379776 bytes. These are distinct scopes; the external evidence was not hidden inside or substituted for the runtime receipt.

The runtime stayed below the sampled 3 MiB stop threshold and 4 MiB final acceptance threshold. The managed GC limit was 256 MiB; sampled single/group RSS limits were 512/640 MiB. Both measured peaks were 132890624 bytes. Limits remained 90 seconds overall, 5/20/5/10 seconds for each suite's prepare/compile/finalize/run stages, and 16 KiB for each stage log. These are sampled resource controls and a managed-heap limit, not a claim of kernel-enforced RSS or write caps. Hard memory capacity was not observable in this environment; known insufficient capacity or a finite inherited file-size limit would have stopped the run.

The persisted protected-input snapshot has 1193 entries. The final run-stream pre-execution record was created after that snapshot's last write and was then added to the in-memory protected set, making its final count 1194. Its hash, PID/start identity and effective limits are present in the stage receipt and were checked separately. This is an ordering difference between the saved snapshot and final in-memory set, not a missing fixture or a reason to rewrite the historical snapshot.

The protected inputs and SDK tree were unchanged, both final owned-process scans were empty without read errors, cleanup reported no errors, the shared execution lock was released and closed, and the final accounting receipt was stable. The new binary identities above refer only to this fresh execution.

### Scope after this follow-up

The published wrapper's two component CLI sequences are now exercised end to end. Complete Main compilation, real Godot input and presentation ordering, live UI signal wiring, actual authentication, Host, persisted Store, TCP/FIN, schema22 UI and generic multipart dispatch remain outside this proof. The 45 missing Content inputs remain unresolved. No production defect or fix is introduced by this documentation update. A real UI wiring check is separate future work, not a result of these passes.
