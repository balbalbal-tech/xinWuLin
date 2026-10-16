# Avatar actual loaded-world slot

This finite cross-version admission now binds the actual allocator-owned world to the Player's same shared-pool NPC. It restores only the knownness/value of NPC+74. Region/cell/offset/context and+70 remain unchanged; it does not complete native migration, enable kind5 walk, or activate positive-Player script execution.

## Source and corrected prior assessment

Fixed original GS5988037 / static ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf:
- Full4CA9F6 writes its input world index at4CAC0C toNPC+74. Only a separate branch for index>0 reads WorldSet[index]+C and writes NPC+70 at4CAC37. Player fresh allocation4CB3F0 initially supplies-1; a loaded admission is a later explicit transition, not constructor zero.
- Same-server transfer640C41 writes the resolved destination world index toNPC+74;640C4B separately writes mapID to+70, followed by region/cell/offset writes. This patch restores only the independently evidenced world scalar within the existing NEW metric relocation transaction, not those other native stages.
- Loaded-world allocation6E7430 uses actual successful-load array order, not mapID sorting. Current finite two-world deployment retains original selected assignment order and produces real owner.WorldIndex values independent of GS instance/template100/105 or mobile25/8.

The earlier NPC context assessment initially described raw seed100 as a live value. That was incorrect: BindMetric explicitly marks Location unknown, and HeldCurrentBridge supersedes construction bytes. Before this patch, live+74 is UNKNOWN. Historical seed100 must not leak through or be used as native SubWorld.

## Actual ownership and commit

Existing Host InitializeMobileTypedRegions calls CreateTypedRegionMembership with the exact live allocator result before any Player admission. The registry now borrows that immutable world owner, requiring matching navigation/map reference identity, no existing roots/reservations for first binding, and refusing replacement by another owner even if numeric map IDs match. The world remains owned by the world set.

PrepareMetric's existing BindMetric is followed by a narrow source-world binding only when the registry has that real owner. HeldCurrentBridge overrides exactly the four bytes at+74 from this separate authority. Its other source-location bytes remain unknown. Unbound profiles keep the previous unknown behavior; no default zero/100 is supplied. A retired world causes an explicit lifetime failure, not an authorized historical integer.

BoundedTransfer captures both actual source and destination world owners in its private spatial preparation. Prepare/Validate require both live, matching actual source/target navigations. A bound-to-unbound or unbound-to-bound move is rejected; old unbound-to-unbound behavior stays supported. Prepare/Abort do not change the source field. The existing no-external-callback commit changes the same root's world authority with the metric binding, after all validation and before publication; no new Player/NPC or source UID is allocated. No source+70/region/position defaults are inferred.

ReadPlayerSubWorldIndex is a narrow current paired-root reader, resolving the published live registry handle and exact P+178/P+180 association before reading root+74. After migration the old registry/wrapper fails its existing removal/retirement checks. A retained raw root is the same actual NPC and naturally observes the new owner; it is not itself an authenticated connection capability.

Existing Host portal durability order is unchanged: validated proposal -> durable target replacement -> old selection/typed membership retirement -> CommitBoundedTransfer -> destination publication. Failure before the registry commit leaves the field unchanged. Failure after that commit uses the existing recovery/retirement policy; this patch does not claim a rollback of a successful ownership commit.

Metric speed, FIFO, current command, region projection, and movement distance are unchanged. This is an explicit NEW field-admission repair backed by the original field meaning, not a claim that all original AddPlayer/6406DA side effects now execute.

## Validation

Final focused run naturally exited 0 with 29 actual paired-NPC world-slot lifecycle checks. Build 29229 completed Debug with 0 warnings / 0 errors. Actual tested cases include admission, direct +74 reads, other fields remaining unknown, abort, commit preserving the same root, stale/unpublished handles, unbound profiles and retired-world rejection. This is a core/registry check, not a new Host TCP run. No Windows execution.

Earlier attempts remain local: 28162 SDK home configuration failure; 96919 cancelled state read with no verified terminal result; 62236 compile failures corrected by using the actual public IsRetired property and renaming a local; 29229 and two resource-path runs lacked a required navigation file. None is counted as a passed runtime check. Final run used both exact navigation resources in a dedicated resource root.
