# Source NPC entity grouping and explicit role selection

Two-source incremental patch after locally reviewed roles-v2 patch c02482fbcbfcefb1acdef6607475b09cdf296c54f0b0bb14bc3cc099b9b7948e. No main edits or publication. The new contract groups six negotiated rows into four unique entity groups. Read-only group containers retain the exact original rows; Selection retains the original RoleSnapshot and row. Group owner/reference, row reference/entity and live handoff role/quest/scope are checked at each choice. Selecting another explicit row invalidates the previous choice. Cancel clears it, Retire permanently closes this selector, and invalid/cross-group inputs do not dispose the session.

A selection is source provenance for a later UI action, NOT a SubmitReady/payout capability. No task phase heuristic selects a role, no model is loaded and no Begin/Submit is sent by this component. The narrow handoff factory obtains its actual current RoleSnapshot. Existing Actor/root/UI code is not changed.

## Actual test

82 source Compile entries; same successful roles source closure plus this contract and factory. The fixture establishes a real Host TLS role snapshot, then tests four entity groups, original references, both choices on the shared NPC, copied row/group and foreign-selector group rejection, previous-choice invalidation, Cancel/reselect, immutable groups, unchanged handoff observation during selection, pending and retired-owner fences.43 checks passed on the first run,exit0. Actual setup network is used to obtain authority; the contract itself is protocol-free. This is not a native Actor/button test or zero-network fixture.

The unchanged successful roles Store/Core DLL outputs are reused with exact hash pins; no new Store build is claimed. New role types remain source-linked into the test assembly with the unique existing Shared for unchanged types. Full new Shared distribution/ABI and the fourth model remain unvalidated. Fixed input hashes, actual compiled sources, output hashes and original manifest location/hash are recorded. The original manifest remains local and was checked before/after; it is referenced rather than duplicated to keep this small target within its budget.

Original120s/1024MiB group/768MiB process and disk guards retained.9.53s,group533364/process531432KiB. Monitored runtime target2,768,896B<3MiB; free2,422,419,456B. Final evidence allocation is separately checked against the same cumulative budget. No failure or guard retry, runtime lock released. No restricted login/v2/Item target was run.

Seven text evidence files plus the two-source patch form this local delivery. No binary, credentials or synthetic saves are delivered. Absolute paths identify preserved cloud inputs and dependencies, not a standalone portable build. Future UI must present a deliberate quest/role choice and recheck this selection before obtaining a separate server confirmation; no UI completion is claimed here.

Source selection is temporarily fenced while the handoff has a pending operation and becomes usable again after a confirmed read under the same owner. That is intentional source provenance, not a one-use transaction capability. Cancel/Retire do not revive. Final physical allocation including preparation and evidence:2,981,888B<3,145,728B (before this short text note; allocation blocks unchanged).
