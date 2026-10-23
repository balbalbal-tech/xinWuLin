# Owner movement creation-boundary regression

Base: 265f4c617508acda49d1e7df8186d82285dbf675. Tests only; no production change.

The current SourceOwnerMotionClient, MobileRepeatedPathState and actual Tumo/target-rebuild consumers were inspected from provider-verified source. No demonstrated production state-machine defect was found in this bounded review. Server collision validation, speed, coordinates, movement defaults and combat mechanisms remain unchanged.

## Additional executable cases

OwnerCreationCases adds 45 checks to the existing MobileRepeatedClient project, which directly compiles the real MobileRepeatedPathState and references the real Shared and MobileWorldProtocol projects. No stub, facade replacement, native bridge or synthetic networking is introduced.

- Five independent stale scope mutations (lease, hero, instance, selection, speed epoch) deliberately retain operation 1. Each is rejected without changing active operation, newest pending goal, predicted position or outgoing writer queue. A valid terminal still works afterward. This catches comparing only serial/selection instead of the full scope.
- A starts, B is queued, C supersedes B, and A collides at its starting position. C receives one independent attempt; its successful bounded segments end at C, not B. This catches stale pending-target restoration or accidental settlement by A's receipt.
- After the replacement segment starts, A's old Advance/TryComplete callback is delivered. It cannot move or finish the new operation or emit a stop. This catches dropping opaque operation-reference checks in visual completion.
- Both map retirement and death retire the old pending destination. A recreated predictor uses the same hero and operation 1 but a new selection. Old callbacks and old receipts cannot revive the retired predictor or affect the new one. The new instance subsequently completes using only its own terminals.

The synthetic navigation fixture is a clear square. It is not evidence of a real-map collision or native FIFO outcome.

## Actual cloud code test

Official .NET SDK 8.0.426; isolated source/output directories. Build: 0 warnings, 0 errors. Run: `PASS MobileRepeatedClient 622 checks`, including these 45 new checks. The supporting Shared/MobileWorldProtocol source closure was copied from the previously provider-verified 33c856e snapshot; the actual movement implementation and test baselines were replaced with provider-verified current files. This is a bounded source composition, not a whole-main game build.

Reproduce with the ordinary tests/MobileRepeatedClient/MobileRepeatedClient.csproj build and its resulting console DLL. The existing SDK default compile includes OwnerCreationCases.cs; Program invokes it explicitly after OwnerGoalCases. No extra packages or resources are needed.

## Combat inspection boundary

The actual MobileBootstrapClient.TumoDemo RequireTumoRoot checks epoch, scope, hero reference, serial, cast instance and target creation. ReceiveTumoStop (197) clears only that held combat root/stage and does not settle or stop the movement goal. Retirement clears combat roots/events while preserving issued serial high-water. BladeRootCombat impact admission additionally retains target creation/refresh identity; BusinessMain target/rebuild input retains owner/scope/creation/death identities.

These combat statements are source inspection, not newly executed 197/facade tests. The 622 checks do not cover TCP, Godot UI, skill animation, real movement, client/server loops, native entities or game acceptance. No deployment, old save, original GS executable or Git operation is part of this batch.
