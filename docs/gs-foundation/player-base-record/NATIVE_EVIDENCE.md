# Original packed player base-record evidence

Original GS static-only, exact ELF and FDE hashes in SOURCE_PINS.json. Nearest objdump symbol labels are not function identity claims.

- 51f870..520d7e references literal `LoadPlayerBaseInfo` at VA136d840 and the CRC log literal at VA136bdc0. This module does not claim the surrounding CRC/envelope path is recovered.
- 51f920..51f938 obtains base-block pointer from the signed DWORD envelope offset at +0x0a. The caller must already provide the exact block here.
- 51f939..51f949 reads signed16 level from base+b2; 5200af..5200bf stores NPC+d6. 51fef7 assigns NPC+15c=5.
- BA→NPC1814 Strength: 51ff05 DWORD read, 51ff0b zero-extends low16, 51ff12 DWORD write.
- BE→NPC1818 Dexterity: 51ff1c read, 51ff28 WORD write. Prefix consumer sign-extends this WORD.
- C2→NPC1820 Vitalty: 51ff33 read, 51ff3f WORD write. Prefix sign-extends.
- C6→NPC181c Energy: 51ff4a read, 51ff50 zero-extends low16, 51ff57 DWORD write.
- CA→NPC1822 Observe: 51ff61 read, 51ff6d WORD write. Prefix sign-extends.
- 51ff78..51ffeb logical-right-shifts each DWORD16. High halves go BA→182c, BE→1830, C2→1838, C6→1834, CA→183c. All are unsigned high16 in DWORD slots.
- 51fff5..51ffff loads base+69 to NPC+d2; later prefix consumes signed8. 520061..520081 sets owner key4 from base+EA; 52008a..5200aa sets key3 from base+EE. These are not inferred current-host injury fields.
- 520a93 calls the original recompute entry after loading; this managed module only exposes the separately recovered five-stat prefix input snapshot.

Writer 5230e0..523faa: 52315b..523168 zeroes0x1aa bytes and 523f9e returns incoming block offset+0x1aa, proving the426B size. The original writer populates many other fields not recovered here. It is not equivalent to the managed opaque-preserving patch convenience.

The five source stores are Observe5237d3→CA, Vitalty523801→C2, Strength52382d→BA, Energy523859→C6, Dexterity523887→BE. Each uses `(capExtension <<16) | (base &0xffff)` in32-bit arithmetic; upper cap bits and upper base bits are deliberately discarded. Signed16 source loads are sign-extended and then masked. Native write instruction order is retained in EncodeNative. Projection ordering is Strength,Dexterity,Energy,Vitalty,Observe; byte layout is Strength,Dexterity,Vitalty,Energy,Observe.
