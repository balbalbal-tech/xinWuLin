# Retained portal travel through the real local WorldSave

Depends on 5d70f2742. This component extends the real 8↔25 retained-portal validation to current NewConfiguredWorldSave.Commit and cold reopen. It creates new isolated test roots, never opens a player save and never logs their generated local test access tokens.

Each root starts through the formal save constructor at the real configured map entry. After closing that root, the fixture seeds two synthetic inventory dictionary entries solely to test whole-character preservation; this is not an item-grant API or real player inventory. The root is reopened through the actual constructor. The source entry cannot travel remotely. Current real navigation computes a path, and every segment is checked before fixture positioning commits. This setup has no Host movement timing or speed claim. At the original portal, actual Travel.Prepare and ValidateCommit precede actual Save.Commit.

After disposing the store, cold reopen must retain the exact original destination, new epoch/revision, name/catalog and both synthetic inventory entries. Reusing the old travel proposal and rolling the store back to the pre-travel position are rejected, leaving state bytes unchanged. Atomic-write temporary files must be absent after success.

This is a real filesystem save/cold-read component, not a live TCP/Host session, UI-to-network integration, power-loss simulation, inventory grant implementation or original server qualification restoration. No production code or source coordinates are changed. 518 remains disabled.

Reproduce tests/WorldMapOriginalTravelSave/run.sh <fresh private fixture stage> <public report.json> only under the original exclusive runtime.lock and unchanged guard. Never publish fixture root files or its token. The report contains synthetic positions/state hashes and counts only. Its component compiles the current catalog, retained population, Travel and WorldSave sources against the established Shared dependency.

## Result

Both retained links completed actual Save.Commit and cold reopen. The real navigation path used two segments for map8→25 and three for map25→8. Both synthetic inventory entries survived. Old proposals and pre-travel scope rollback were rejected without changing committed state bytes. **29 checks passed**, zero build warnings/errors, 4.77 seconds under the original 60s / 2048 MiB aggregate / 1024 MiB process guard, no trigger; peak aggregate RSS 346,184 KiB. Results and current source hashes are retained, but private fixture files/tokens are not committed. No network, gameplay timing, full Host or original qualification claim is made.
