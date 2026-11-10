# Ordinary task deferred View.Send coverage

Test-only addition; no production code or player saves. The fixture compiles the actual client View, coordinator, state and original TaskForm/Dialogue widgets. Physical clicks reach real View.Send; injected TaskCompletionSource tasks pause its actual await/catch. No copied async bridge or manual SendFailed drives the new cases.

## Actual results and correction

normal01 exited zero with only the previous 74 checks: DeferredWriteCases was defined but not invoked. This was a coverage defect, not a successful run of the new cases. Original source, manifest, logs and actual PE/PDB have been preserved; text evidence is included here. fixed01 changes only one fixture call before teardown, then passes all 89 checks (previous 74 plus 15 deferred cases).

The new cases cover current send failure locking uncertainty; physical close; late failure after a new transport binding on the same coordinator; monotonic request IDs; transport completion not fabricating persistence; late old receipts; switching NPC; and delayed dialogue ACK failure after close. All injected tasks finish before exit.

Initial admitted contexts, replies and transport are synthetic. This is headless native widget and real component coverage, not Main/Host/TCP, server persistence or full-client acceptance. Fixed retained dependencies are 87 DLL and 85 PDB; all 12 compilation source hashes and actual loaded PE/PDB identities are checked. Two fault-injection JSONs are independent copies; all 11 resources and other pinned inputs match after execution.

## Unchanged protection

fixed01: exit 0, no guard stop, 19.05 s, peak group/process 594724/592796 KiB. Runtime cumulative allocation 39616512 bytes; cap 50331648. Limits remain 120 s, 1024/768 MiB group/process, preflight 2415919104 bytes and stop 2281701376 bytes free. Minimum free 10790862848 bytes. Runtime lock was reacquired and released. No prior failure was removed or frozen target rerun.

Only UTF-8 source, logs and audit text are packaged. Cloud PE/PDB and original evidence remain intact. Local build paths and source hashes appear in records; no credentials, binary assets or player saves are included.
