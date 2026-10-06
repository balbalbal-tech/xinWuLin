# Bounded original wanted-target dialogue

This adapter runs the verified original `killer_talk.lua` functions `main`, `Killer_Fight`, and `Killer_Exit` through the protected official Lua 5.5.1 bridge. The module contains only those functions and the two task constants they read. `main` is renamed to the fixed internal entry `WantedTargetMain`. No original GS executable, Include graph, officer assignment flow, native combat, movement, death, drop or reward logic is executed.

The bundled verified source root is `server-business/Online/WantedQuest/Sources`. Enable this slice with `--wanted-source server-business/Online/WantedQuest/Sources --wanted-catalog server-business/Online/MonsterConfiguration/Sources` alongside the ordinary server arguments.

`WantedQuestSource.BuildBytes` reads each source through one bounded file handle, verifies its pinned Git blob identity, and emits GBK Lua bytes. Host strings also cross the bridge as GBK. `BuildAuditModule` is a separate legacy source-analysis fixture and is never loaded by this service.

## Explicit initialization

Old saves have an empty `Wanted` dictionary. They remain unknown, including task 1100 and task 1105; no absent task is supplied as zero. A stopped-server trusted import supplies ownership generation, task values, target identity and generation, target name, the explicit GetPlayerSex result (`少侠` or `女侠` only), timer 500 handle and state, lifetime, and provenance. It explicitly selects a permitted source template and position. The template, map, raw world coordinates, and raw CreateNpc numeric arguments `[map, x, y, -1, 1, 1, 450]` must match the pinned catalog. The source combat attributes and meaning of the raw numeric arguments remain unproven.

Target names are trusted imported GBK strings; this slice does not claim that the original surname/firstname table derivation was executed. The accepted GetPlayerSex strings are exactly the original helper outputs for GetSex values 1 and 2; unknown values are rejected instead of inventing a title.

Task values retain the proven original signed 32-bit storage range, including negative values. This slice admits task 1100 states 0, 1 and 2. Target identity must be a positive signed 32-bit index. Timer 500 handles are also limited to positive signed 32-bit values as an explicitly NEW finite adapter policy. These constraints do not narrow the generic Lua value ABI, generations or revisions.

The imported target is a logical dialogue context. Import does not create a world actor or prove player proximity, world coordinates, model rendering, combat attributes or native ownership. `LifetimeSeconds` is an explicitly imported logical field changed only by the source call in this slice; no engine lifetime scheduler is claimed.

## Admission and outcomes

The authenticated server selects the actor; the protocol contains no actor identifier or Lua function name. Session and option tokens each contain 256 bits of server randomness. Each choice binds current owner generation, actor revision, assignment ID and revision, target generation, and a two-minute expiry. An accepted option is retired before any source invocation or random call. There are at most 128 active sessions. Logout and Close invalidate the actor's session.

The original source guard checks selected target against explicit task 1105 and task 1100 against 1. When false, the source emits its refusal and makes no random draw. Production randomness is sampled on the server only when the source reaches `random(1,100)`. Values 91 through 100 produce the source Say, task 1100 = 2, TaskTip, timer lookup/removal, script clearing and lifetime zero, in order. Values 1 through 90 preserve the source Say and fight-script binding, then fail explicitly at unsupported `ChangeNpcToFight`. They never claim combat or a kill.

## NEW persistence policy

The following crash policy is adapter behavior, not a claim that original GS saved on every API:

1. Before entering Lua, consume the choice, increment the assignment revision, and save an invocation reservation
2. Record the random draw and every accepted source effect in order, saving each prefix before continuing
3. Stop immediately when a checkpoint or unsupported API fails. Keep the real in-memory prefix and its durable reservation; never roll back source effects or rerun the choice
4. Only a successful Lua return clears the reservation. A completion-checkpoint failure keeps the complete real state dirty and retries persistence without executing Lua
5. A process restarted from an incomplete reservation refuses further source execution for that assignment. Re-import cannot overwrite it

A separate checkpoint fence rejects service reentry and disposal from save callbacks during reservation, source effects, completion and dirty retries; a reentry error never marks that checkpoint saved.

Replies separately report actual script success and actual save success. Even when a one-time checkpoint failure is followed by a successful prefix save, the source invocation remains failed and its reservation remains blocked. The returned events contain the complete current invocation; old history is an explicitly NEW recent journal of at most 128 events per assignment. All wanted metadata shares a 512 KiB budget, with 32 KiB reserved before import or invocation admission. Revisions, host-call counts, string sizes and invocation event counts are bounded.

The controlled tests are in `tests/WantedDialogue`; the final service run passed 443 assertions. The Online and combined BusinessHost test builds completed with zero warnings or errors. They cover verified source bytes, original positive/negative branches, source guards, opaque session fences, exact expiry, partial effects, permanent and one-time persistence failures, reload without reroll, and the metadata/session/journal limits. They use explicit test input and an injected random source; no network request can supply a random result.
