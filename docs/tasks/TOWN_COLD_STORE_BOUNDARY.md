# Town cold Store resource boundaries

This test-only increment adds fresh-process coverage to the existing real Service journey. No production code, source rows, task permissions, or save schema change.

The parent creates both saves through normal isolated fixture APIs: a new character before Town progression, and the completed 274–278 journey. Each scenario copies build output and one newly generated business-world.json to a unique temporary directory. It starts the official dotnet executable with the copied test DLL. No listener, network, game, original GS, or user save is used.

Cases:
- No Town state, entire StarterTown/Resources directory absent: normal Store open and Validate succeed.
- Completed Town state, directory absent: DirectoryNotFoundException must name the exact manifest path.
- Completed Town state, appended manifest byte: exact starter_town_source_length rejection.
- Completed Town state, same-length altered manifest byte: exact starter_town_source_hash rejection.
- For each rejecting case, repair the resources in the same process. Reopening still throws the same exception object cached by Lazy. A new process with repaired resources opens successfully.
- Both successful no-Town and rejected completed-Town cases preserve the save bytes.

Each child has a 60 second timeout. Copies are limited to 4096 files and 128 MiB and reject linked files. Only unique test directories are cleaned up. The existing movement fixture still sets positions directly; this is not movement/network acceptance. Actual execution covers 95 parent checks (original 84 plus 11 cold-boundary assertions), with child assertions additionally required for their PASS markers. The seven child processes are four scenarios plus three repaired restarts.

Build with the existing StarterTownRewardPlan project. For an audited prebuilt Host, pass HostSnapshot pointing to its output directory. Run the generated DLL with the accurate repository source root argument and the approved test-only bounded Lua library path. The recorded Host is the previous Town validated closure, not a claim to have built every latest-main file. BaselineOnly mode must be built with BASELINE_ONLY and does not run these new cold children.
