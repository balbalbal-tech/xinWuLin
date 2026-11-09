# Actual theme and extracted basic-attack control layout

This is an isolated Godot control measurement, NOT the complete Main scene, Host,
network, gameplay, pixel screenshot or original game acceptance. `prepare.py` extracts
the exact production CreateBasicAttackBar method, retaining its fingerprint; the
fixture compiles the unchanged actual Ui, SourceFonts, SourceIcons and AssetFile sources
plus the current formatter and protocol. The attack callback throws if invoked.

The original project SimHei file (SHA256 aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8)
is referenced by a read-only hardlink, never rewritten. No editor import or system-font
substitution occurs. Theme font size 20 and all panel margins/style/separation remain
unchanged. The baseline is the pre-HP notice string in the CURRENT neutral-title
construction method, not the older remote unarmed-title version.

## Preserved failure and successful measurement history

1. Initial fixture build failed CS8669 because generated source lacked an explicit
   nullable context. The extraction wrapper was corrected with #nullable enable;
   production method bytes remained unchanged.
2. Fixture build then passed, but Godot default user-data directory creation under
   /home/agent failed and the engine crashed before the script ran. No guard/OOM or
   reviewer denial occurred; zero layout measurements were produced.
3. With coordinator approval, all three XDG directories were resolved inside the
   authorized workspace, following existing RebindTaskLobbyNative/run.sh isolation.
   Exactly one retry of the already compiled fixture ran under the same shared lock
   and 120s/1024MiB-group/768MiB-process guard. It exited 0 in 1.25 seconds, peak RSS
   202280 KiB. The 12 measurements are preserved in before-measurements.json.

Execution success is NOT a layout pass: all 12 current panels end at y739 beyond
viewport720. Baseline/short-HP/cleared controls are 308x127; long numeric HP causes
478x127. At width360 even baseline ends x383, while long ends x553. At width640 long
ends x693. Short HP does not enlarge this current candidate's baseline panel.

inputs.json preserves the exact initial production method and source hashes. No
production layout fix was included in this evidence commit. No branch push attempted.

## Three-property fix and guarded remeasurement

The subsequent candidate changes ONLY PanelContainer GrowHorizontal=Both and
GrowVertical=Begin, plus notice AutowrapMode=WordSmart. The existing center/bottom
anchors, offsets, actual Ui theme, 20px font, separations and margins are unchanged.
Minimum dimensions now grow symmetrically horizontally and upward vertically while
retaining the original 12px bottom gap. Long health numbers wrap without truncation.
Input, selection, attack queue, health authority and lifecycle behavior are untouched.

The exact updated method/source fingerprint is inputs-current.json; inputs.json and
before-measurements.json preserve the initial construction and failed bounds. A new
small fixture build and headless run under the unchanged shared lock and original
120s/1024MiB/768MiB guard passed in 4.01 seconds. Peak group/process RSS was
331572/200364 KiB. Free disk before/after was 2458746880/2458705920 bytes.
No full Client build, editor import, theme replacement or frozen runtime was used.

All 15 measured controls were inside their viewport with every label line visible:
- At widths1280,640,360, normal text yields308x127 and two-line long numbers308x151.
- All panels end at y708, preserving12px below. At width360 they start at x26.
- On the SAME control at width360, long→short→cleared heights are151→127→127.
- The original callback never ran. All11 static production/dispatch contracts passed.

These measured bounds are not full Main scene, online gameplay, pixel screenshot,
all-language/font-scale, or widths below360 acceptance. No screen-obstruction test
against unrelated HUD controls is claimed.

The prior approved eight-commit endpoint fb8eb6698 was published separately. This
layout evidence/fix and its subsequent commits remain local; they were NOT included
in that approved push or sent through a different destination/history.
