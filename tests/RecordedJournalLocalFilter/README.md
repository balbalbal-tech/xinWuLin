# NEW local journal filter

The original list-group title area now contains a NEW local button: “全部记录” / “未完成记录”. Default and reopened journals show All. Unfinished excludes exactly confirmed Completed rows; it retains Accepted, AwaitingSubmit and UnsupportedOrUnknown. This is a local reading preference, not inferred task eligibility or a reward operation.

The filter is disabled while no confirmed snapshot is displayed. A hidden selected row falls back to the first sorted visible record. Filtering to no rows says “当前筛选无匹配记录”, not that the server returned no tasks. Rebuilt rows have a revision guard, so an old row callback cannot select a now-hidden entry even though the confirmed snapshot object remains the same. Old filter callbacks are retired by view generation. The filter participates in the existing keyboard focus cycle; physical click and Enter use the same guarded local handler.

## Production scope and reachability

Only client/UI/NewRecordedQuestJournalView.cs changes. Existing ordinary Main passes confirmed records to this View, so filtering is reachable without changing Main lifecycle or admission policy. It does not invoke read, navigation, Accept, Talk, Submit or reward actions. The MainNotice37 partial and state are test dependencies, not new production changes in this package. No previously rejected/unpublished Journal timeout View strings are included.

## Actual verification

first passed 60 checks: existing 37 actual Refresh/Close/state/View checks plus 23 filter cases. The test compiles six actual sources and checks PE/PDB and every source-document identity. It drives real admitted fixture replies, physical filter clicks, Enter, completed/unknown retention, selected-row fallback, captured stale row/filter callbacks, pending-read disablement, empty-filter wording, restoration, reopen reset and owner retirement. Request counts and owner snapshot remain unchanged by filtering.

The peripheral owner/context/replies are synthetic. Complete Main/TCP/Host and rendered-pixel acceptance are not claimed. Native filter bounds are nonzero and within the actual 1280×720 viewport. Ten resources and all pinned inputs match after execution.

## Protection and retained evidence

Preparation: 278528 bytes before the plan text, under initially approved 384 KiB. Runtime exit 0, no guard stop, 6.77 seconds; peak group/process 396228/314644 KiB. Final cumulative runtime allocation 38756352 bytes below 48 MiB; final free disk 10683666432 bytes. Existing 120-second, 1024/768-MiB, disk and serial-lock guards remain unchanged. Lock was reacquired and released.

Only UTF-8 source snapshots, logs and audit text are included. Large original resources and 87 DLL/85 PDB fixed dependencies are reused, not duplicated as another large working tree. Actual compiled output remains in the cloud stage. Build paths/hashes appear in records, but no credentials, binary assets or player saves are included.
