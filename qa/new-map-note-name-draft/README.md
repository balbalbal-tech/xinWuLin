# NEW map-note name draft

The place-note name previously lived only in a `LineEdit`. A same-map zoom or ordinary window rebuild recreated that control empty, while the existing coordinate draft survived.

Keep the name in the same `CoordinateInspectDraft` as X/Z. Restore only its text on rebuild; accept text changes only from live current inputs with the identical draft object. Old-window callbacks do not update the replacement draft.

Existing draft retirement is unchanged: explicit Refresh, close/reopen, catalog replacement, selected-map changes, current-map changes and owner changes clear it. This does not preserve a confirmed coordinate or restore Save permission. A fresh successful “locate map only” action is still required before saving a note. No movement, travel or server request is added.

Scope: one production source file. Source checks confirm the existing retirement, confirmed-coordinate and Save handlers are unchanged. Compiler verification is recorded separately; it is not a native interaction test. Native zoom/rebuild, delayed callbacks, Refresh and close/reopen still need final UI acceptance.

Recovery note: the prior uncommitted candidate and its compiler output were lost in a workspace rollback. This package is reconstructed from fixed published main, with new verification only; it does not claim the old candidate identity or reuse a missing result.
