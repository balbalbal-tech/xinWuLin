# Reached Type15/16 actor-flag branch

The original skills table contains85 rows with Type15 (including IDs40,80,155) and no Type16 row. Fixed source rows and the original dispatch table prove both type values branch to6a13db; the absence of Type16 source rows is preserved. Source availability does not establish any live cast or learned skill.

At6a13db the caller invokes4d48e2(actor,8). That complete getter reads DWORD actor+1448, tests(mask&flags)!=0 and returns0/1. Nonzero rejects via eax0 then caller return6a27f9. Zero jumps6a143b NOP and continues6a143c. The component inlines this existing getter's exact read/mask behavior; it does not claim the getter itself was previously missing. Only the dedicated type branch was absent from the inspected published component paths.

The supplied reader must represent the actual source actor+1448 observation reached after prior resolution and original-type dispatch. It is not a target flag, mobile UI bit, attributeC1 or arbitrary boolean permission. No meaning such as dead/stunned/mounted is inferred for this bit. It reads once per invocation and propagates unavailable-read exceptions. True means only continuation at6a143c.

No generic type dispatcher or combined cast-permission API was added. Other special type branches, original association lookup and later common/state/window checks remain independent and unclosed as a whole. Frozen701 and all previous stop/call surfaces are unchanged. No Host/Client/VM entry invokes this component.

## Evidence

Fixed ELF SHA and original decoded470245-byte skills table SHA verified. The39-byte type branch,1-byte clear continuation and36-byte getter are pinned; original table-relative dispatch offsets are checked for every selected row. Native code was never executed.314 nonquarantined published snapshot heads/2095 relevant unique C# blobs yielded no6a13db/6a13ea address hits. The scan is bounded to recorded paths/snapshot, not arbitrary renamed/unpublished code. Existing Type→18 producer binding is reused unchanged from NativeSkill701/Recovered_Skill701Bindings at6a5af5; no frozen loader was run.

## Validation and resources

131334 checks pass under the unchanged shared runtime lock and120s/1024MiB group/768MiB process guard,3.01seconds, peak299756KiB. They cover all low16 flag patterns, signed extremes, exact one-read behavior, live changing flags, thrown reads, and85 actual table-row dispatch observations under clear/set actorbit8. These are synthetic actor observations, not live ownership or gameplay tests.

Predicted increment<0.4MiB; measured fixture including build output220757bytes plus11511-byte evidence before final prose. Available before2406522880bytes, after2406178816bytes, above2GiB. No large output/stage/copy/cleanup. No push attempted; destination authorization remains pending.
