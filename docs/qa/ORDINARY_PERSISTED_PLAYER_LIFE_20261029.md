# Default ordinary persisted player life — NEW foundation

Normal server/client BATs negotiate the ordinary life protocol automatically. HP, max HP, life sequence, health revision and current death nonce are persisted in the existing authenticated ManualAggregate root, not a sidecar. Fresh values are NEW temporary rules: life1, revision1, HP100/100. This is not reconstructed original GS balance.

The default ordinary save directory is now `runtime/saves-new-world-ordinary-player-life-schema10-v1`. Both BATs use their shared launcher. Existing old directories are left intact; explicitly opening an old profile is rejected, not migrated or reset. Consequently this default test profile starts new progress; old progress preservation is NOT claimed. Field/generic profiles retain their separate prior behavior.

Read63054, Revive63055 and State63056 use authenticated character/connection, exact current map/instance/epoch/world revision and durable root identity. Reconnect reads the persisted life, including injury or death; it does not heal. Invalid scope/nonce requests cannot poison the valid request sequence. Dead ordinary players cannot move, travel, attack, or perform gameplay writes; permitted reads and exact revival remain available.

Revival first commits a real new DEAD map entry, then CAS-updates life against that entry/root, then sends actual State, acknowledged roster, complete monster-health snapshot and the revival proof. Before the life commit a crash remains dead; after it reconnect observes the committed new life. A nonce replay cannot heal twice. Client admission requires both the proof and actual new world admission, never a guessed local heal.

## Actual results
- Protocol15 PASS 3.885s; full Shared215 compiled inputs PASS8.214s.
- Store50 independently exercised injury/death reopen, exact revival, four fault points, history tamper rejection and stale-alive dead attack rejection (separate Store QA).
- Full Host788/248 references/59 resources/8 analyzers PASS19.450s, zero warnings/errors.
- Real TCP PASS29.666s: three normal Host lifetimes and six authenticated connections, 47 fresh +47 injured +69 death/revival checks. Fresh HP100 stayed100, injured75 stayed75 on reconnect, dead state admitted and blocked movement, wrong nonce left the valid request usable, actual new entry revived exactly once to life2/healthRevision4, and reconnect preserved it. All Host/probe exits0, owned process groups empty and both locks released.
- Client37, its full Client build and UI11 are separately reported by their owners; TCP is not a real Main input or raster test.

The injured/dead saves were prepared OFFLINE through the actual Store Damage API with Host and owned process groups stopped. This first foundation has no production enemy-damage caller, close retaliation or pursuit. Those are a subsequent gameplay increment, with explicit damage proof and immediate death capability retirement; do not label this foundation as already playable monster retaliation.

One preserved fixture failure stopped before Host startup: a synthetic compile project's one-row dependency descriptor failed the existing86-assembly/90-runtime-row closure gate. The successful run restored the original complete verified runtime descriptor without changing any C# oracle or weakening PE identity/reference validation. No old binary application was executed.

Published developer C# probes are the actual executed source. Portable project wrappers are parameterized and have not been separately rebuilt; no scratch paths, credentials, save contents, build DLLs or full logs are published.
