# Pending attack Escape cancellation

Base: `fd565cb52c926a388e45db8056653a6bcf654d1d`.

The existing selected-skill and click-attack approaches had pointer/state cancellation, while plain Escape eventually left the character. This gives the first Escape priority to cancel the pending attack without leaving the character. A later fresh Escape with no continuation retains the existing leave-character behavior. Repeats from the consumed press are swallowed until release or a new press, so a held key cannot fall through and exit. This adds an Escape path for the local, not-yet-dispatched attack continuation only. It does not send Stop, undo an accepted movement/cast, or clear the selected target.

NPC and existing skill/item panel input retain precedence. This handler excludes modal/text focus, unfocused windows, key release/modifiers and idle state (except repeat events from the consumed cancellation press). The configured-world entry exits before this legacy CombatTest input chain, so its portal cancellation is not intercepted. Existing StaticTransferInput handles mouse buttons only.

Two production files: one added call in BusinessMain.CombatTest.cs and the new BusinessMain.CombatTestCancelInput.cs. No changes to CostPoint, authentication, storage, skill sync, ranges, monster damage or original source configuration.

Validation: `check.py` verifies the exact insertion, ordering and no-send boundary. `Program.cs` exercises the real new helper with explicitly simulated UI/cancel-chain objects. `ApiCompile.cs` compiles that helper against the installed real GodotSharp API, but its output must never be executed. Controlled and real GodotSharp 4.6.3 API compilations passed, and the controlled helper program passed. The real API fixture emitted two unassigned-field warnings; its output was not run. The first API fixture compile failed on two test-only constructs and was corrected, without changing production. See RESULTS.json. Neither check proves native input dispatch or game/server integration. Native acceptance remains outstanding.
