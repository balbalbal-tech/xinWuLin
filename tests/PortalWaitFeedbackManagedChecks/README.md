# Portal waiting Feedback: complete-file managed checks

This package preserves a new 2026-11-13 execution of the complete original and candidate Feedback helper, not a simulation of Carrier or Main. The same Program.cs is used for both; its mode argument only labels output.

- Read: all 32 boolean combinations × three representative codes, 96 rows.
- ReadGroup: six group shapes × current/sent × null/a/b/missing selection, 96 rows; one retired enumerable must never be enumerated.
- CanCancelIntent: all four boolean combinations.
- Each execution emits 197 actual result rows. Exactly 44 text cells change by the two intended messages. All other text, colors, result counts and confirmation/cancellation gates match.

## Check preserved evidence without .NET

From this directory:
```
python3 -B validate_recorded.py
python3 -B comparison_selftest.py
python3 -B recipe_selftest.py
```
Optionally use `validate_recorded.py --repo /path/to/checkout` to require production Feedback to equal the exact candidate. The two self-tests are synthetic comparison and recipe-construction models, not additional C# execution.

## Reproduce offline

Use an already installed .NET SDK 8.0.428 with the 8.0.34 runtime/reference pack and Python 3 on a POSIX host. Nothing is downloaded or restored. Use a fresh output directory outside this package.
```
python3 -B reproduce.py --sdk-root /path/to/dotnet-8.0.428 --output /tmp/portal-feedback-new-run
python3 -B reproduce.py --sdk-root /path/to/dotnet-8.0.428 --output /tmp/portal-feedback-new-run --prepare
```
The first command only prints the four commands and response-file plan. The second prepares the fresh output directory, response/runtimeconfig files, explicit HOME/XDG/TMP environment and RECIPE.txt. Neither command launches .NET or any other process. To execute, use the four commands in RECIPE.txt with a trusted supervisor or your normal operator controls, then compare the two stdout matrices with compare_matrices.py. The command chain stops at the first nonzero exit. This generator supplies no timeout, cleanup, process supervision or OS resource quota. The recorded original run used 30/15/30/15-second stages, a 120-second whole-work limit and an 8 MiB per-stage log cap; those are historical controls, not guarantees from this generator.

The original successful execution used a separate isolated four-stage runner. This portable generator is tested only as recipe construction and never executes the commands. It was not the original run's supervisor. Compiled hashes are historical identities, not reproducible-build promises: absolute source/PDB paths can change them. No SDK, DLL or PDB is committed.

`actual/` contains the original complete stdout/stderr bytes, including four empty compiler logs and two empty managed stderr logs. RECORDED.json is a path-neutral projection of that run's results, not its original private receipt. The public validator checks file identities and recomputes the matrix comparison.

## Limits

No Godot, Carrier, Main, font/label layout, picking geometry, server transmission/ACK or complete-map scenario was run. Longer strings can alter text-derived click geometry. This does not recreate missing earlier native/fullClient evidence. See [the time-scoped QA summary](../../docs/qa/portal-wait-feedback-managed-20261113.md).
