# Recovered missile cell probe feeding held movement

The original6cf71c differs from NPC movement6cf854. It takes the low4 bits of the
raw DWORD as value, bits4..7 as shape. Shapes2/3/4/5 clear the value on u+v>32,
u<v, u>v, u+v<=31 respectively. A remaining nonzero value returns immediately.
A zero result, including one cleared by shape, then reads overlay+1570; nonzero
returns5. Otherwise overlay+1170 nonzero returns4, else0. Unknown observations remain
unknown and are only required when the source branch reads that layer.

`MissileCellProbe` implements this exact leaf on explicit observations, including
signed comparison and wrapping sum. It does not silently substitute zero for a layer.
Raw terrain and overlay indexing differ: source raw address is+170+4*(32*x+y),
overlays are+1570/+1170+(16*y+x). The observation callback receives named cell keys;
no byte-array address layout or live layer producer is invented.

`MoveHeldWithCellProbe` connects the leaf to the existing held movement/migration
owner. e250ba passes CURRENT body region/cell/fractions and zero offsets to6d9e28,
not predicted velocity-displaced position. In the NEW limited canonical domain
x0..15,y0..31,fractions0..32767,6d9e28 performs no carry or region change and supplies
u=fractionX>>10,v=fractionY>>10. The resulting byte feeds the existing terrain gate.
The template type2 branch skips terrain observations entirely. Other template types
still need separately observed collision outcomes when requested.

Noncanonical coordinates stop at TerrainQueryUnsupported before observation or
mutation. This includes fraction32768: native terrain query uses>=32768 carry,
whereas the recovered position writer carries only>32768. Reusing the movement
projection to query that boundary would be incorrect; it is deliberately unsupported.
The observation callback must be stable, read-only and nonreentrant; this is not a
security capability or dynamic scene registry. Missing layer or template observations
do not become passable terrain. Value5 is not itself a native-return2 blocker: the
existing e250ba gate blocks terrain AL1/3 specifically. No hit or damage is implied.

278798 checks passed, including all16 shapes/16 values with u/v0..32, the shape-clear
then overlay witness, unknown-layer gates, held position unchanged on blocked/unknown
terrain, actual position commit for value5, type2 callback bypass and32768 rejection.
Small standalone build zero warnings/errors. Fresh ELF/FDE checks:6cf71c312 bytes;
query/caller evidence3 functions2884 bytes. No original execution or full Client build.
Frozen runtime entries unchanged; real terrain/overlay production, arbitrary query
normalization, candidate collision callbacks and Host integration remain unresolved.
