# Global anti-punish countdown

Fixed GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf, static inspection only. Startup4B0609/4B061A explicitly initialize global+172C48/+172C4C to0. Registered Lua SetPunishFlagEnable E5E3E8 (table1899B80 and189C870) converts argument1 via Lua number then signed32 truncation; >0 writes flag1 and270 frames, otherwise flag0 without resetting countdown. All branches return zero Lua results. This managed leaf accepts an already Lua-converted number; it is not an installed Lua callback.

WorldSet6E8049..6E8099 checks signed countdown>0, decrements32bits, then clears flag when the new countdown is exactly0. One call represents one reached frame, not a second or timer callback. 8F7244 reads flag for punishment-state processing; this is separate from the AntiPlug screenshot configuration.

NEW boundary: one serialized managed owner provides the two actual fields; it does not emulate concurrent changes of the native global GOT between reads. Constructor and setter state persist on that same owner. No complete WorldSet prefix, native0x60 sender or mobile time-packet mapping is enabled. In particular, native0x60 is5bytes(frameU32) and has no established jian2Code consumer; mobile4/5/6 carry other time semantics and are not substituted.

2026-10-15: single Debug source-linked console compiled with0 warnings/errors; session6638 naturally exited0,16 checks passed (initial state,270-frame expiry,disable retaining countdown,re-enable reset,fractional/invalid signed32 conversions). Existing Configuration SDK default source inclusion picks up the new source. No full Host or original GS execution was performed.
