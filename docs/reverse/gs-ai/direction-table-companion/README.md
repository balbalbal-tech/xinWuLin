# Direction-table wrappers and signed scaling lookup

3 complete original FDEs /153 bytes /2 calls recovered and statically verified:
5D7854,5D787E and4C16D0.65 C# scenarios /66 checks /42 strict memory operations
PASS; normal and poisoned-ancestor copied builds identical,0 warnings/errors.
Preflight scan evidence records existing C# references: no preexisting recovered
Lookup5F816A or direction body was found; RegionUid is not reimplemented.

Direction5D7854 reads GOT1E8A8B0 then QWORD[root]; Direction5D787E reads
GOT1E8C050 then QWORD[root]. Both pointer reads occur **before** range rejection.
The common helper rejects direction<0 or direction>=divisions with−1, otherwise
computes signed index = wrap32(direction<<6)/divisions, then sign-extends index
before *4 and reads that exact DWORD from the table. Division truncates toward0.
The accepted domain necessarily has divisions>0, so division by0 and INT_MIN/−1
cannot occur through this original guard. A wrapped shifted numerator may be
negative; no invented clamping/modulo/sine/cosine recalculation is used.

The symbol labels indicate Sin/Cos roots, but **original table contents and
initialization are not provided**. Two real storage projections remain required;
tests supply explicit arbitrary table entries, not claimed original trigonometry.
Fresh root/table reads, invalid-range wrapper reads, signed extrema,64-direction
normal indices, manual360/3-division vectors, negative scaled index and wrapped
addresses are tested. Missing storage fails rather than returning a default value.

This directly narrows ValidationCore's type14 target-offset direction dependencies.
No frozen ValidationCore is changed and no Navigate5EA968/Template lookup, original
actor/manager/region lifecycle, production storage or GS↔Unity identity is supplied.
It is not evidence of successful original skill execution or production AI.

Run tests/DirectionCheck.csproj with the pinned local .NET SDK. Run verify_source.py
--elf cloudlane-task-native-inventory/derived.data for whole-ELF/architecture/
PT_LOAD/FDE/bytes/instructions/calls verification. Source provenance is pinned in
source-map.json. Author tests are not independent root review. No original GS or
Lua execution/emulation, no production/Store change and no Git write.
