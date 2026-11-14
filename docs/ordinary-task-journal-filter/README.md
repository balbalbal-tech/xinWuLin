# Ordinary journal: local status filters

Adds All / Active / Not accepted / Completed to the existing journal. Not accepted means only the last confirmed record flag, never present eligibility. Completed takes priority over Accepted when classifying. Filtering sends no request, movement or task mutation.

Each category retains its selected task ID. A remembered row that no longer matches clears the detail instead of silently selecting a different task; switching back restores the still-matching intended task. New categories initially select their first ordered row. Character/generation retirement resets all filter preferences. Old UI callbacks require the current render epoch, owner and filter control. Existing practice-dummy navigation and published nearby NPC conversation are unchanged. The separate283 journal row follows its own confirmed state through the same filter but still invokes the original283 view.

Base212dc3c3. Two production files: GameUi.TaskJournal and new OrdinaryTaskJournalFilter. No unposted HUD selection interface is used.

Verification: actual new filter-control binding snippet compiled against official Godot API with explicit outer facade; actual complete pure filter and published TaskJournalModel compiled and ran. All3 stages exit0 in1.560s,178 pinned inputs unchanged, groups empty, no timeout. Input SHA f7f02d0d43bfdc57565912de23f5da82688facc82ed43852179a1b86306ab1f4. CS0649 warnings concern facade fields. This is not a full Client compile or native/layout/input acceptance. No Main/Auth/Store/Godot execution. Existing callback/283 branches were source-inspected; their real UI operation was not run.
