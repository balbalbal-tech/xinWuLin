# Recorded quest source reward preview (NEW)

The journal now shows the experience value from the already bound source definition, separately from the recorded completion/reward receipt. It does not quote a claimable reward, display the current balance, or authorize acceptance/submission/payment. The existing action flow remains NPC inspection → admitted coordinator → TaskForm action → server request; this preview adds no action.

Only admitted Talk 1204/1207, Kill 1205/1208 and Guide 1206/1209 are supported. Talk/Kill use SourceExperience; Guide uses Experience. Each lookup requires the row's quest ID, primitive and exact DefinitionSourceSha256, a unique match, the current journal owner/snapshot and matching deployment. Pending/obsolete reads, missing/ambiguous definitions and negative amounts display nothing. A reward is never inferred from a family template or task title. Other reward types remain unknown, not zero.

The existing protocol's MaximumRows is 6. This change is not a large-task expansion. Completed/RewardReceiptVerified remains last-confirmed recorded evidence, never current submission eligibility. Target-kind navigation-description changes are independent and are not included.

## Validation (2026-11-14)

The complete new TaskRewardDescription partial and exact changed RenderDetail method compiled using direct Roslyn /noconfig, .NET 8.0.34 and official GodotSharp 4.6.3. Explicit test facades stand in for outer state, bound definition containers and source UI. Focused checks passed for all three families, source/ID/primitive mismatch, duplicate/negative reward, deployment mismatch, pending state, obsolete reply and missing owner. Compiler and runtime stderr were empty; warnings were disabled for intentionally incomplete facade fields.

No native objects, real binding loader, server, Store or networking were executed. Main/View callback wiring was source-reviewed, not a whole-client or full-View build. Native follow-up must verify displayed source values and separate receipt/phase text, refresh/close/role-switch behavior, and retained layout. No original GS reward equivalence is claimed.

## Narrow check recipe

Compile production New_ConfiguredWorldMain.TaskRewardDescription.cs with Checks.cs and Facades.cs. For the optional UI API portion, copy the production View's DisplayDurationText and RenderDetail methods verbatim into a temporary partial NewRecordedQuestJournalView : Godot.Control (same namespace), and reference official GodotSharp. Do not combine the test facades with complete production View or binding classes. Execute Checks.Main with .NET only; it creates only the explicit business facade, not engine controls.
