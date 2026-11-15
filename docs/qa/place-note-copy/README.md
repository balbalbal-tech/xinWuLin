# Copy a local place note (NEW)

One production file: ConfiguredWorldMapView.PlaceNotes.cs, before blob 982f5d4e6bd63bd66f03faed6d9cf7768ef2e0b2.

Each saved local note has an explicit Copy note button. A click copies the existing name, map ID and X/Z with invariant numeric formatting after checking clipboard support. It does not read the clipboard, switch maps, change coordinate drafts or waypoints, persist a note, or send navigation/gameplay requests. Feedback says only that copying was requested, not that the OS clipboard was read back successfully.

The callback checks the existing catalog/owner/current-map/render scope and exact note membership, plus live button/row/feedback controls. A renamed or removed note cannot be copied by its retired callback. Tooltip setup is detached; guards after the new AddChild calls stop construction after retirement. Existing HFlow layout and rename input sizing remain: the additional control may wrap rather than shrink rename/delete controls. Native wrapping and clipboard behavior remain unverified.

## Actual compile
PlaceNoteCopyClient-A: 2026-11-15T07:25:09.022538+00:00, 61.557 seconds. Complete Client: 1676 C# / 1849 inputs, based on the preceding f2aa graph with this one source replacement. Compiler exit 0, zero warnings/errors, 12 existing CS9258 informational diagnostics. Inputs unchanged and compiler process group empty.

INPUTS SHA256: f7e72e0f64ae4d04786d2476f47475327eb862b0205c78e14b2d440909dba9d7

Output SHA256: e517603e51f1f85ece508bfa9f301b39a5a9389e24cd9d6f33521d64d332dcea. Output was not executed. Independent source review passed; no native UI, clipboard, or map/application run was performed. Other features in the compiled base are not part of this two-file patch.
