# Explicit schema18 manual-level authority

Base: c69be71270b9768f6543fefd3cd0fe0bf8837302. This slice does not change the unified wire identity or client, register a route, grant experience, or enable a default entry.

`RebindLevelUpgradeService` is explicitly constructed on the already authorized server TLS and existing schema18 MapEntry. Its independent identity and one-service-per-map claim prevent accidental inference from ordinary map access. It never creates another lease or reader. The source Store remains the sole authority for available experience, level costs, expiry and durable receipts.

Prepare takes only the exact root revision/hash. Confirm accepts only the same in-process intent object and atomically delegates to the existing Store under the shared map gate. A copied, cancelled, consumed or stale-root intent cannot commit. Each successful confirmation advances exactly one level using earned experience; no requested level, price, XP, pose or time is supplied. The map's active owner/life/epoch fence is checked on each call. Cancel/dispose retires only this pending upgrade capability, not the task or map owner.

The integration test compiles actual production source. It uses the existing actual Directory/TLS/MapJournal fixture, original 1207 talk reward to earn 70 XP, and this new service for the original costs 10+20 to reach level3. It then runs the existing three-task TLS/dialogue/receipt/cold-open regression. Negative checks cover missing XP, wrong identity/TLS, duplicate service, cancelled/copied/replayed intent, same-pose root interleaving and disposal.

This is a server-authority prerequisite, not a complete playable wire upgrade feature. The fixture's normal1207 and navigation preparation remains server driven. Future integration needs an explicitly negotiated operation on the existing unified reader, a current-observation-bound client intent and a truthful cost/confirmation display. It must stop any outstanding movement path and must not retry an uncertain commit. Schema14–18 definitions, old saves, task hooks, equipment permissions and defaults are unchanged.

## Verified result

2026-11-08: 273 actual-source integration checks passed, exit0, 51.65 seconds. Peak aggregate RSS760920KiB; peak single process572724KiB. Original guard unchanged:120seconds/1024MiB aggregate/768MiB process; no guard trigger. Source build produced no warning/error. Three task receipts,2020 total earned experience and full cold history were verified after replacing the two direct upgrade calls with the new authority service. Evidence and executed command are included. No full client/Host build, default deployment or CI claim.
