# Actual journal owner read-failure notice

This small production change preserves the existing ordinary Main policy: an unconfirmed or timed-out journal read closes the page and requires explicit reopening. It now distinguishes “任务日志读取超时” from “任务日志读取未确认”, and both say “不代表没有任务；已关闭本页，请稍后显式重开。” The original status code remains appended. No automatic retry, request, navigation permission, task action or persistence rule is added.

## Exact production scope

The real RefreshRecordedQuestJournal and one-line CloseRecordedQuestJournal methods move from New_ConfiguredWorldMain.TaskJournal.cs into New_ConfiguredWorldMain.TaskJournalRefresh.cs. The client project uses default compile inclusion and no exclusion for the new partial. Close is byte-identical. Refresh differs only by capturing status before Close resets it and selecting the notice; execution order, early returns, cancellation and resource-error handling are unchanged. source-equivalence-audit.json proves the original file otherwise matches its base. Two production files only.

The earlier Journal component experiment is NOT included. Its 92 checks required an unpublished View-string candidate that actual Main never presented: Main closes TimedOut/Unavailable first. That candidate and both failed runs are preserved separately, and View was restored to HEAD before this run.

## Actual verification

first passed 37 checks: 18 type/PE/PDB/source identity checks and 19 owner/state/UI assertions. The production Refresh and Close source is compiled directly alongside real readonly state, original HEAD View, presentation and selection. The peripheral partial host supplies fields, synthetic admitted context and a navigation-cancellation counter. It is not a copied Refresh or a full Main/network host. Calls verify pending-before-deadline, actual timeout closure, differentiated visible notice, one cancellation/no automatic retry, explicit fixture reopen, stale send failure isolation, current send failure, negative reply, confirmed-empty native presentation, Close(false), and owner retirement.

All six source PDB documents and loaded PE/PDB identities are verified. Retained dependencies comprise 87 DLL/85 PDB; 10 resources and all pinned inputs match after execution. View is HEAD SHA f30908f19f84a7fa2a45b8e329fd796a917aaa39269502dfc5d5f923c1f2cb2b. This is targeted actual-method/native-component validation; full Main/TCP/Host and rendered UI acceptance were not run.

## Guard and evidence

Exit 0, no guard stop, 5.27 seconds; peak group/process 368984/282424 KiB. Cumulative runtime allocation 38694912 bytes below 48 MiB. Existing 120-second, 1024/768-MiB and disk guards remain unchanged. Minimum sampled free disk 10736324608 bytes, final free 10736320512 bytes. Lock was reacquired and released. Preparation used 274432 bytes under its initial 384-KiB budget.

Only UTF-8 test/source snapshots, logs and audit text are included. Actual PE/PDB remain in the cloud stage. Records include build paths and hashes but no credentials, player saves or binary assets. No frozen full-client target was run.
