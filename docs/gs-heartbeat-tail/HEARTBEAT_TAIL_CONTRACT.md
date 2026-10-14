# Finite ordinary heartbeat outer tail

Static-only analysis, 2026-10-14. Original GS was never executed, loaded or emulated. No SDK, Git, or Library operations. Fixed ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. EVIDENCE.json and asm contain exact file offsets, bytes and SHA256 for 23 independently byte-verified ranges. This closes the outer continuation conditionally on the separately recovered maintenance call, not the whole heartbeat or full construction/readiness.

## Result and important correction

Both legitimate nonplayer and live-player finite profiles can reach 5aaec4 without artificial flags80 or frame exclusions. They must carry authoritative post-maintenance fields and a real initialized attribute-owner link. Even unchanged A[c1] is written at60acee and owner/player synchronization executes afterward. A raw newly allocated/freshly constructed root alone does NOT qualify: attribute owner A+a90=root+c50 is null after constructor606539;5ffb94 does not null-check its receiver. A valid owner producer exists:5a987e calls606d74(A,root), whose606d8c writes the link. Treat completing that producer or a verified live observation as prerequisite, not permission to silently seed the link.

## 1. Source order and boundary

Entry5aaada is reached only after command dispatch and its selected callback on the same root/invocation. Read current flags1448&80; clear calls5afb1a at5aaaf4. Ordinary profiles keep this clear and REQUIRE a maintenance-completed continuation before5aaaf9. No fake flag80 skip. Other worker owns maintenance semantics and proof it preserves/updates these fields.

At5aaaf9 call4b9eee, pure root138&200. Nonplayer skips entire player section to5aab7a. Player reads13c through4b9f08, resolves global+12a9e0 player pool via4d4f3c. Pool function accepts signed index>=0 and index<count(+8), returns qword slot at poolBase+8*index; otherwise null. For nonnull player,4d49b8 reads player8720c&40000, normalizes bool. True returns immediately through5aaeba, with NO skill, flag branches, c1 write,1920 or kind read. Ordinary live-player profile uses known clear40000. Null player does not skip6b4afe.

After player section,4d48e2 tests root1448 mask1000, then400000. Both pure normalized mask getters. Known zero from reset5a9a15 can prune only if still current after later initialization/action/maintenance. Unknown is not zero. Nonzero1000 or400000 is outside this finite profile; exact original bytes retained. Do not call5c3696,5a9398 or6401f0 as guessed no-ops.

Then mandatory c1 update, then signed1920>0 test; reset5a9fe4 supplies zero if retained. Known<=0 skips5ce470. Finally kind(root15c)!=7 returns at5aaec4. Kind7 excluded, never reinterpret its owner/timer branch as idle.

## 2. Player skill tail6b4afe, empty but valid

Context C=root+14d8. Read C[0] and resolve NPC global+12a9e8 pool via4bb42e, same signed bounds/slot pattern. Known null result returns; unknown lookup cannot be assumed null. Ordinary valid-player profile requires the real held root's slot resolve to that root. This NEW ownership validation is stricter than native, which has no generation or source-ID comparison.

For resolved NPC N,4b9eee reads N138&200. If player:5ffb94 repeats flag test then resolves player by N13c through4d4f3c; null returns immediately. If nonnull,4dcef4 reads player+c DWORD. Zero returns immediately; nonzero continues. This is a nonzero test, NOT signed positive. Ordinary valid-player profile uses actual linked player and a known nonzero+c, rather than exploiting invalid identity or inactive player to erase skill work.

Only after those reads does6b4b8c read C+2d8 (root17b0). Zero returns with no skill-array reads or writes. Constructor6b2b72 writes zero; existing NpcChild14d8 represents this exact fact. C[0] is not set by that child constructor; index setup5ae3ee writes it at5ae435 along with root+c and108. Existing Recovered_NpcIndexSetup.cs matches these source stores. Pool registration must independently make that index resolve to the same root. Nonzero C+2d8 enters64 slots and is outside the empty finite profile.

## 3. Trigger predicate5d0d24

Source first reads A[c1] at5aad05, saving its32 bits locally. Then5d0d24 re-tests root player flag. Nonplayer returns0 without any map/location access. Player calls5ffbe0:
- signed root74<0 OR root7c<0 returns null, giving trigger0;
- otherwise region address is worldArray[root74*0xc70].pointer18 + root7c*0x1f88. No native upper bound or null guard. Managed valid-region authority must establish backing and ownership; do not use an invalid location for an ordinary in-world player profile.

For valid region,6cf6ca reads coordinates root80=x and84=y. Signed x outside0..15 or y outside0..31 returns0; valid coordinates read region+970+4*(32*x+y). This is X-major stride32, not reversed. Region constructor6cdd6c zeroes all0x800 bytes at970, matching existing RegionConstruction. Retained fresh data is one legitimate zero producer, but loaded/current map data supersedes it. Cell0 is not a generic assumption.

Exact mapping: a18ead86=>1;6cd626ff=>2;6ead2f84=>3;6864d509=>4;6a33da9e=>5;678ac023=>6; everything else=>0. Outer tail uses only nonzero: newC1=oldC1|4000 for any match, else oldC1&ffffbfff. Preserve every other bit, including8. Any known cell value is supported, including trigger cells; no requirement to fake zero.

## 4. Mandatory writer60abe0(A,c1,newC1,0)

Mode0 jumps60ace1;60acee writes A[c1] unconditionally BEFORE subsequent reads. No equality gate. At60acf7 special slotc1 branch:
1. Read A+a90 owner pointer (root+c50); call5ffb94(owner). This dereferences owner even for nonplayer. Owner must be real live NPC, and finite profile requires same-root link.
2.5ffb94 checks owner138&200; nonplayer returns null, writer returns60b250. Thus nonplayer still performs the scalar write and owner flag read.
3. Player resolves actual player as above. Known null returns writer (but ordinary player profile requires valid identity).
4. Read current A+304 (=A[c1]) bit8. Call4e48fc(player,2,bit8?1:0).
5.4e48fc mask2 bypasses special mask20 branch.4e4a02 reads player8721c&2 and returns normalized0/1. If equal requested bool, helper returns; no write/send. This legitimate synchronized profile supports A[c1] bit8 either0 or1.
6. If unequal: set/clear player8721c bit2, then650160(globalService+2950,player2fc,newFlags). This constructs EXACT6-byte packet [32,1c,flags LE32]; checks global+130b20 callback; null returns, nonnull invokes callback(player2fc,packet,6). This alternative is fully characterized until callback; callback implementation/transport is NOT closed here. Do not lose preceding c1/player flag writes if stopping at that boundary. Ordinary live profile does not fabricate null callback; prefer proven synchronized state or separately recovered sender.

Because outer trigger update changes only4000, it preserves c1 bit8. Once actual synchronization is established and no other actor changes bit8/player flag, repeated outer visits retain the equal path. That is a real invariant, not suppressing c1 writes. Maintenance must supply its actual final c1 and player flag effects before claiming the invariant.

## 5. Finite profiles and required producers

Common: valid held root, reached5aaada once; maintenance completed with actual flag80 clear; post-maintenance flags1448 masks1000 and400000 clear; authoritative A[c1]; attribute owner points to same root; signed1920<=0; kind!=7. Reset producers: flags1448=0 at5a9a15,1920=0 at5a9fe4. Later changes must be accounted for. No new dedup, no re-entry5aa094, no elapsed-time scheduling.

Nonplayer: current138&200 clear; then no skill/player pool/map/cell reads. Execute c1&~4000 store and owner flag getter; return. Kind0, positive admitted index, real live region registration and positiveHP can coexist with this finite outer profile, but establishing whole ordinary NPC setup belongs to caller/other contracts.

Player: current138&200 set;13c resolves real live player; player8720c&40000 clear;14d8 index resolves same NPC; actual player+c nonzero;17b0=0 from child initialization, still current; real valid map/region/cell authority (or genuine source null region branch, separately labeled); player8721c bit2 synchronized with A[c1] bit8; common fields above. This supports every accepted source frame, not just pre-cadence frames. It is a conditional full outer-tail closure, not proof maintenance admits all such frames.

Unresolved producers that MUST NOT be invented: native player flag registration/root13c linkage, player+c live-state admission, player8720c/8721c current state and pool membership. Relevant observed source accessors are proved; construction alone is not live-player evidence. A+a90 binding producer606d74 is fully captured but entire producer transitive closure is not asserted: it also zeroes arrays and calls616e26 twice andb1723c. Do not take only its pointer store and label the whole original initialization complete. Current owned observation is a legitimate contract input; fake arbitrary caller booleans are not.

## 6. Implementation and test requirements

A continuation token must originate from the real action boundary and compose maintenance completion on the same root/frame. Execute repeated getters in source order or explicitly label a serialized stable-state observation adaptation. Finite admission/preflight is NEW policy if performed before source mutations. Reading only required fields preserves branch read sets: nonplayer must not require player/map/skill data; early player40000 return must not require c1 or flags later.

Essential tests for a future implementation (not run here): unchangedc1 still trace60acee plus owner lookup; nonplayer clears4000 without map reads; each of six trigger IDs sets4000 and preserves8; ordinary cell clears4000; x-major grid corners and out-of-range source returns; valid empty player skill visits pool and active getter before count; player+c negative nonzero proceeds; count unknown unsupported not zero; player8720c40000 early return skips c1; synchronized flags skip sender; changed flags preserve write order then callback boundary; missing owner fails closed rather than treating null as nonplayer; fresh fields changed by maintenance are reread; signed1920; kind7 exclusion. Native unsafe null/bounds cases are not graceful skips. All mandatory writes remain on every supported repeated visit.
