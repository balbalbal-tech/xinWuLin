# Undo one local waypoint edit (NEW)

An explicit “撤销上次编辑” button restores one previous local waypoint list, including its coordinates and order. Add, remove, update, reorder, reverse, remove-last and clear save one bounded snapshot of at most eight points. Snapshot and restored entries are new immutable records, so later replacement cannot mutate the saved state and old row callbacks cannot acquire restored identities. Undo consumes the snapshot; subsequent edits replace it. Window rebuild/close discards this local history.

Existing “撤销末点” keeps its remove-last behavior. No move/teleport request, persistence, automatic route or cancellation is introduced. Undo does not stop or alter previously sent walking requests. Refresh retains existing generation retirement and marker/number updates. The newly added button checks current owner/map/catalog/generation and parent validity before and after attaching.

Independent source review passed for this limited change. The complete joint Client graph compiled on 2026-11-15 at 09:29:14.266837 UTC in 63.719 seconds: 1,684 C# sources / 1,857 pinned inputs, compiler and wrapper exit 0, zero warnings/errors and 12 existing CS9258 informational messages. Stderr was empty, all inputs remained unchanged and no compiler process-group members remained. The graph includes the separately packaged journal Ctrl+F focus change and the bandage-use integration baseline; those sources are not part of this two-file waypoint package.

Input manifest SHA-256: cfb707c3eac13d19660fff5cca48b197bccfbc88ad0f4910a1b439fe74fc2645.
Client DLL SHA-256: 8742e66a3cdc0f0b9ad6357e7b8b7b64ffed0c2cea03db3ecf4dc6f8eed54df7.

The compiled output was not executed. Native layout, input, focus, actual marker restoration and runtime callback ordering remain untested. Compilation does not establish application or bandage-use runtime acceptance.
