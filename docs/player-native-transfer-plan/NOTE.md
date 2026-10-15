# Native same-server transfer location contract

Source: fixed GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf; static 6406DA..641005. NewWorld registration E497BE calls this function at E49C27 with the actual P resolved from global PlayerPool. X/Y conversion E4985B/E49876 is low32 <<5.

This batch provides a read-only, immutable typed location-write plan. No Host caller, region/event callback, packet codec or transfer authority is enabled. Inputs must be actual native values. NEW Unity metric coordinates/mirror values do not establish these fields. The finite validation excludes detached old-world, same-map and unresolved-region cases; it does not claim to reproduce source preflight side effects.

## Original order (Player and different loaded destination map)

1. Resolve SAME P and P+178 NPC. P flag2000 is required (6407D5). Current map's signed restriction byte from6E8ADE must be <= input permission (640823).
2. Resolve destination world6E6FB8. Immediately run4E1E32(P,destinationIndex==1), BEFORE destination-coordinate validation. It clears P flags80,4000,400,800,100,1,1000 in that order; if index1 invokes P+5FD0→5175F8(2); then sets actual NPC flag80000 and NPC+18D4=1 via4F25BE. These are mutations, not validation. Branch destination=-1 and same-map branch are outside this plan.
3. 6D9ADE resolves destination region/cells/offsets. Region<0 logs/returns0; earlier mutations are not rolled back. For P with old NPC world>=0 remove P+0C from old world's +C0 membership (640B09).
4. If old world/region>=0: remove NPC from old Region (640B75), remove occupancy layer(kind4?2:0) (640BE5), then broadcast PC29 using OLD NPC location (640C21). Opcode+UID are explicit but length9 has unresolved four trailing bytes; no codec supplied.
5. Capture old world/region (640C26..37); perform the nine position writes in the supplied exact order. Same NPC object, pool index, UID and P+178 association remain.
6. Insert NPC in target Region (640D15), add occupancy (640D83). Resolve4AF015 and set NPC flag800000 according to pointer nonnull (640DB1). Repeat NPC+88=0 (640DBA), invoke immediate command13 (640DED), set NPC flag1000000 (640E03). These mandatory calls cannot be replaced by empty callbacks.
7. Remove Player index from captured OLD Region (640E48), insert into NEW Region (640E7E), update destination world membership using actual P+2FC (640EBA). P and NPC pools are not released or reconstructed.
8. When old world>=0 invoke original P+51C8 trigger type2(old map,0), then event_player_leave_map; invoke type2(new map,1), then event_player_enter_map. Calls640F0A/F58/F9E/FEC; strings13A5E6D/13A5EA8 and format sdd. These callbacks may mutate other Player state; no blanket claim that every P byte is unchanged.

## Preservation boundary

The direct branch retains actual P/NPC lifetime, identity, child objects and field contents except explicit writes/callee effects. It does not run general exit4E3538, Player cleanup4DB5DE, PlayerPool release4D5136, or NPC destruction. Thus team/task/local queue/event/storage objects must not be recreated merely to change a map. Neither an unknown byte nor a known value should be filled from constructor defaults on migration. Region membership, occupancy, map flags/action and actual event side effects do change as above.

Current NEW portal runtime rebuilding is a separate policy. A future integration needs persistent global P/NPC ownership, unique global pool slots, transferable metric/map membership and fresh revocable packet leases; this data plan alone satisfies none of those gates. Full checker scheduling remains blocked by its existing missing providers.

Validation: driver24540 naturally exited0; Debug0 warnings/errors; 9 standalone constructor/order checks passed. No original GS execution or actual world transfer.

Region Player membership details: 6D0EE4 resolves the actual global-pool P, requires P+5F64>0, unlinks SAME P+5F48 and decrements its reference field via6D85AC. 6D0E58 requires P+5F64==0, appends SAME P+5F48 to destination Region+C8 and increments via6D8590. Outer6DDB00/6DD9C4 also update current/eight-neighbor Region+1F80 through5D6E60/5D6E20; insertion updates world+ABC using global+24. A managed membership set alone does not establish these original effects.
