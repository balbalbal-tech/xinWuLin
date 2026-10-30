# Ordinary route native navigation smoke

This test links the current reconstructed route helper and policy and reads the original native map navigation through the current Host catalog. It does not launch Host, Godot, the original executable, or Windows BAT files. The two map1 entities are fixed regression fixtures, not production map/entity whitelists.

Run after restoring actual configured-world assets:

`dotnet run --project tests/OrdinaryRouteNativeNavigationSmoke -- /absolute/repository /absolute/asset-repository-root`

The second root must contain client/assets/maps with all31 catalog navigation inputs. Use a private build/runtime lock and a120-second process-group/RSS watchdog in shared environments. The test writes no save or source asset.

It checks one target4m away behind an obstacle and one target1.19m away behind a wall. The actual helper must plan once, obey every native segment, advance at most0.4m per tick, remain in the12m source leash, and stop when visible and within1.2m. It then checks the next tick remains stationary without epsilon drift. The near-wall point agent can first become visible substantially inside1.2m; exact collision separation is not claimed.

The earlier executed DLL-reference fixture passed140 checks against route source cb4be4c46eafaf084bd2905ea2b22eb09985fde6df0694d1d00da479b5a05445 and policy63e96e9916da67638d67e1e4537a7a96a8057da25418f9612ae37ea3bc984438. The historical140-check receipt is retained unchanged. The repository-relative ProjectReference wrapper was subsequently built and run from an independent complete source/output copy: 0warnings/0errors, 9.52s build, 2.01s run, 163checks (the native140 plus23 ownership/position/coincident-corner checks). BuildProjectReferences=false reused the already-built, byte-verified Host dependencies; it does not claim a second full Host rebuild. See ordinary-route-portable-wrapper-20261030.json for exact source/DLL hashes and bounds. Production route implementation must be present first.
