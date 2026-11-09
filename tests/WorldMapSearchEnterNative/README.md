# NEW unique map-search result on Enter

A nonblank map-directory query with exactly one displayed, enabled result can
open its read-only detail with Enter. Empty/whitespace, zero/multiple results,
disabled rows and route-filtered-out rows do nothing. Existing entity-query
carry-through and window/row-generation fences remain. This is a NEW convenience,
not original-game parity or permission to move/travel. Coordinate Enter still
never requests movement.

This change also corrects the previous Ctrl+F shortcut: GrabFocus alone does not
ensure Godot LineEdit edit mode. It now calls Edit after focusing, within the
same existing unhandled-only, external-focus and popup restrictions.

The first attempt compiled but failed the unique-result assertion. Its fixture
only called GrabFocus between Enter cases; submitting exits LineEdit edit mode.
That fixture defect and the Ctrl+F product edit-mode omission are distinct. The
first Probe, receipt, log and stage remain preserved. The authorized r2 fixture
uses real mouse clicks for editing-state setup in ordinary cases. Crucially, a
separate keyboard-only case starts on another control, injects Ctrl+F, asserts
editing, types the Unicode/key events for 25, verifies Text actually became 25,
and presses Enter. It does not assign Text or mouse-reset that path. Repeated
Enter keeps the same detail instance. All 67 checks passed, including whitespace,
ambiguity, disabled/route-filtered rows, committed Chinese query, owner retirement
and coordinate Enter. All navigation event counts were zero.

OS IME preedit/composition cannot be injected by this headless fixture and was
NOT accepted. The implementation hooks native TextSubmitted rather than raw Enter;
the committed Chinese-query case does not substitute for an IME composition test.
Evidence covers actual View input, not Main, server movement or rendered pixels.

Both attempts use the original guard (60 seconds, 2048 MiB group, 1024 MiB process)
and shared runtime.lock. r2 exit 0: 8.03 seconds, sampled group peak 445248 KiB,
process peak 281880 KiB, no guard trigger. The first exit 1 is not relabelled.
21 source documents, PE/PDB identity, original csproj/deps generation and official
CreateSymbolicLinksForCopyLocalIfPossible references are retained. Four output
symlinks are checked before runtime; original-base hashes match before/after.
Symlinks are not enforced read-only. Copy fallback is failure, not claimed saving.

Original 150 MiB prepare and 2.25 GiB startup checks and 2 GiB retained reserve
remain. Per-new-stage actual limit is 3 MiB / logical 26 MiB; authorized aggregate
actual limit for both preserved attempts and archived evidence is 6 MiB. See
final-budget.json (includes directory blocks). No old stages were overwritten,
no failed files were deleted, and no four-leg travel test was run.
