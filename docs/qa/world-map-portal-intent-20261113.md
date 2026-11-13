# NEW world-map current portal intent, 2026-11-13

## Change
A read-only row in the NEW world-map window displays the current portal target and distinguishes a local target from a processing operation. It uses the existing per-frame refresh and window rebuild/retirement lifecycle, with no new timer. Closing or invalidating the owner hides the row; reopening reads the current intent rather than an old captured target. A newer C intent replaces B.

No movement queue, transmission, cancellation, retry, action-permission or server protocol is added or changed. A retained blocked entrance can be displayed without granting permission to use it. “处理中” is not an acknowledgement: the existing travelSent flag can be set before the send finishes.

## Actual checks
1. **Pure component execution:** 2026-11-13 08:32:39–08:32:41 UTC, compile and run exit 0, 1.528 seconds. The 30 JSON rows exactly matched the oracle. The complete new helper and existing WorldMapCatalog/WorldMapWindowState were used. Cases cover no/closed/invalid owner, B to C replacement, selected-map browsing, close/reopen, cancellation projection, old/new epoch, catalogue replacement, unknown/foreign keys and retained blocked entries. Observed window-state values were unchanged. Inputs model state transitions; this is not actual Main/provider or Godot input routing.
2. **Known-Client wiring compile:** 2026-11-13 08:52:56–08:53:34 UTC, single csc exit 0, stage 37.648 seconds / total 37.939 seconds. It compiled 1,532 known Client/component sources plus one GlobalUsings source, using 167 references and the real Godot source generator. There were 2,480 generated sources, 12 informational CS9258 messages, zero warnings and zero errors. New View Label get/set/serialization, refresh-method dispatch and ScriptPath bridges were read from actual generated output. Already-published Combat bridges were retained. The Client DLL was not executed.
3. The portable prepare-only recipe has not been executed. Its pure Python configuration models and the public read-only record reader were checked separately.

## Exact scope and base
The compile used fixed f75f73c9c05a37b211e080657a943261e416431e plus these four Map files, preserving published Combat, NPC, Font and Stop changes. Publication is prepared against ffe1a91db3f04ca39851a3eb9355c8dc447a3d0a; its only intervening production change is MapLoader's independent missing-path wording. Main stayed unchanged. That later MapLoader source was **not** part of this recorded compile, and this base relationship is not a new compile.

The known source graph is not a resource-complete build or proof about unavailable asset C# files. Three existing libraries were reused. Their historical combined window had a later Client OOM; the successful library stages and a later separate Client compile do not turn that original failed window into a success.

## Not validated
No native game, Main loop, live server, player movement, portal transition, visual glyphs or new Label layout/lifetime ran. No loaded MVID was observed. Original coachman/Script16 travel parity is not closed by this NEW display.

Manual UI follow-up should check repeated B→C clicks, closing/reopening while an intent changes, map browsing, cancellation/rejection, disconnect or epoch retirement, graceful exit, wrapping and whether the added row reduces usable map space. These remain checks, not passed cases.

## Evidence format
SOURCE-BINDING.json pins exact sources and reversible small Main/View edits. RECORDED.json separates pure execution from compile-only evidence. The four pure logs are unmodified. Compiler stdout replaces only its private absolute source-root prefix with $SOURCE_ROOT/; its original hash and byte count are preserved. Generated excerpts are verbatim original line ranges with whole-file and excerpt identities. They show what the compiler emitted, not native method execution.
