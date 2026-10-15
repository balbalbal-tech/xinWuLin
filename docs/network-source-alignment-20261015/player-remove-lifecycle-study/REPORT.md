# Ordinary Player removal producer chain

2026-10-15. Static GS evidence only; no production changes, SDK, original binary execution, or AOI policy changes.

## Result

Ordinary Player receiver unlink is not a per-observer object deletion producer. Actual Player destruction has separate callers in logout/timeout processing, save-wait shutdown processing, and transfer permission handling. These converge on Player release 4ca520, which detaches that Player's receiver first and only later calls NPC release 4ca324 with a saved notification flag. This supports explicit departure, not ordinary distance/Region exit. The missing same-version PC client remains necessary to establish how previously materialized remote objects expire after ordinary Region movement.

## New caller evidence

- 67bc62 validates Player index 1..1799, then 67bc90 calls 4ca520 on global+28. Whole-text direct callers are 454e5c and 45511d in complete function 4548a4, plus 4554ff and 455893 in complete function 4551da.
- 4548a4 processes account/player departure work. Raw ELF strings used in the function explicitly identify LOGIN/OUT, account-offline response, offlinelive kickout/timeout, role logout, and role-data/login timeout. The normal departure branch calls core command 0x37 at454e26, 67cd82 at454e41, then release at454e5c. Another timeout branch invokes command0x37 at455102 then release45511d. These strings classify the enclosing producer; they do not establish every branch's higher-level cause independently.
- 4551da includes separate raw strings “Save offlinelive player wait result timeout.” and “Save player wait result timeout.” It invokes release at4554ff/455893 after its wait/processing paths. This is not a routine Region tick or an observer-specific leave list.
- 67beb4 is a second validated-index shell route to 4ccf34. Its direct callers are45e9f2 and46f762. 4ccf34 resolves the actual Player, requires Player+2FC>=0 and Player flag0x10 set, calls4e3a32(player,1), then4ca520; returns1 only on this path.
- 46f762 belongs to a transfer-permission receive path, corroborated by the immediately preceding exact ELF log “[Transfer] [Recv Permit] [acc:%s role:%s] [bPermit:%d, gsIP:%d, port:%d]”. The full enclosing FDE was preserved in the original analysis; it is not among this archive's selected assembly listings. We do not rename arbitrary nearby functions based on nearest exported symbols.
- 45e9f2 is selected by byte input+28!=0; the alternative45ea0b calls67521e with a stored discriminator. This is consistent with the independently proved Player/observer distinction in67521e; the entire upstream transport lifecycle is not reconstructed here.
- The third direct caller of4ca520 is4ca286 in bulk cleanup4ca26c, already proved in the PiP lifecycle study.

## Precise receiver and deletion order

4ca520 obtains Player and linked NPC, saves Player flag0x2000 at4ca613, then performs cleanup including4dcef4. It invokes6ddb00 at4ca679 before remaining Player teardown, reset4db5de, Player pool release4d5136, and final4ca7df→4ca324 using saved NPC index and flag. The departing Player's receiver therefore has already been detached when this explicit NPC removal is broadcast to the old neighborhood. This order is different from a simple “broadcast to everyone, then detach” recipe.

4ca324's existing evidence remains: valid old world/Region AND notify!=0 gates the 9-byte0x29 old-location broadcast, object unlink and occupancy cleanup. Only opcode+ID first5 bytes are explicitly initialized. Later ID erasure/reset/pool release occurs outside that notify block. Do not reduce notify0 to suppression of emission alone, invent the remaining4 bytes, or equate all0x29 events to pool destruction.

Fresh complete receiver helper closure:
- 6ddb00 validates Region, calls6d0ee4(currentRegion,player), applies5d6e60 to current and each non--1 neighbor, and optionally updates world+ABC.
- 6d0ee4 validates Player, reads player+5F64 count, unlinks player+5F48 via4f2344 when positive, decrements node+1C via6d85ac. Both helpers are direct data operations, no sender/callback.
- 5d6e60 decrements Region+1F80 when greater than18; otherwise emits a diagnostic. No packet producer or object enumeration is hidden in these helpers.
Thus this closure cannot synthesize object remove messages merely because receiver membership changed. Prior ordinary6dd502 movement calls this same detach then attach. The source entity's explicit release notification is separate.

## Excluded false lead and boundary

The direct4e28f7→4ca324 call does not release the Player's normal NPC unconditionally:4e2856 reads Player+6880/index and+6884/ID, verifies both positive and actual NPC ID matches, releases that linked NPC, then clears48h bytes at Player+6880. Without a recovered field meaning it must not be labeled ordinary Player logout or generic visibility deletion.

No new ordinary Region-crossing remove producer was found in this targeted caller closure. Previously proved explicit relocation6401f0/cross-world6406da and special corpse/latent state0x29 remain distinct. Previously proved6495A0 request-only full detail and64A6A0 relationship flag modifier are not reinterpreted here.

Stopping boundary: PC unknown-minimal-sample request/refresh and object retirement consumer semantics are unavailable. Mobile83 alone cannot supply those rules. Current explicit finite Host departure mapping may remain a documented NEW bridge; no distance AOI, known-set diff, TTL, or empty observer is justified by this evidence.

## Evidence

GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. GS_FUNCTIONS.json contains14 complete FDEs /7961 bytes checked against original PT_LOAD bytes; The original analysis used a static extraction check. Only selected full-function assembly listings are included in this archive. SOURCE_STRINGS.json retains original addresses and values. Prior release body and relocation evidence are in gs-visibility-producer-source-study/NOTE.md and map-transition-isolation-study/REPORT.md, not presented as newly discovered work.

## Addendum: flag0x2000 versus mobile known creation

4d49b8 reads Player+8720C and returns `(field & mask)!=0`. 4dcea8 sets or clears mask in that same field according to its third argument. A bounded whole-text direct-call/immediate-mask scan found exactly two setter calls containing bit0x2000, both with third argument1:
- 67467a in Ready6745d6 sets0x2000 BEFORE object Region insertion6746c8, occupancy67473e and receiver attach67477c. Hence it cannot certify that any remote peer has already received a full create packet, or even that those later source operations have completed.
- 4dc020 in4dbfcc sets it again after4e2548 and event3 callback8014f6. The only direct caller of4dbfcc is674886 in the same Ready function.
No exact-bit clear call was found in this scan; this does not exclude indirect writes or aliases. Whole-field initialization/reset writes at4d94ac,4d975c,4d97d5,4db900,4db979 are zero (prior player-counter-lifecycle-study/source/player-init-reset.asm). Player release saved the bit before its reset, so final NPC notification uses the captured old value. This is a Player world-lifecycle flag, not a receiver-indexed knowledge table. The source operation order establishes this distinction without requiring a guessed official enum name.

The inspected Host TwoPlayers version is pinned to main318523d69, previously updated in e34197df. Inspected exact final file player-notification-flags-next/overlay/server-business/Online/BusinessServer.MobileTwoPlayers.cs SHA256 a234c149a8b7ca6e0bc3a9c52caf132ef6be4d932564388639b7d2cd3b4934a7. Compared to the prior verified Host snapshot, its only change passes HeldRootFlagsAt138 to command receiver qualification; creation/departure logic is unchanged.

Host SendRemotePlayerCreate records recipient.KnownPlayers only after SendMobile(82) returns. This means accepted local publication, not a network/client ACK. PublishRemotePlayerDeparture requires exact known source-selection identity, excludes self, removes that identity and emits83 for the known Hero. Deferred departures capture recipient+scope and revalidate current scope/readiness before publication. Same-GUID replacement therefore retires the prior creation without treating an unrelated replacement as known. Neither path uses source flag0x2000 to claim per-recipient knowledge.

The explicit difference is already the finite mobile bridge: GS release is source-flag-gated old-neighborhood broadcast with its normal shared recipient budget, whereas mobile departure is addressed to the current recipient's actual finite creation record. Replacing that known filter with source0x2000 would send unknown/self-inappropriate removals and would not recover PC visibility rules. No concrete enabled-path regression requiring a production change was established. No implementation or test was started.

Final evidence count after this addendum:18 complete FDEs /9966 original bytes. FLAG2000_SETTER_CANDIDATES.json retains the bounded direct-setter mask scan; original field reset evidence is reused, not represented as freshly verified entire constructor bodies.

## Archive evidence selection

GS_FUNCTIONS.json records the historical full analysis inventory. This archive includes only the selected assembly files listed in ../INDEX.md, not every FDE named by that inventory or every referenced study. Historical byte verification is not a new verification run of the entire original binary.
