# Quest1267 last verified status panel (2026-11-17)

This is a NEW, read-only UI projection for the isolated Quest1267 client. It preserves only the last Host-confirmed phase/progress after the task dialog closes and labels the text “上次服务端核验”. It does not preserve XP, reward entitlement, submission capability, or an owner-rebind token.

The tracker is bound to character, connection generation, map epoch, and 1267 agreement identity. A pending task write marks the old snapshot stale; a changed root revision/hash also marks it stale. Unknown write outcome, ReadOnly scope, session/map change, or retired scope clears it. Only a correctly scoped Snapshot or durable Committed reply can supply a new phase. Intermediate pages and older replies cannot refresh the label.

The current-source test `tests/Default1267VerifiedStatusCurrent` passed 17 assertions. `dotnet build client/Jianxia2.Client.csproj --no-restore` completed with zero warnings and errors on the shared worktree; that build also saw the pre-existing uncommitted visual/ordinary-attack sources, which are not included in this change. The UI remains behind the existing `RequireDefault1267BridgeComplete` gate, so this implementation is not yet exposed to ordinary gameplay. No Godot run, Host end-to-end flow, reward behavior, or in-game acceptance is claimed.
