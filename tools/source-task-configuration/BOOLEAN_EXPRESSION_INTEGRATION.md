# Trusted opt-in condition expression integration

## Current behavior stays conjunction-only

`task-runtime-bindings.json` gains an optional server-owned `conditionExpressionsEnabled` boolean, defaultfalse. No shipping binding or resource bytes are changed. The flag is read only from the trusted source configuration, not player saves, client messages or request parameters. Existing binding bytes and existing conjunctive condition records remain unchanged.

With the flag false, source admission retains its original conjunction-only syntax gate and compiler default. Conjunctions retain flat ordered evaluation, the old equipment-proof collection path and the exact original catalog identity serialization. The actual default configuration was compiled using both baseline and candidate Host assemblies: mobile catalog identity, source identity, definition IDs and denial map were byte-identical (result SHA256 `fef1898f5c9218efc80b11edd1e036e9747f7776ff3a9cf1ddc71576a7ea877c`). No shipping task was activated.

## Opt-in production path

- Source reference validation allows structurally valid condition grouping/OR only when the trusted flag is true. Action/prize expressions remain conjunction-only. Every referenced source row is still unique, present and compiled; all existing task bitmap, NPC, reserves, source, action and profile gates remain unchanged.
- Condition compilation builds the same immutable `GsTaskBooleanExpression` phase tree used by ordinary/mobile checks and mandatory cold receipt replay. Only grouped/OR phases get a tree; conjunctive phases preserve their original representation and identity.
- Exact accept/finish expression text and `gs-lua4-boolean-v1` semantic identity enter the MobileV2 catalog identity whenever a compiled tree exists. Existing catalog/world identity checks require a fresh matching world; this is not live migration.
- Ordinary profile proactively denies every expanded expression containing its unsupported SpecifiedTaskComplete/PlayerSex leaves, even behind OR. Legacy-mobile profile rejects expression phases entirely. MobileV2 keeps its complete per-leaf capability gates. Unknown kinds and unresolved rows cannot hide in short-circuited branches.
- Expanded mobile phases collect equipment proofs using the actual short-circuit visitation path **before** slot, bitmap or reward mutation. Only visited successful equipment leaves contribute proofs. Cold replay visits the same tree against reconstructed historical state and compares the resulting ordered proof list. An evaluated successful equipment leaf can be recorded even if its larger AND branch later fails; an unvisited leaf never contributes a proof. A failed equipment leaf contributes no proof.
- Existing conjunction-only receipts retain their exact old proof collection branch. No reward, inventory mutation, trigger producer or task storage domain was added.

## Leaf and source boundaries

Supported source leaves remain Lv, pinned Tv modes1/2, no-route(mode1), previous completion, specified completion(mode1), sex, and admitted equipment, with existing individual restrictions. Item/Exp destructive conditions, Killer, Script, arbitrary Lua, TaskID modes0/2, additional task variables and Tv modes3–6 remain unsupported. Missing source cells are never coerced to empty true expressions. Native Lua4 precedence and boolean truth evidence is in `expression-contract/`.

## Verification and limits

Actual isolated Release Host final rebuild: zero warnings/errors.48 focused pure checks cover default denial, unchanged conjunctive serialization, phase trees, truth/precedence, callback/context consistency, malformed/unresolved/unsupported branches, defaultfalse binding and synthetic equipment proof visitation. A separate copied configuration with opt-in true compiled successfully, changed catalog identity and added/removed zero definition IDs under current independent task gates. This was configuration compilation only, not task playability evidence.

No server startup, gameplay, original GS or live/cold receipt execution was performed. Receipt integration is compiled and statically reviewed; the proof-visitation checks use synthetic read-only leaf results, not inventory/task transactions. Parent cumulative compilation is separate from this isolated build.
