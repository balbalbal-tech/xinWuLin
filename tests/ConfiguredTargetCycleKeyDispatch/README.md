# Isolated NEW T candidate event dispatch

First guarded actual-engine run passed15 event-dispatch checks. No production Main, default key or selection handler is changed.

The real Godot scene compiles the complete unchanged production SourceMotion partial, including its actual _Input method. FixtureContext supplies the rest of that class's fields and fake gameplay/presentation DTO/cancellation methods, but inherits the real Godot Node. The fixture's actual _UnhandledInput callback invokes the isolated NEW T matching candidate. This callback is not the complete production Main _UnhandledInput and its world/modal booleans are fixture input, not authenticated owner admission.

Events enter via actual Viewport.PushInput, not direct calls to the key predicate or _UnhandledInput. Actual Button/LineEdit focus and GUI processing are tested. Cases cover T reaching _Input then Unhandled, release, Echo, separate non-Echo presses, modifiers, Button focus, existing Tab traversal, LineEdit text, modal/unready fixture gates and unrelated keys. One non-Echo press is one explicit selection request; repeated non-Echo presses are distinct requests. No held-key queue or delayed action is introduced. Actual selection/cycle/ownership composition remains future integration.

The send counter is only an unchanged spy. This does not validate real server receipts, OS physical key delivery, actual default Main, map registry membership or source visibility. Those scopes are not inferred from event dispatch success.

Hard32MiB target includes .godot build output, all engine cache/userdata/tmp and logs. Original120s/group1024MiB/process768MiB,2415919104B preflight/2281701376B stop, shared runtime.lock. Success requires engine exit0 and explicit PASS, not --quit-after fallback. No full Main, role models or frozen scene is executed.

Actual4.01s, group317584KiB/process165480KiB,7,614,464B under32MiB, exit0/no bounded failure. Engine emitted explicit PASS15. All7 inputs, including the unchanged SourceMotion production partial, matched after execution. Shared lock independently reacquired/released. Evidence: first.log.txt, engine-first.log.txt, first.log.result.json, first.disk.json, post-input-pins.json. No active GuiReleaseFocus call was used; initial no-focus was asserted and later focus retired only when the fixture UI was removed from the tree.
