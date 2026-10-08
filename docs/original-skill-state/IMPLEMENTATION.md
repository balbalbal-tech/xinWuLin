# Source-backed active-skill cooldown input projection

## Scope and source identity

Original client: `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`. Byte-exact fetched `CoolDown.cs`, `CoolDownMgr.cs`, and `SpellCooldownInfo.cs` are retained under `source/`; `source-manifest.json` records verified Git blob identities and SHA-256 digests. The original `SpellCooldownInfo.Load` translates packet elapsed time to `Time.realtimeSinceStartup`; `GetRemainder` clamps at zero and `CanCast` tests that remainder. `CoolDownMgr.GetCoolDown` flushes and removes completed entries. `CoolDown` also projects remaining time locally.

GS authority remains the admitted existing implementation pinned to `5988037fa7f800370581c30c23d3b12a37655a9c`. Original GS was not executed. This change does not introduce or change server cooldown durations, numerical results, school/route/learning rules, resources, or rewards.

## Connected behavior

- Validated 214x snapshots establish a local monotonic projection of `CooldownUntilMs - ServerTimeMs`.
- Both the actual `CastActiveSkill` / `Send` input gate and the existing skill button consult the projection. Its existing label shows the remaining cooldown; no new popup or oversized control was added.
- Expiry only permits a new explicit click. It never queues/repeats a click, sends an automatic cast, alters gas/HP, or generates presentation events.
- Replayed identical snapshots do not restart the projection; older timestamps/revisions and decreasing deadlines are rejected. A newer sample cannot shorten an existing projected cooldown. Same-revision deadline rewrites are rejected by the production envelope.
- Close, actor retirement, disconnect, and logout clear the projection to an uninitialized, non-castable state. Reopening/reconnecting needs a new matched authoritative snapshot. Existing pending-request, actor-generation, movement-session, saved-state, and event-receipt fences remain in force.
- Accepted and refused cast replies continue through their existing matching request ownership path. Cooldown is observed only after that path accepts the snapshot. Effects remain exclusively under existing live-cast/event admission.

## Differences from original

This is a scoped compatibility adaptation to the reconstructed host protocol, not a full port of original cooldown management. It supports the already-admitted isolated GS35/Luohan chain only. Ordinary characters do not acquire GS35, GS33/34/175/176, invented resources, or new routes. Original category/global/item cooldowns, charge storage (`MoreCount`), recovery modifiers, and original UI layout restoration are not implemented here. Current verification UI and protocol remain explicitly NEW.

The original uses Unity realtime values; the adaptation uses Godot monotonic ticks and 64-bit integer milliseconds. It clamps clock regressions and conservatively preserves the longer remaining cooldown when resynchronizing. Server authority still performs the final cooldown and all other validation. Client-side projection can therefore delay a click slightly after network latency, but never grants gameplay authority.

Close cancels local ownership/presentation only. It does not claim to cancel a server-accepted cast. Server interruption rules are unchanged.

## Verification

`tests/ActiveSkillCooldown` links the actual production projection, uses pure boundary fixtures separately, then authenticates against a real production BusinessServer over loopback TCP. It covers ordinary non-grant, explicit QA preparation, accepted/refused/replayed replies, logout/relogin, the final one-millisecond boundary, and a new explicit cast after expiry. The existing headless `ActiveSkillLiveAcceptance` adds production-controller checks for repeated clicks during cooldown and close/reopen preserving authoritative cooldown. Existing host suites provide broader target/range/reward/lifecycle regressions. The frozen validation report records exactly which commands ran and their outcomes; GUI verification is not implied by headless results.
