# Standalone native60 accepted-frame notifier candidate

Scope: complete95B helper64e55c..64e5bb only. Independent source study PASS_STATIC is worldset-sampler-placement-study REPORT c6349400c0e20c6edcc534567e70fd3bc54334d3315021199fb2a249dc5ebc66, PINS9cc74c19b15f784642ad170711b17cb6f19db7ee2c3a26b435a101a7c30f83bc. The prior report's initial timing-slot order typo was corrected before implementation; SUPERSEDES retains the prior identity. Original ELF is only read as bytes, never loaded/executed/emulated.

## Implemented boundary

Recovered_WorldSetFrameNotifier.Notify64e55c(sourceThis,capturedLink,unusedCallerFrame) retains all source arguments. Saved this and caller frame are intentionally unused. The helper creates exactly5bytes:0x60 plus raw32 fresh global+1c little-endian. Payload frame is captured before sender probing. It reads global GOT three separate times: frame base, sender probe base, actual sender base. First sender0 returns normally. A nonzero first probe always causes fresh second read and Invoke(secondTarget,link,packet), even when secondTarget is0. Link has no positive-value guard. Sender return supplies no ACK/result; exceptions propagate without retry or rollback.

Mandatory existing IExternal_PlayerCallbackMemory and IExternal_PlayerTaskNativeSender interfaces are reused. Unknown addresses/targets must throw at the provider, not default0. Sender receives a synchronous borrowed span, not retained packet ownership. NEW managed restrictions: constructor null argument checks and checked opaque address formation. There are no native memory writes in this helper; prior effects of providers are retained on failure. This standalone entry does not claim to perform the caller's pool iteration/eligibility check or argument preparation.

## Frozen dependency closure

Exactly six official files from main6878b0d09b2ee02ed761c7eb71114d15914faf07 are retained and blob-verified: source/project each for PlayerTaskSetter, PlayerPreCheckerCallbacks and IntrusiveLists. Project references resolve only inside this candidate. No mutable ownerHP tree, old DLL or broad segment composition is referenced. DEPENDENCY_IDENTITIES.json and complete remote receipts retain provenance. Compile uses offline package sources and standalone net8.0 projects.

## Validation and evidence

Console suite32 tests covers independent hex golden6044332211, mismatched unused caller frame/sourceThis, all combinations of frame0/1/80000000/ffffffff and link0/-1/Min/Max, exact three-global-base trace, first0 skip after frame read, second0 mandatory invocation/throw, frame capture before sender-side mutation, injected exception at each of six reads and sender invocation, unknown storage rejection, and separately named NEW null/overflow guards. Tests capture sender bytes synchronously and assert exact event prefixes, provider effect count and absence of memory writes/retries.

Eight production-helper mutations must compile then fail named assertions: wrong opcode, caller-frame substitution, big-endian payload, invented positive-link guard, second-zero skip, cached first sender, sender probe before payload frame read and swallowed sender exception. negative.py restores original source in finally. Final Debug and Release builds/runs are repeated after restoration; run.sh shuts down build servers. Logs retain exit results and final DLL hashes. verify_candidate.py checks all dependency bytes, source-study pins, restored production hash, named final test results and DLL hashes. audit_pdb.py independently parses PE CodeView and embedded PDB checksum bindings, verifies every portable-PDB source document SHA256, and records actual compile input closure in PDB_CLOSURE.json. No original GS or real socket was run by these tests.

## Integration boundary

This is a reusable native notification helper only, not a live server feature. No Host, WorldLoop, scheduler, transport admission, mobile clock6/7, ownerHP85, game settings or constructor/live-state defaults were changed. Native60 raw accepted frames have no proven conversion to mobile6's U64 movement milliseconds or mobile7's C2S float/float/U64 sample. Future caller integration must independently supply original WorldSet player iteration, eligibility, argument fresh order and a qualified sender. Empty Host domain is not treated as proof for populated native worlds.
