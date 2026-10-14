# Positive NPC command boundary: finite source continuation

2026-10-14. Static-only research; no original GS program execution, loading, emulation, SDK, repository edits, Git or Library operation. This proves an entry-to-command prefix and maps the unresolved post-callback tail. It does **not** close the full NPC heartbeat.

## Result

There is a short exact ordinary alive path from existing boundary5aa8be to dispatch5aaa6a. No regeneration runs in that prefix. An important dependency is now closed for a finite profile: 58b392 is an unsigned global-frame timer with an optional virtual callback, and its null-callback path has a real stamp write. Existing fresh construction establishes the fields needed for that path; there is no need to invent flags138 bit2 to skip it.

Full heartbeat remains blocked at the actual post-action maintenance call5aaaf4→5afb1a for ordinary fresh flags1448=0. This call cannot be replaced by idle regeneration or PassiveRegeneration1228, nor suppressed by a fabricated bit0x80. Its body is18,794 bytes including alignment through5b4484, with nested maintenance60cfde and several separate cadences. Exact bytes are supplied for follow-on static recovery.

## Evidence

Fixed ELF SHA256: ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. EVIDENCE.json has PT_LOAD file offsets, address ranges, complete raw hex and hashes. asm/*.asm records every disassembled address and raw bytes, with misleading nearest-export names removed. extract_static.py reads the ELF as data only, invokes objdump only, verifies all disassembled bytes against PT_LOAD data, and checks nine key instruction anchors. VALIDATION.json distinguishes these checks from behavioral testing, which did not occur.

Representative anchors:
- 5aa0ce: 89 90 e8 18 00 00, store observed global frame to root+18e8.
- 5aa8cf: 0f 85 df 05 00 00, nonzero flags1448&200 returns through5aaeb4.
- 5aa968: 89 90 b0 18 00 00, incremented counter store.
- 58b3c0: 0f 97 c0, unsigned strict-greater timer predicate.
- 58b432: 89 10, due timer writes global frame to root+ef8.
- 5aaa6a: e8 5d 49 00 00, dispatcher5af3cc.
- 5aaad8: ff d0, post-dispatch selected action callback.
- 5aaaf4: e8 21 50 00 00, maintenance5afb1a after action.
- 6ce992: e8 fd b6 ed ff, region primary-list call to heartbeat5aa094.

## 1. Existing entry and deduplication

At5aa0a8 read root+18e8, compare its32 bits with global+1c read5aa0b5. Equality returns without any stamp/kind/index/body writes. Inequality re-reads global+1c at5aa0c7 and stores it5aa0ce **before** testing kind or index. Source uses equality, not increasing-frame comparison and not elapsed milliseconds.

Next: kind11 returns; kind4 and14 take distinct bodies; ordinary kind reaches signed index+0c check5aa8b8, where index<=0 returns. The existing held-root entry correctly preserves this stamp even when it stops UnsupportedPositiveIndexBody at5aa8be. A continuation must consume that reached boundary on the same root and same invocation; re-entering5aa094 would see the stamp and suppress itself. A same-frame call after a partial unsupported prefix cannot replay it.

AcceptedCoreFrame is a NEW host acceptance handoff. Its existing positive long frame requires an explicit checked/admitted mapping to source32-bit frame. Do not silently truncate unbounded host counters, reset the source stamp, or create another per-root dedup stamp in the walk owner. Stable snapshot substitution for repeated global reads is already a declared NEW serialized adaptation.

## 2. Exact finite prefix from5aa8be

All fields must be current authoritative observations. Unknown is unsupported, not zero.

1. Read flags1448 at5aa8c2. If mask200 nonzero, source returns at5aaec4; no command, counter or action.
2. Read flags1448 again5aa8d9. If10000000 nonzero: action==5 returns; otherwise calls action installer5aaec6 with5, zeros CurrentCommand operands1..5 at12f4..1304, and returns. This special branch is outside ordinary idle/walk; do not fall through.
3. At5aa95b..5aa968 increment signed counter18b0 with low32 native wrapping. This happens before HP and AI tests.
4. Read A[2] through pure direct getter4d483a at5aa980. For signed A[2]>0, branch directly5aaa37. For<=0, source computes a clamped percentage from1248*100/(1808+1), reads signed byte95, and calls admission5aca52(command8,...) before continuing. This is an unsupported death/admission branch, not a source early return and not permission to continue ordinary alive processing. Preserve committed stamp/counter if using partial execution. Division edge cases belong to that unrecovered domain.
5. Read flags138&2 using5d6ebe at5aaa43. Nonzero genuinely skips58b392. Zero calls58b392(root+ef8) at5aaa5e; its return value is ignored.
6. At5aaa6a invoke5af3cc once. No queue-draining loop and no return-based gate for the following callback.
7. Load callback pair148/150 **after** dispatcher at5aaa73 onward. Null first word skips callback. Native nonnull member-pointer form supports virtual and adjusted-this variants; finite action0/1 supports only known ordinary nonvirtual pair with adjustment0. Call occurs5aaad8. The actual idle/walk dispatcher/action contracts own these semantics, including the same-frame stop and command-discard cases.
8. Arrive5aaada. This is post-callback-tail entry, **not heartbeat return**.

Only three direct pre-dispatch callees occur on positive-HP ordinary path: pure attribute getter4d483a, pure flags getter5d6ebe, and conditional timer58b392. No other unknown pre-command call is hidden on this path.

## 3. Finite58b392 timer closure

4d4a8a at4d4a92..4d4a9d ignores its receiver and returns global+1c directly. It is logical frame, not wall-clock.

58b392 receives context=root+ef8:
- Read frame through4d4a8a; read context+0 (=root ef8) and+1c (=root f14).
- Compute unsigned32 difference frame−ef8 with wrapping, compare unsigned strictly greater than f14 (58b3be/58b3c0).
- If not due, return0. No callback-pointer read and no stamp write.
- If due, read context+a8 (=root fa0). Null skips directly58b41d. Otherwise read context+b8 (=root fb0). Null also skips. If both nonnull, load callback object's vtable+10 and call it with callback object and owner pointer: this leaf is unresolved, stop58b41b rather than assume no effects.
- After skipped or completed callback, re-read global frame via4d4a8a at58b427 and write context+0 at58b432. Return1. Do not omit this store on a due null-callback visit.

Known-null fa0 means fb0 is not even read in this branch. Fresh constructor plan establishes ef8=0 at58b054, f14=0 at58b0a0, fa0=null at58b129 (also reset58b20c), and fb0=self at58b23e. Fresh first accepted nonzero frame is therefore due and stamps ef8, despite no virtual callback. Future successive frames with period0 repeat that real stamp update. Do not add flag2 or set the timer to a huge period to avoid it.

These constructor facts do not by themselves establish a living, registered player: source fresh root has index0, flags138=0, kind0, action pair null, attributes not a player template. The host must retain proven later producers/observations for positive index, player identity, HP, action pair and walk state. Source construction is evidence only for fields not since overwritten.

## 4. Stale/removed subjects and region ordering

Primary-list caller6ce6a4 caches next node using4f230c at6ce6f3 **before** current lookup/update. It reads node+18 index and pool lookup4bb42e at6ce71c. Lookup is bounds check0<=index<poolCount then direct pointer slot; it has no generation/source-ID comparison. The caller immediately dereferences through4b9eee with no null test. Do not describe a hypothetical null/stale pointer as a native graceful skip.

For non-player (flags138&200 clear), expiry1840!=-1 and signed expiry<global frame selects removal at6ce76a. Equality is not expired. Removal calls5cf376, potentially kind-specific work, then4ca324(index,1), and jumps6ce99b: neither sample nor5aa094 occurs, so no NPC stamp write. Player roots bypass this expiry test. The held-root heartbeat itself does not inspect expiry or re-resolve a pool slot before dispatch.

Nonexpired primary subject: optional region-cursor sample64a1ae at6ce986 precedes heartbeat6ce992. Then advance cached next node. Sampling can occur again on a repeated semantic region visit even when NPC heartbeat dedups its action. Do not broad-dedup the sampler or move sampling after movement.

For managed authority, require live ownership, matching slot/root/source identity, valid stable region membership and serialized disposal before entering the held-root operation. A stale authority ticket/removed registration must fail NEW owner validation without mutating gameplay. This safety guard is a declared NEW lifecycle adaptation, not an invented native stale-ID branch. A standalone Hero loop is NEW scheduling and cannot coexist with the same root's region callback. Prefer binding existing matching region onNpcUpdate to one authoritative root.

## 5. Exact outer tail and unresolved leaves

After action callback:
1. Read flags1448&80 (5aaade..5aaaeb). If clear call5afb1a at5aaaf4; if set source skips it. Fresh reset writes flags1448=0 at5a9a15, so fresh ordinary state **does not qualify for this skip**.
2. Test player flag138&200 via4b9eee. If player, resolve player by13c/4d4f3c; if nonnull player flag40000 is set, return after maintenance. Otherwise call6b4afe(root+14d8) at5aab75. A null player is not a reason to omit that native call.
3. If flags1448&1000, call5c3696. When it returns0, clear words18b8/18b6 and clear bit1000 through5a9398 (which has its own dependencies). Known fresh flags0 legitimately prunes this branch.
4. If flags1448&400000, perform timed/map branch5aabf7..5aacf3, including possible6401f0 and5a9398 calls. Fresh flags0 legitimately prunes it.
5. Always read A[c1], call5d0d24 at5aad14, and call writer60abe0 to set/clear c1 bit4000. This is not prunable merely because c1 is already0. For nonplayer,5d0d24 returns0 from5d0d45; for player it calls5ffbe0 and, when nonnull, region cell reader6cf6ca and compares six magic values. Unknown location/trigger data cannot become no trigger. Even known-zero unchanged c1 needs the writer's slot-c1 branch characterized.
6. If signed root1920>0 call5ce470. Fresh reset writes1920=0 at5a9fe4, legitimately pruning this branch while unchanged.
7. Kind!=7 returns. Kind7 has additional owner/source-ID/timer/player callback branch throughb2f7ac, unsupported first.

6b4afe further resolves embedded context's first word through pool lookup. If valid player it queries actual player and4dcef4 before examining context+2d8. A known-zero context+2d8 skips its64-slot skill scan, but does not erase preceding lookups/gates. Full bytes are supplied in player-skill-tail; do not claim this leaf is closed merely because no active skills are expected.

## 6. Regeneration and maintenance recovery boundary

Idle callback0 is separately closed by IDLE_CONTINUATION_CONTRACT.md at /tmp/jianxia-gs-idle-continuation-contract-20261014. Its182 callback cycle is not heartbeat maintenance. Incorporate that contract; do not substitute PassiveRegeneration1228 or freeze idle counter at181.

5afb1a..5b4482 is post-callback maintenance, not a single HP helper:
- frame&7==0 calls60cfde(A) at5afb52. Known non-due frames can skip **this call only**. Indefinitely running source frames will reach multiples8.
- Positive signed short138c enters skill lookup/virtual/period branch; fresh zero138c can prune it.
- Container atroot+a50 is queried via5d7f3c; a truly established empty container can prune its scan, but the emptiness getter and container producer need proof.
- Later attribute/list branches, player relation, and multiple independent cadences still execute.
- frame%9==0 at5b041a..5b0445 gates one restoration section. Nonzero remainder jumps5b1df5, **not return**.
-5b1df5 reads A[3d] and computes signed period trunc(wrap(18*(100−A[3d]))/100). Period0 or divisible frame enters another large branch; otherwise jumps5b3f31, again **not return**.
-5b3f31 onward has more frame/attribute gates through final return5b4482.

60cfde..60d975 is an attribute-container maintenance routine. Its entry constructs local helper objects616f54/616f6a, then traverses list at attribute-context+a98 (=root+c58) via4f23a8. An empty initialized list is promising for finite closure, but the local helper construction, subsequent tail/list operations, cleanup and actual list producer still need characterization. This report supplies complete bytes, not a false no-op implementation.

No indefinitely closed full-heartbeat ordinary profile has been established here. Restricting test frames to1..7, requiring frame%9!=0 forever, or setting flags80 is not a valid ordinary fresh closure. A future small no-effects profile may be possible with real initialized empty containers and known source attributes, but must execute its actual due scalar writers and refreshes.

## 7. Bounded implementation plan and tests

Implement only an explicitly named finite pre-command continuation first. Share existing root, source stamp, timer fields, counter18b0, attributes, FIFO and WalkState authority. Return a single-use owner-issued reached-command token carrying the invocation/frame/root binding; caller-supplied bool or fresh fake CommandBoundaryEvidence cannot establish that the prefix ran. Consume token at dispatch once. Prefix result must distinguish source-return, unsupported-with-prefix, reached-command and post-action-tail-pending.

Either extend held-root current-field ownership to these writes or make its view and WalkState the same owner-backed state. Never copy the stamp into a parallel heartbeat actor while walking mutates another root. If whole-prefix preflight is chosen to avoid partial mutations, label it NEW policy and preserve source early-return read sets. Existing source-ordered entry already stamps before later unsupported fields; don't silently change frozen behavior.

Compose dispatch/action only after reached-command; after action report TailPending5aaada or the first unresolved tail leaf. This is useful command-boundary integration, not full NPC tick. Full live gameplay acceptance requires independently recovered tail closure plus original source tick path; do not add an elapsed-time scheduler.

Tests to add (not run here): same-frame equality suppresses all body reads; changed frame stamps before invalid kind/index; source flag200 return; special10000000 branch unsupported;18b0 wrapping; dead A2 commits only justified prefix; flags138 bit2 skips timer; timer equality not due; uint32 wrap difference; null fa0 due writes stamp; nonnull virtual callback unsupported without stamp; dispatcher exactly once; callback post-dispatch pair; empty FIFO still callback; no duplicate action on second region visit while sampling repeats; expired nonplayer no heartbeat stamp; player expiry bypass; disposed/stale authority NEW rejection; idle cycle182; tail flag80 skip only when genuinely supplied; flags0 demands maintenance; frames8/9/18 exercise distinct maintenance gates rather than fake success.
