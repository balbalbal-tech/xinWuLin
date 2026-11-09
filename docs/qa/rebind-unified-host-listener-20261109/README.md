# Explicit single-session TLS listener, 2026-11-09

## Delivered

`NewRebindUnifiedHostLaunch` adds the opt-in `--rebind-unified-host-config ABS_JSON` path. `BusinessEntry.RunAsync` dispatches this exact family before legacy modes. No option selects it by default; mixed legacy arguments are rejected. This is an independent, single-connection loopback service, not a default Main client connection or a continuously accepting server.

The launch JSON must contain version 1, mode `NEW-rebind-unified-loopback-single-session-v1`, absolute `deployment`, `catalog`, `assets`, `population`, `questConfiguration`, `npcSource`, `reviewedSource`, `certificatePem`, `privateKeyPem`, a nonzero `startMap`, explicit `navigationUse`, and a port in 1024–65535. It accepts no credential/password field. The deployment file is the prior Host entry's exact public identity contract plus the private existing directory path. Operators must supply their actual reviewed sources, matching existing schema18 directory, and existing certificate/key; no production bootstrap or credential/certificate generation occurs.

Launch loads the actual catalog/population/quest startup/binding/factory, validates the deployment with Host.Open, and checks the existing certificate's private key and validity interval before binding. The only bind address is IPv4 loopback. It accepts one TCP connection and stops listening immediately, then authenticates server TLS 1.2/1.3 with a 15-second handshake deadline and calls the existing dispatcher. Account authentication remains the existing independent credential protocol, not TLS client certificates. The client must independently trust/pin the operator certificate; launch does not provision client trust.

Cancellation while waiting, during handshake, or during Serve disposes only this launch's owned TCP/TLS, listener, certificate, and directory. Console Ctrl+C/SIGTERM feed the same token. No second reader, protocol sniffing, ordinary-client migration, Main wiring, or implicit retry loop was added. First invalid connection/handshake causes this single-session invocation to finish/fail; operators must restart deliberately. A directory lease may update its ordinary lease metadata: Open-only does not mean filesystem-write-free.

## Actual verification

The reused successful native stage compiles the production launch class and invokes `RunAsync` with actual file arguments. It loads the real repository source configuration, reads an isolated temporary test-only certificate and key, binds an actual loopback TCP listener, negotiates TLS, and runs existing selected-character handoff plus the real Godot queued root. Synthetic credential/certificate/save data exist only in the fresh runtime root and are not committed or production defaults.

43 checks passed:
- Default routing predicate and rejection of mixed arguments/duplicate JSON; missing navigationUse is rejected rather than silently choosing enum zero.
- Missing configuration, wrong deployment identity, and absent private-key file fail before binding; port and directory remain available.
- Actual TLS listener authentication, real lobby selection, queued single-reader handoff, and task1269 Inspect in normal and Serve-cancel cases.
- Wrong credential is rejected through the actual dispatcher.
- Accept cancellation, handshake cancellation, malformed TLS, and Serve cancellation release the listener port and existing directory lease.
- Inspect preserves the exact hashes of aggregate **top-level `*.json` files** enumerated by the fixture. This is not a claim that all directory files or authorized mutation routes are read-only.

The full BusinessEntry executable was NOT rebuilt or launched: its one-line dispatch is statically inspected, while the production `RunAsync` listener path above was executed. No full Client/Host failure target was repackaged. Console signal delivery, port collision, certificate trust deployment, concurrent OS process operation, multi-session service, and Main/selector integration are not claimed by these checks.

Original guard: 120 seconds, 1024 MiB group, 768 MiB process; original shared runtime lock and 2.25 GiB preflight. r3 exited 0 in 25.58 seconds, peak group 775436 KiB, peak process 773500 KiB, no resource failure. Stage increment 1079372 bytes, below the 10 MiB budget. 68 compiled source hashes match before/after; manifest also identifies the statically reviewed BusinessEntry. Old stage snapshots and evidence remain in place.

Initial run failed only compilation because the generated fixture's inherited local `Reject` function was unused under warnings-as-errors. It did not run TLS or create a fresh save root. Initial source/manifest/build/guard logs are retained. r2 added a meaningful duplicate-config assertion using that helper, then executed successfully in a fresh root. Independent review then identified that an omitted navigationUse could deserialize as valid enum zero despite the explicit-input contract. r2 source/manifest are retained; the final production record requires this JSON property. r3 adds the missing-field negative case and revalidates the complete listener path in a new fresh root. No protocol or guard was weakened.

## Reproduction and next integration

`tests/RebindUnifiedHostListener/prepare.py` is a one-time preparation against the exact successful Host-entry r3 stage manifest; it preserves old Probe/project/manifest/project.godot before modifying the reusable stage. Run with the existing bounded runner and `tests/RebindQueuedSessionCoordinator/run.sh`, supplying fresh log and save-root names. Never overwrite previous evidence or reuse a populated fresh root.

For a real deployment, an operator still needs a matching existing directory, explicit source paths and identity deployment, a server certificate/private key, and separately supplied client trust/credential. This code does not create those resources or claim they have been deployed. The next client slice must consume those public identities and attach the unique queued root to a real authenticated scene with exact map/epoch retirement. Full guide/selector integration additionally needs genuine queued guide operations, not a second stream reader or a fabricated exchange.
