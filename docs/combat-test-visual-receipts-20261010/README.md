# Combat-test visual receipts: pure client seam

This package adds a small, presentation-only receipt consumer for the published
`new-source-monster-single-impact-five-models-v2` combat-test contract. It does not
wire visual playback into the client. The test project uses the real Shared
project and the already-published `CombatTestMonsterProjection`; neither is
replaced or modified here.

## Accepted current command

`CombatTestVisualReceipts` binds an already-admitted local view identity. It
observes saved snapshots without replaying their event history. A visual batch
can be produced only from the matching accepted, saved, non-replay `cast-skill`
command, for skills 35 or 36, with a complete newly observed operation:

- Matching request and operation IDs, character generation, movement session,
  combat epoch, target identity and target generation.
- Exact previous test revision and target revision; the returned target revision
  must advance by one. Actor/player command watermarks may independently advance
  from the observed frame, but may not regress. The reply must strictly exceed
  those exact command watermarks.
- Contiguous new event IDs, same operation/skill/target/time/resource identity,
  and the server's complete Cast, Damage-or-Miss, optional Hurt/Death/retaliation,
  Completed sequence. Nonzero Damage must pair with Hurt; Death requires lethal
  server damage. No hit roll or damage formula is calculated here.

Initial reads, paging, reconnect/recovery, WasReplay and incomplete or malformed
visual groups do not become deferred attacks. A successfully observed saved
snapshot consumes its watermark even when no animation is eligible. Retired or
stale view contexts cannot consume or restore the current context.

The controller remains responsible for transport envelope, authentication, RPC
matching, session, map/view ownership, and canonical state validation before
calling this seam. Its output is presentation data, never authorization to issue
a command or modify HP.

## Fresh verification

On 2026-10-10 the exact published source bytes built with .NET 8 against the real
Shared project and published monster projection, with **0 warnings and 0 errors**.
**68 fresh checks passed**: 53 receipt behavior cases and 15 running-assembly,
portable-PDB and exact-source identity assertions. Both skills cover hit, miss,
target death, retaliation and player death. Negative cases cover duplicate and
historical replay, stale identities/revisions, incomplete or reordered receipts,
zero-damage Hurt and invalid Death. Independent owner-watermark progress has a
positive case, with regression and insufficient final revisions rejected.

`VALIDATION.json` contains the producer identity and source digests.
`PURE_RECEIPT_CHECKS.txt` contains the fresh assertion output with local execution
paths omitted. No prior pass was reused.

To reproduce from a repository checkout with .NET 8:

    dotnet build tests/CombatTestVisualReceipts/CombatTestVisualReceipts.Tests.csproj --configfile tests/CombatTestNuGet.Config
    dotnet tests/CombatTestVisualReceipts/bin/Debug/net8.0/CombatTestVisualReceipts.Tests.dll --repository-root /absolute/path/to/repository

The repository-root argument must refer to the same checkout just compiled; the
test verifies PDB document digests against those source files.

## Limits

This is a pure receipt-project result, not a full client or gameplay acceptance.
The uncompiled Godot adapter and AdventureView visual partial are excluded, as
are art resources. No original animation/effect/audio playback, pixels, Godot
scene, Host integration or end-to-end combat result is asserted. The client must
not reinterpret a server visual-coverage label as proof of rebuilt playback.
