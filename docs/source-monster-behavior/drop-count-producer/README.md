# Original drop-count producer and identifier side effects

**Closed:** column-to-packed-count producer and bounded text conversion. **Still closed to runtime:** death/drop activation and ownership/transaction integration. No original binary ran.

## Producer chain

The original NPC loader FDE `[0x5f6eec,0x5f7db2)` reads one-based column 38 into template+0x94 (drop-file text), then one-based column **39** into a temporary 128-byte string buffer with default text `0`. At 0x5f7864 it calls `[0x4b3a3a,0x4b3b5e)` and stores EAX at local template base `rbp-0x5c0` plus **0xe4** (`rbp-0x4dc`). Actor construction copies template+0xe4 into actor+0x1220 at 0x5adbb0–0x5adbc0. This closes the previously missing link to the repetition consumer's packed field. It does not authorize creating an actor or granting a drop.

The fixed table hash is checked by the arithmetic checker. All 4952 source rows have either empty text or decimal values 0..50 in zero-based column38. No source row there uses a semicolon range. Their exact frequency map is in `evidence.json`. Empty source text and native default `0` both produce zero in the supported path, without assuming the table virtual method's missing-cell behavior.

## Native conversion

The native function initializes its result to zero, copies the input with `strcpy`, and searches the **first** semicolon with `strchr`.

- Without a semicolon: length >7 returns zero; otherwise return `atoi(text)`.
- With a semicolon: terminate the first part there, skip one leading double quote if present, and return zero if this leaves no characters before the separator. Parse the lower part with `atoi`.
- If the entire suffix length (before trimming a final quote) is >7, return zero. Otherwise remove one final double quote if present and `atoi` the suffix.
- Return the 32-bit **addition** `(upper << 16) + lower`, not OR and not independently masked halfwords. Signed values and carries can affect both halves.

Native imports are identified by their PLT entries: atoi 0x44b298, strlen 0x44b3d8, strcpy 0x44b3e8 and strchr 0x44b5c8. Prefix-number parsing and trailing junk are not replaced with strict whole-string integer parsing.

`SourceMonsterDropCountText.TryParse` implements a bounded supported subset. Its **NEW safety fence** rejects length >63, non-ASCII, embedded NUL and an atoi operand outside signed int32, returning false rather than emulating unsafe native copy or undefined overflow. Those are unsupported inputs, not recovered GS rejection rules. Within the supported subset it preserves early zero returns, quote/semicolon order, six ASCII whitespace characters, signs, numeric prefixes and unchecked shift/add. It does not allocate a table, mutate a source object, consume RNG or issue an item.

## Identifier helper is stateful, not a guessed killer ID

The earlier consumer's helper 0x53b5bc calls 0x53b546. That helper requires input byte+8==1 and DWORD+0>0, then looks up a container through registry pointer `[global+0x12a9f0]` using 0x5414aa. Null or missing container gives zero.

For a present container, 0x53b5bc branches on byte+0x15c:

- Mode1 returns sign-extended WORD+0x164.
- Mode2 compares DWORD cursor+0x160 with **signed BYTE**+0x154. If cursor >= that bound, writes cursor=1; otherwise increments the cursor. It then calls 0x54e090 with that mutated cursor.
- Other modes return zero.

Helper 0x54e090 scans exactly eight signed 16-bit entries at +0x166. For nonzero requested ordinal it returns the positive entry at target rank obtained by 32-bit wrapping `ordinal-1`, followed by clamping a negative result to zero; if none exists, zero. Its ordinal-zero branch instead returns the first positive entry unequal to signed WORD+0x164. The consumer falls back to its initial identifier when the selector returns zero, but the cursor mutation has already occurred.

These are byte/side-effect contracts, not a proved party, loot-owner or killer policy. Container lifetime, registry membership, mode invariants and caller eligibility remain unknown. No ownership module was invented from the suggestive layout.

## Checks and next boundary

Exact production source compiled with checked arithmetic and no stubs: zero warnings/errors. **4991 cases pass:** 39 boundary/safety cases plus all 4952 hash-pinned source count cells. Checker usage from repository root:

`dotnet run --project tools/source-monster-drop-count-text-check/SourceMonsterDropCountText.Check.csproj -c Release -- server-business/Online/CombatTestMap/Resources/npcs.original.txt`

This runs text/arithmetic checks only, not original code or gameplay. The parent still needs aggregate Host compilation. Remaining runtime barriers: complete caller eligibility, container/identifier authority, shared RNG sequencing, and item allocation/placement/rollback/save-replay contracts.
