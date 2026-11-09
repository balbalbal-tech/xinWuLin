# Finite held missile release and reuse

This extends the previously published creation owner, not Host registration or gameplay.
It operates on the same private body images, real managed intrusive nodes and index
permutation used by creation. Frozen runtime candidates are unchanged.

## Evidence and implementation

The pinned original `695770` calls `6cf252` to unlink, resolves the template using
body+28, reads **template**+20 (not body+20), and conditionally performs association
cleanup. A non-null skill pointer at body+30 introduces another virtual-call branch.
After those branches it calls `e23670` at695b31, then `f6108e` at695b42.
Evidence: ../missile-body-reset-20261108/source/695770.asm and SOURCE_PINS.json;
region unlink evidence: ../missile-region-membership-20261108/source/.

`ReleaseOwned` requires an explicit matching template-ID/field20 observation.
Unknown template, field20==1 or non-null skill pointer stops **before mutation**.
This is a NEW conservative preflight, not the original partial-execution semantics:
the original has already unlinked before its template/association branches.
No callbacks are invented or acknowledged as completed. Stable external observations
are required; this is single-threaded and not a template registry implementation.

Inside the supported canonical same-world domain, the owner unlinks its actual node,
mirrors count0 to body+114, performs recovered body reset, and releases the actual
active index. Checkpoints prove index publication is retained until body reset and
removed afterward. Re-creation selects the released ID through the actual recovered
permutation, reuses the same held slot/node and appends it to the region tail.
Header and tail bytes outside the original reset range remain untouched. Managed
node references are maintained by the intrusive list, not encoded as native pointers
in the byte image. Body reset does not itself implement node lifetime.

Invalid/beyond-owned indices are safely rejected (NEW bound); retired identity is a
no-op. Noncanonical membership throws before mutation. Unexpected mutation exceptions
make the owner fail-stop, with no invented rollback. No dispatcher/0xFA1 consumer,
association cleanup, native pointers, dynamic region activity, live skill factory,
capacity producer, collision or gameplay loop is connected here. The raw ID API has
no generation token; this component does not make delayed stale commands safe.

## Verification

- Release/reuse: 8588 checks, 31 pool sizes, 20 cycles each; rejected observations,
  non-null skill, stable headers/tail, node order and staged active counts.
- Existing creation regression: 1625 checks.
- Both small Release builds: zero warnings/errors. No full Client build attempted.
- Fresh derived binary hash, six function byte ranges/FDEs and memset relocation:
  1816 bytes verified. Original binary was read only, never executed.

Run using the existing cloud toolchain, then:
`dotnet build tests/MissileReleaseSlice/MissileReleaseSlice.csproj -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false`
`dotnet tests/MissileReleaseSlice/bin/Release/net8.0/MissileReleaseSlice.dll`
