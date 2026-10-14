# Persistent Player checker binding and actual Host gaps

## Result

The additive `PlayerCheckerBinding` module closes a missing address-to-instance connection:
`PlayerLifetime / PlayerCheckerTail -> exact P+0x5cf0 -> one persistent CheckerComposition`,
with the same checker bytes visible through the existing pre-checker/task/business memory
facades. It is not a live Host Player implementation and it emits no new network traffic.
No combat, production Host, existing recovered algorithm, or frozen candidate was changed.

The next real integration is blocked by named live Player fields, initialization events,
and call opportunities, not by an unavailable HP number. A timer around the current fixture
would hide these gaps rather than close them.

## Verified initialization order

Static source is the pinned ELF SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
Eleven retained windows are instruction-contiguous and reproduce 4,168 original bytes.
Original GS was never executed. `study/SOURCE_PINS.json` identifies exact ranges.

1. Within Player constructor `4d9010`, call `4d914c` invokes `52f1e4(P+5cf0)`.
2. Inside `52f1e4`, `52f211` calls the data reset with owner zero, before installing
   the default member-pointer table. This is a constructed checker, not a bound Player.
3. The later Player initializer `4dacd6` reaches `4dafa4`, invoking
   `52f3a2(P+5cf0,P)`. That writes owner at checker+1a0, resets slot+ a0 to zero,
   resets the documented caches/count, and empties only the active relation prefix.
4. Player tail `4dc7a0..4dc7f8` eventually passes that same `P+5cf0` to `52f74e`.
   All preceding Player control flow and providers remain mandatory. Construction,
   login, selection, NPC heartbeat completion, or an accepted core frame alone do
   not establish that this call has been reached.
5. Source counter `P+8731c` is separate from checker state. Constructor store
   `4d964d` and cleanup store `4db6e4` write -1; reset52f3a2 does not reset it.

The new binding therefore starts unqualified even if the borrowed owner word
already equals P. The explicitly named `ApplyReachedOwnerResetAt4dafa4()` executes
the unchanged reset and records the supplied event. Before that event, calls are
refused. After it, initial slot is zero. No API silently selects slot1. Synthetic
storage tests select slot8 explicitly only to exercise the real call bridge without
inventing unrelated Player/attribute data.

The event API is not proof that the enclosing initializer finished. Its caller must
establish that this actual source event was reached. One event per managed binding,
retirement, exact-address/owner guards, range-overlap refusal and reentry prevention
are NEW managed safety policy; they are not source early exits or native destruction.

## Usable composition interface

The owner supplies one initialized 448-byte checker view, one explicit Player lifetime
object/address/generation, its matching persistent relation arena/records/state, a
strict external storage object, and real sender/AOI boundaries. No storage is allocated
or filled with zeros by the binding. Borrowed bytes retain the existing composition's
initialized/readable normal-domain preconditions; unknown external bytes must throw.

- Construct `New_PlayerCheckerBinding` over those existing objects. Constructor
  neither resets bytes nor reads the outside provider. It accepts constructed-null
  owner or the same Player address for a reused view, never a foreign owner.
- At the verified `4dafa4` event, call `ApplyReachedOwnerResetAt4dafa4()`.
- Pass the binding as the external store to `New_PlayerBusinessMemory(task,config,binding)`.
  Its `SegmentMemory` feeds the existing notification/business/three-segment chain.
  The binding implements both existing external interfaces, including Write64, so
  timer/owner QWORD writes do not land in a second dictionary.
- Construct the existing `New_PlayerLifetime(P,businessMemory.SegmentMemory,binding,segments)`.
  The existing constructor-counter event and all other actual lifecycle events remain
  separate. A qualified Region caller supplies the saved per-Region signed64 T to Visit.
- Retire this binding before removing/reusing the associated Player/pool/session mapping.
  Retirement revokes all raw reads/writes and calls through the old object without
  changing native-state bytes. A replacement uses a new explicit lifetime and generation.
- The caller still serializes access and prevents direct aliases from outliving the
  source lifetime. The binding does not own/dispose the borrowed storage or arena.

The exact checker range `[P+5cf0,P+5eb0)` is served directly from the canonical byte
view. Entirely outside accesses forward once to the same authoritative provider.
Crossing reads/writes fail rather than splitting or falling through. Slot/cache/pending
changes made by the real composition are immediately visible to the pre-checker facade;
source reset writes made on the same backing are immediately visible to the checker.

## Minimal external fields for the HP-containing opportunity

This is a reached slot1 field closure, not permission to start at slot1:

- Checker: complete initialized persistent data view, owner+1a0, actual slot+a0,
  live caches a8/b0/b4/b8/bc/bd/be/c0 and pending pairs/count; valid relation header.
- Player: DWORD +2fc (signed link), +178 (NPC pool index), and +87180.
- NPC: DWORD +138 flags, +13c owner index, +8 raw identity; QWORD +1800; raw DWORD
  attributes A[2], A[0f], A[4], A[3], A[17], A[44], where A=N+1c0.
- GlobalVariable GOT at1e8e4c8, global NPC pool+12a9e8 and Player pool+12a9e0,
  each pool's signed count+8, pointer table+0, addressed pointer slots.
- GlobalFunction GOT at1e8c9e8 and captured direct-sender identity at global+130b20.
- Real native sender identity/link must resolve to the current exact managed
  connection, selection, map and actor-creation lifetime. No GUID-to-pointer cast.

Every fresh source load stays a load. Owner is resolved again during self routing;
firstOwner's index-zero guard does not allow caching secondOwner/link. Dirty values
use the source-defined reread and helper capacity behavior. A missing required field
is not zero, not an empty source object, and not permission to skip a helper.

`study/FIELD_INVENTORY.json` records the additional unique fields needed by all ten
slots. Important non-HP Player fields are +5fd8, +5fdc, +6008, +92aa0 (conditional VIP
object), +92a90, +6820, +8718c, +6828, +682c, +87198, +3a8, plus relation records/clock.
The strict source getters and existing composition already implement access order;
this inventory must not be used as an eager snapshot or a replacement algorithm.

## What current Host actually owns

Inspected bytes are pinned in `HOST_INPUTS.json`; local snapshots are the existing
owner-hp-wire candidate sources, not a claim that a remote branch cannot change.

1. `NewMobileRuntimeRegistry.Entry` owns a stable actual NPC root, authority, managed
   Player object, region and selection handle. `Resolve` verifies the exact current
   handle, pool entries, generation and membership. `Retire` invalidates held
   registration before clearing pools/disposal. These are useful existing lifetime
   boundaries for a future registered binding.
2. Its private Player is currently only a small readonly heartbeat projection:
   Index, +6008/+6010, active+c, +8720c/+8721c and control fields. It has no canonical
   +178, +2fc, checker storage, counter8731c, task state, source callback/queue state,
   VIP pointer or the other checker Player fields listed above. The object reference
   is useful ownership evidence, but does not manufacture those fields.
3. The actual NPC root owns all initialized attribute DWORDs through A+7cb. HP and
   maxHP are supplied in the documented NEW unpublished mobile initialization and
   live authority updates overlay that same current view. Attributes are not read
   from an old constructor snapshot. Fresh reset also really supplies scalar
   1800/1814/1818/181c/1820/1822, subject to later mutation being reflected.
4. A specific first-slot blocker remains: slot0's flags getter always reads N+19d8.
   The current constructor plan, unpublished-mobile initializer and held-current
   bridge provide no value for that DWORD. The nearby child1928 covers only through
   19c7; reset writes19dc/19e0 do not cover19d8. The strict current view must report
   unknown. Do not set it to zero to make the initial slot0 pass.
5. `BusinessServer.MobileBootstrap` creates its core with an empty KSubWorldSet.
   Current metric polling runs the NPC heartbeat to5aaec4; it does not traverse
   source Region Player membership and invoke the recovered Player chain. A future
   WorldSet clock integration alone cannot supply the missing Player opportunity.
6. `ContinueMobileMetric` already commits through `SaveMobileMetric`, and
   `CommitMetricRecord` durably replaces canonical resources and mirrors before
   publishing live BusinessStore fields. This is the correct existing persistence
   fence, not a substitute for checker eligibility.

### Smallest NPC read adapter for the later owner

Use the already-held root's current `CopyCurrentRange(offset,width)` for byte/word/
QWORD reads and `ReadKnownDword(offset)` for DWORD reads, under the existing serialized
owner/session admission. Require every byte to have IsKnown and a scalar Value;
reject typed references rather than converting their tags to invented addresses.
The public current view consults `currentAuthority.TryRead` before its retained
construction facts, so current finite resource writes are visible without a mirror.
Map raw NPC address to that exact held root through the registry; pool pointers and
Player references require their own explicit registered address/object mapping.

This is a minimal implementation plan using current APIs, not an installed Host
adapter or a tested claim that every required NPC field is available. N+19d8 is the
concrete counterexample. Do not use historical `CopyConstructorHistory` or an
unowned `WalkInitialState` dictionary as the live provider.

## Source mutation and network trigger separation

The freshly inspected complete writer60abe0 first assigns or performs its signed
saturating-add scalar prefix, then enters attribute-specific behavior. No checker
cache or checker invocation is written by that prefix. HP index2 has further event,
state and conditional side-effect calls; raw A[2]=value is not complete HP mutation.
No HP setter or combat behavior was implemented in this candidate. The separately recovered noncombat scalar flag setter is described below.

The eventual checker compares current source state at its reached opportunity.
Self recipients are determined by the original owner/sender/link chain; only the
slot0 drain uses AOI. The existing production HP85 admission still accepts a wholly
explicit fixture and exact adjacent12/13 pair group. A real initial slot0 and later
slots can emit other native groups, so the fixture-only projector cannot consume a
full live checker stream by silently dropping unmapped pairs.

## Remaining blockers before any live HP85 claim

- Actual Player allocation/initialization/reset/retirement and pool mapping for all
  reached fields, including the specific 4dafa4 owner-reset event and missing NPC19d8.
- Task/config/callback queues and remaining mandatory business/date/script providers
  used by the real Player prefix; source counter/link semantics remain separate.
- Actual Region Player call opportunity, membership, saved T and required WorldSet /
  Region sequencing. No per-HP timer, forced slot, frame dedup or lockstep invention.
- Registered native-sender-to-session envelope; source-compatible handling of all
  reached groups, or a narrowly proved supported state that does not suppress them.
- Publish any selected mobile output only behind the existing durable save and
  selection/map/creation guards; source normal return remains unrelated to delivery ACK.

This candidate intentionally adds no BusinessHost reference, profile switch, timer,
packet codec, gameplay rule, network command or default provider.


## N+19d8 producer found by bounded static follow-up

The literal-offset cross-reference pass found one applicable NPC DWORD setter,
`4e7c5a..4e7c9c` (66 bytes). Another literal19d8 write at70dcb7 is a QWORD in the
special-attribute function table, not this NPC field. It cannot justify NPC zero.

The complete applicable setter is now implemented as `Recovered_PlayerNpcFlag19d8`:
1. Write the original raw32 argument to Player+92978, unconditionally.
2. Call the existing recovered `ResolveNpc4e3452` on that Player. It reads +178
   twice when first positive, then uses the real global/pool leaf; do not cache
   the first index or a previously saved NPC.
3. If the resolver normally returns null, return with the Player write retained.
4. Otherwise write the same raw32 to the freshly resolved NPC+19d8.

It performs no dirty-bit/cache update or send. Unknown source reads throw after
any committed Player prefix. It does not normalize negative or multi-bit values.

The proven initializer caller is4e7732: after its earlier mandatory services,
4e7770 reads saved Task[c19] via4e76b6 ->7e61e2(P+68f8,c19), then normalizes
with **signed >0** and passes that bool at4e778e to4e7c9c. The latter wrapper:
- saves bool=(originalArgument !=0), then calls the raw setter with the original
  argument (not with that normalized local);
- invokes4e76e0 -> the existing task setter7e6212 with keyc19, normalized bool,
  needSync0 and accessCode7; ignores its normal return;
- freshly resolves the NPC again, and if nonnull constructs native13-byte0x34
  (length field12, raw NPC ID, pair type0x71, normalized WORD value);
- captures sender from current global+130b20, reads current Player+2fc, and calls
  that sender directly, with no first-pointer-zero guard in this body.

The wrapper is intentionally not implemented or replaced by a successful no-op.
No mobile mapping of native type71 is established. C2S_Notify also reaches this
wrapper from an input bool; that is a separate protocol producer, not authority
for a new mobile command. The original Task[c19] load/persistence/configuration
and enclosing4e7732 opportunity remain binding requirements. Fresh task reset
zeros do not prove a selected live character has a loaded zero value.

This narrows the former unknown-field gap to an exact setter and an identified
loaded-task initialization chain. The Host still needs an authoritative Player
+92978 location and a typed current-root19d8 write operation tied to this source
setter/loaded event. It must not patch the root constructor's unknown bytes or
set19d8=0 merely because no NPC/Player system has been connected yet.

### Additional address-map constraint

The current `New_PlayerCallbackQueueLifetime` reserves only the explicitly finite
Player projection through87320. The full checker/pre-checker set reaches92978,
92a90,92a98 and the QWORD92aa0. A future canonical address registry must therefore
check disjointness for every actually represented range through at least92aa8,
without treating that bound as recovered sizeof(Player). Reusing the old narrower
range as a whole-Player allocation proof would permit hidden aliasing.

A further bounded upstream cross-reference identifies `7e68d0..7e6918`: it writes
Task+40800=1, calls mandatory7e692e, reads Task+40808 owner, and only when nonnull
calls4e7732 at7e6911 using a fresh owner load. This locates the c19-derived flag
initialization behind task-state processing. The called7e692e and broader task
loading/storage graph remain outside this candidate; no completed load is inferred.

## Validation completed

- Debug and Release: each29 named tests passed, zero failures, zero warnings/errors.
- Four compiled negative controls (implicit readiness, copied backing, late Player
  store, raw32 normalization) each failed their designated assertion. All builds
  themselves succeeded; compile failure was never counted as a detected mutation.
- After restoration, Debug29/29 passed again. All57 source/project inputs match
  the pre-build seal, including all52 unchanged existing dependencies.
- Read-only PE/portable-PDB verification binds50 actual retained DLL/PDB pairs to
  their identities and182 unique SHA256-matching source/generated documents.
- Independent source/API review passed against frozen snapshots and the complete
  eleven-window source evidence. It caught and closed two initially missed explicit
  Compile Include dependency files before any SDK run.
- All builds used this candidate's own CLI_HOME, NUGET_PACKAGES, TMPDIR and output
  tree, m:1, nodeReuse:false, UseSharedCompilation:false and disabled build servers.
  No global shutdown, process-name kill, original GS execution or external Git write.

These tests validate the bounded binding/setter and its supplied storage contracts.
They do not provide live Host Player state, implement4e7c9c/4e7732 or task loading,
exercise combat, or establish mobile85 production outside the existing explicit fixture.
