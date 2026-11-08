# Small-step keyboard reading in original item details

When the existing inventory keyboard flow opens the original ItemTips and gives
the description viewport focus, Up/Down now scroll in 24-unit steps. Held keys
remain bounded at either end. Existing PageUp/PageDown overlap and Home/End
behavior are unchanged. Recognized reading keys are consumed at boundaries;
invalid/nonfinite scroll geometry does not write a scrollbar value.

This is a NEW Godot accessibility adapter, not a claim that original gameplay
used these keyboard bindings. No item action, request, cooldown, focus stealing
or deferred work is added. The original focus, live-tip, visibility, modifier
and accept-key guards remain byte-for-byte unchanged, as do attachment and
layout logic. Mouse-open details retain their previous behavior.

## Reproduction and evidence

    dotnet run --project tests/CombatTestItemDescriptionNavigation/CombatTestItemDescriptionNavigation.csproj -p:UseSharedCompilation=false -m:1 -p:ClientAssemblyDirectory=<existing-matching-client-output>

The overlay links the complete changed production scroll class and compiles it
against the real existing Client/Godot dependencies. Its default dependency
folder is `client/.godot/mono/temp/bin/Release`. A successful previous Client
output is required; this test does not create one or prove the whole new Client
has built. The executed dependency Client SHA256 was
`7086544bf443038a0f90f8c365fd491ba61bda0464a45b0131245d930248481d`.
Only CS0436 is suppressed because the overlay intentionally compiles a new
version of a public class also present in that dependency assembly. There are
no SourcePrefabView stubs or substituted UI APIs.

On 2026-11-08 all **779 checks passed**, covering small steps, edges, repeated
keys, unsupported keys, malformed geometry and numerical equivalence of the
existing four navigation keys over 180 geometry combinations. The existing
attachment/guards/layout source was independently compared with the parent
commit and found unchanged. `git diff --check` passed.

The unchanged guard completed in 4.01s: exit 0, no bounded failure, peak group
RSS 354484 KiB and process RSS 194716 KiB. Limits stayed at 180s, 2048 MiB group,
1536 MiB process and the derived 1152 MiB GC heap limit. All analyzers remained
enabled. No warnings/errors were emitted beyond the explicit duplicate-type
overlay suppression described above.

The test executes the pure numerical navigation helper, not native key events.
Native key routing, real focus, scrollbar pixels, Main, Windows launch, full
Client compilation and the broad scene suite remain **unverified** for this
slice. No Godot scene was started and no frozen operation retried. This branch
follows the compact inventory summary branch; it does not include the frozen
bulk-unequip candidate.
