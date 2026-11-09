# Role Actor/source recovery audit, 2026-11-09

This is a read-only source/hash audit against main `4a1f63de1bbb595b00e15c6e988c172aaf42cfbd` plus the three recovered candidate files. No compiler, Host, Godot, or runtime test was launched by this recovery audit. The original candidate source and original evidence remain unchanged.

## Recovered feature

`NewRebindTaskTlsLobbyClient.QueuedNpcRoles.cs` separates display-source lifetime from the pending command gate. `NewRebindNpcRoleActions.cs` exposes the corresponding original-group source/selection checks. `NewRebindQueuedSessionRoot.RoleActors.cs` explicitly mounts supported original groups and opens the existing role menu without automatically selecting a role or submitting a task. All three files match the historical production hashes in `tests/MainRoleSourceAlive/final-manifest.json` exactly.

This is NEW queued roles-v2 behavior, not recovery of the original complete NPC interaction system. Publisher is still disabled in the Root menu; only explicit Verifier1267 completion is wired. Unsupported models are rejected, not silently omitted or reinterpreted as v1. The bridge has no automatic approach, ordinary Main registration, or login UI integration.

## Evidence checked

- Historical console: all six saved run results report exit 0 and no bounded failure (103 assertions total). Its PDB source table maps 82 production files, of which 81 match this checkout. `NewRebindTaskSessionLifetime.cs` differs. Therefore these 103 assertions are historical, not a complete current-main console pass.
- Historical complete Root/Actor compile: all 352 production source files match this checkout. Its 353rd explicit input is the unchanged historical Probe, verified separately. Saved build result is exit 0 with no bounded failure. This is source equivalence to an existing successful compilation, not a new compilation.
- Historical single-Actor menu run: all 352 production source files match this checkout, and the 353rd explicit input, Probe, matches its recorded hash. Saved normal-01 result is exit 0 with no bounded failure, 111 assertions. This supports source-equivalent recovery of that exact one-model scenario, not a new runtime pass or all-model certification.
- Every absolute-path SHA entry in the retained final manifests was checked against its existing file: MainRoleSourceAlive 1024 matched, zero missing/mismatched; MainSingleRoleActorMenu 651 matched, zero missing/mismatched. Generated PDB documents are not counted as checkout production source files.

The separately prepared `main-role-source-alive-integration` directory has completed pending-01 and owner-01 result records. Its throw-01 log ends after successful compilation; no run result or disk terminal record is present. There is no observed running test process. Its runtime outcome and termination cause remain unknown. It was not retried, renamed, replaced, or counted as passing; the other modes cannot be counted as executed in that target.

## Scope and limits

The original runtime resource guards and frozen-target restrictions remain unchanged. This audit used Python standard-library file hashing only, under a 15-second timeout and 128 MiB address-space limit. No generated binary, saved character, credentials, or complete font/model payload is added to the repository.

The recovery commit may include the three candidate production files, the two preserved text-only historical evidence directories, and this audit. Do not describe it as a fresh current-main six-mode run, ordinary Main acceptance, fourth-model validation, or full client/server build. A later RoleMenu admission improvement must be a separate change; it is not part of the byte-equivalent recovery scope.
