# Explicit read-only continuation HUD selection (NEW)

Scope is the existing ordinary Quanzhou HUD (GS100/client10025). It uses only a saved, already accepted-by-envelope StarterStoryReply delivered through the existing owner/session-aware BusinessMain path. It never requests state itself. It does not implement a Shaolin live tracker or change the existing Shaolin 283 journal routing.

The independent model defaults to no tracking. Only an explicitly chosen row from the exact retained snapshot can be tracked. The UI shows accepted-without-completion or completed history, last confirmed player revision and actual historical XP. It makes no current eligibility, objective, balance or reward-claim assertion. Original task selection/count/model remain unchanged. Explicitly selecting an original task cancels the historical text overlay; cancelling historical tracking restores the original task presentation. The existing HUD click still invokes the existing user-initiated journal event; no new navigation or request event was added.

Source lifecycle review:
- Without any saved snapshot, there are no selectable history rows. An unsaved reply does not replace the last confirmed snapshot; it is not treated as a fresh confirmation.
- A lower revision is rejected. Missing/invalid continuation data does not invent rows; a new valid snapshot missing the selected row clears the local selection.
- Character, generation, movement session or map change resets state and choice; reset retires the UI delegate before any subsequent control reuse. Out-of-scope maps hide this selector. The model relies on the existing BusinessMain request/session validation before UI delivery; the DTO itself does not contain a movement session.
- Render advances its own epoch, snapshots and clears the old handler, unsubscribes before option/control changes, and checks epoch/control identity/lifetime after signal-capable setters. A callback must still own the exact snapshot. Reset clears model and references before unsubscribe. Text setters do not authorize gameplay.

Source review is not a native run. Added selector placement, focus behavior and actual clipping have not been validated in Godot. No new original assets/templates were fetched. No Host/Store/API/gameplay execution or persistence mutation is part of this change. Known four-NPC decoding restrictions remain outside this batch.

## Actual joint type validation

All three production source hashes match frozen manifest `ccccc6ac001444ee5c2674a6b7b18f20400f2d112e140ce8fa0401c516980ffc` and the actual full Client input list. 1650 C# sources, 1821 pinned inputs `5b67ffd926cbd249b162b8ef666a30f7aee3758babccf326574fba6c57c4477d`; all pins independently rehashed unchanged. The joint graph also includes independently packaged skill35 upgrade/Shared changes and map copy changes that were not yet published when this record was made. Their inclusion is a type-compatibility result, not a claim that those features are deployed or natively accepted. No generated artifact was executed.

```json
{
  "started_utc": "2026-11-15T02:26:04.178000+00:00",
  "exit_code": 0,
  "timeout": false,
  "elapsed": 57.676229213000624,
  "pid": 5,
  "remaining": [],
  "inputs_unchanged": true,
  "output_sha256": "c4a1cab9da13c1c32f65410ad62bd403ddf3431dbfa13dac320c3b78678ee3b4",
  "scope": "joint-client type compile only; output never executed"
}
```
