# NEW wanted-combat profile checks

This isolated .NET8 executable links only the new profile loader, the existing source catalog and bounded pure TrainingArithmetic. It does not start the host, touch user saves, execute original GS/Lua, create an actor or grant a player profile.

Run only while holding the integration build lease:

```sh
dotnet run --project tests/WantedCombatProfiles/WantedCombatProfiles.Tests.csproj -- /absolute/path/to/candidate-wanted-combat-20261006
```

The foundation includes the additive `NewWantedOrdinaryV1` arithmetic-contract enum/guard change. The suite retains the full pre-existing TrainingArithmeticChecks, including rejection of unspecified/unknown contracts. It compares the NEW wanted and existing training contracts for all pairs drawn from four NEW monster profiles, the separate NEW companion1006 profile, one explicit player fixture and the safe admission minima/maxima; checks an independently fixed damage result; and confirms bounded exclusive attack sampling and HP settlement.

Other checks cover strict required fields, unknown/duplicate/case-variant JSON rejection, exact schema and template identities, companion table identity and its source-Level-column join, UTF-8 and size limits, immutable profile exposure, explicit test-player labeling, configuration revisions/SHA-256 binding, invalid legacy switches and inclusive finite raw-coordinate radius. Source catalog evidence remains incomplete for original effective combat actors even after this separate NEW design loads.

The JSON report contains assertion counts and exact configuration SHA-256. These are profile/pure-arithmetic results only. Player import, authenticated target ownership, persistent death receipts, source rewards, store migration, real TCP, rendered client behavior and original-value parity require their own acceptance evidence.

## Recorded run

2026-10-06 11:42:11 UTC: .NET SDK8.0.425 built and ran the linked-source suite successfully under the exclusive build lease. [Report](results/report.json): 632 profile/NEW-contract assertions plus all310 pre-existing TrainingArithmetic assertions, total942; exit0 with no compiler warnings/errors emitted. [Verification manifest](results/verification.json) binds the actual source files. Configuration set revision3 SHA-256: `88bc32e4d8d447b61d8d9cf259cc46882033911f597c73bd783dbb19f2f43bf9`.

The runner used the installed SDK at `/workspace/scratch/82170c2f696a/shared-game-dev-tools-20261004/dotnet/dotnet` because `dotnet` was not on PATH. Use a temporary `DOTNET_CLI_HOME` outside the source checkout and set `DOTNET_GENERATE_ASPNET_CERTIFICATE=false` for future runs; generated caches are not deliverables. The lease was released immediately after the successful run.
