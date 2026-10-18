# Open skill detail follows current MP

## Confirmed code path

`ObserveMobileCombatHud` already refreshes the learned rows when the current MP projection changes. `RenderMobileCombatSkillRows` invalidates the destination chooser and rebuilds the rows, but previously did not refresh the still-open `$Tips` detail. Opening Fuhu with MP 8 then receiving MP 7 or an unknown MP observation could therefore leave the old resource-satisfied text visible.

The local repair remembers only the selected skill ID for the current panel. The existing row-refresh path refreshes that same detail through the same `MobileCombatResourceDetail` projection and the already validated local text layout. It preserves the panel/text nodes and both status/list scroll offsets. It keeps the existing chooser invalidation and exact panel/owner/book epoch guards. Closing or replacing the owner clears selection; an absent learned skill cannot retain its old detail.

No resource prediction, MP mutation, request admission, protocol or general layout helper changes. Session permutation retention remains the responsibility of the existing shortcut book.

## Actual finite validation

The actual-Godot node scene uses the same 24 verified original form/font/atlas resource paths as the layout probe. It calls production Observe and panel callbacks with synthetic learned/MP inputs: 8→7→unknown→9, repeat 9, change selected skill, remove that learned skill, replace owner, reject the stale callback and reopen.

- Baseline client build: natural exit 0, zero warnings/errors (1:35.94). Actual compiled inputs contain exactly the old Skills SHA256 `9f81829b985d9eba6910c7f20ef15b06868288609b8e494d0beba034e57633de`. Actual-node baseline: 14 checks, natural exit 0, reproducing stale text after MP7, unknown and MP9.
- Fixed explicit full client Rebuild: natural exit 0, zero warnings/errors (1:33.16). Actual compiled inputs contain exactly the new Skills SHA256 `7f261de268536d25ff05309c7cf83b626f750a8f198981f2ed4f37c888660239`.
- Fixed actual-node run at 1440×900: 18 checks, natural exit 0. The text updates on each changed observation; the panel/text instances and list/status scroll positions remain. Repeated observations do not drift detail position. Selection change, lost learned eligibility, owner replacement, stale callback and reopen are checked.

The first fixed incremental build also exited 0, but took only 1.40 seconds and did not establish that the source override was recompiled. Its log is retained as a non-validating build. No fixed runtime was run against that uncertain output; the explicit Rebuild above preceded the fixed node run. No production or fixture repair was needed during testing.

The lock records 1,043 actual source/project/scene/resource inputs. Each actual Client compile contains 828 entries, with the other 827 identical between baseline and fixed. The baseline override replaces only Skills through an isolated MSBuild target; it never edits the integration source tree. This is a node/consumer test, not a live Host MP sequence or GUI visual acceptance. The prior layout batch's two-window tests remain separate and were not repeated here.
