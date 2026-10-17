# Bounded mobile weapon-supply catalog, version 1

NEW optional capability `--mobile-weapon-supply true`, default false. It requires
the published IronSpear capability and its existing equipment/practice/starter
parents. The existing supplier, contact proof, one pending client fence and
2930–2934 opcode family are extended, rather than duplicated per weapon.

## Fixed identity and compatibility

Ordinal1 is permanently reserved for original 竹木弓, GS(0,4,108), mobile1008.
The original model4237, handType1 left socket and male stand/walk/run are closed
by the separate `docs/mobile-bow-appearance/SOURCE_PINS.json` batch. No combat
attributes, arrow logic or weapon-specific damage/range is introduced here.
The published six-item type array, stride and GUIDs are unchanged. The existing
MobileIronSpears format,1006 identity, GUID and original grant receipts remain.
Medicine wire slots6/7 remain reserved. An ordinal is never its array position,
never reordered or reused; another entry needs separately verified source and
explicit version admission. This version admits only one supplementary row.

Auth/register/resume explicitly negotiate integer catalog version1; absent0 is
old behavior. Unknown versions are rejected before account/session mutation.
A catalog-enabled server rejects a nonmatching peer before82. The2932 optional
RequestedType defaults0, which still means1006. Explicit1008 requires version1;
an old peer never receives a bow by omitting or adding an unadmitted field.
Optional supplementary state fields are omitted for old peers. The old iron
claim API remains a wrapper around the same request with RequestedType0.

## NEW24-bit character domain, not an original game limit

Only the new capability/profile admits persisted character IDs in
`1 <= id < 0x01000000`, and `1 <= NextCharacterId <= 0x01000000`. Its save is
read-validated before service initialization or any save write. An out-of-range
save is refused without truncation, migration, renumbering or rewriting. A
creation at the upper bound is refused before staging. Existing profiles with
no supplementary state keep their prior identity rules. A persisted new
namespace requires the new capability on reopen; it cannot be opened as an old
profile and silently discard unknown weapons.

The checked allocation is `0x70000000 | (ordinal * 0x01000000) | character`,
after validating character and reserved ordinal1..15 bounds. Published ordinal1
maps to0x71000001..0x71ffffff. For the admitted whole-character domain:

- old six GUIDs are1..0x05fffffa;
- published spear GUIDs are0x40000001..0x40ffffff;
- all reserved supplementary partitions are0x71000001..0x7fffffff;
- MP and HP domains are0x80000001..0x80ffffff and0xc0000001..0xc0ffffff.

Thus domains are disjoint and ordinal/owner components injective. Allocation
rejects unknown/unpublished ordinals too. Range proof does not replace runtime
checks: all actual preview Guid/Serial, spear Guid/Serial, both medicine grants
and supplementary Guid/Serial values are checked globally and bidirectionally.

## One shared inventory exchange and one whole-state commit

The optional nullable MobileWeaponSupplies sidecar starts absent. Enabling the
capability does not initialize or grant it. Each actual claim records the real
NPC24849 contact, creation, movement session and player/actor/preview revisions.
Same-map, living, idle, actual distance<=2m and the existing60-second contact
proof apply. One claim consumes the token; the user closes/reopens to claim the
other weapon. First free combined cell starts at8, with6/7 always skipped.

MobileEquipmentExchangePolicy composes the original six, published spear and
finite supplementary rows. The old spear Bag/Equipped/StageSwap APIs delegate
to this coordinator. A98/100 swap selects actual source GUID and slot, moves
the displaced item to the vacated bag cell, and permits only one equipment10
owner. Old-to-new, new-to-old and spear-to-bow use this same swapper. Clothing
retains equipment2. Both original sidecar and new collection revisions remain
monotonic when present.

CommitMobileIronSpear delegates to one shared prepared whole transition. All
validation occurs in a private proposal. One durable replacement precedes
publication of preview, spear and supplementary sections; only afterward are
original102 or106/99/101/417 emitted. A post-replace fault publishes no success
packet or partial live owner sections, and requires cold recovery. The actual
same-map remote82/417 projection uses the same combined equipment list.

The existing supplier panel expands by the negotiated rows, retains one pending
fence, and labels the menu “铁枪/竹木弓”. No duplicate per-bow controller, protocol,
GUI, bag, or save writer is added. Client inventory admits only original six,
optional published1006, and exact negotiated1008 with its expected GUID.

## Verification results, 2026-10-17 UTC

The complete integrated tree passed one serialized verification chain, with no
production or test repairs:

- Pure production catalog/strict-launch parser: build0 warnings/0 errors;
 117 actual checks, natural exit0.
- Host plus linked real client Networking inventory consumer: build0 warnings/
 0 errors. One fresh real TCP run completed122 checks, natural exit0.
- Production Godot C#: build0 warnings/0 errors, natural exit0 (1:28.93).
- Actual merged PowerShell parameter/config/argument preparation:36 checks,
 natural exit0. It launches no native/game/SDK and creates no game save.

TCP coverage includes actual261/622 prerequisites for the existing medicine
consumer; bow claimed before spear via real NPC contact/102; legacy omitted
request type still claiming1006; medicine6/7 coexistence; exact old six item
identities unchanged; real98/100 through106 then99/101 then417; both sidecars
exchanging through the shared swapper; same-map remote82 and417; leave/cold82
with the held bow; and a version0 peer refused before82. Two separate controlled
save copies exercised the actual BusinessStore constructor with an out-of-range
owner or NextCharacterId, and preserved their original bytes on rejection.
A single controlled after-replace fault emitted no successful exchange packets,
published none of the three live sections, and cold-recovered all sections
consistently. No retries, HP/seed edits or altered combat rules were needed.

Log files, each with recorded SHA256 in the delivery validation receipt:
`weapon-supply-catalog-focused-build-first.log`,
`weapon-supply-catalog-focused-first.log`,
`weapon-supply-catalog-host-build-first.log`,
`weapon-supply-catalog-tcp-first.log`,
`weapon-supply-catalog-godot-first.log`,
`weapon-supply-catalog-launcher-first.log`.
The earlier isolated candidate PS check also passed36; one later launcher
invocation omitted the documented environment and failed before running the
script because its default HOME was read-only. That original log was retained;
using the existing isolated environment passed36, as did this final merged run.

This is limited source/build/network verification. There was no rendering,
Windows double-click, arrow combat or broad combat-regression run. Original
model bin/texture remain unrestored in this cloud checkout; their official
source OIDs are preserved by the separate appearance batch. Visual acceptance
still belongs to the user's local client with its original assets.
