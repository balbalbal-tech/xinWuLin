# Current mobile HUD wording

Only the known-MP tooltip changes from the obsolete claim “entry snapshot only, consumption and recovery are not available” to “当前服务器角色内力 / 最大内力”.

Evidence in existing current C#:
- GameUi.MobileBootstrap already displays CurrentMp/CurrentMaxMp and fills the original MP foreground.
- MobileBootstrapSnapshot uses actual current-creation attribute85 slots5/6 when active, with the existing finite MP knowledge gate.
- Unknown MP still shows“—”and its existing waiting tooltip. The exact same condition, values and fill code remain.
- The retained original MainWindow.json HP/MP foregrounds both have imageType3 and horizontal fill; this is not a text-only HUD.

Other “not available” labels were not globally removed. The static/single-path profile restrictions remain true; equipment requires the repeated-path profile. AP still comes from the admitted Hero entry values in this presentation. Disabled/unbound source buttons retain their accurate unavailable hints; the newly bound portrait clears its own former tooltip. No missing functionality is claimed as implemented.

Validation: exact single-literal replacement checked by reversing it and comparing every byte to the preceding source. No conditions, calls, values, controls or click behavior changed. Actual compilation: this exact single-literal change was semantically rebased after the preceding experience HUD, preserving all experience/portrait/journal bytes. The tested GameUi.MobileBootstrap.cs is SHA2560385d5c7f89cc7ceab0848221b25196959007589ff9918d775bce931a7840245 (preceding SHA256ccad98470feded2c048dd58ab933bbd648f6056a78b6bbdeb70b5f0172e7965b).

The subsequent mobile-practice-stop-live complete Godot build exited naturally0 with0 warnings/0 errors in1:25.21. Its1041-input lock includes this file; no independent HUD test matrix or runtime tooltip rendering is claimed. Evidence: integration/validation/mobile-practice-stop-ui-godot-first.log and .exit, mobile-practice-stop-ui/FINAL_VALIDATION_RECEIPT.json.

Await the original writer sequence for publication; this batch does not publish itself.
