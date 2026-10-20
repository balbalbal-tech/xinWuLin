# NEW selected-target skill-distance readout

## Actual gap and scope

The existing menu25 K panel, six-slot tooltips, and rejected shortcut/click notices already explain weapon, resource, cooldown, and range failures through `MobileTumoDemoView.Reason`. Those controls are unchanged. The target HP panel previously had no distance information, so a player who was told to move closer could not see the selected target's distance or vertical separation.

This change adds one NEW, read-only, two-line cue below the current selected-target HP bar:

- Current horizontal distance and absolute height difference, displayed in metres to two decimals.
- The result of the existing `BladeTargetLocallyInRange` preflight, explicitly a local distance check rather than overall readiness or server acceptance.
- Unknown replaces the previous numbers when the current position/predictor/preflight is unavailable. No last-known value is retained.

This is a new testing UX, not a claim of original-client UI fidelity. It is for the existing blade-root skill range only, not ordinary attack range. No original asset bytes or original gameplay rules are changed.

## Ownership and safety

The adapter runs only after the existing exact owner/scope/creation/death target-selection gate. It reads the current movement predictor's wire-space position and the selected entry's current wire snapshot. It does not use rendered actor transforms or recover a target by UID.

The display helper performs the same float subtraction before double conversion as the existing preflight, but defines no range threshold. Pass/fail is supplied directly by `BladeTargetLocallyInRange`; rounded numbers never authorize a cast. Non-finite input or subtraction overflow yields unknown.

The target HP eligibility remains unchanged. Death, removal, replacement, invalid HP, owner loss, and scope retirement hide the entire target display. Fresh selection is required after replacement. The independent practice-mode consumer receives no distance cue. The new label ignores pointer input.

No networking, server, Tumo receipt, VFX, hotbar persistence, weapon, cooldown, damage, movement, automatic attack, or retry code is changed. In particular, `BusinessMain.MobileTumoDemo.cs` and `MobileBootstrapClient.TumoDemo.cs` are unchanged.

## Focused validation

Use an existing .NET 8 SDK, with `DOTNET_CLI_HOME` pointing to a writable directory:

```sh
dotnet run --project tests/MobileCombatTargetFeedback/MobileCombatTargetFeedback.csproj -p:UseSharedCompilation=false
python3 tests/MobileBladeTargetFeedback/run.py --dotnet /absolute/path/to/dotnet
```

- Pure projection/text suite: 32 assertions, including invariant-culture formatting, unknown/NaN/infinity/overflow, no invented threshold, and unchanged HP gates.
- Source-bound target suite: 32 assertions. It compiles the actual target-info adapter and extracts the current selection gate and current Networking range-preflight functions unchanged. It uses the real ordinary-object registry with the 29 menu25 targets. It covers near/far/height rejection, opposite sides that both round to 1.20, moving/absent/retired position data, switching target, health/death/recreation, owner loss, and scope retirement.
- The source-bound suite uses explicit owner/movement/UI drawing doubles. These checks do not constitute a full-client build, real Host test, Godot run, or pixel acceptance.

Integration acceptance still needs the serialized full-client build and actual UI checks at the supported viewport sizes: select near/far targets, move and stop, change targets, kill/remove/recreate a target, open/close K, leave the map, and verify the new two-line readout neither overlaps nor intercepts controls.
