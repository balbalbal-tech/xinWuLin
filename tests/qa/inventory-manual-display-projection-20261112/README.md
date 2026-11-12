# Manual display: committed balance and current-receipt boundaries

Accepted on2026-11-12: **3 independent cases /8 business assertions**, real headless SceneTree Control/View/original form resources and mouse motion/press/release. No production changes. This is a new fixture after cloud recovery, not recreated lost evidence. The published `inventory-manual-form-20261112`4-case/20-assertion fixture remains byte-identical and its historical limits are unchanged.

## Coverage

1. **Committed original slots and disabled input (3).** Real Control Read/Open, explicit mouse Confirm and correlated supplied committed reply. Actual `$Manuallevelupcur` is90 and `$ManuallevelupNeed` is20, not Earned100. Full100/10/90 ledger and current durable-receipt wording appear. Consumed capability disables Confirm; a real disabled mouse press/release sends nothing.
2. **Explicit View-only projection boundary (2).** After a positive current receipt, public `View.Show` receives the same authenticated local UI scope and committed snapshot, empty capability and no `currentReceipt`. Original slots90/20 and full ledger remain; no stale “本次服务器已持久化” text remains. Real disabled press/release invokes neither callback nor sender. `PROJECTION_BOUNDARY` explicitly labels this as View-focused, **not Control Read reconciliation**.
3. **Control close/cancel/read/reopen (3).** Actual close → matched Cancel4 → current Read5 → new Open6/prompt. Every post-commit supplied state preserves revision8/hashd/Level2/Earned100/Spent10/Available90/NextCost20. Scope is map25/epoch21/world31; IDs and empty-capability rules are exact. Reopened original90/20 slots and full ledger contain no stale receipt. A valid new capability correctly reenables Confirm, without automatically confirming.

Initial positive-receipt setup, original font/texture checks, pending state, exact helper sender sequence, real960×540 viewport, source-role selection, hover/hit-test/containment and entire subtree cleanup are prerequisites, not additional business assertions. All three setup flows also test an actual second disabled pending click. The two rebuilt-disabled probes use the current original source role, never stale node names or expected receipt text. No direct callbacks or EmitSignal substitutes are used.

## Actual validation

- Original15 production inputs plus6 fixture C# inputs;165 references; official .NET8.0.428 and Godot4.6.3 source generator. Fixture sources here are byte-identical to the accepted component inputs.
- Component first compiled successfully with no diagnostics. Its initial metadata verifier failed because it required generated PDB documents below the project root instead of the actual bound generated-output root. That failed3-command window is retained as failed.
- A separately reviewed metadata-only window rebuilt only the corrected verifier and passed. The component was not rebuilt or replaced. Actual21 inputSHA256+47 generatedSHA1 documents and all68 embedded documents match exact source files and their recorded algorithms. Future acceptance must derive the actual source/document closure, not trust historical47/68 counts. New Shared has272 PDB documents and11 resources.
- One separately reviewed Godot native launch exited0. Exact3 ordered CASE lines,8-assertion summary, one projection boundary, all12 sender records, typed loaded identities, all6 resources and two identical logs passed independent post-exit checks. Processes closed and the singleton lock was released; a separate nonblocking lock probe also succeeded.

`case-output.txt` is the complete unchanged native stdout. `result.json` binds fresh compile/metadata/native/loaded/outer identities and retains the failed stage. `dependencies.json` records inputs, official references and original6resource targets. Binaries and large fonts are intentionally not duplicated here.

## Reproduction and limits

This was an isolated direct-csc component build and explicitly assembled native deployment, not a normal full-project MSBuild or Godot editor build. No portable one-command runner is claimed. Use the listed15 production sources and these6 fixture sources exactly; map `New_ConfiguredManualLevelClient.cs` to project-relative `client/Business/NewConfiguredManualLevelClient.cs`. Keep plaintext and decodedBase64 generator roots identical. Embed a newly derived InputIdentity, validate the newly generated PE/PDB/documents/Shared identities, and construct a new absolute-path typed identity contract for that deployment. Never reuse retained MVID/hash contracts for different outputs.

Source sender/context/permissions and all server replies are explicit doubles. Receipt wording is tested against supplied correlated replies, **not live-server persistence**. No fullMain, Host/TCP, OS input/focus or GPU-pixel proof. Component/Shared loaded evidence is controlled disk metadata/resource correspondence in the official PluginLoadContext, not proof of their actual backing path or every loaded IL byte.
