# Configuration read guards: parent integration

This packet hardens existing medicine configuration reads and the existing NEW CombatTest rules-file entry. It adds no gameplay, source admission, AI behavior, policy activation or save migration.

## Actual compiled source evidence

- Base publication: `f6e4c2cdc07c50906b3694c53a67c3c2d079bad2`.
- Actual Host build: **0 warnings / 0 errors**. DLL `40a548af149beca211233c7e190e5e23a606a046a487165544712b4823ebc55b`; PDB `535b59d4d034050d69cd926bbfff7e8ebcd42d48c2d38f172757db44e8383135`.
- **687 source documents / 0 mismatches**. Relative to Host `50e418f9897a2f9f4ffeeaf66a29d5f9eef90d653092edb35636c4bafed595b0`, exactly three existing Host source documents changed and one reader helper was added. The four selected source hashes match frozen packets and the captured PDB. All other historical Host document hashes and Host embedded resources match.
- Recorded AssemblyRef names/versions match; **referenced DLL byte equality is not claimed**. Later unrelated source changes do not rewrite this captured proof.
- Actual preflight build: **0 / 0**. All **89 lines** exactly equal corrected V15, SHA-256 `6ed68f8272383c6bc56206c6aa068fdaf595dc99f375983b6eef0ca3b5f74e4f`. See the [dated result](preflight.v15.20261025.jsonl). No changed source overlaps V15's 84 reviewed source pins; no historical lock or attributes change is needed.

Exact inputs, preimages, source deltas and evidence fingerprints appear in [parent-integrity.json](parent-integrity.json). V15 parity preserves existing coverage; it is not new execution coverage of these readers or services.

## Consumer and failure boundaries

| Change | Actual existing entry | Preserved boundary |
|---|---|---|
| [Medicine bounded reads](../../item-configuration/medicine-bounded-read/README.md) | Two catalogs replace their three prior size-check/read patterns with one handle and one Length observation. The registry's original usable comparison copy also gains a 1 MiB limit. | Initial size error families remain; truncation and growth have explicit suffixes. Policy SHA verification remains before JSON duplicate/type/domain checks. Shipped files, source pins, enabled state, grant/replay ownership and stored schemas are unchanged. |
| [CombatTest duplicate entry guard](../../combat-test-config-entry/README.md) | Load first deserializes into a pure unpublished record, checks the same text recursively for duplicate decoded names, then validates and returns. | Existing serializer syntax/shape/unknown-field exception subtypes remain. Defaults and valid unique-rule JSON/hash are unchanged. Duplicate last-key-wins input now fails; no global serializer or gameplay formula is altered. |

Medicine allocation is bounded to the captured length in **1..65,536** or **1..1,048,576 bytes**, followed by one EOF probe. The original usable file is **115,583 bytes**, SHA-256 `3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7`. The added limit therefore accepts the same authenticated original bytes. It does not establish a full filesystem snapshot: same-length rewrites, growth after the probe and path identity remain outside the guarantee. Other operational errors propagate; complete failure-timing equality is not asserted.

CombatTest's rules and nested policies have only pure default initialization and auto-init properties. The custom `Known<T>` converter does not match them. Serializer and document parsing both reject comments/trailing commas and use effective depth 64; duplicate comparison is Ordinal, matching typed case sensitivity. Escaped equal property names collide. The local record is never returned before uniqueness and existing validation succeed. This patch does **not** add a size budget to its existing `File.ReadAllText`.

## Recorded checks, not new service execution

- Medicine's historical pure-reader component recorded three stable size boundaries, eight initial length rejections, one controlled-stream growth case, one truncation case, and byte parity for four shipped files. It used no Host dependency. The reusable supplement links the helper source directly, but its new path/source-hash arguments were **not rebuilt or rerun**.
- NPC's historical component compiled the changed rules against frozen Host `50e418...` and recorded **37 configuration-only checks**, including eight duplicate forms, valid complete JSON/hash parity, error subtype parity and explicit missing/empty paths. Retain that old Host for comparative reproduction; the newly integrated Host is not its own independent baseline. No combat or service was run.
- The actual integrated Host compilation, PDB identity and V15 parity are complete as recorded above. Neither component run is reclassified as execution of Host `40a548...`.

Frozen worker documentation may still state parent integration is pending. This dated report resolves only **compile/PDB/preflight integration**, preserving the historical component boundaries.

No new builds/tests, reader runtime checks, services, Stage/grant/replay, user-save mutation, original GS/Lua, server entry point, listener or broad gameplay/renderer validation was run by this assembly. Git publication and remote preimage verification remain separate.
