# One-connection Chengdu / Emei circuit

Linear dependency: `bab9f45794349026a86c0828886fbdada70f191b`.

Adds the explicit fixture `--chengdu-emei-circuit`: Chengdu South 3 → Chengdu 2 → Chengdu South 3 → Emei 4 → Chengdu South 3. The four original portal keys are exactly 3:201, 2:198, 3:203 and 4:224. Every leg uses the same authenticated GameConnection and same real Host/WorldSave without reconnect, respawn, position reseeding or speed changes. Arrival from each leg becomes the next leg's authoritative start position.

The fixture now carries a strictly enumerated itinerary, selects portals by both source and destination, supplies the actual three-map sorted roster to the native world-map UI, and validates every increment of epoch/revision. Production Main SelectPortal, Move/FlushMove, AcceptPosition and TickPortalTravel still own commands; the probe does not send Move/Travel. Final cold WorldSave must match the last original arrival, epoch6 and revision10.

The original limits are unchanged: 30-second client response budget, 45-second Host lifetime, shared runtime lock and 60-second / 2048 MiB group / 1024 MiB process map guard. Source geometry, movement speed, contact checks and availability are not altered. Original two-leg modes remain available.

Scope remains isolated Main dispatch. Actual completed roster ownership and native navigation are supplied at each mount boundary; full Ready/Mount/Receive lifecycle and visual rendering are not claimed. Map518 remains unavailable and absent from the roster. Credentials and synthetic saves are not committed.

Command: `bash tests/WorldMapMainPortalDispatch/run.sh <fresh-ui-stage> <fresh-private-host-stage> <host-report.json> --chengdu-emei-circuit`

Initial ordinary fixture failure: the first two legs reached map3 epoch4/revision6, but the third leg's second portal button was outside its inner ScrollContainer clip although its center was inside the outer viewport. The probe previously checked only the outer viewport. It now uses the real ScrollContainer EnsureControlVisible layout operation and asserts every scroll ancestor contains the click point before sending genuine pointer events. No control callback is invoked directly, no UI permission changes and no assertion weakening. Initial run exited 1 in 21.33 seconds with no guard trigger; evidence is retained.

## Successful continuous result

The same TCP connection completed `[3,2,3,4,3]`: four genuine pointer-selected portal intents, four production Main walking/travel legs, no reconnect and no starting-position reset between legs. The final client state equals the cold-reopened WorldSave: map3, epoch6, revision10, X=9.888520240783691, Z=62.836700439453125.

2180 client checks (including frame-dependent polling), 125 Host checks, 245 authoritative State frames and 40 roster pages passed. Current 272-file client and 116-file Host PE/PDB closures were verified; builds had zero warnings/errors. The original guard exited 0 in 30.86 seconds, peak group/process RSS 789224/624932 KiB, no protection trigger. The original global client 30-second response deadline and Host45-second lifetime were not extended.

## Existing two-leg compatibility

After generalizing the shared fixture, the existing `--chengdu-city` mode was rerun with the same current sources. It completed `[3,2,3]`, 583 client checks, 125 Host checks, 36 State frames and 20 roster pages; exact cold arrival remained map3/epoch4/revision6. Guard20.85 seconds, peak group/process RSS797996/633824 KiB, exit0, no trigger. Builds again had zero warnings/errors. Other route modes were not rerun.
