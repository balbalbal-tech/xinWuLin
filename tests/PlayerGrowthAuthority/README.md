# Manual player growth authority

Build `PlayerGrowthAuthority.Tests.csproj` with the existing .NET 8 SDK, one
worker and shared compilation disabled. Run the resulting
`Jianxia2.BusinessHost.Tests.dll` with the repository root, verified maps package,
and JSON report path.
Do not run builds concurrently with the host, client, or source suites.

The suite exercises the production stopped-store import and strict persisted
schema. It verifies explicit actual potential and context, ownership and revision
fences, atomic rejection, no mutable input aliasing, old-save Unknown behavior,
book ownership admission, declared NEW stat gains, source table identities and
disk reload. Its fixtures are intentionally new and isolated; they are never
production character defaults.

`PlayerGrowthHost` separately covers real source callbacks, authenticated TCP,
interruption/restart, the original next reward at actual level87 and client
integration. Native refresh formulas and poison-attack gameplay are outside the
current claim; the NEW typed damage filter recognizes the persisted source
poison100 status, while current world strikes remain physical.

Verified 2026-10-06: `results/report-r5.json` records 162 passing assertions,
including whole-snapshot, growth-section and combat-section reservation boundaries,
real callback/timer continuation after refused imports, and a completed-save retry
that clears its transient error only after a durable save. The build has zero
warnings and errors. `verification-r5.json` identifies the tested source and
assemblies after the run.

`results/compatibility-final-20261006/verification.json` records six growth-disabled
suites, 108 scenarios and 2,654 passing assertions, including recovery enabled with
growth disabled. All seven builds, including the default server, have zero warnings
and errors. The reports contain only sanitized results; all private fixtures were
removed.
