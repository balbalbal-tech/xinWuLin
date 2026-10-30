# NEW normal lobby state, standalone phase

Scope: pure typed state and the actual original Creator/Selector adapters. This is not a network codec, public login, account directory implementation, filesystem mutation, root factory or gameplay entry. Server still owns authentication and all actual root changes.

## Inputs and dependencies
Uses server's only shared DTO source `shared/New_OrdinaryCharacterDirectoryContract.cs` SHA82fdf8a9e25f762fb9fb78dadeac82c6719def39424a21529a61c7aec496e060. Listing/CreationOutcome now carry incoming Version (not a constant getter), so version2 can be rejected. No duplicate mirror network types or opcode is introduced. A trusted adapter must correlate actual replies to its exact transport/request before calling this state.

Dependencies: Named input16 policy/UI, original selector11, original creator18-node descriptor. This slice adds New_NamedLobbyClientState and updates creator contract/view only to present exact local `IssuedName` and `IssuedCareer` during Waiting/Unknown. This field is neither a server commit claim nor a wire field; the displayed name no longer silently resets to 新侠客 while waiting for a differently named request. Earlier frozen Named16 evidence remains unchanged.

## State behavior
One controller supplies both interfaces. Create/Select share a single unresolved mutation across navigation, Close, disconnect and authenticated same-directory rebind. List is readonly; only its exact request can retire on read timeout. Pending/NotFound Outcome never settles Create. Outcome query must retain the original OperationId; Committed must bind exact DirectoryId/OperationId/rawName/Career/named policy and valid row. Receipt may carry an older immutable creation revision than a later List; it is not substituted for latest directory CAS. A fresh matching List is required before selection. Precommit readonly flights are retired on exact direct commit; late responses cannot block or clear later mutation.

Directory snapshots are copied before publication, versioned, duplicate-free, and append-only. Same DirectoryId+Revision must contain exactly the same ordered rows; higher revision may append, not alter/drop old records. The original selector's DirectoryRevision is the actual server value, not UI refresh count. Directory changes while mutation unresolved are rejected.

Only the exact trusted adapter's proof that no request was ever queued/sent may use ProveDefinitelyNotSent, and not after ObserveSendAccepted. Generic write failure/timeout uses AmbiguousFailure and retains mutation. Snapshot proof is tied to old exact request; stale repeat callback cannot mark an earlier sent request as never-sent.

Select emits only shared NewCharacterSelectionIntent(DirectoryId,Revision,SlotId). **No Select-success API exists in this phase.** An internal server reference-owned handle cannot be serialized or fabricated as a client capability. Select remains pending/unknown until the later real public receipt+gameplay handoff contract is implemented. In particular a List/creation receipt/new DisplayOwner cannot unlock it. Definitive remote pre-intent rejection classification is also a future typed wire concern, not guessed from arbitrary I/O errors here.

## Evidence
- Pure50: same nonce/outcome/owner/revision/version/immutable rows/known-not-sent/late-read/append-only/issued-name tests, build0W0E.
- Original-control native18: actual RoleCreator/RoleSelector sources, physical Create/row/Enter/Back, shared unknown lock across both windows, exact IssuedName while waiting, exact typed receipt then fresh list, selection intent only, disconnect/rebind and exit. Replies are synthetic admitted DTOs, **not TCP or real root mutations**.
- Exact existing Named72 suite replayed against this updated creator contract/view plus frozen policy and actual Store model DLL. Covers raw16Unicode-scalar rules, supplementary key input, error-code differentials and existing UI unknown/resource boundaries. No font-glyph coverage beyond logical control text is claimed.
- All native terminal logs clean (no ERROR/WARNING/leaked), no Main or Host full build claimed.

## Portable replay
Pure project defaults to repository client/shared sources; Native project defaults to compiled full Client and does not compile duplicates. During component-only verification the native project uses CompileLobbySources=true and explicit StateSourceDirectory, NamedSourceDirectory, SelectorSourceDirectory, SharedSourceDirectory and ClientAssemblyDirectory (see exact command receipts). Full Client dependency is3b1f826775f8839a206a355cfb1a1f64f180308af8a0d6ddfb2e4cb3e7b13ce9. Future integrated builds should omit CompileLobbySources and run against the rebuilt full Client.
Native assets require both original subset JSON descriptors and the union of their original resource closures. No separate BAT or gameplay flag is added. The native test host explicitly synchronizes the two view instances from controller snapshots; production Main integration is not implemented.


## Issued draft correction (supersedes the earlier lobby14 candidate)
The prior standalone candidate preserved pending Name but rebuilt the original selector marker at Career1 even for an actual Career2 request. A real original-control negative probe against old14 passed source-check1 then failed pending-draft check2; old logs/DLL/probe are preserved. The narrow correction pairs IssuedName with IssuedCareer1/2, validates both before resource catch, and initializes the original selection marker from the exact pending draft. No mutation/owner/capability rule is changed. New pure50 + original-windows18 (including invalid/unpaired draft model and Career2 pending/unknown/Back-reopen marker) + unchanged Named72 regression all pass clean. This was a standalone pre-integration presentation defect, not a claim of a Main/root bug.
