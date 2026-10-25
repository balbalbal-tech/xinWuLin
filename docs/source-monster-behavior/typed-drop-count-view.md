# Typed original drop-count configuration view

The existing strict configuration path now exposes `configuration.ReadDropCount(sourceRowId)` and `configuration.ReadBehavior(sourceRowId).ParsedDropCount`. The exact source row is still selected by `RequireTemplate(sourceRowId)` inside the existing behavior reader; no name lookup, ambiguity resolution or fallback is added. Existing 54-column/header validation remains in place.

The typed view retains the original `SourceMonsterFieldConfiguration` object, including source key, raw text, lexical Empty/Integer/Opaque state and original integer interpretation. It separately exposes:

- `ParseStatus` and nullable `PackedCount` from the recovered bounded column39 parser;
- unsigned `LowerBound`, signed `SignedUpperBound`, and nullable `ConsumesCountDraw`;
- `ParsingUnsupportedReason` when text falls outside the parser's safe ASCII/int32 subset;
- an unconditional false `RuntimeEnabled` and explicit `ExecutionUnsupportedReason`.

An empty raw field remains Empty even though its supported packed interpretation is zero. An unsupported field remains raw and has null packed/bound/draw values, not an invented zero. Header/index mismatches still fail closed. The public lexical `ReadField` entry point is not source certification; only the strict imported configuration establishes provenance.

`CalculateRepetition(suppliedState)` delegates to the already recovered pure repetition module and returns its new explicit state/count/draw-consumed result. This is a deterministic arithmetic preview: it does not obtain a seed, mutate a global RNG, prove death eligibility, choose an owner, allocate an item or issue a drop. Unsupported text rejects arithmetic preview. The existing `DropUnsupportedReason`, raw drop-file reference, AI and behavior-tree semantics remain unchanged.

## Validation

The actual Host caller sources plus the exact selector/repetition/text prerequisites compiled against the restored real dependency reference assemblies: zero warnings/errors, no stubs. This bounded compile used `BuildProjectReferences=false`; it is not a fresh all-lane/full-dependency rebuild.

The check executable referenced that actual Host DLL. It projected all **4952** hash-pinned original table rows through real behavior records and the new typed property, preserving field identity and raw text. **3669 empty rows** remained empty lexical evidence. Arithmetic returned unchanged supplied state and exact decimal count for every current cell; no count RNG was consumed because current source cells are simple empty/decimal values. Five edge checks cover range parsing/delegation, unsupported text preservation, unsupported preview rejection, wrong index and wrong header.

These are source-data/arithmetic checks only. The global imported-bundle `Load` path was not executed by this check; its unchanged row/header logic was compile-checked. No Host entry point, actor, listener, native executable or gameplay ran. The parent must still validate publication preimages and aggregate build.

After building the Host in Release, reproduce from repository root:

`dotnet run --project tools/source-monster-drop-view-check/SourceMonsterDropView.Check.csproj -c Release -- server-business/Online/CombatTestMap/Resources/npcs.original.txt`
