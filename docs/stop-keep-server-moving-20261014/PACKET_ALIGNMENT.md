# Source packet alignment and naming migration

Original source: balbalbal-tech/jian2Code at
28a9d045635b830e32b03ef55364de13c1c4f6d8. Payload offsets below exclude the existing
transport header. All vectors are three binary32 values in X,Y,Z order. Existing
codec fixtures use little endian; original NetBuffer uses native writes/BitConverter
rather than a portable endian-negotiation abstraction.

## Direction-specific contracts

| Packet | Payload, in order | Bytes | Original writer/reader |
|---|---|---:|---|
| C2S48 | speed-sync instance u32 at0; position vec3 at4; direction vec3 at16; current absolute path count u32 at28 |32| GameSession.SendHeroMovePathSync:1804–1815 |
| S2C48 | object GUID u64 at0; discarded u32 at8; position vec3 at12; direction vec3 at24; path count u32 at36 |40| GameSessionHandler.HandleMovePathSync:3332–3345 |
| C2S49 | speed-sync instance u32 at0; position vec3 at4; direction vec3 at16; isKeepServerMoving bool-byte at28 |29| GameSession.SendHeroMovePathStop:1817–1827 |
| S2C49 | object GUID u64 at0; discarded u32 at8; position vec3 at12; direction vec3 at24 |36| GameSessionHandler.HandleMovePathStop:3348–3365 |
| C2S54 | sum(costTime) float at0; move speed float at4; speed-sync instance u32 at8; repeated position vec3, direction vec3, costTime float |12+28N| MoveProver.SendAllAllPathFrags:74–98; Enable called with54 |

There is no fragment-count field in54. Its supplied sender only flushes when N>0.
There is no supplied mobile-server54 decoder and no54 handler registration in the
inspected GameSessionHandler registration list. Do not label a reconstructed
server decoder or proof policy as recovered from these client-only sources.
The current patch adds neither48 nor54 acceptance to the limited runtime profile.

NetBuffer.Write(bool):125–128 writes0/1. Read(out bool):200–203 accepts every
nonzero byte as true. Write/Read(Vector3):339–347/302–310 use X then Y then Z.
The patch preserves this complete byte behavior, including canonicalizing decoded
nonzero bytes to1 on re-encode. C2S/S2C49 lengths and fields remain distinct.

## Calls, time and spatial interpretation

HeroController.Update calls base.Update before AutoWay.SyncMove4AutoWay.
AutoWay:187–198 accumulates RealDeltaTime only while moving, sends48 at strict
sum>0.1f and zeroes the remainder. It is not a catch-up timer or server clock.
Natural completion invokes First/Move/Last synchronously; HeroController:291–297
sends49(false) for natural and explicit control completion. Pause sends its
isKeepServerMoving argument, suspend sendsfalse; resume/awake sends47. The OffMesh
caller at AutoWay:106 passestrue, but does not define the general bool meaning.
All47/48/49 sends first flush pending54 movement fragments.

Movement costTime is seconds of actual subsegment movement (distance/speed),
not an absolute timestamp, server frame or granted time budget. Speed is Unity
world-coordinate distance per second. Wire position is the local net Vector3;
wire direction is a vector, not GS's packed discrete direction. No conversion
from those world units to meters or PC GS native units is established.
54 sum is a binary32 accumulation of pending fragment durations, reset by flush.

S2C48 changes current path index and invokes existing-path speed smoothing; its
netDir argument is not used by that geometric smoother. S2C49 clears path
moving/turning and starts smooth stop, with no completion callback or immediate
49 echo. Direction sentinel check is netDir.y<2147483647 represented as float;
accepted direction is passed through the Unit/Locatable direction setter. Smooth
stop uses real frame delta, whereas ordinary Hero movement caps delta at0.125.
No discarded u32 is interpreted as a path ID or ACK by the original consumers.

## GS cross-check, bounded negative result

The source-backed PC queued command entry663bd4 reads command and integer operands,
then5aca52 admission. The five-slot FIFO dispatch5af3cc invokes command1/2 before
the same accepted frame's action callback. Command1 changes action toidle; no
reported client P/D is imported. PC notification64935a serializes0x26 plus source
ID, command and three operands under AOI recipient logic. These are command
operands, not a guaranteed post-step authoritative position. Natural/blocked stop
helper5b6276 itself does not construct a mobile49-equivalent endpoint packet.
PC sampled position64a280 uses0x25 and native coordinate/action packing; explicit
relocation6401f0 has separate commit/removal behavior. Those records are not
mobile48/49/54. Native region/cell/fraction1024 positions,64-direction stepping,
near-distance rules and accepted18Hz callbacks do not establish a historical
Unity coordinate bridge or identical interpolation timing.

Prior full static contracts are referenced in the accompanying input pins. This
pass does not invent a mapping, threshold, terminal ACK, extra simulation step,
or proof validator. GamePlugAnti is not used as movement-correction evidence.

## Minimal API correction and compatibility

Only semantic name changes from OffMesh to IsKeepServerMoving. Host still rejects
true in its deliberately finite ground-only profile. It still enqueues exactly
the same command1 forfalse, ignores reported position as authority, preserves
FIFO and persists the same canonical results. Existing normal movement is unchanged.

Repository-wide inspection of the retained official source found only property
reads and positional construction for this DTO: codec, one Host read and four
regression tests. No old named constructor argument, with{OffMesh=...}, record
reflection use, persistence or JSON consumer of MobileStopRequest was found.
No claim is made about external consumers outside this repository snapshot.

The record constructor remains positional in the same order and deconstruction
keeps the same four values. Named source construction now uses IsKeepServerMoving;
external callers using OffMesh must update. Default System.Text.Json now emits
IsKeepServerMoving instead of OffMesh, with NO legacy alias or duplicate bool
field. This is an intentional JSON/source-API name change, not blanket external
compatibility. This DTO is sent by the explicit binary codec, whose wire bytes
are unchanged. Tests explicitly check both bool values, all256 decoded raw bytes,
named/positional construction, record equality/with/deconstruction and canonical
single-field JSON roundtrip.

Original receive guards are also consequential: S2C48 resolves a Player before
reading the trailing fields; S2C49 first resolves a PlayerController then its
Player. Unknown objects skip those reads in the shown handler. The handlers do
not demonstrate the rebuilt codec's strict all-payload/finite-coordinate policy.
Current managed input validation remains unchanged, and is not recast as native
malformed-packet equivalence by this naming correction.
External precompiled assemblies that referenced get_OffMesh must be rebuilt; this
is not .NET ABI compatibility. Record diagnostic ToString also uses the corrected
property label. No binary-wire endpoint or saved gameplay schema is changed.
