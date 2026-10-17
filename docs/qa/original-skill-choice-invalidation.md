# Original skill detail selection retires stale shortcut choices

Base: `f7d310b50343cab070d2de0219b15a31093354b8` (HP shortcut published).

## Defect and bounded change

`BindOriginalStudy` updates the selected detail but previously only opened a new
level/shortcut choice for a learned active study. Selecting an unlearned or passive
study left the previous active study's choice visible and its callbacks current.
That allowed a previous skill A to be bound while the detail displayed skill B.

Every valid detail selection now increments the existing choice epoch and hides
the previous choice before updating the detail. The unchanged learned-active path
then opens a fresh choice. Existing row/owner/epoch guards run before retirement,
so a hidden, suspended or obsolete detail callback cannot close a current choice.
No packet, skill identity, learned ownership, icon, placement or binding range is
changed. The nine session-local skill shortcuts and medicine slots are separate.

## Focused callback fixture

`tests/OriginalSkillChoiceCallbacks` extracts these complete production methods
without rewriting their bodies at build time:

- `BindOriginalStudy`
- `BindCombatTestPanelClick`
- `ShowCombatTestSkillChoice`

It links the actual `CombatTestSkillBook` and original study record/catalog. Small
UI doubles represent the scene tree, visibility and button subscriptions. Tests
invoke the actual stored callbacks, including stale level and bind callbacks.
The generated `.inputs.json` records full source and method SHA256 hashes.

Coverage includes active → unlearned, active → passive, active → active, stale
callbacks after artificial visibility restoration, fresh legitimate level-2
binding, hidden rows, suspended availability and a retired panel. This is a
callback-contract test with synthetic model input. It is not Godot pointer/asset
rendering, original atlas pixel verification, or a live server test.

Build normally with `dotnet build tests/OriginalSkillChoiceCallbacks/OriginalSkillChoiceCallbacks.csproj`.
Run the resulting DLL without arguments for the fixed behavior. A test-only
`OriginalSkillFormOverride` build property can select the pinned unmodified
preimage; running that build with `--expect-stale-baseline` must reproduce A's
binding while C's unlearned detail is selected. Do not run that expectation against
the fixed candidate. The following results come from the serial integrated build, not source review.

## Actual integrated validation (2026-10-17 UTC)

- Original preimage callback fixture: build exit 0, 0 warnings/errors; baseline
  reproduction exit 0 with 1 check. While C's unlearned detail was selected, the
  old A level-2 callback actually bound A.
- Fixed candidate: build exit 0, 0 warnings/errors; all 19 callback-contract
  checks passed, natural exit 0.
- Complete Godot 4.6.3 .NET client build: natural exit 0, 0 warnings/errors.
- The initial test generator build failed with CS8669. Adding an explicit
  `#nullable enable` to the generated callback source fixed that test-only issue;
  the failed log was retained. No production code changed in response.

The actual fixed OriginalSkillForm source SHA256 was
`25d985a469cdc20313669f8b8a29155a29f05b3ce3bd581b22dcc4b9ca3b22a3`
(preimage `ede2bd47187b8b2a94416fbcf1c7ef501fb154f43a530d4d304cb33f46dfbc4a`).
The other two extracted methods retained identical source and method hashes
between baseline and fixed runs. This validation uses production callback bodies
and the real skill book with UI doubles; it does not claim actual pointer input,
atlas/visual acceptance, or a live server journey.
