# Actual Host accepted-frame time chain, explicit finite test window

This opt-in integration is an internal Host test configuration, with no CLI or automatic activation. Ordinary production starts with no installed owner. It demonstrates the actual Core call point; it is not a claim that all original scheduled scripts are restored or that players can enable this profile through a launcher.

## Real call chain

Original WorldSet6E8251..6E82C0 checks the accepted global frame modulo16, saves the full time(NULL) result, writes low32 to global+24, calls KSystemTimeTaskD5F93A using localtime, then calls EventCenterD6EC8A before per-world processing. Existing `New_CachedWorldSetTime24.SampleAtWorldSetPoint()` already returns the optional full sample. The only prefix change is consuming that same returned value; comparing timestamps or re-reading the clock would be incorrect. Repeated qualifying frames in the same Unix second still invoke the task and calendar owners.

After a real ready Player/connection has been verified, `InstallOriginalMidnightTestWindow` accepts a complete actual original-init scope and service paths. It constructs the existing full-table announcement task driver and creates the same-scope actual original CalendarStage. Scope adoption occurs after the calendar creation succeeds. Pre-admission rejection leaves an already-owned caller scope intact; a mutation failure in CalendarStage follows that stage's existing whole-owner retirement policy.

At each actual sampled Core frame, the Host owner checks the saved timestamp with the explicit timezone, calls the intact persistent scheduler, then calls the original CalendarStage with that same full timestamp and zone. Only a successful return allows the existing Core MainLoop to visit maps. No second timer or manually sequenced test call substitutes for this production chain. Read-only progress records actual call entry/return order.

## Finite window and complete table

The first sample must be23:59. Subsequent samples may remain in that date's23:59 or the following date's00:00:00..59. The whole original systemtimetask table is loaded and hash-verified by the existing owner. Rows are not removed or filtered. Its original pending-entry and one-minute advancement rules remain intact. The real23:59 announcement executes and broadcasts mobile75 to actual ready Player/connection pairs. The table naturally has no00:00 task, after which the original same-owner midnight lifecycle executes.

The original calendar first gates by observed second: a test must actually sample23:59:59 before00:00:00 to reach the midnight branch. This integration does not manufacture a missed event. At00:01 the original northern BOSS task would be mandatory; its general NPC/lifetime/death-script effects remain unrestored. This profile therefore rejects the window before task/calendar/maps execute. It does not pretend the BOSS row was disabled.

## Safety and ownership

The raw24/full sample is already written when window validation runs. It is not rolled back on a rejection. Window errors and mandatory provider failures close the peer connections, stop the listener/timer path, and retire the composite task/scope owner only after the call stack unwinds. This is a NEW fail-closed test-domain policy; it does not fabricate the unrelated unpublished-save recovery latch. Scope owns its private calendar process, Phase3Host, and eight external target VMs. Normal Host shutdown disposes the composite once, and repeated disposal is safe.

Source scope validation, task hash pins, real receiver qualification, and fixed underlying script execution remain in their existing owners. No default world timing, UI, battle rule, task row, or original calendar ordering is changed.

## Dependencies and verification

BusinessServer.cs is based on the exact tested clock-resume f0d6f502dfa8da0fb431a913cd4fd14d94c0973dcb30699d82cd777b4a647676 image; its only new change releases the optional owner at shutdown. Other prerequisites are the scheduled-announcement95330 byte-script/75 implementation, complete original-init98743 and same-owner newday40044. The build closure preserves announcement module-loader native bytes and uses the exact paired newday event/isolate native bytes. Validation details and final hashes accompany this note; no Windows runtime claim is made.
