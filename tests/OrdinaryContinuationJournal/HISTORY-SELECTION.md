# Independent continuation-history selection

NEW local read-only list over the existing authenticated ContinuationJournal snapshot. It does not append business tasks to Tasks or reward receipts to JournalRewards. History rows follow the existing task rows in the reused source grid, are named `TaskJournalHistoryRow_*`, and display a distinct historical label. The existing 283 business row/event remains unchanged and separate from historical 283. No read, navigation, acceptance, completion or reward operation is sent by history selection.

Original task selection/filter and TaskJournalRowCount retain their business meanings; existing probes depend on 20/21/1 counts. History uses independent selection, phase filter, revision and TaskJournalHistoryRowCount. The filter distinguishes all history, accepted with no completion receipt, and completed. A completed entry retains both receipt identities. Owner/generation changes reset local history; revision changes retire its selection. Each new callback checks render epoch, owner/generation and revision. Original task clicks leave history selection. Missing history is unavailable information, not proof of no task; a valid empty snapshot is not current eligibility.

New history filter and row delegates join the existing safe retirement sequence: snapshot and clear references before detach, advance epoch before control setters, and stop an obsolete render on synchronous reentry. Selecting history does not bind the navigation hitbox; old bindings are retired. A pending old navigation notice does not overwrite selected history details.

No new resources were obtained. Existing known grid/name/detail aliases are reused. The original LegacyQuestListForm template is not available in authorized local material, so ancestor visibility, clipping, the added filter position and native layout/focus behavior remain unverified. Type compilation is not a UI or network acceptance run. The separate four-NPC decoding restriction remains unresolved by this change.

When the original task filter is empty, a non-default history phase filter never falls back to all receipts. A valid nonempty snapshot with no phase matches reports no matches; matching rows without a selected history ask the user to select one. Missing/invalid snapshots and truly empty snapshots retain separate semantics. Default all-history mode may show its overview.

## Actual validation

Production manifest `79a3a03ddc22cc8634d7f87d4642719a986525a2cf650f8f80f3acad55b72232`. Full Client graph: 1648 sources, 1819 pins `d4c6da53940ee232e78f9848cb4eb6a5e0f285b022fbce3704f5dd1bf2aae381`, based on the published cd824 source graph plus these two history sources and two independently packaged local-map waypoint sources. No independent gameplay authority or native execution is claimed.

```json
{
  "started_utc": "2026-11-15T02:03:01.577582+00:00",
  "exit_code": 0,
  "timeout": false,
  "elapsed": 60.94439426000099,
  "pid": 5,
  "remaining": [],
  "inputs_unchanged": true,
  "output_sha256": "48bcbfb7a9ca166d9194528ef685eace08456525315c3579403d92fd61c5502d",
  "scope": "client type compile only; output never executed"
}
```
