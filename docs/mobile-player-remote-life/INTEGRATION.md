# Remote Player death and revival integration

This sequential batch builds on the frozen owner-death55 change. It adds default-off CombatRemoteLife negotiation, dependent on CombatRevive, to both server and client launch consumers. The two existing Player lifecycle wire messages carry no generation field; the profile retains current-known object ownership, exact writer identity and FIFO boundaries rather than claiming arbitrary late-packet epoch identification.

After durable owner life change and actual runtime application, negotiated same-instance observers receive actual Player health-ratio85 and then171 or172. Existing remote controllers expose their real death state through the original renderer and HP consumer. Non-negotiated observers receive an explicitly NEW display refresh:83 retires their exact old display, then the existing sampler creates82 from the current Player state. The server Player root and lease remain the same. The server capability being disabled leaves this bridge inactive.

## Actual verification

- Host/TCP56819 completed naturally, Debug zero warnings and errors, with992 source/project inputs checked unchanged.
- The new-capability observer scenario passed154 checks: actual combat death and159 revival preserved remote creation identity, with actual85 before171 and172.
- The old-capability observer scenario passed151 checks: actual83 preceded dead82, then83 preceded alive82, with no unsupported remote171/172. Both observers remained connected with their own HP100.
- Both scenarios used real fresh characters, original task/level/learning, navigation, skill casts, source RNG and explicit resource supply. HP was not injected. These305 checks complement rather than repeat the earlier owner147 cold-death/cold-login checks.
- Godot61940 completed naturally with zero warnings and errors,815 inputs. Only three startup consumers were needed; the existing remote Player registry/projection/renderer already consumes real dead state and actual85 health.
- Launcher focused PowerShell tests passed168 checks. Windows process launch and scene/animation/click/audio acceptance remain user-machine checks.

No original return-city policy, full NPC AI, arbitrary old-message immunity or additional skill recovery is claimed by this batch.
