# Curated NPC native popup-keyboard supplement

arrows01 PASS98, zero gameplay requests,1920/560 widths. Same production candidate as published67f35ccc0; no production changes. Actual Space opens the OptionButton popup. Popup keyboard events use Input.ParseInputEvent with the actual WindowId and corresponding releases, not Select/ItemSelected/WindowInput.EmitSignal. Up wraps from All to Curated, Enter activates51 rows; Down then Enter returns to All; on an unsupported map the disabled curated entry is skipped. Changing owner with the popup open removes/hides it, and late Enter cannot revive the closed view. Parsed releases retire global key holds.22 real PopupMenu.WindowInput key arrivals were recorded (Space/Up/Down/Enter).

These are controlled Godot engine input events, not OS/hardware keyboard testing. This supplement does establish native popup activation/selection absent from the prior204 control-signal scope. It is not full Main/server/pixel acceptance. The original481/204 publication package remains byte-identical.

## Preserved failed assumptions and correction sequence

- first-01: compilation succeeded; Space opened popup, but direct PopupMenu.PushInput End/Enter did not select the target. No resource stop.
- diagnostic: same keys/assertion; traced popup visible/focused at item0 with no selection changes after direct viewport delivery. Failed unchanged.
- window01: using actual runtime WindowId0 (embedded) through Input.ParseInputEvent produced observed WindowInput arrivals. End arrived but did not move focus; Enter arrived and selected existing All0/closed popup. The failure was the fixture's End-navigation assumption, not a demonstrated curated production defect. Home was never reached in these failing runs and is not claimed empirically failed.
- Official godotengine/godot source at installed commit7d41c59c4, scene/gui/popup_menu.cpp blobf78d7f12c7ffbc31c20b649b41d6accb96746b63, provides ui_up/ui_down/ui_accept in _input_from_window_internal and no ui_home/ui_end branch. The precise excerpt, MIT notice and source identity are retained, not executed.
- arrows01 uses those supported Up/Down navigation keys to reach the same intended options. It also routes key-up through the parser when a popup-delivered Enter closes the menu, preventing stale global key state. Original expectations (curated selection, restore All, disabled item and owner retirement, zero requests) remain. No production was changed to satisfy the test.

## Identity, resource and replay limits

arrows01 exit0,9.53s/group420140KiB/process268860KiB, cumulative peak7,372,800B. Original60s/group768MiB/process512MiB and32MiB cumulative budget cover pure481, native204 and the whole keyboard target including old failures/snapshots. Disk preflight2415919104B/stop2281701376B unchanged. No limit triggered.34 compiled sources/PE/PDB and original donor assets verified; all34 pins plus all76 original publication entries unchanged; shared lock independently reacquired/released. Build0 warnings/errors. First6.02s,diagnostic5.52s,window01 5.52s failures remain preserved, not counted as passes.

Exact projects contain absolute historical source paths and reference the prior published frozen curated overrides/helper. They are evidence fixtures, not portable fresh-clone runners. All original Probe/pins/project/receipts/observations/logs and binary identities are preserved. Binary artifacts remain local and are excluded from publication, along with assets/caches/credentials/player saves. Raw ignored logs have byte-identical .log.txt copies. Future replay must restore a separately verified matching fixture and never overwrite these historical attempts.
