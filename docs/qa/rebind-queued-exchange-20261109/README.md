# Exclusive queued guide presentation composition

The queued handoff now owns a permanent, single presentation claim. Both readonly sources and the new guide exchange acquire that same claim. It is never released or transferred. Constructor rejection does not dispose the already legitimate owner's connection. The exchange internally owns one claimed readonly source for Inspect and forwards explicit Begin/ACK/Accept/Cancel/Restore to the same published handoff; it never opens or reads a stream.

The coordinator adds `enableGuide=false`. Default mode still creates one readonly Tasks adapter. Explicit guide mode instead creates one `NewRebindTaskSessionLifetime` and uses that lifetime's existing Tasks adapter. Its task-display dispatch forwards to the original lifetime, retaining dialogue cancellation and serialized transition semantics. No second adapter is installed. Ready and disposal still fence the handoff; cleanup finally retires it even when a presentation subscriber throws. No default UI or Root/scene wiring is added.

The independent console fixture contains real business and presentation logic but no rendered Godot scene. It uses isolated synthetic identities and TLS certificates, actual authentication/listing/selection, a single receiver, the real server route and actual guide transactions. It does not rerun or repackage the resource-stopped native client scene. It does not touch ordinary equipment sessions or Git main.

Modes:
- Direct exchange: rejects competing readonly/exchange/lifetime constructors, then successfully completes genuine Begin, four ordered ACKs, explicit Accept, task Inspect and Cancel through the legitimate owner. Stale reply ID is refused; disposing permanently retires the handoff.
- Guide coordinator: same actual guide transaction and display path, asserting its Tasks is exactly the lifetime Tasks, and retirement is observed through coordinator Pump.
- Direct readonly: rejects guide/readonly duplicate claims and proves the original source can still Inspect afterward.
- Default readonly coordinator: does not expose GuideSession, and keeps its readonly task presentation usable.

The first coordinator run's disposal check did not independently inspect retirement. That fixture assertion was strengthened to Pump and inspect IsRetired, with old source/manifest/log retained and the affected coordinator mode repeated. No production contract or resource limit changed. Direct exchange's initial disposal check was already real.

Restore is forwarded but not re-tested in this composition slice; its real cold-directory validation belongs to d0614abf6. The production guide abilities can persist Genesis, acceptance and owner bindings, so this exchange is not readonly. No automatic action, retry, unknown-outcome recovery or new credential is introduced. Synthetic runtime secrets/stores/binaries are not committed.

Final targeted results and actual source hashes are recorded alongside this document. Original guard:120s,1024MiB group,768MiB process; shared runtime.lock and2.25GiB startup gate unchanged. Previous evidence is preserved.

## Results

- exchange: PASS TOTAL 46 REAL_QUEUED_EXCHANGE exchange; exit0, 38.12s, group761512KiB/process572804KiB, guard None.
- coordinator-guide: PASS TOTAL 41 REAL_QUEUED_EXCHANGE coordinator-guide; exit0, 30.6s, group739464KiB/process571976KiB, guard None.
- coordinator-guide-r2: PASS TOTAL 41 REAL_QUEUED_EXCHANGE coordinator-guide; exit0, 33.36s, group750848KiB/process571248KiB, guard None.
- readonly: PASS TOTAL 22 REAL_QUEUED_EXCHANGE readonly; exit0, 30.59s, group738360KiB/process570460KiB, guard None.
- coordinator-readonly: PASS TOTAL 22 REAL_QUEUED_EXCHANGE coordinator-readonly; exit0, 31.1s, group732144KiB/process567484KiB, guard None.

All68 actual Compile sources match their recorded hashes. Initial exchange/coordinator logs use the preserved initial Program manifest; the strengthened coordinator and readonly modes use the final manifest. Production source hashes did not change between these iterations. Final fixture generation reproduces executed Program exactly. Counts include repeated setup; they are not a sum of unique features. Five isolated roots total under2.5MB; source/log snapshots preserved within4MiB allocation. The readonly coordinator test passes explicit false, matching the declared default false. No rendered UI acceptance is claimed.
