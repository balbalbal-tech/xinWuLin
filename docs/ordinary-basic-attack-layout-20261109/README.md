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
