# Recorded task list focus visibility (NEW)

The published journal creates a custom SourceScrollRegion for the left list, but discarded it and provided no FocusEntered reveal handler. SourceScrollRegion implements wheel/drag and explicit offsets, not ScrollContainer automatic focus following.

This change retains that region, reveals an existing row when it obtains keyboard focus, refreshes scroll bounds after list reconstruction, and drops the reference when closed. It does not select a quest, add arrow/F5/back shortcuts, navigate, send requests, or change task authority. Existing generation, row revision and snapshot guards reject retired callbacks.

## Validation, 2026-11-14

Direct Roslyn /noconfig compilation against .NET 8.0.34 and official GodotSharp 4.6.3 passed for the exact added RevealListControl and RevealOffset methods with explicit surrounding state/scroll facades. Eight pure offset checks passed: visible, above, below, oversized, lower/upper clamp, invalid viewport and nonfinite bounds. No Godot objects are created by these checks. Compiler warnings were disabled for the intentionally uninitialized facade fields. Compiler and runtime stderr were empty.

This is NOT a whole View/client compilation or a native keyboard/layout acceptance test. Native follow-up must cover Tab focus beyond the clipping boundary, many rows, search narrowing at a nonzero offset, close/reopen, and retired row callbacks. The scope field in the local raw runner receipt was mistakenly inherited from an earlier Guide test; it is not evidence for Guide or full-business validation. Actual input list and output logs were checked independently.

## Reproduce the narrow check

Create a temporary partial class derived from Godot.Control in namespace Jianxia2.Client.UI. Copy the two methods from `void RevealListControl` through the end of `RevealOffset` verbatim from the production file into that partial. Compile it with Checks.cs and Facades.cs, .NET reference assemblies and official GodotSharp. Run Checks.Main using .NET only, without creating controls or starting the engine. Facades are test-only; never combine them with the complete production View/SourceScrollRegion.
