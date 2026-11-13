# NPC rejection dispatch ownership, 2026-11-13

## Change

One condition in NewConfiguredWorldMain.Receive now pre-cancels task navigation only when WorldRejected.NpcRequestId is null. This is a NEW client ownership correction, not a claim about original game behavior.

At fixed 65ea64faefd4e3bbc92e4ffab2fffa49e6905d8a the Main source equals the reviewed d84 baseline. The official d84-to-65ea comparison contains two commits and 34 documentation/test files, with no production changes. The complete Receive method (9,500 UTF-8 bytes) hashes to d7c4ea94a4634bc315b965255231204a7819a631026cdcaf4fc3692377a8b190. The integration derives a one-line patch; it must not overwrite later Map/Combat/NPC edits.

## Why the classification is narrow

The server's generic Reject path constructs WorldRejected without an NPC ID, including movement/travel failures. The NPC Open/Read inner error handler attaches request.RequestId. Earlier global NPC-origin errors can still be untagged and deliberately retain conservative cancellation. Task navigation sends movement/travel and typed journal requests, not NPC Read requests. Its approach-completion path only closes navigation and displays information. Both existing approach observers already distinguish non-null NPC tags.

This is source-backed ownership reasoning, not a reproduced network schedule or an authentication decision.

## Recorded validation

- One compile and one managed run, both exit 0; whole runner duration 1.533 seconds.
- Thirteen exact source files, 163 references, 444 unchanged pinned inputs.
- Ten CHECK lines and final PASS match the expected log exactly.
- Compiler stdout is a 129-byte banner, not an empty log; no diagnostics. Both stderr logs are empty.
- Before prefix reproduces cancellation of a later navigation intent after an old NPC rejection. Candidate preserves it.
- Both versions retain stale/current NPC correlation, matched Close/notice, duplicate protection, original no-expiry semantics and untagged cancellation across all nine public-method-created active navigation phases.
- Candidate preserves all nine phases for NPC-tagged zero/stale/wrong-epoch rejection. Typed journal FreshRead refusal still cancels through its real method.

The receipt, exact logs, source hashes and DLL/PDB identities are projected into [RECORDED.json](../../tests/NpcRejectionOwnerChecks/RECORDED.json). Public [validation](../../tests/NpcRejectionOwnerChecks/validate_recorded.py) checks the projection and exact source/log relationship without running C#.

## Limits

Only literal decoded prefixes, real NPC State and real navigation transitions ran. Main, JSON, real transport timing, catalog/menu/page/idle/success paths, engine/UI generation, Auth/Directory/Store and fullClient did not. Wrappers, observers and generic continuation are controlled boundaries. The same-window runner process-group closure is not a cross-exec PID-identity or old global-lock proof. Original fullClient session 89156 remains UNKNOWN after environment loss, and twelve catalog-dependent test intents remain blocked.

No protocol, request permissions, server behavior, expiry ordering, correlation rule or generic rejection continuation was changed.
