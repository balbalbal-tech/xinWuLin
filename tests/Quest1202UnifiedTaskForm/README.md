# Quest 1202 common task form adapter (NEW)

1202 already has a real source-bound NPC/Inspect/Accept/Submit/receipt path. This change uses the common retained TaskForm renderer for that path, without adding 1202 to the separately negotiated 1204–1209 journal or changing any wire/server contract. The prior NewQuest1202View remains source-only for explicit rollback; it is not instantiated in parallel. The disabled default1267 bridge is untouched.

The adapter uses the unchanged NewQuest1202ViewModel to validate source identities and consume its original capability once. The common form receives only display text/action availability, never the token. Requests return to the unchanged client Execute checks. Only after the existing Projection.Project admits a correlated Accept/Submit reply does the client settle the exact token/action in the adapter. Original receipts, scope/expiry checks and source reward text are retained.

## Deliberately more conservative uncertainty boundary

Closing, timing out, receiving a weak Rejected response, or displaying a new Inspect snapshot does not settle a previously issued mutation. Same-session actions remain blocked with “上次操作结果未确认”; read-only inspection can still occur, but does not prove the old write failed. The adapter follows the existing client ResetSession call contract and establishes a new display owner; old issued snapshots remain unresolved rather than being relabeled as failed. Main invokes that path after an admitted JoinResult. ResetSession does not authenticate the session itself. This change neither adds nor proves a once-per-connection JoinResult gate; repeated same-connection join admission was not established by this review. There is no automatic retry.

A typed local form-resource failure closes the presentation. It does not activate the old renderer or replay an action. The client preserves that error notice instead of overwriting it with the subsequent ordinary status line.

## Validation (2026-11-14)

- Actual original 1202 ViewModel, common form contract, new adapter and wrapper compiled against official GodotSharp 4.6.3/.NET 8.0.34. Pure lifecycle checks passed for projection, exact token/scope delegation once, wrong/stale actions, expiry, readonly mode, closure/new-inspection uncertainty, exact outcome settlement and session-reset non-settlement.
- A separate compile-only pass covered the complete changed 1202 Client with the actual Projection/model/contract and adapter/wrapper. Wire/context types and the common renderer were explicit facades. Both compiler logs were empty with warnings enabled.
- The actual common form was separately source-reviewed for reentrancy and unresolved-owner behavior. This is not native execution or a full client build. No Main, Auth, Store, real server or network was run.

## Pure check reproduction

Compile Checks.cs and GlobalUsings.cs with production NewQuest1202ViewModel.cs, NewSourceTaskFormContract.cs and NewQuest1202TaskFormAdapter.cs in a .NET 8 console project. No Godot assembly, wrapper, renderer, Main or server is needed for that pure lifecycle check.

Consolidated acceptance still needs original artwork/layout, true button signals, retained close/pending behavior, real 1202 source NPC inspection, server-correlated Accept/Submit and receipt display. Do not describe this as complete native replacement acceptance.
