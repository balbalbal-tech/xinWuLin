# Current root enemy return-home regression harness

## Scope

The existing isolated `MobileRootEnemyReturnHomePolicy` fixture linked the current production return-home partial but lacked two later dependencies: server disposal state and the independent Luohan fetter query. The harness now declares those explicit test seams while preserving all existing assertions. No production scheduler, navigation, packet, skill-control window, or gameplay policy changes.

Eight additional cases exercise actual scheduler routing with fake navigation/FIFO adapters: independent fetter stopping the queue, unchanged six-frame replan throttle after release, resumed planning, unchanged400-frame deadline during fetter, disposed-server start rejection, unpublished-recovery retirement, and current/route FIFO tokens blocking duplicate planning. The underlying NEW return-home contract remains four plans, six-frame throttle, fewer than400frames, exact entry/creation and0.02m arrival without teleport or healing.

These adapter tests do not execute Luohan skill probability/window generation, live source navigation, network publication, or Godot visuals. The test boolean represents the production query result only. Original-versus-NEW provenance remains in `docs/mobile-root-enemy-return-home/SOURCE_BOUNDARY.md`; old25-check evidence is historical and not asserted as a fresh run.

## Validation status

One coordinated .NET8 Release build/run passed with zero warnings/errors and33 scheduler-adapter assertions: the existing25 plus8 new checks. This is fresh execution of the current production partial against explicit fake adapters, not a claim that historical navigation/TCP evidence was rerun.

Run took3.51s, peak group303148KiB/process154332KiB, exit0 and no bounded failure. The unchanged shared runtime.lock and run_bounded.py enforced120s/group1024MiB/process768MiB. The target owner wrapper retained the original2415919104B preflight,2281701376B disk-stop and32MiB output/tmp caps, with an additional2MiB total-target cap. Actual target total352256B; free disk2426470400B after completion. Disk and bounded-run JSON records are retained beside the fixture. No previous output, failed evidence, or old artifact was deleted; no production admission or resource guard was weakened.
