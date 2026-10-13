# NEW independent character-skill stream

This is a NEW adaptation, not the original native GS or Unity wire protocol.
Native GS writes a six-byte application message (32/03 and two little-endian
16-bit words), buffered together before socket writes; its login loader
sign-extends the input ID and level as signed short. A distinct Unity version
queries opcode 421 using RPC and reads a ushort count plus four uints per skill.
Neither observation establishes interoperability with this reconstruction.

## Contract

- 2705 query; 2706 reply; 2707 changed. Version 1 JSON framing remains unchanged.
- Static prototypes: 1245 client entries generated from the pinned server table.
  Names, faction, route, maximum level, type, classification and weapon mask are
  local. Static prototypes never grant learned or executable state.
- Each dynamic record is 16 little-endian bytes: ID int32 (positive), level
  uint16, capability byte, visual byte, source-client ID int32 (0 = absent),
  cooldown int32 (-1 = absent). Delta deletion has level 0 and all remaining
  fields zero. Unknown capability/visual codes fail closed.
- Capability and exact source identity come from the existing server decorator.
  Appearance/gender-dependent visual coverage is dynamic, not a static promise.
  Existing 743 exact icon entries remain; missing icons use existing fallback.
- Count is the target full skill count, including for delta/unchanged. Delta
  record count is Data.Length / 16. All vectors and deltas are bounded to 2048
  records. Data is Base64 in the existing JSON envelope; no enlarged frame limit.
- SkillSession is per authenticated peer/selection, independent of map movement.
  Revision changes only when canonical decorated skill bytes change.
  ContentSha256 hashes the resulting full ordered byte vector. A delta carries
  BaseRevision/BaseHash. A snapshot uses BaseRevision=0/BaseHash="". Unchanged
  uses BaseRevision=Revision/BaseHash=ContentSha256 with empty Data.
- Query replay reauthorizes against the current owner/ticket; it never publishes
  cached old-owner bytes. Changed is excluded from command replay capture.
- Successful query explicitly negotiates skillsDetached on world replies. Then
  world Skills is empty, page=0/pages=1, with true learned count and legacy hash.
  World, monsters, items, CAS/nonces, saves and combat authority remain unchanged.
- New clients query once, then receive bounded changes. World polls remain 500ms.
  A catalog mismatch requires a matched version, never an implicit 78-page fallback.
  Legacy clients retain existing pagination and the 50ms read protection.

## Lifecycle and safety

A successful map transfer retains the authenticated skill cache and nine local
shortcuts. World targets, movement gates, cooldown observation and visual receipts
are retired; casting cannot resume until the new world is current. Authentication,
connection, character or generation changes clear ownership. A static join or
stream validation failure suspends casting and permits only a bounded resync.
Only saved canonical state is published, behind the existing ticket/send fence.
There is no save schema migration, execution-policy expansion, AOI rewrite,
encryption change, original GS binary patch or rate-limit increase.

## Reproduce static generation

From repository root:

    python3 tools/generate_static_skill_catalog.py server-business/Online/CombatTest/CombatTestCatalog.Generated.cs client/Business/CombatTestStaticSkillCatalog.Generated.cs

The adjacent manifest records input/output hashes, original input hash and count.
The input server table is authoritative for this generated display projection;
original source resources are not required to repeat it.

## Deferred CPU optimization

The wire is incremental; CPU work is not yet fully incremental. On ordinary
world replies, the server still rebuilds the bounded decorated vector and hashes
it to detect capability/appearance changes. The existing decorator also performs
linear prototype lookup per skill. A later, separately measured optimization can
use a static ID dictionary and cache on stable authoritative input revisions.
This release deliberately fixes network amplification without adding that refactor.

## 2026-10-13 implementation verification

The coordinator built the combined final production sources: Host and Godot
client both completed with zero warnings/errors. Earlier author notes in test
READMEs describe preparation only; the executed results are:

- Full WireJson/FrameCodec DTO payloads: 0/1245/2048 records = 663/27226/44358
  bytes, all below 65531. Client buffer/envelope: 34 checks passed.
- Real Host TCP: 39 checks passed, including durable-save failure, one 1245-row
  delta, replay, 500ms polls, map roundtrip, queued-ticket revocation/EOF and
  account/selection isolation. Single upgrade/delete and appearance-change
  coverage are pure producer fixtures, not added production commands.
- Real Godot/controller/UI-book + Host roundtrip: 13 checks passed. Exactly one
  query, one initial snapshot, one changed frame, zero nonzero-page requests;
  1245 UI entries and a real shortcut survived both map changes. Old-world cast
  gates closed; leaving the character cleared the cache/shortcuts. This is not
  physical-mouse evidence or a claim of casting at a selected live target.
- Existing source-identity 114, travel-readiness 52, dense-field 1183 and original
  skill-form 102 checks passed. The legacy skill-bridge passed its first 24
  assertions, then its old synthetic 26-page loop timed out because it does not
  wait for the already-shipped 50ms read gate. It is not reported as a full pass;
  that fixture needs a separate timing update. Production throttling was retained.
- The dev-only missing original notice JSON/font were restored byte-identically
  to files already on main. They are not part of this release's changed files.

### Three local acceptance steps

1. Start the matched client/server, enter a test character, use the test NPC to
   reach level 60 and learn all skills; confirm 1245 entries and bind a shortcut.
2. Travel to the test field and back; confirm no disconnect and that the skill
   book/shortcut remain. Casting must stay disabled during map loading.
3. Leave and re-enter the character; confirm fresh authenticated synchronization.
   Switching characters must not reuse the previous character's skills/shortcuts.
