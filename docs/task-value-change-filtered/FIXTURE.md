# Complete-owner zero-watch task-change fixture

Validated in shared driver 59488: natural exit 0; scope fixture FINALPASS 17, paired actual Host setter/TCP fixture 39 checks; both Debug builds 0 warnings and 0 errors. The two fixture sources were byte-compared with the actual driver source tree. No separate SDK run was started for this fixture.

`tests/TaskChangeZeroWatch` takes the actual player-event resources directory, fixed realm `servercfg.ini`, and a fresh writable runtime directory. It constructs the original eight external target VMs and the complete original four-module initialization through the production factory. No watch count, date or owner state is injected by reflection.

The consumer resolves `event_player_taskvalue_change` through the live definitions (fixed source ID 17), then reads its live count after all actual registrations. The fixture expects zero and verifies exactly one increment each of Total and Filtered. A subsequent actual scope inspection validates retained VM/watch identity and the native Lua fire ledger; this zero-watch branch does not execute Lua Fire.

Negative cases cover wrong format, a different actually subscribed event name, incomplete initialization, retired external targets, and retired scope. Signed integer payloads remain unchanged because setter key validation is a separate earlier contract.

The positive-count task-specific rejection is reviewed statically only. The existing complete four-module graph has no task-change subscription. The wrong-name case uses an actual subscribed event but does not claim to reach the task-specific positive-count guard. No fake registration or count mutation was added for coverage.

Source timing: D6D774 resolves name and count; D6D8BA–D6D8E5 records the exactly-zero filtered event and returns before D6D8EA begins Player reads. Actual Host integration must separately retain the setter's Player lease, mission prefix and post-event sender/link reads. This fixture alone does not prove network delivery.
