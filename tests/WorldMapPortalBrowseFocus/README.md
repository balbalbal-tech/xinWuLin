# Continue keyboard focus after browsing a portal destination

NEW presentation behavior: after “查看目的图” rebuilds the details, focus is deferred to the new “返回入口图” button. Focus does not press the button, return to another map, move, request travel, or cancel an accepted action. It does not change ordinary selection or portal sorting.

The helper verifies successful destination selection and a matching one-step origin. At deferred execution it rechecks view generation, catalog, location owner, current content and visible/live/enabled button ownership. It declines if another control has gained focus in the meantime. In-game acceptance still needs real keyboard activation, narrow layouts and close/reopen behavior.

The only original View change is one helper call directly after its existing destination SelectDetail call. Rebased on published sort-reset commit `b5297dc2e14a91d2646ce7752876c924fb34d3a0`, View before blob `518857c15112d7aae488b7fc1e3b796086baca46`. The published reset remains byte-for-byte intact; the only additional View change is the one focus call. No unpublished sort payload is included.

## Verification

On 2026-11-14 UTC, direct csc with SDK 8.0.428 / 163 net8.0 references compiled the actual new helper and the small explicit Godot/owner doubles. Compile and run both exited 0, without warnings or stderr. Eight checks passed: focus is deferred, successful browsing focuses return, newer focus wins, old generation/changed owner/disabled/hidden controls do not receive focus, and unsuccessful browsing schedules none. Both process groups closed. Static comparison separately confirmed that the original View differs by exactly the one call after destination selection.

This is not a complete Client/API compilation or native Godot execution. The supplied no-package csproj links the production helper; the actual run used direct csc instead of MSBuild. Test doubles do not prove Godot’s native focus lifecycle or visual layout.

Production helper SHA-256: `b3652ca1879639ee4b29153285d32d2d57b45eb33ee960e8e7a80d58ec72ae57`.
Test program SHA-256: `339aba3d733be61b714ca1c4a493dc49ddfcebdddb44863b9f9720d562d39687`.

A second compile-only window used the unchanged production helper with the actual GodotSharp 4.6.3 assembly (SHA-256 `2142e62894176d7340f50581f8b2fe84e36ae64e1a85f1b2bd7737a7e8a5c8ba`) and an explicit minimal View/state facade. It exited 0 with five facade-only unassigned-field warnings and no errors. This verifies the actual Godot API signatures used by this helper, including deferred callable, node lookup, visibility, ownership and focus calls. No resulting DLL or real Godot object was executed. It is not a full View or Client build, nor native focus acceptance.

After the rebase, the new helper, controlled program and API inputs are unchanged from the recorded successful windows. The combined View was checked by exact one-line subtraction against the published source and by the existing sort-reset source contract. Those checks were rerun, not a new full View compilation or native test.

## Approved narrow rebase, 2026-11-14

The previously unreferenced five-file commit b9f4fb498f27c6990115ff23e2d5b161ef5a4a1f was reconstructed against fresh main f9b65521f1721100dfced95e3a9e80284f34293a. Current View412fff6d receives only the original FocusPortalReturnAfterBrowse call immediately after explicit destination browsing. Removing that line reproduces the full current View byte-for-byte, preserving every intervening feature. Helper and both test-code files match the original commit exactly. This new check is source-level integration review only; the eight controlled checks and narrow API compilation above are earlier completed runs, not newly rerun evidence. No native focus acceptance or full View compile is claimed. No additional focus, pan, viewport, movement or travel feature is included.
