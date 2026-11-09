# Held same-region motion in the finite world update phase

`MoveHeldSameRegion` is a new partial entry on the existing finite missile owner.
It reads movement kind+24 and signed velocity fields+A8/+A4 from the actual private
body, not a detached caller copy. The caller explicitly supplies the template lookup
observation, terrain/collision AL observations, step argument and selector21 result.
A template observation must identify the same body+28 template ID. No terrain layer,
collision effect, script callback, live template registry or direction table is faked.

The method executes the existing recovered substep, normal cell projection and
neighbor resolution components, then commits the five position fields to that same
held byte image. The canonical node remains in its actual owned region list.
Only same-region commits are supported. Unknown inputs preserve the body. A resolved
region change stops BEFORE position writes (NEW conservative preflight), whereas the
original caller writes position and then performs migration. This boundary must not
be reported as original cross-region partial execution or successful movement.

A returned0/1/2 substep value is not a hit boolean. Source terrain AL1/3 map to2;
collision nonzero maps to1. This entry returns those values but does not perform the
caller's phase2/phase3 changes or subsequent skill callbacks. Relative-position
selector branches remain unsupported. Zero delta returns the recovered no-write
result. Single-carry arithmetic is retained, with no invented arbitrary-distance
normalization. Membership/world/count validation is a NEW finite-owner precondition.

The runnable composition test uses `MissileFramePhases`: finish all message handling,
perform this actual held movement inside the later update callback, explicitly enqueue
a synthetic retirement message, observe the moved object still active, then release
it in the next frame's message phase. Enqueue is a test operation, NOT a claim that
movement itself caused retirement or that phase3 producers have been recovered.
No per-frame missile traversal, source lifetime/collision callbacks, frame increments,
vertical-step timing or real Host entry is implemented here. Frozen files are unchanged.

1274 checks passed across181 signed delta fixtures and unknown/cross-region/terrain/
collision branches. Standalone Release build zero warnings/errors. The two existing
source disassemblies were freshly compared byte-for-byte against the hashed original
derived ELF;38 existing instruction pins also passed. No original binary execution,
full Client build or unsupported source reinterpretation was used.
