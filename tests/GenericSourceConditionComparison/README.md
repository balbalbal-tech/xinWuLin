# Source condition comparison

Adds display-only source level bounds and raw career bitmask to the existing Generic TaskForm condition text, plus the last confirmed snapshot's character level/career number. No eligibility calculation, state change, capability creation or protocol change.

Pinned source base 264533ac. New_TalkFamilyBindingInput maps MinimumLevel/MaximumLevel/CareerMask from exact questReqMinLv/questReqMaxLv/questReqCareer. GenericQuestCore RecoveryRules.Eligible checks upper bound only when MaxLevel>0; zero is shown explicitly as no upper bound under the NEW rule, while minimum zero stays zero. CareerMask is labelled raw, without invented original career/script meanings. State.Inspect retires Snapshot first; therefore a pending new read shows no old character. Existing snapshots are explicitly labelled last-confirmed, never realtime/current eligibility.

2026-11-14: exact newly added method extracted from final source and compiled/run in 0.738 seconds, two small presentation cases passed, zero compiler diagnostics/stderr, no timeout, process groups reaped, all 170 input pins unchanged. Real declaration field types/names and namespace were checked. Explicit lightweight property type facades are used: this is NOT complete coordinator/client/API/native or real network validation. The source integration is a single call in Refresh; no authority gates changed.
