# NEW local journal filter (prepared, not yet run)

Current ordinary Main already presents confirmed journal snapshots directly. This change operates only inside that existing View: the original list-group title slot hosts a NEW local button, default All records, cycling to Unfinished records. It excludes exactly confirmed category Completed and retains Accepted, AwaitingSubmit and UnsupportedOrUnknown. It never infers current eligibility, rewards or missing records.

Filtering is disabled while no confirmed snapshot is displayed. Reopening restores All. A selected hidden row falls back to the first remaining sorted record; filtering to zero rows says current filter has no matching records, not that the server returned no tasks. Row revision retires old callbacks even if the original confirmed snapshot object is unchanged. View generation retires old filter callbacks.

The six-source target retains the 37 actual Refresh/Close owner-method checks and adds native physical filter click, keyboard Enter, state/snapshot invariance, zero extra requests, stale callbacks, pending-read lockout, filtered empty, restore and reopen cases. Peripheral owner context and replies are synthetic; complete Main/network acceptance is not claimed. The current Main notice candidate is only a dependency, not part of this View change's production scope.

Budget authorized before preparation: 384 KiB preparation; 48 MiB cumulative runtime, 120 seconds, 1024/768 MiB group/process, original disk preflight/stop and one shared serial lock. Prepared material 278528 bytes before this plan. References and large resources are reused; the sole copied UI JSON is only159881 bytes. No runtime has started.
