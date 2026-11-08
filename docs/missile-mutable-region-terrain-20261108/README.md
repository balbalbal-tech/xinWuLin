# One finite overlay owner for source writes and missile reads

Read-only source investigation identified existing recovered producers:
6cfab6 Add and6d048c Remove, implemented in MovementOccupancy. Mode0 mutates1170;
mode1 mutates1370; mode2 mutates1170 center then independently clipped3x3 at1570.
They are count bytes, with source saturation and sequential partial-write semantics,
not boolean occupied flags. A raw mode is not an NPC kind or TID.

`MissileMutableRegionTerrain` reuses those original leaf implementations without
editing their files. It privately owns the observed occupancy state. Both Add/Remove
and missile observation use one outer gate, so separate internal plane copies cannot
interleave with writes from this owner. The private state is never handed to a second
writer. The immutable raw static grid can come from the original PAK loader, as tested.
This closes the finite composition gap where missile reads could keep a stale copied
overlay after recovered writes changed a different object.

Initial overlay observations are still REQUIRED and nullable. No constructor-zero or
native Ready certification is invented. Unsupported mutation may already have changed
the center: the owner retains it for ReadDiagnostic, marks itself incomplete, and
rejects further mutation/gameplay observation. This fail-stop restriction is NEW;
there is no retry, rollback, later-cell skipping or pretending the original function
returned success. Mode3 remains unsupported. Diagnostic output is not authorization
to continue gameplay.

Caller identity, Ready/entry/leave/movement conditions and mode selection are not
implemented here. Source research indicates Ready6745d6 can invoke6cfab6 after
NPC membership, with kind4 choosing mode2 on that particular path, but other lifecycle
paths differ. This component never infers those calls or applies them to frozen live
regions. It is an exclusively owned finite instance, not an overlay attached to an
existing Host region as a second authority.

Validation uses one fixed original PAK static region and explicitly SYNTHETIC empty
initial overlays. Mode0 becomes probe4, mode2 becomes probe5;100 add/remove cycles
verify the nine-cell footprint and return to zero. These probe values are not damage
or collision booleans. The actual held missile movement consumes the same updated
owner: terrain5 does not trigger e250ba's terrain1/3 block. A partial unknown footprint
fixture preserves center+1 and prevents retry/normal observations.

The original binary was not executed. Two producer FDEs and5025 bytes were freshly
verified against the complete derived SHA. Protected component build/run used the
unchanged120-second/1024MiB group/768MiB process guard, exited0 in13.54 seconds,
peak group361956KiB, no guard trigger or retry. Exact checks in result.json.
No full Client/Host build, real NPC candidate scan, production activation or frozen
entry modification is claimed.
