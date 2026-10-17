# Original item record63: selected fields and instance reconstruction

This is a pure source-recovery batch layered on the validated EquipmentAttackSource8 snapshot. The exact dependency hash is in SOURCE_PINS.json. It adds no host/client/profile/capability or current-save mutation. No original GS code is executed.

## Proven original record fields

The ordinary genre0 item path writes a63-byte record. Byte0 is0x3f. Known identity fields are signed-byte genre at+01, signed-byte detail at+06 and signed16 particular at+08. These signed interpretations are the original reader's movsx operations, not inferred from appearance item names.

The selected instance fields are:
- max durability: unsigned16 little-endian +16, runtime item+8a
- current durability: unsigned16 little-endian +18, runtime item+96
- native creation time: uint32 little-endian +1a, runtime item+628
- item seed: uint32 little-endian +26, runtime item+570

These are HEX offsets. Neither physical item pair+7c nor magic pair+80 is written directly by the ordinary weapon record writer. They are regenerated from the template using the saved seed and creation time.

## Actual save/load chain

The pinned51f644 references original `[CheckCRC] UpdateDBPlayerInfo` logging and builds the player blob. It calls523faa to enumerate actual inventory indexes, resolve items through4f3e80, and serialize through9c9528→9c9a28→9c95dc. Common9c95dc writes record size/tuple/seed/time. Ordinary details0..14 take9c9b90, which writes the durability words. 523faa adds inventory position bytes, count and the item-segment offset in the player header. It advances the current format by63 bytes per record.

The reverse player load chain is674478→51ed2c→520d7e→9ca790. Original strings explicitly identify PlayerDB load / PlayerDbLoading / PlayerItem load. 520d7e has a separate old version<=4 path using41-byte records; the pure API does not implement that legacy format.

9ca790 first creates a temporary item, then genre0 dispatches9cb250→9cadce. Common9cadce installs the SAVED creation time and seed, and9cb34a restores saved durability for the selected ordinary path. 9ca790 next calls7788f8 with clone flag0. The new actual instance receives saved creation time and seed BEFORE its77c27e quality rebuild. At778e70..778e95 the ordinary path restores the saved max/current durability words AFTER rebuilding. Therefore a temporary current-time allocation cannot replace the saved quality version, and a saved reduced maximum durability is not replaced by template durability in the final instance.

All original predicates selecting the ordinary branch are pinned, including the excluded genre2/detail20, detail113..117,119..121,107/112 and122 paths. None is guessed into this API.

## Managed scope and NEW boundaries

`OriginalItemRecord63.Decode` accepts exactly63 bytes with size marker63, then restricts to genre0/detail0..14 and positive signed16 particular. These length/domain rejections are NEW safety admission; they are not a claim that every native corrupted record was rejected.

`Encode` returns a detached byte-identical copy. `WithInstanceFields` rewrites only the four proven fields and preserves every other byte. The API never creates unknown flags/location/extensions from zero or name lookup; those bytes remain explicitly opaque. Input and output buffers cannot mutate the captured record. The source copies ushort durability as-is, including current>maximum; this module does not invent a clamp.

`Reconstruct` requires exact template genre/detail/particular identity. It reuses the validated EquipmentAttackSource module with saved seed/time, keeps template durability for the rebuild's discarded draw, then returns saved durability in the final instance projection. Seed0 and time0 are explicit saved values; there is no GUID-derived seed, current clock fallback or implicit RNG. This method models the final pair/instance projection only. Temporary native allocation/global RNG side effects, unrelated item attributes, actual inventory ownership, active-requirement production and full player-blob CRC are outside scope.

The record fixtures are synthetic byte witnesses assembled at the pinned offsets, with fixed arithmetic expectations from the prior source batch. They are not captured original save files. Unknown fixture bytes exercise roundtrip preservation, not whole-item validity.

## Persistence boundary

The source chain now proves selected item fields through original player-blob serialization, reading and final-instance reconstruction. It does not recover the database transport/commit/ack owner, transaction semantics, every record field, all historical formats or a complete legacy import path. No claim that an original database has been written/read in this environment is made.

The existing mobile appearance-only save remains untouched. See INSTANCE_PERSISTENCE_PROPOSAL.md for the proposed separate, default-off current-host instance policy. Damage remains unchanged until a complete authoritative base-Attack producer is closed and separately integrated.

## Validation status

On 2026-10-17, the exact integrated candidate completed its first focused managed build with 0 warnings / 0 errors and natural exit 0. The focused executable then completed 157 checks with natural exit 0. Before compilation, all 9 candidate leaves and both EquipmentAttackSource project/source dependency hashes were checked against the pinned candidate. There were no failed attempts, source fixes or retries.

The checks cover 5 synthetic record witnesses, exact signed identity and little-endian instance fields, all63-byte roundtrips, detached buffers, opaque-byte preservation, original time-boundary quality branches, original local RNG ordering, saved durability restored after template reconstruction, deterministic cold reconstruction and bounded invalid-input rejection. All 19 embedded static native function byte ranges were SHA-256 checked. Synthetic records are not original database captures.

Logs: `equipment-item-record-source-focused-build-first.log` and `equipment-item-record-source-focused-first.log` in integration validation. The receipt preserves their exact hashes and the validated input hashes. No Host/Godot, TCP, original-native or visual test was run for this batch. Database commit/ack recovery and online integration remain false.
