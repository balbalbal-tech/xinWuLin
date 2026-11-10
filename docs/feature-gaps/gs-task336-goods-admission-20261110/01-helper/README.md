# GS 74f234 prerequisite: fixed-byte closure, not full equipment permission

Static data-only review of original GS revision 5988037fa7f800370581c30c23d3b12a37655a9c. Existing decoded ELF is 26,589,960 bytes, SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. It was found under an existing audit's `derived.data` name, not regenerated or downloaded. Only readelf/objdump and Python byte parsing ran; no original instruction, loader, native library or GS server was executed. Disassembler nearest-symbol names are stripped because they are not names of these functions.

## Exactly established

1. Caller slice 764166–764196 loads a pointer from `[rbp-0xa8]`, dereferences its `+8`, passes that value as RSI and the item-like pointer `[rbp-0xb0]` as RDI. The direct E8 call at 76417e resolves exactly to 74f234. Zero return takes an immediate return-zero branch from the surrounding eligibility function.
2. FDE establishes complete function 74f234–74f287 (83 bytes, SHA256 016d169b02e9c0dedbe3512c8a29110c10ced20a4f8c45c9fec81c5bc3bb10b0). It adds 0x68f8 to the second argument, passes constant index 0x150 (336) to 7e61e2, reads DWORD first-argument+0x4dc, and returns signed32 comparison `field <= returnedValue` using SETLE. It changes stack locals only. There is no null-pointer check in this leaf.
3. FDE establishes complete getter 7e61e2–7e6212 (48 bytes, SHA256 e3d8be4ca617b92812d4600c70c2c7a5081789333472f12540272b0bf4b230a3). Signed index outside 0..65535 returns zero; otherwise it reads DWORD `base + index*4`. The constant336 in this caller is within bounds. Hence the compared read resolves to second-argument+0x6e38, without a speculative property-name assignment.
4. evidence.json includes all bytes, slice hashes, exact direct-call encodings and complete-FDE assertions. Three asm files show only the selected spans.

## Explicitly not established

- This is not the previously recovered required-level field at item+0x8c. Calling it a level check based on the equipment table would be incorrect.
- The producer and semantic identity of item+0x4dc, and the producer/name/lifetime of attribute slot336, remain unknown in this slice. No original career, faction, gender, level or NEW alias equivalence is inferred.
- Null validity, ownership of the caller's nested +8 pointer, actor initialization, all earlier eligibility branches, 74df46(arg7) and later CanEquip script behavior are outside this closure.
- Signed comparisons matter, including negative inputs. No positivity clamp or default permission is added.
- A passing leaf is only one prerequisite on this observed path, not proof of equip transaction success, atomic replacement, bag capacity, permissions or recovery compatibility.

## Reconstruction impact

No production code or rule changed. This evidence prevents incorrectly merging original level metadata and a distinct attribute-index prerequisite. It is a separate source-review candidate, not part of the previously approved eleven-document package or a gameplay/runtime test result. The next bounded recovery would identify actual writers of +0x4dc and slot336 before assigning gameplay semantics.
