# Actual four-module registration attempt and initialization return counts

Original isolate_center_impl.lua131 increments load_cnt before each enabled registration SendScript2VM; line108 increments init_cnt after initial-module dispatch and the optional activity dispatch return normally. Original SendScript2VM logs/returns normally on a missing target or Lua failure, so these are dispatch-attempt/normal-return counters, never proof of handler success. The current fixed four modules have activity group/version0.

This finite same-owner bridge executes those exact original write lines on its existing real registration and module initialization consumers: load_cnt before actual config-read/registration, init_cnt immediately after the existing successful native initialization call, before later receipt checks. The current NEW initialization policy rejects failed native calls rather than continuing like original generic Send; failed setup disposes the scope. No artificial success callback or retrospective count assignment is used. Same-center inspection checks actual fields against qualified local sequencing, and disposal rejects access.

The full original _step_init is not complete: has_finish_init stays0. today_date and list nLoadDate stay their source constructor0; they are not a current-date claim. Step2 imports do not increment either count. Existing EventImpl/Gdata and module receipt identities remain untouched.

ShowIsolate itself only reads list entries/count, not load_cnt/init_cnt/has_finish_init. These counters belong to the separate original _init completion log; this patch is real stage bookkeeping, not an invented diagnostic prerequisite. No diagnostic Fire or general gameplay event is enabled here.

Validation: native and Debug builds completed successfully; the actual four-VM full-export/step2 test passed 30 checks. Driver 54276 terminated naturally with exit0. No Windows execution was performed.
