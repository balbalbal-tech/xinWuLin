# Medicine shortcut confirmed-failure feedback

## Reproduced source gap

`ReceiveMedicineControl` already validates the NEW2904 attempt, owner, success
sequence and unchanged inventory on a rejected original88. It then clears the
pending-use fence and publishes `State=Error` with the exact server `Code`.
The MP/HP shortcut status methods previously displayed `medicine.Error` only
while use was pending. A completed rejection therefore reverted to the normal
"click once" tooltip while the screen notice still described the submission.

Both shortcut status methods now display a readable bounded code mapping and
retain the diagnostic code. Unknown or empty codes produce an incomplete-operation
message, never an inferred success. Broad server codes remain broad: unavailable
does not claim that a specific resource is full, and the attr9B rejection does not
claim the exact inversion value. No server result or resource value is edited.

The existing per-frame bag observation also consumes a presentation-only feedback
tracker. Each distinct error state produces one existing original PromptBubblingBox notice.
The ordinary map-status refresh cannot overwrite this separate short notice. Its key includes
the request, owner session, attempt/use sequences, revision, pending flag and error,
so repeated observations and equivalent snapshot objects do not flood the notice.
A new operation replaces the error with pending text; a fresh Saved result replaces
it with synchronized-state text. Reset/owner replacement retires the notice key.

The former MP/HP click-admission expressions are shared unchanged by a small helper:
an empty item remains unclickable, a pending query/use remains fenced, and a populated
failed snapshot can still be explicitly queried again. MP30 and HP31 identities,
callbacks, source art, full33 persistence and HP exhaustion-clear behavior are unchanged.

## Source boundary

Original code is pinned to `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`.

- `itemQuickUseForm.cs:353-358` looks up the actual inventory item before `ItemStorage.UseItem`.
  Its Git blob is `f0eedd9e43240226915e2c8fb4beb202f399ee32`.
- `GameSessionHandler.cs:3044-3048` handles original89 by emitting the item-handler event;
  it supplies no rejection reason and is not a success fence. Its Git blob is
  `ef5b39ffab35c8c9971403ab4e5480fc86dd59b0`.
- The rebuilt Host `BusinessServer.MobileMedicineUse.cs` emits the explicit NEW2904
  accepted flag, code and attempt receipt. `BusinessServer.MobileHpMedicineUse.cs`,
  `BusinessStore.MobileMedicine.cs`, `BusinessStore.MobileHpMedicine.cs`, their
  source restore helpers and `FiniteMetricHealthRecovery.cs` define the mapped codes.

This patch consumes the existing NEW result contract. It does not invent an error
payload for original89 or restore an unverified original popup/text table.

## Focused validation

`tests/MobileMedicineFeedback` links all production networking sources and the
actual feedback/admission helper. Its build extracts both production HUD status
methods and the prominent-notice hook unchanged and records their source/method SHA-256 values. The baseline
override `StatusSourceRoot` points to the pinned preimage tree; running with
`--expect-feedback-baseline` must reproduce the hidden MP and HP rejection codes.

The fixture uses real TCP framing and the production shortcut2900 -> original88
writer and NEW2903/2904 receiver. Hero/scope admission and server replies are explicit
fixtures. The fixed checks cover both rejection kinds, unchanged counts, duplicate
snapshots, fresh-query/success recovery, empty inventory and unknown-code fallback.
The success completion includes actual109 before accepted2904. This is a client
consumer/feedback contract test, not a natural Host use, UI pointer or pixel test.

### Executed results (2026-10-17 UTC)

- The baseline status-method override compiled with 0 warnings and 0 errors;
  its actual loopback run reproduced both hidden rejection codes in 12 checks,
  natural exit 0. The baseline used the original two status methods and the
  initial fixture input, retained in the validation record.
- After the same-frame notice overwrite was found by source inspection, the
  UI hook was changed to the existing prominent-notice consumer. Its exact
  four-leaf before/after SHA increment was applied before the fixed build.
- The fixed consumer compiled with 0 warnings and 0 errors and passed 36 checks,
  natural exit 0. The three extracted production methods are the two HUD status
  methods plus the actual `ObserveMobileMedicineFeedback` notice hook.
  A notice-call double verifies `SetAdventureNotice(..., prominent: true)` is
  called once per error; it does not render the original resource.
- The full Godot C# client compiled with 0 warnings and 0 errors, natural exit 0
  (1 minute 30.73 seconds).

All eight final source leaves matched the candidate SHA manifest during validation.
The retained `medicine-feedback-*-first.log` records contain the baseline build/run,
fixed build/run and full Godot build. `medicine-feedback-fixed-extracted-inputs.json`
records exact source/method hashes; `medicine-feedback-checked-inputs.json` records
all candidate leaves. No natural Host battle, Godot pointer session or visual
acceptance is claimed. This result section is the only post-validation change.
