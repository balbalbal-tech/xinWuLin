# NEW exact-entity typed Region membership

This optional component attaches actual current Registry entities to actual typed
World/Region chains using the published current-state source-point reader. It is
not Host/AOI activation or a restoration of native Region field storage.

## Recovered source boundary

Fixed GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf,
static only. The already-published region-migration study identifies:
- 6CEFFC..6CF0D2 add NPC: actual NPC pool resolution, count at NPC+10C must be0,
  embedded index node at+F0; kind+15C==4 selects Region+38, others Region+08.
  Append then node+1C increment; nonzero activation flag+1924 changes activation.
- 6CF0D2..6CF16B removes NPC: positive count permits unlink then decrement;
  activation processing is separate.
- 6D0E58..6D0EE3 adds Player node+5F48 into Region+C8 only for indices1..1799 and
  actual count+5F64==0; 6D0EE4..6D0F61 removes when count positive.
- 6DD0DE adds mandatory reset(1,0), native region-field writes and other ordering.
  6DD502 adds current/eight-neighbor activation plus optional world+ABC updates.
Those extra dependencies are not satisfied merely by a valid projected region.
This component therefore DOES NOT invoke Recovered_RegionMigration or pretend
that unknown native fields/activation hooks are empty or successfully executed.

Actual admission already writes NPC node index+108 via5AE40E and Player node
index+5F60 in canonical backing. They are re-read and checked against actual
resolved pool identities. Actual current Player+178/+180, link+2FC and flags8720C
are read when the receiver interface requests them. These reads do not make the
sidecar KNodes native+F0/+5F48 pointers or create known raw membership counters.

## Ownership and lifecycle

CreateTypedRegionMembership binds exactly one provider to a live typedWorld
whose navigation/definition objects are exactly the Registry's. World receiver
provider installation/removal uses exact-reference atomic exchange. Every actual
WOR Region owns freshly constructed finite intrusive lists: ordinary NPC, kind4
NPC, and ordinary Player. These are real NEW lists, not guessed original empty
lists. The bound domain is the existing finite metric avatar Registry, not the
entire original global population or ordinary-creature runtime.

Attach(handle) resolves the exact current published unfrozen entry under its
Registry gate, creates the already-published finite source-point reader, and
reads actual current Metric/Spatial binding. No coordinate, region index or
snapshot argument is accepted. The component records actual Entity/root,
persistent Player data owner, shared pool owner and both pool indices. Duplicate
entities across these components reject. It appends separate real intrusive
nodes to the classified region and resolves later receiver reads back to exact
current Player/NPC objects. No original native location/count field is written.

Every read revalidates current handle, entity, raw index backing, root kind,
list ownership, data lifetime and actual source-point reader. If walking changes
the classified region, reads refuse until Refresh() re-reads the actual current
point and moves both sidecar nodes. Refresh is a NEW atomic Registry-gated list
operation, not the full original migration sequence. No frame/tick calls it
automatically. Callers must integrate explicit refresh before relying on it.

Ordinary receiver traversal is backed by actual Player lists. AuxiliaryAtF8 and
all auxiliary resolution operations explicitly throw unsupported, even when the
ordinary list is empty. World.ReceiverFields still throws when no provider is
bound. No AOI traversal/send/filtering is enabled: the recovered broadcast visits
auxiliary after ordinary and must not be invoked as a complete sender with this
partial provider. Source PC29/mobile83/82 ordering remains an independent blocker.

## Transfer ticket and failure recovery

DetachForTransfer unlinks the exact old sidecar membership and returns a one-use
ticket retaining the SAME two node objects, actual Entity/root and persistent P
data identity. It does not move the runtime entity, clear commands, stop motion,
change a lease, or authorize native transfer. The old membership lease becomes
ended. Its later Dispose cannot unlink a new destination lease.

After the separately authorized bounded runtime transfer, the destination must
be published, have the exact current handle, and satisfy its own current reader.
Attach(newHandle,ticket) checks the SAME Entity/root/P data/shared pool, then uses
the destination's actual current position and finite NEW source-point policy.
It reuses both node objects and consumes the ticket only after successful attach.
A different entity, unrelated pool, stale handle or already-consumed ticket fails
before insertion. This component does not modify or automatically run the bounded
transfer commit or its Host integration.

If preparation/commit is aborted before the runtime moves, Attach(oldHandle,
ticket) restores source membership with the same nodes, but by APPENDING them.
Thus source-list order can change; it is explicit NEW recovery, not exact original
rollback or permission to send AOI. If runtime commit has occurred, the old handle
cannot restore source membership. A destination attach failure leaves the ticket
unconsumed and the runtime at its already-committed destination with NO sidecar
membership. Retry only while that actual destination is still valid; otherwise
explicitly retire the ticket. No runtime rollback or fake source restoration is
performed. Disposal of an unused detached ticket retires just these sidecar nodes.

Lease disposal unlinks only its exact current nodes and can clean up after
Registry/world retirement without dereferencing retired entity fields. Provider
disposal removes its active leases and unbinds only itself. Detached tickets have
independent explicit disposal. Stale reads always reject; snapshots and node
identities are observations, not future commit permission.

Validation: final driver24783 natural exit0, .NET8 Debug0 warnings/errors,111
checks passed. Production remained independent of the bounded-transfer core.
Tests use its stable source tree plus these independent files. Actual25→8→25
roundtrip preserves both sidecar nodes, Entity/root and P data; before-publication
attach and stale old leases reject/leave destination intact. Preparation abort
restores source by explicit append; real accepted managed Core frames move across
a region, stale-chain reads refuse, then Refresh changes the actual lists. Native
Location/Context remain unknown. No Host, original ELF, receiver send or visual run.
