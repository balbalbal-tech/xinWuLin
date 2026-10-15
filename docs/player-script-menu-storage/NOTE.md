# Actual Player menu storage construction and pool reuse

This batch admits a finite original menu-storage region on the real owned Player slot. Existing ReadPlayer8/16/32/64 and positive Player backing reads now consume that same storage through the current lifetime lease. It does not enable a positive-Player VM, Say, callback execution, a script setter or a menu mutation API.

## Source closure

Original static ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Complete verified ranges/hashes are retained in GS_FUNCTIONS.json.

M=P+875A8. Player constructor4D92D8 calls4F367A:4F2B54 zeroes the current0x2588-byte record;4F4378 constructs three more0x2588-byte records and writes cursor0 atM+9620. These establish exactly M+0..9623. PaddingM+9624..27 is not established and remains unreadable. Later4D9B65→A6FF56 writes the actual Player owner QWORD atM+9628 (P+90BD0). Current scriptID is the first DWORD, current count the next; the saved-record layout is unchanged.

Pool allocation4CB372 calls4DACD6 even for an initially allocated object. Its4DB301→A6FF2C clears only M+2588 for0x709C bytes: saved records and cursor. It preserves the entire current record and the owner pointer. Construction and this admission reset must not be combined into whole-structure clearing.

## Real managed lifetime integration

OwnedPlayerSlot constructs this finite storage once, with its own existing Address. That is the project's current opaque logical-address model for the actual allocated slot, not an assertion that managed objects expose native GS addresses. Each successful new Claim runs only the evidenced saved-record reset, including the first Claim after construction. Release revokes the wrapper and clears the unrelated general backing, while retaining this same-slot menu storage for the next allocation.

The general NewOwnedPlayerData backing previously clears all bytes on Release/Claim. Therefore the menu region has one dedicated persistent owner; live Player.Read obtains its menu bytes directly from it. The underlying cleared general byte buffer is not treated as a second authoritative menu copy. Known-byte markings track the admitted region and owner QWORD; the four padding bytes stay unknown. The existing lease check precedes every read, so a retained old wrapper cannot read the next occupant's state. Existing same-slot cross-map wrapper replacement shares the slot and does not call Claim or this reset.

There is no full-record snapshot/restore around script execution. Future Say/VM work must preserve real issued-menu effects and retain the separately recovered normal-return versus exception behavior of4B170C. This batch supplies no such execution capability and does not depend on Tag2 or the unpublished NPC-script-root binding batch.

## Verification

Official modified-file preimages are fixed main0b11999dbdffa62e3bfc7e692d5e95dbc2be1360. The two new production partials plus the two modified files are verified against the actual core build inputs. Test-only reflection injects sentinels into the finite storage to distinguish current-record preservation from saved-record clearing; no production arbitrary-memory mutation endpoint is added. Runtime checks cover source initialization, owner width/address, unknown padding and adjacent byte rejection, same-slot reuse, second-Player isolation and stale-wrapper rejection.

Core driver26800 naturally exited0 with Debug0 warnings/0 errors and19 actual Player construction/reuse/revoked-read checks. All four production postimages equal the compiled input bytes. No Host/Godot or positive-Player script-execution test is claimed. The build used isolated source/home/tmp/output, single MSBuild node and disabled compiler sharing.
