# Routing oracle wire format v1

`oracle-fixtures.json.gz` contains a JSON object with `schema`, `provenance`, `classes`, and `cases`.
`source.inputs.jsonl.gz` and `source.expected.jsonl.gz` are a mechanical split of those cases, one JSON object per line. A candidate harness receives **only inputs**. A separate comparison process reads expected after the candidate process exits. `split_fixtures.py` does no execution and makes no semantic changes.

## Inputs

- `id`: unique case identity.
- `class`: `normal-stable`, `read-tape-probe`, or `new-boundary-probe`. Do not merge these proof domains.
- `operation`: `outer_gate`, `read_owner_link`, `resolve_npc`, `whole_owner`, `builder34`, `dispatch34`, `slot9`, `tick_empty8`, or `tick_slot9`.
- `checker_hex`: exactly 448 bytes, little endian. Nonfield bytes intentionally contain nonzero sentinels. This is the only canonical checker storage. Raw-memory objects do not contain a second checker copy.
- `npc`, `command`: opaque uint64 hexadecimal identities. `command` is used only by direct `builder34`; `dispatch34` must read the global-function GOT afresh.
- `count`: explicit builder argument. For scheduler operations, the count comes from live checker+0x1bc. In builder operations it need not be reread from that byte.
- `route`: `Self` or `Aoi`; tick derives its own post-advance route. `tick_empty8` and `tick_slot9` are the only supported tick fixtures, and execute the real empty8/default9 bodies. They do not substitute no-op slots0..7.
- `memory`: sparse, nonoverlapping segments `{address, hex}` with the literal memory bytes. Address strings are fixed-width `0x`-prefixed hex64. No already-resolved owners, differences, success values, translated identifiers, or packets are injected as ordinary raw-memory input.
- `read_tape`: adversarial optional replacements by one-based **external raw read index**, with exact expected `address`, `width` (bytes), optional `value_hex` (fixed-width big-endian spelling of unsigned returned integer), optional `after_checker_patches` (offset and little-endian bytes), or `fault`. These changes are explicit test instrumentation outside the stable normal source domain. Fault injection produces a read event and then throws. Patches are applied after the read event/value is captured and before it returns.
- `boundaries`: optional direct-return integer, direct/AOI/diagnostic throw, or mutable AOI packet patches. These are external boundary probes, not recovered sender/AOI implementations.

Unmapped raw-memory requests append a read event with `fault=NEW_UNMAPPED_READ` before throwing. This is a safe test provider trap, **not** a promise that native null/corrupt pointers throw. A null second owner still requests address 0x2fc, proving that the adapter added no second-owner eligibility gate. Returning data for such low addresses would not make native null objects valid.

## Operations and returns

- `outer_gate`: only `ReadCheckerOwnerLink`, then conditional `ResolveCheckerNpc`. Return `{outcome: NegativeLink|MissingNpc|Resolved, npc: null|hex64}`. No slot, advance, packet or clear.
- `read_owner_link`: signed32 integer.
- `resolve_npc`, `whole_owner`: returned opaque uint64 as hex64, including zero.
- `builder34`, `dispatch34`, `slot9`: void represented as JSON null.
- tick operations: `NegativeLink`, `MissingNpc`, or `Completed`. Completion is scheduler control flow, never successful network delivery.
- Any injected/trapped failure leaves return null and sets `error` to its exact symbolic marker.

## Observable expected

Each expected line has `id`, `events`, `return`, `error`, and final `checker_hex`.

- `read`: `read_index`, `address`, `width`, `value_hex` or `fault`, and full `checker_hex` as seen on entry to that actual provider call. After explicit test mutation, also `checker_hex_after_injection`.
- `direct130b20`: the already-captured `sender` hex64, **signed** `link`, `packet_hex`, `length`, full `checker_hex`, and `return_int` or `fault`. No sender callback result changes scheduler success.
- `aoi64844a`: `command` hex64, the same `npc` hex64, `budget=100`, `packet_hex`, `length`, full `checker_hex`. If its boundary mutates the borrowed packet, `packet_hex_after_boundary` records those actual bytes. No recipient list is supplied or inferred.
- `excess_pending`: signed count and full checker, only on the explicit abnormal-count diagnostic branch.

There are **no fake raw-read events for direct span accesses to checker+0x1a0 or its pairs**. This does not claim every x86 load/store, member-function ABI or private-stack store is observed. Bound-owner reread is tested through an explicitly labelled after-read checker patch; ID-before-copy and copy-before-self-gate are similarly probed. All ordinary raw-memory reads and boundary calls snapshot complete canonical checker state.

The unsplit file additionally preserves `reference_constructed_packets` and its explanatory note. These are reference encoder bytes, including filtered packets; they are not observable production events and are excluded from the differential comparison. Successful routing compares actual boundary packet bytes. Encoder's existing separate tests establish private fully-built bytes without inventing a test event in production.
