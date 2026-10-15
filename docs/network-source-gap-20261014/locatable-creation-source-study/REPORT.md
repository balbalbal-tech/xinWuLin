# Locatable creation: recovered fields and bounded NEW instance policy

Read-only study, 2026-10-14. No GS execution, SDK, Git or candidate edits. Fixed mobile jian2Code 28a9d045635b830e32b03ef55364de13c1c4f6d8; asset/export identities preserved in the pinned source-index. All 23 asset-mapping source SHA256 and Git blob hashes independently rechecked, zero mismatches.

## Result

Creature spawn24849 -> prototype1116 -> model4075/name/XYZ is closed at the fixed exported display-data level. Historical GS owner/master, lifetime, spawn age and heading-to-wire conversion are NOT established. This is not a prohibition on an explicitly NEW canonical test instance: initialize its own no-master/no-attachment/infinite-lifetime policy and actual creation timestamp, then serialize those real instance values using the recovered wire contract. Do not claim these choices were recovered from row24849. Hero CreateConfig1011 does not establish its CharPrototype; no new Hero production is justified by this study.

## Source facts

- aoi-entry-exit-source-study/mobile/ObjGUID.cs:18-21 defines ObjGUID_NULL as ulong0. Locatable.cs:60-83 reads InstGUID, XYZ, direction vector, model, uint elapsed milliseconds, signed lifetime milliseconds, master GUID and conditional master name, attachment GUID and conditional node. The master and attachment zero cases omit their strings. This is an entity relationship, not a network connection owner or task-owner pointer.
- Locatable.cs:79-83 sets spawnTime = realtimeSinceStartup - elapsed/1000. For lifetime != -1, deadline = spawnTime + lifetime/1000. Thus 0 is a deadline at creation, NOT infinity. -1 leaves no finite deadline on a fresh object. Important original refresh detail: -1 does NOT clear an already populated nullable deadline, and null master/attachment do not clear old optional strings. Preserve this distinction in compatibility claims.
- The inspected Player/Creature controller chain does not establish automatic object deletion from that deadline; aoi-entry-exit-source-study/REPORT.md:48 records this bounded negative result. Do not turn the field into a newly invented despawn timer.
- GameSessionHandler.cs:1035-1048 updates masterGuid/masterName independently. Hero.cs:443-471 uses master relationships for summon/Creature hostility; null means no referenced master, not an arbitrary routing identity.
- Unit.cs:199-205 reads a separate uint CharPrototype key, resolves tblCharPrototype and obtains name using TextMgr.GetCharName(key). Player.cs:60-66 then reads explicit player name and a DIFFERENT CfgId into tblJXCreateRole. No 1011-to-CharPrototype mapping follows.
- /tmp/jianxia-mobile-asset-mapping-20261014/display-projection.json:345-425 records spawn24849, entry1116, model4075, name 野叟（游戏指引）, XYZ (74.41600036621094,0,79.4822998046875), raw heading270, map25/type1. rawSpawn has isRespawn but no owner/lifetime. rawPrototype has deadDisappearTime60000; this is not creation lifetime and must not fill it. Right weapon3035 is also a display fact, not grounds to omit mandatory remaining82 fields.
- LocatableController.cs:150-172 consumes a direction vector, zeroes its Y and uses Quaternion.LookRotation; line252 takes m_netDirection. This proves vector semantics, not the original spawn.o conversion. A declared NEW finite nonzero horizontal vector is safe to specify as test policy; claiming raw270 is already a wire vector is not.
- Asset-mapping REPORT.md:6-8 and display-projection hero section explicitly leave CharPrototype unresolved. 900 occurs in reconstructed asset-FakeServer, not an original1011 mapping. PlayerController.ReloadPrototype dereferences GetProto().charRace, so parser acceptance of unknown900 does not prove original renderer validity.

## GS boundary

Existing complete GS evidence in aoi-entry-exit-source-study/gs/6495a0.asm describes PC0x24 details (length300+strlen(name)), while64a1ae is PC0x25 minimal state. These are not mobile82. Prior initializer/task-owner studies concern distinct KNpc/KPlayer fields and lifetimes; no evidenced assignment from them to mobile m_masterGuid / signed lifetime / tblCharPrototype was found in this bounded corpus. Original ELF identity remains ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Do not equate a zeroed GS field, PC template ID, or unrelated owner pointer with a mobile field. This study establishes no historical GS-to-mobile initialization bridge.

## Smallest implementable scope

An opt-in, bounded canonical Creature fixture state (not default production) can use the pinned1116/4075 display projection and explicit NEW choices: no master, no attachment, lifetime -1, actual monotonic creation timestamp, explicit finite horizontal direction, and copied XYZ. At each82 serialize elapsed age from that same instance timestamp; do not reset age merely because another observer is admitted. Treat retirement/recreation as a new instance identity, with existing send-before-ticket/selection fences. Unknown historical owner/lifetime remain documented even when NEW test policy is concrete.

This closes only Locatable/base provenance. Full82 still depends on the separate mandatory field/slot audit and valid canonical instance state; do not synthesize unknown attributes as zeros, expand object limits, invent AOI/timing/ACK, or create a full producer on the strength of this report. Tests for later implementation should distinguish lifetime0/-1, fresh vs repeated reads, master/attachment conditional strings, monotonic age across observers, and stable creation identity. No code or tests were added here.
