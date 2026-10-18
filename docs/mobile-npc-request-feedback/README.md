# NEW NPC request feedback

## Confirmed gap and scope

The existing original-packet test dialogue is Li Fengshou (UID 24860), separately from Starter261 / wild elder UID 24849. Original 241 opens the dialogue; 240 selects an issued option; 41 completes the request. The existing facade retires an unresolved request at 5 seconds and correctly retains its exact retired-sequence fence. The business view previously closed silently on that inactive snapshot; another click merely printed `request_rejected_locally` to the console.

This patch exposes that existing fence read-only and displays one waiting notice and one unresolved-completion notice per real sequence. It uses the retained `PromptBubblingBox` foreground notice via `SetAdventureNotice(..., prominent: true)` (existing eight-second lifetime), so the ordinary HUD refresh does not immediately erase the message. Owner/map-scope changes reset the presentation-only deduplication state. Repeated frames and clicks do not renew or flood the same notice.

The timeout explicitly says the outcome is unknown. The user may wait for a late same-sequence 41 or return to the character list and enter again. Existing correlated successful CharacterLeave ACK releases the retired completion fence; merely clicking, closing the window, timing out or initiating leave does not. No automatic resend, fence clearing, fabricated failure/success, distance relaxation, new ledger, server/protocol packet or timer change is introduced. A late response still cannot reopen the retired menu. Completed server errors keep the existing 229-text / Error=1 menu path.

The audit did not establish an unsafe permanent-busy defect. Pending options are already disabled; server errors already prevent choosing cached options; closing is local; Starter261 JSON control timeout already fails/retires its owner. This patch does not rewrite those paths or claim to implement all NPC interactions.

## Input and local validation

Base: tested local `integration/mobile-portal-feedback` snapshot, not an official published commit. Git and Library publication remain paused.

Locally validated on 2026-10-17 UTC: first Host/production Networking build completed with zero warnings/errors; the first finite three-argument TCP consumer exited naturally 0 with 45 checks (8 pure feedback checks and 37 actual-chain checks); first Godot C# production build completed with zero warnings/errors. No rendered click/visual acceptance is claimed.


### Actual finite checks

One fresh role used the existing real 47/49 navigation and opened the original Li Fengshou Lua menu. The consumer then selected the real Info option via 240 and held its outbound completion 41 at the existing writer test barrier. Advancing only the controlled client deadline past 5 seconds produced the actual inactive/retired snapshot, the explicit unknown-outcome feedback, and the unchanged missing-41 fence. One hundred repeated observations did not produce another notice; repeated main/option attempts did not send another request.

The first case released the actual late same-sequence 41: the fence cleared but the retired menu stayed closed. The second case used a successful correlated CharacterLeave ACK after the original authority retired: the obsolete blocked 41 was dropped, and the ACK released the fence. Returning to the character and explicitly reopening the dialogue succeeded. Both cases checked that there was no background retry or duplicate option request. These are actual Host/Networking paths; the visible business binding is covered by production compilation and source review, not a rendered Godot UI or physical pointer test.

Revision 1 is retained. Before any SDK run, static review added one explicit csproj link to the unchanged existing AckFence TestClock (revision 2). No production or fixture repair was needed after compilation began; there is no failed build/runtime to discard. The input lock captured 2706 broad source/resource leaves including runtime and the explicit test-clock dependency, plus 5 external inputs, before the first build. Final byte reconciliation found no tested input drift. This conservative inventory is broader than the compiler's minimal dependency trace.

No full NPC matrix, gameplay mutation replay, distance-relaxation test or Starter261 regression was added. The new feedback itself is read-only; the underlying requested NPC services continue their normal behavior. Git/Library publication remains paused, and all evidence is local.

Preserved logs:
- `integration/validation/mobile-npc-request-feedback-build-first.log`: natural exit 0, SHA256 `e7957dab2cffd321f0af900ef170543db27d44c7b5b3b49d9d229cdc52786b74`.
- `integration/validation/mobile-npc-request-feedback-tcp-first.log`: natural exit 0, SHA256 `2efa319a12c87e8c08641cb03b4e08d4bf5ae9c784ddd8f974b2a8a1f7810ee6`.
- `integration/validation/mobile-npc-request-feedback-godot-first.log`: natural exit 0, SHA256 `bbdf4313a7381bcee0f24a37fc9c903384b4779468a64dc8da1b1ee3841f17de`.
