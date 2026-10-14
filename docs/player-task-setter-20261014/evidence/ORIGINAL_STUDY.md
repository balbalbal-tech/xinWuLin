# KPlayerTask::SetSaveVal 7e6212: bounded recovery contract

Static only. No old GS execution, SDK, task-system implementation, host packet output or database expansion. Source identity is pinned in PINS.json. Current main-module reuse check fixed at6f61c43b1740207e63e00a19f938916abeff7d65.

## Decision

A faithful isolated setter can be composed with mandatory providers. A raw int-array writer cannot replace it. Real task storage, task access configuration, owner binding, mission-slot lookup and callbacks remain required. Unknown providers must stop execution rather than supply zero or success. PC opcode0x50 below is native GS evidence only, not a mobile packet mapping.

**Owner distinction:** setter base A=P+68f8; owner is QWORD[A+40808]=P+47100. This is NOT the save-queue timer member M=P+47120 whose owner is P+87130. Keep both lifetimes and memory slots distinct.

## Full top-level order

The diagnostic string at1401c00 identifies the signature as KPlayerTask::SetSaveVal(nNo,nFlag,bNeedSync,nAccessCode); nFlag is the requested stored value. Registers: A=rdi, key=esi, requested=edx, needSync=ecx, accessCode=r8d.

1. Signed key outside0..65535 returns0 at7e625a with no task read/store/callback.
2. Read old=A[key] once at7e6272.7e6278 calls7e6cd4 to obtain config;7e6288 calls7ed06c(config,key), a DWORD read at config+8*key. Compare with supplied accessCode.
3. Mismatch: call7e6cd4 and7ed06c AGAIN at7e629e/7e62ae; use fresh config value in sprintf44bfb8 at7e62ea, logf6029c(level3) at7e6303, diagnostic8d5b38(1,formattedMessage) at7e631c, then return0. **No raw store is reached.** Do not cache the first access-code value for the message.8d5b38 is a variadic wrapper calling8d5c0e; its deeper behavior is an explicit mandatory diagnostic boundary, not assumed harmless logging or a made-up script.
4. Match: raw store A[key]=requested at7e633f, even when old==requested. This is the first committed task write.
5. If freshly read owner A+40808 is non-null, iterate indices0..35 inclusively. Each iteration reloads owner and calls76997c(owner+3a8,index). Positive result resolves through global+12a9f8 via4f3e80. Null/nonpositive skips this iteration. For a resolved object, read the CURRENT task slot at7e63c6 before calling4f246c(object), which returns object+10. Then invoke d85c6a(object+10,0x20001,key,capturedCurrent,old) at7e63f0. No old==requested check protects this loop.36 slots may all run on a same-value write. Preserve ordering and owner rereads; do not replace live results by an entry snapshot.
6. If needSync!=0 AND original old!=original requested, capture fresh owner then call event-center getterd6d65a at7e6433 and event dispatcher d6d774 at7e6469. Exact event string1401c68 is `event_player_taskvalue_change`; format1401c86 is `sddd`; arguments after center are captured owner, format, event name, key, old, requested. No owner-null guard is present for this event branch. This event uses original requested, not post-mission current storage.
7. Reload owner; require non-null, fresh signed owner+2fc>=0, and needSync!=0. Build9-byte native packet: byte0=0x50; bytes1..4=key DWORD LE; bytes5..8=original requested DWORD LE. Load global+130b20 sender THEN reload owner/link for actual invocation7e64e8. Thus guards and final recipient load can observe different live state; no eager recipient cache. Same-value writes can send this packet. A null owner/negative link or needSync0 skips it.
8. Return1 after the successful-store path, even if no event or packet was emitted. Exceptions/callback failures leave the committed prefix; do not add rollback, retry, ACK waits or transactional success reinterpretation.

## Direct dependencies and finite stopping frontier

-7e6cd4: lazy singleton getter at2aed0e0 with C++ guard2aed0c0; invokes constructor7e6d76 and registers KPlayerTaskConfig destructor. Do not invent an all-zero access table or assume constructor already ran. Access getter7ed06c is a small indexed DWORD leaf; its actual config contents/loader remain a provider.
-76997c: uses helper74401a(child+68,0,slot); positive mapped index selects child+2a0+20*index and returns positive DWORD+8, otherwise0. Mapping and real live records remain required; it is not a plain array of36 task IDs.
-4f3e80: live global object pool resolver; no fake non-null objects.4f246c simply returns object+10 and is narrowly recoverable.
-d85c6a: dispatcher over callback collection, including an indirect call atd85d6c. Direct body callsd8cfae,d8ce0c,d8ce98,d8cfc4,d8ce26,d8ce40. Preserve it as a synchronous mandatory mission/event boundary unless that registry and callbacks are actually recovered. This study stops here rather than expanding the complete mission system.
-d6d65a/d6d774: actual event-center singleton/dispatch boundary; preserve name, format, arguments and reached-call semantics. No unconditional success shim.
-global+130b20: mandatory native sender boundary. Packet codec alone cannot provide recipient validity or delivery. Do not send0x50 as a mobile opcode.
-sprintf/log/8d5b38: preserve mismatch prefix/return semantics through an explicit diagnostic boundary; NEW safe string formatting may be documented separately rather than reproducing native unbounded sprintf.

## Prefix call contexts and effects

All direct prefix calls use accessCode0, but this does NOT prove config[key]==0.

-339 decrement,33a zero reset,a26 date assignment,a25 zero reset,a25 +5: needSync1/access0. Access mismatch returns0 with no task write; callers do not inspect that result and may continue their own source stores/notifications. For example WorkB writes P+683c from its local+5 value even when setter returns0. Do not make setter return0 abort the whole Player visit.
-9e6a6a(manager,P) increments a dynamic configured key with needSync0/access0. It still performs the mission-slot loop after a permitted write. It skips change event and native sync packet, not all side effects.
-33a=0 when old is already0 still requires access validation, raw write, eligible mission callbacks and possibly PC0x50; change-event branch is specifically skipped for equality.

If a mission callback mutates the same slot, subsequent iterations observe fresh slot values while change-event/packet retain original requested. No automatic coalescing or equal-value fast return is source-equivalent.

## Existing module reuse check

Main server/GS/PlayerChild3a8/Recovered_PlayerChild3a8.cs blob a2122cf5b35d141321fb59c3c31a4f68731e1b62 recovers constructor761718, fresh member footprints and cleanup. Its public Recovered_ConstructAt761718(), byte observations and partial-record views do not implement76997c/74401a live mapping or mission callbacks. It cannot be used to assert all36 runtime slots are zero. Existing generic ActorPool identity APIs are not evidence for this exact global+12a9f8 pool binding. No direct setter/config/mission-event runtime match appeared in the inspected local GS sources or fixed-main named inventory. ScriptStartup/Lua construction modules do not establish runtime dispatcher equivalence by name alone.

Reusable narrow pieces are getter7e61e2 (previous report), config slot getter7ed06c, object+10 accessor4f246c, raw-width arithmetic and existing packet framing only. Main's current publication/selection safeguards remain separate from native setter semantics.

## Minimal implementation boundary and tests

Recover the top-level setter with explicit synchronous config getter, slot mapper, object resolver, mission dispatcher, event dispatcher, diagnostic and sender providers; capture only source-prescribed values. Providers must share live storage and identity. Missing state initialization or unresolved callback blocks the reached path. No blanket owner=P, no default zero slots/accesscode.

Tests: invalid keys; access mismatch double config read and no write; old==requested with mission and sync but NO change event; needSync0 mission only;36 ordered slots; callback mutation affects later current values; event captures owner before singleton getter; sender captured before final owner/link; post-store callback exception preserves write; mismatch diagnostics exception preserves old. Add actual task initialization/binding/config evidence before claiming a live provider. This is a finite setter component, not a complete task system or ready-to-run Player tick.
