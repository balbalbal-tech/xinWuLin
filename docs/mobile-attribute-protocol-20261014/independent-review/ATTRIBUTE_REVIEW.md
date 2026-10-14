# Independent mobile attribute codec review

## Result

No codec byte or field discrepancy found for mobile84–87. A second reviewer independently decoded every frozen raw body, reconstructed every expected field, and compared all6,557 complete records to both checked Debug and Release actual outputs. All match. The review did not import or execute the author's fixture generator, prior Python contract codec, or C# implementation.

Independent output `INDEPENDENT_EXPECTED.jsonl` SHA-256 `e88045a32e838878269f979512aa66000b3439622fc66897c79268011698b152` happens to be byte-identical to both actual JSONL files because record ordering/serialization are also stable. Frozen fixture source SHA-256 `807f644f517d03d1afdfb69bc19bdd4c23ebbb71ad3cb9fde255330e0657355c`.

## Independently verified

- Nine retained source files recomputed SHA-256 and Git blob SHA-1 match their fixed jian2Code28a9d045 index, and bytes equal the separately supplied source contract directory.
- Eleven concrete ObjectProperty schemas, manually transcribed from ObjectProperty.InitBuffer and numeric ObjectDef enum: all valid slots in each of84/85/86/87 have singleton coverage for0,1,signedMax,signBit,allOnes.
- Raw body parser derives full64-bit GUID, fixed bitmap size, LSB-first ascending selected indices, exact raw32/raw64, signed views, no nonexistent padding values, notification IDs, exact preserved encoding and separately canonicalized padding. These derived fields match both fixture annotations and all actual fields. Thirty-two fixtures exercise padding bits.
- Empty masks, zeroGUID, maximal GUID, floating-point special payload bits,400 sparse/dense deterministic cases and mixed padding+selected values remain intact.
- Single86/87 read unsigned16 index then one value and produce no property notifications. Bulk84 raises index IDs;85 raises1000+index. These methods report IDs only, not execution of the original multicast callbacks or Unity UI actions.
- Five shared world source/project files in the candidate are byte-identical to the reviewed finalized world dependency, including Common.cs SHA-256 `b4aa0dd8f56a24f7088431a0299e6a0457b164a76816e80b1720488f481b6c3d`. Actual project references retain common type ownership instead of defining duplicate GUID/Packet classes.
- Read entire production codec/model and harness. Guard suite's121 reported checks cover each-byte truncation of representatives in all four opcode families, strict trailing rejection versus explicit prefix consumed length, invalid u16 index, duplicates, out-of-schema values, raw32 overflow, wrong opcode/type/mask shape, forbidden single masks, constructor input copying, raw signed reinterpretation and common assembly/type identity.

Original evidence: `ObjectProperty.cs:34–93,168–199`, `BitMask.cs:11–25,44–79`, `GameSessionHandler.cs:978–1016`, NetBuffer/ObjGUID/ObjectValue32/ObjectValue64. Numeric endianness remains an explicitly supported little-endian profile.

## Test integrity issue

The original comparator verified a fixture hash read from a mutable metadata file; it did not itself pin the approved6557-case hash/set. A co-edited metadata+fixture subset could reduce coverage. Resolved without C# or expected changes: the comparator now hardcodes6557 cases,2737656 bytes, approved SHA and exact ordered IDs c00000..c06556. Reviewer read the new code and independently reran all14 tamper probes under both ordinary Python and Python -O, followed by healthy comparison; both pass and protected inputs are unchanged. Probes include co-edited fixture/metadata/actual, not only isolated metadata faults. Reviewer also independently reran eight actual-output corruptions (empty/missing/duplicate/order/raw/signed/notifications/GUID), all rejected. See REVIEWER_COVERAGE_GUARD*.json and ACTUAL_COMPARATOR_NEGATIVES.json. This was a test coverage integrity issue, not a production codec discrepancy.

## Boundaries

Concrete target ObjectProperty type is out-of-band input, just as the original handler first resolves a known object; it must not be inferred from arbitrary GS IDs or solely from GUID.TID. Missing-object source handlers stop after GUID and do not parse the body; this standalone codec deliberately parses a known-target body and does not implement those lookup side effects.

Strict trailing rejection, index/domain/width guards and atomic detached decoding are NEW safety behavior, not source malformed-packet exception/partial-write fidelity. Prefix decoding still inherits the new shared payload limit. The source loader84 additionally updates icon/PK UI even with an empty mask; those actions are outside the DTO notification helper. No GS field-to-mobile-index map, cache write, scheduler, recipient choice, network send, client-state apply or owner reconciliation is implemented here.

Author's final logs record standard net8.0 offline checked Debug/Release builds with zero warnings/errors and6,557 cases+121 guards each. Reviewer did not start SDK, execute a PE or run GS/Unity. No compiled production mutation testing or real client interoperability is claimed. Code/project/PE pins and full comparison receipts are in `REVIEW_RESULT.json`.
