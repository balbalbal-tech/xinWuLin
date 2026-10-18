# NEW mobile261 read-only task journal

## Scope and current behavior

The ordinary/CombatTest path already has the original-art F6 task journal and its navigation/actions. The mobile input path did not call it; mobile hid the task HUD button and exposed261 only in Ye Sou's dialogue. This batch leaves the ordinary journal unchanged.

Mobile now has System → Tasks (`$QuestListBtn`) and idle F6, both using the same current-owner/modal/text gate. It opens the retained `LegacyQuestListForm`. Opening only displays an already received, currently valid receipt; the explicit Refresh button alone invokes the existing `TryRequestStarter261State` / NEW2100 StateRequest. Closing is local only. There is no automatic query, retry, movement, Accept, Finish, Abandon, reward claim or service Close.

Only the actual single261 task name and server `Accepted`, `Completed`, `ObjectiveMet` booleans are displayed. No `0/N` quantity or reward is inferred. Character, generation and record revision identify the latest server confirmation; text explicitly says manual refresh and no realtime claim. Missing, loading, rejected, invalid, foreign-character or unsupported receipts are unknown, not unaccepted/zero. Pending task actions block an additional query and hide their preceding result.

The existing networking consumer validates reply requestId/opcode and selected owner. The new UI does not bypass `CanUseStarter261`, the negotiated capability, living hero, map25 or current actual NPC scope. StateRequest is already server-readable away from NPC contact, but that does not widen the consumer's current scope. On map8 the journal can open to explain unknown/unavailable; it never displays the previous map's task data. Owner/character/authentication/connection/map/ordinary scope changes dismiss the prior panel. A late reply cannot reopen it. F6 on the ordinary path is unchanged.

## Retained UI

- Actual MainWindow `$QuestListBtn`, complete original atlas region (no cropping), is the fifth System entry. Existing return/logout/map/bag entries are preserved.
- Actual `LegacyQuestListForm` list/status/description nodes are retained. All original action buttons are disabled first; rewards and recommendations are hidden, row is display-only. The original120×30 `giveUpBtn` label is explicitly adapted to `【刷新】` and bound only to the read service. No abandon/navigation binding is installed.
- Header and unknown/detail text are NEW adapter wording. No new quest or task progression format is introduced.

## Exact original resources (read-only recovery, not new payload)

Original resource commit: `c373619c8ec4c3d7a9e2dc6a7f815a698495452f`; UI subtree `afc8f5c5312ca32921c23673615d5dcd3cdf4fa2`.

`LegacyQuestListForm.json`:159881B, Git blob `2efe28038269138e70cf7eba4ab41a6f8acc5244`, SHA256 `d6e8a67fceec878767239e52c746f8f6aee26057e87be00f14d2fc5db5242fa0`.

The exact JSON, six referenced PNGs, exact font and actual SourceFonts CJK fallback have all been byte/OID checked. Missing original form background was recovered from the fixed official commit; CAFETA9 uses exactly the same original blob as the already recovered font alias, not an invented substitute. The task icon's actual MainWindow JSON is297772B, SHA256 `67cbeab7c693046de47eb08d4f896038bc4723b7e340a430aae8d6959bfff8a8`.

Recovery proof: `recovery/mobile-task-journal-ui/proof.json`, SHA256 `66802c26a019889e9ce3c9313f01d3a93fb2dfe5f4152764703b0643aca873b8`. Resources remain in the separate read-only recovery cache. They are already official repository leaves, not added to this eight-file code payload.

## Actual local validation

- First focused compile exited1 with0 warnings/10 errors from one fixture-only naming collision: top-level helper `Task` shadowed `System.Threading.Tasks.Task` in the linked Networking sources. The first log is preserved. Only that fixture helper was renamed to `SnapshotWithTask`; production code did not change.
- Second focused compile:0 warnings,0 errors, natural exit0. Actual26 production formatter/source-binding assertions: natural exit0. Synthetic receipts cover name/status/boolean objective, loading/reject/unknown, map8, foreign/retired scope, exact original JSON/button nodes and read-only binding. This is not a live TCP or rendered UI test.
- Godot C# production build:0 warnings,0 errors, natural exit0. No Host, TCP, task progression or reward matrix was run.
- Before first compile, all eight candidate leaves, eight source pins,1176 broad source/resource files and12 external inputs were byte checked. Original input lock `130f0f6dda6dcd3b3e0e10a92e526efa86a0c208ec5c57ff6317395399b9c845` is preserved; second lock `4c35ff81a5481eff9d0ffe75a0655752d497f8d12e6b11971db8580a8055fb7d` records the sole fixture rename. All second-lock inputs were rechecked unchanged at completion. The inventory is broad Shared/Client plus fixture/resources, not a compiler minimal dependency trace.
- Graphical layout, actual pointer hitboxes and runtime original-resource loading remain user-local acceptance. Compilation and exact asset hashes do not establish rendered visibility.

Actual focused arguments: complete `integration/mobile-task-journal` tree, recovered exact `LegacyQuestListForm.json`, recovered actual `MainWindow.json`. Logs below retain their natural exit files.

- `mobile-task-journal-build-first.log` SHA256 `dc977ed3b6f7880a8a9ddbd253428cd99fb4609b5775b8c5b6f557f99deb657c`, natural exit1.
- `mobile-task-journal-build-second.log` SHA256 `e042a9d899acdab45937e2bd36710a0fb4b4d358c9de45595c9e05a6d9242667`, natural exit0.
- `mobile-task-journal-run-first.log` SHA256 `a9fe995cd4f13b29cb0baac58a09a6ea60a2e7303fcebb19aab667a82c8f741e`, natural exit0.
- `mobile-task-journal-godot-first.log` SHA256 `b9b8213725d57c6aa80aadb40bae7e67b6799c22725ab11bbf7b2b57cdf05f67`, natural exit0.

Git and Library publishing remain paused. The base is a locally sealed integration snapshot, not a new official commit.
