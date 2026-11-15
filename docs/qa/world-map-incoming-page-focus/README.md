# NEW incoming-portal paging focus recovery

When an incoming-portal page action disables the button that held focus, the window explicitly focuses the still-enabled reverse page button. It does not distinguish whether mouse or keyboard originally focused the sender.

After button-state changes, the callback rechecks the current window generation, catalog, owner, selected map, live controls, and sender lifetime. It does not take focus if another control now owns it. This changes only local paging focus; no map selection, movement, transfer, server request, or permission is added.

Baseline: 92be13e7, IncomingPages.cs blob e3a8ad552f6557fcc68b4932490bec92419dfea0. No pending loading-notice, note-rename, or Huogong budget changes are included.

Verification: source review passed. On 2026-11-15 at 01:30:36 UTC, the combined actual Client graph (1,647 C# inputs; 1,820 pinned inputs) compiled successfully in 60.09 seconds, exit 0, with 12 existing CS9258 informational diagnostics and no warnings or errors. The graph combines the published Journal baseline, storage-capacity two-source candidate, this paging-focus source, and the independent combat shortcut two-source candidate. This is joint type-compilation evidence, not an isolated runtime test. Inputs were unchanged and no compiler process remained. The compiled IncomingPages.cs exactly matches blob 54dd5f132e39697bc5ddcfb70a03ad96ce5a2647.

Input manifest SHA-256: 0a06dccfa1d77fc6082ffcf69f25c06e522f830d2993af378eea832f6d4e6053. Output DLL SHA-256: 874cf3cee1c8044f61fd1def7ba4d1f70b59d3adc72a3eb4a82995d487485731. No generated artifact was executed. No native input or layout acceptance has run. Concentrated native acceptance should cover both page edges, first/last buttons, focus moved by synchronous callbacks, and closing/rebuilding during the action.
