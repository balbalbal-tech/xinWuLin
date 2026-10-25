# Kill-template field mapping addendum

Depends on the preceding native entry evidence. Same verified ELF, static disassembly only. No task admission or runtime changes.

The function at 0x81422a..0x8146a1 reads the exact literal column names listed in kill-loader-evidence.v1.json. It iterates rows starting at 2, clears a 0xde-byte template for each row, reads the ID into the second component of a two-integer key whose first component is zero, and passes the key/template pair to 0x81b732. This proves the field reader and type-zero key construction, not the duplicate-ID insertion policy.

Field-to-template-to-runtime mapping:

- EventType: numeric temporary stored as 16 bits at template +2 (0x81437e), then CreateHelper's parameter loop sets index 0, runtime +0x16a.
- TargetMap: template +4 (0x814483), parameter 1, runtime +0x16c.
- TriggerType: template +6 (0x8143cb), parameter 2, runtime +0x16e.
- TotalCount: template +8 (0x8144d0), parameter 3, runtime +0x170.
- TargetName: template +0x0e, copied up to 0x40 bytes. CreateHelper calls setter 0x7fa740, which copies only 0x20 bytes to runtime +0x149 and forcibly zeroes byte +0x168. The effective native target string therefore holds at most 31 bytes, not arbitrary Unicode character length. Encoding and split-multibyte edge cases must not be guessed away.
- ScriptFile: template +0x4e, passed to setter 0x7fa7c0 and copied to runtime +0xa9 on its accepted branch; that setter has a separate validation/flag branch, so unrestricted acceptance is not claimed.
- ScriptFunc: template +0x9e, passed to setter 0x7fa876 and copied to runtime +0xf9.

The prior report's tentative field names can now be narrowed: KillTrigger's mode is EventType, its map field is TargetMap, its increment-choice field is TriggerType, and its threshold is TotalCount. Its documented mode/map asymmetry remains present in the bytes; mapping names does not correct it. Native numeric table reads receive a zero default argument, but this does not authorize replacing missing source cells with zero in the rebuilding configuration catalog.

Duplicate IDs remain blocked: helper 0x81b732 forwards to 0x81b8b8 and returns a pointer/boolean-shaped pair. The loader stores that pair but does not branch on it. Without analyzing the insertion/comparator implementation, claiming first-wins, last-wins, or duplicate rejection from this shape alone would be an inference. Upstream event ownership, script context lifetime, reconnect persistence and durable completion receipts remain unresolved. No executable generic Killer condition follows from this addendum.
