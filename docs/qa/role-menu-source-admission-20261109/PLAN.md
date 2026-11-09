# Root role-menu source admission candidate

Base: recovered main 8c40ba3ceb5c29e4ea386ced359a67ef816d020b.

## Change

OpenRoleMenu now checks the existing original group's IsSourceAlive before RetireRoleMenu. That helper already checks exact group owner/reference and the negotiated source lifecycle. A retired actions owner or retired role source must not cause the direct Root API to replace an existing menu. This change does not grant action authority or send a request.

Do not use CanChoose here. A legitimate pending operation must still permit deliberate menu replacement, so late SubmitReady cannot populate the replacement. Actor clicks retain their stricter busy check. Existing explicit late-Ready replacement behavior remains required.

This is NEW queued role-menu lifetime protection, not original NPC script/menu parity. It adds no Publisher implementation, extra Verifier quest, automatic approach, or ordinary Main entry.

## Planned targeted validation (not run)

Reuse the complete 353-source structure of the successful historical single-Actor menu test, with all 47 Actor and 6 Root partials, the complete original font, the same actual 1280x720 viewport and the same 1068/4066 model. Retain all 111 existing assertions and real TLS/session/receipt flow. Do not overwrite that successful target or its evidence.

1. Preserve the existing foreign/copied-group rejection assertions.
2. Preserve the held SubmitReady replacement assertion: OpenRoleMenu must still return true while pending, then the old Ready must not populate the new menu.
3. After all normal completion/read-after-close assertions, keep the existing visible menu and capture its identity, visibility, and Root child count. Explicitly retire the actual actions owner with its production Retire method, without disposing the Coordinator or Root.
4. Verify the source is no longer alive, then direct OpenRoleMenu(originalGroup) returns false, the same menu remains present, unqueued and unchanged, and no replacement child is added. No artificial group or substitute source lifetime is used.
5. Continue the original Root ExitTree cleanup and durable receipt reopen assertions. Retiring actions after completion must not create a second transaction or change saved bytes.

Do not call this an injected network/receive-generation test. It targets the separate actions-source retirement path, which is sufficient to reproduce the missing early admission check without changing runtime dependencies.

## Execution constraints

Runtime is awaiting the parent scheduler's exclusive window and a fresh disk assessment. No new runtime target has been prepared or executed. Proposed unchanged limits: 32 MiB cumulative target allocation, 120 seconds, 1024 MiB group / 768 MiB process RSS; 2.25 GiB startup, 2.125 GiB early stop, 2 GiB floor; the shared nonblocking runtime.lock. No failed or uncertain earlier target is being retried. The incomplete main-role-source-alive-integration throw-01 remains untouched.

## Executed outcome

The approved first target subsequently ran successfully with the planned 111+4=115 assertions, current352 production sources plus Probe, and unchanged guards. See ../../../tests/MainRoleMenuSourceAdmission/README.md and its result/pins. Five original assets were reused by verified symbolic link; preparation233472B and runtime16883712B. The incomplete throw target remained untouched. Publication is handled separately by the parent.
