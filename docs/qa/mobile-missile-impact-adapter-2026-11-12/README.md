# Accepted missile adapter: actual 48-scenario result

On 2026-11-12 a fresh direct-csc build and the new adapter executable both exited 0. All 48 named CHECK lines and PASS48 matched exactly. Compilation took 1.022 s; execution 0.442 s; the complete bounded window took 4.2 s. **Two compiler warnings**, CS2023 and CS0414, are preserved in the compiler log.

This is a test-only addition, not another production change. The source baseline is df7a8dfe65295f7e7ac26a3733f267b4c0feaf29. The nine compiled source files are unchanged from the observed run. The previous 8 old-code witnesses / 35 fixed-code checks were not rerun or relabeled as these 48 scenarios.

## What ran

- Seven complete production methods, the entire Changed branch, whole Reply partial, event declarations and three original predicates inside a separately compiled local partial.
- Real production OrdinaryScope, Registry, Receiver, object controllers and CreationIdentity, using actual codecs 82 and 83 from the existing combined Client assembly.
- Strict 195 stage and authorized 176 FIFO consumption, nonempty two-target queues, next-batch ordinal progression, queued terminal consumption, creation-reference replacement, retirement and precise rejection gates across roots 38/39/41.
- Fresh PE/PDB association, all nine source checksums and embedded sources, eight relevant production Client PDB source checksums, and actual terminal managed-module hashes/MVIDs.

`CASES.json` separates normal source-producer-shaped order from robustness injections. In the real server source, authorization2435 precedes the whole 176 batch. Early terminal while a queue remains, and 83/remake inside a queued batch, are explicit robustness inputs, not reproduced network interleavings.

Invalid second-item atomicity applies only to the queue and accepted ordinal. Changed already calls BindCombatRebuildTarget, which can rebuild the target mapping. An accepted terminal clears SN when the queue has drained but intentionally retains accepted target/instance. The fixture records hurt events; it does not apply UI health or pretend to run server health publication.

## What did not run

The full client/Pump, an authenticated owned stream, Directory/Auth/Store, Host/Main, socket transport, Lua and Godot native gameplay were not executed. Controlled local capability/living/learned prerequisites are not successful authentication or proof of earned skills. No reflection sets trusted fields and no success sentinel bypasses authorization. The bounded Daxumi helper only accepts consumed grant value 0 and does not validate acquiring or using a new grant. Existing 39 L1/42 permissions and game rules are unchanged.

The actual stable managed inventory was 24 modules: 20 framework, the new fixture, and Client/Shared/WorldProtocol. AttributeProtocol was a pinned reference/copy but was not observed loaded. This is a terminal module inventory, not full module-method coverage or a native-mapping inventory.

## Evidence and reproducibility

- [Fixture, exact source bindings and portable source checker](../../../tests/MobileMissileImpactAdapter.Checks/README.md).
- RESULT.json: exact exits, scenario count, warnings, bounded measurements, original evidence hashes and cleanup observations.
- BUILD-IDENTITY.json: normalized actual commands/response file, production assembly identities, source/PDB bindings and runtimeconfig. The optional csproj was not executed.
- LOADED-ASSEMBLIES.json: all 24 actually observed managed modules, with only absolute directory prefixes normalized.
- adapter-run.stdout.log: exact unmodified actual output.
- adapter-compile.stdout.log: actual compiler output with only its absolute test-source prefix normalized; original byte count/SHA retained in RESULT.json.

The one runtime window used private HOME/TMP/XDG, diagnostics disabled, a shared singleton lock, a 150 s total limit, 512 MiB GC limit and 1 GiB sampled owned-process-plus-supervisor RSS at 20 ms. Regular-file output was limited to 64 MiB and stdout logs to 1 MiB. Visible-memory/disk prerequisites were 2 GiB/1 GiB. Actual peak sampled RSS was 196,399,104 B. Hard cgroup limits were unknown; this was a sampled watchdog, not a kernel hard memory or disk guarantee. No OS settings changed.

After terminal exit, an independent check observed three empty scans, confirmed both original PID/start identities absent and independently reacquired/released/closed the shared lock at 12:39:51 UTC. A separate byte-only outer verification then exited 0. Later independent runtime windows do not alter this historical cleanup observation.

No binaries, machine-specific absolute paths, approval records or internal collaboration are published. Original full exec/poll, guard/outer and cleanup records remain frozen; their hashes are retained without replacing raw evidence with these portable summaries. Packaging changes only documentation and the byte-only source checker, never the nine tested C# files. All new publication checks are static, not a second SDK run.
