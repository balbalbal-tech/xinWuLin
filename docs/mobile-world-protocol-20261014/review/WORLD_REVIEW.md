# Independent mobile world codec review

## Result

No production byte-layout or consumed-field semantic discrepancy found in the bounded Creature/Player/Hero mobile profile reviewed here. Independent source-reader validation passed all 53 frozen binary fixtures (36,547 bytes), and 6,555 consumed fields in all 35 opcode82 actual C# decoded outputs agree with the independent reader. This is materially stronger than symmetric decode/re-encode alone.

One test-coverage integrity issue was raised: the harness's fixture loop trusted its manifest without independently pinning its 53-case membership/order or frozen manifest hash. Deleting a non-rich case could reduce coverage without necessarily failing the remaining tests. Resolved without C# or fixture changes: the author added `check_frozen_fixtures.py` pinning manifest/writer hashes, exact53 names/order and every binary length/hash, and the formal reproduction entry invokes it before and after SDK activity. The reviewer read the guard and reran it independently: healthy set passes; deletion, duplication, rename, reorder and expected-hash changes fail. See `REVIEWER_FIXTURE_GUARD.json`. The new full wrapper has not been rerun with SDK; direct preexisting runtime results remain the build evidence. This was a test-reproducibility issue, not a codec wire-layout failure.

## Independence and evidence

- Review authority: the 44 retained fresh C# files from `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`, in `/tmp/jianxia-mobile-world-contract-20261014/source/`.
- Recomputed every retained file's SHA-256 and Git blob SHA-1 against `source-index.json`: 44/44 match. These are retained fixed-ref source bytes, not an original Unity runtime execution.
- Read original methods and field declarations directly, then separately transcribed `source_fixture_reader.py`. It does not import/evaluate the author's fixture writer, generated contract, model generator, or C# codec.
- Source parser produced `SOURCE_FIELD_EXPECTED.json`: 53 cases and 6,624 scalar/count/vector/array/string field assertions with byte offsets. Every input was consumed exactly to EOF. Expected SHA-256: `9ce6de674b60a060fbdaf74dbe3dd44be2bee8e7a3ac97c321d4d867ca702dfa`.
- The worker's actual C# output, `artifacts/decoded-semantics.json`, SHA-256 `f027a319b1020287af165cbe54b72c713d406d8c9d083b0bcde34e0729033b5d`, contains all 35 opcode82 cases. `compare_source_fields.py` compared every consumed field by selector, numeric/string/bool type, value and collection count. Result: 6,555/6,555 agree. This covers rich/minimal cases and individual item/quest branch fixtures, including both states of the quest parent gate.
- Other 18 login/map/remove fixtures: independently parsed and source-reviewed, and the author's tests report exact re-encoding. Their actual typed JSON was not present at this review checkpoint, so the 6,555 dynamic-output claim is deliberately limited to opcode82.
- Comparator self-test rejected eight successfully parsed corruptions: missing/extra/reordered case, GUID truncation, same-width semantic field swap, signed64 change, lost private quest branch, bool represented as integer. These are comparator mutations, not compiled production mutants.
- Frozen manifest SHA-256 `07753b5f521b4194121a2907ef5790a9929f6b0df1ffb304c34972f01bfeec48`; original manual fixture writer SHA-256 `d40c6af8620b64fb07f2fbab369e5a3b233a3e628d0d7751c3f05a00ab6a953c`. `verify_fixtures_and_pins.py` independently enforces those hashes, all 53 lengths/hashes, unique names and no extra/missing `.bin` files. No fixtures or production were edited.

## Source correspondences reviewed

- `NetBuffer.cs` primitive reads/writes, null zero-length strings/bytes, UTF-8 byte lengths, nonzero bool truth; `BinaryHelper.cs` and `Utils.cs` distinguish var7 lengths from ordinary u16 strings. GUID and InstGUID explicit-layout members remain full64-bit on the declared little-endian profile.
- `ObjectProperty.cs:34–93,156–166`: Creature25×i32+24×i64; Player/Hero38×i32+80×i64. No invented property count or bitmap in82.
- `AppGame.cs:975–1031`, `GameSessionHandler.cs:964–975`: TID10 Creature; TID11 Player unless entire GUID equals established Hero singleton GUID. Internal TID13 is not a new-object creation branch. No `fullHero` flag. Existing-object dispatch/state is outside this stateless codec.
- `Locatable.cs:60–84`: instance; position; direction; model; elapsed/lifetime; master GUID and conditional name; attach GUID and conditional node. Full64 nonzero, not UID-only, controls these two branches.
- `Unit.cs:199–264`, `PathMoveComponent.cs:86–121,160–178`: unit move has face+target vectors; Player nav path omits face; independent move/turn bools; u32 path count. Unit buffs and three cooldown groups precede concrete tails.
- `Creature.cs:27–36`, `Player.cs:60–100`, `InteractiveData.cs:22–48`: complete concrete tails, signed guild title, unconditional interaction timestamp, conditional action fields/title nickname.
- `Hero.cs:745–756`, `ItemStorage.cs:156–193`, `QuestStorage.cs:54–88`: five capacities, seven item lists, quest/watch lists, unlocks, second buffs/cooldowns, modifiers, replacement triples, terminal stealth bool. Inventory fixed-slot safety bounds match source array capacities.
- `inst_item_prop.cs:177–471`: all 19 consuming status bits in literal source order, including17 before16 and20/21 before18/19; repeated durability reads remain distinct wire fields. U8 inner counts and string16 are retained.
- `inst_quest_prop.cs:39–80`, `QuestStorage.cs:114–185`, `QuestCondition.cs`, reward/base types: private child gates only run under0x10000; each child has source width/count; condition lists use var7, not u16; dialogue arrays are exactly5+5 with no counts.
- `GameSession.cs:314–403`, `GameSessionHandler.cs:447–613`, preview types: login, success-only28/34, no outer preview count, 130-byte UTF-8 string7 boundary,42/43/44 lengths40/16/32, empty45,8-byte83. Opcode36 body is intentionally not fabricated.

## Validation boundary

Author logs report both checked-overflow Debug and standard Release builds with zero warnings/errors; each test run reports53 fixtures and36,577 assertions. Reviewed harness includes every proper prefix of82, trailing bytes, unsupported/profile-mismatched GUIDs, raw signed64/float bits, item slot/count/payload limits and primitive varuint/NaN probes. Reviewer did not launch SDK or execute these PEs; actual JSON/log provenance and source/PE bytes are pinned in `CANDIDATE_PINS.json`.

This is a wire-consumption codec profile, not a model of all original client side effects. Prototype/config lookups, text-appearance grammar, dictionary duplicate-key constraints, clock conversions, UI/social callbacks and assets are not validated by these syntactic fixtures. Rich fixtures use synthetic IDs/text. Decoded raw elapsed fields are not reconstructed runtime timestamps. Repeated item durability values preserve wire history rather than automatically applying original last-write-wins state.

NEW safety differences must stay explicit: payload/count/string limits, strict EOF, selected supported classes, bounded varuint overflow, slot guards and managed null/model checks. Original `Utils.ReadFromBuffer7BitEncodedInt` is less bounded. Source accepts nonzero bool bytes; re-encoding canonicalizes true to01. Zero-length strings/bytes become null, UTF-8 uses replacement fallback, and nonminimal varuint can normalize. Do not claim byte-lossless roundtrip for every accepted input merely because frozen canonical fixtures roundtrip.

User-approved authority split remains: jian2Code supplies mobile packet structure; GS may inform separately implemented timing/relevance mechanisms. This review neither proves historical GS wire compatibility nor implements Host, transport LZ4, session lifecycle, complete Player loop, or a playable Unity login. Frozen historical NEW32/36 bridge work is outside this change.

## Reproduction (Python only)

From this sidecar, run `python source_fixture_reader.py`, `python compare_source_fields.py`, `python selftest_comparator.py`, and `python verify_fixtures_and_pins.py`. They read the named candidate/source directories; output stays in this review directory (except explicit comparator output path). No SDK, network, GS execution or emulation is needed.
