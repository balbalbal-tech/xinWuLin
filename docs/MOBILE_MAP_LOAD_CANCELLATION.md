# Mobile map-load cancellation and failure recovery regression

This is a test-only follow-on to entity creation-reference isolation. It does not
change production behavior or repeat the old-actor catch repair. The present
review found no additional production defect requiring a patch.

## What is actually exercised

The generator copies complete production ApplyMobileBootstrap, MobileCurrent,
LoadMobileGeometry, MobilePosition, FailMobilePresentation,
DropMobileBootstrapActors and RetireMobileBootstrapBinding methods. It also
copies the common Clear, DropHeld, ForgetMeshes, ReleaseScene and _ExitTree
methods, plus the actor loader's finally body. Generated-source pins identify
the exact source being checked; rerun the generator after changing production.

Async scheduling, CancellationTokenSource, SemaphoreSlim and the main-thread
synchronization context are real. Godot nodes, asset verification, map building
and frame delivery are explicitly synthetic boundaries. No graphics, filesystem
asset integrity, original GS runtime or visual acceptance is claimed.

Controlled gates pause an old geometry operation before build, before publish,
or at the frame await. For each boundary, success and non-cancellation failure
are released only after either Clear (disconnect) or a new selection. Assertions
cover cancellation, no stale geometry-ready/UI-failure event, current ownership,
loading-reference cleanup, active-load accounting and scene cleanup.

Additional cases cover synchronous Clear inside the ready callback, current
geometry failure with/without synchronous UI Clear, subsequent successful load
on the same semaphore, current failure cancelling all pending models, old actor
finally preserving a same-GUID replacement pending entry, and exiting during an
unfinished geometry load. Pending model objects in the cleanup-specific test are
boundary fixtures; the production actor-finally body is executed directly.

## Important limits

The current geometry catch is map-binding-scoped, correctly distinct from the
creation-scoped actor catch. Clear advances the view epoch before cancellation;
old finally clears _loading only if it still owns that CTS. These are local UI
lifetime properties, not new wire generation semantics or packet replay rules.
The suite cannot prove that a native Godot scene has no rendering issues, or that
a third-party cancellation callback which throws cannot disrupt cleanup. It
uses the callbacks and lifecycle contracts present in the current product.

Run from a matching source tree:

    python3 tests/MobileMapLoadCancellation/generate_methods.py client/Business/AdventureView.MobileBootstrap.cs client/Business/AdventureView.cs tests/MobileMapLoadCancellation/GeneratedMethods.cs
    dotnet run --project tests/MobileMapLoadCancellation/MobileMapLoadCancellation.csproj -c Debug

Repeat with Release. Final execution: Debug and Release each passed 136 assertions; five additional
restored Release runs passed. Two test-only mutations (removing the loading CTS
reference guard and geometry-failure binding guard) each triggered their specific
expected assertion, and the restored Release DLL hash exactly matches the initial
passing Release DLL. See MOBILE_MAP_LOAD_CANCELLATION_TEST_EVIDENCE.json.
