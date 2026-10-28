# Original angle table selector — required distance and real table storage

One complete FDE516D81..516EDB /346 bytes /one direct call recovered. Full original
ELF/architecture/PT_LOAD/FDE/bytes/instruction verification PASS. Distance506118
(102 bytes) is separately pinned/disassembled, NOT implemented.21 local C# cases
/26 checks /953 storage-and-distance operations PASS; normal and poisoned-ancestor
copied builds agree,0 warnings/errors. No original binary execution/emulation.

## Exact behavior

Equal coordinate pairs return−1 before distance or table reads; distance0 also
returns−1. Otherwise ratio=wrap32((toY−fromY)<<10)/signedDistance. Scan indices0..31,
retaining best while table[index]>=ratio. Best starts−1. Subsequent reads of best,
best again and best+1 are fresh independent GOT1E8A8B0→root→table observations.
Compare wrap32 differences; tie keeps best, strictly greater lower-distance moves
to best+1. Finally reflect as64−best when wrap32(toX−fromX)>=0 and best!=0.
No Atan2, degree conversion, absolute-distance repair, interpolation or modulo.

No clamping is added to best−1 or returned65 under adversarial explicit test data.
Such tests provide valid memory at the accessed negative index; they are NOT claims
about actual game table contents. All accessed storage must be valid. Native IDIV
fault cases, invalid memory, arbitrary floating environment and lifetime races are
outside the equivalence domain; the C# code does not convert them into success.

## Still required

IAngleDistance.Distance506118 has no fallback. Its source performs wrap32 squares
and sum, then signed int→SSE float32→double→sqrt@plt→truncated int. This differs from
ordinary double-precision Euclidean distance; the external sqrt/floating conversion
behavior is not silently invented. Original Sin table values/initialization and two
memory projection methods remain required. Tests use an explicitly synthetic
linear table and explicit distance values, not recovered trigonometric contents.

Cases cover same-point/distance0 early exits, manual table ties/rounding,positive
and negative dx reflection,wrap dy shift/dx sign,best−1 behavior,fresh root/best
reads,negative distance not repaired, and missing required distance/table failure.
This narrows Probe's Angle516D81 algorithm; WorldFlag and Distance plus real runtime
identity/storage remain unimplemented. No navigation/movement/skill execution or
production AI is enabled, and no frozen previous package is changed.

Run tests/AngleCheck.csproj and verify_source.py --elf
cloudlane-task-native-inventory/derived.data. Source provenance and complete
instructions are pinned in source-map.json/evidence. Author tests are pending
independent root review. No original GS/Lua run, production edit or Git write.
