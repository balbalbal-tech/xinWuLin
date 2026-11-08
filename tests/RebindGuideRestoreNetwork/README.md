# Explicit v7 restore over the selected TLS stream

This actual source component uses the previous service fixture's real creation,
1207/manual levels, navigation, page acknowledgements and Active persistence.
After closing the old owner it cold opens via Directory, selects the actual root
on a new authenticated TLS stream and enters an actual MapJournal. Ready must not
restore anything. An explicit Restore operation on the exact current root CAS
must append only the separate owner binding. Old v6, action data, stale CAS and
repeat restore are rejected. The same reader then visits the original landmark
and submits at the original NPC. Only Submitted carries the actual reward receipt.
A replayed Restore sequence retires the reader. Another cold open verifies the
binding, unchanged business prefix and single650XP reward.

Version7 uses Restore=18, Restored=11 and mode
NEW-rebind-guide1267-1269-explicit-restore-v7. No client automatic retry or operation
ID is accepted. Restored returns only the newly committed root, no reward receipt,
page or task snapshot. No existing v6 client is silently upgraded. Default Host/UI,
Store policy and equipment remain unchanged. The fixture uses actual Directory
selection bound to TLS, not the production login-prefix UI; movement and1207
preparation remain server-side actual operations, not new network endpoints.

Use the unchanged shared runtime lock and120s/1024MiB/768MiB guard. Build Test.csproj
with the verified HostAssemblyDirectory and run with repo/new-fresh-root arguments.
