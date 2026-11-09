# NEW unhandled Ctrl+F search focus

While the map is visible, an unconsumed Ctrl+F focuses the directory search in
overview, or the entity search in detail (scrolling it into view). Query text is
preserved. This is a NEW convenience, not original-game parity. Plain F, repeats,
extra modifiers, another panel's focus and known map popups do not activate it.
The handler is _UnhandledKeyInput: native controls and modal dispatch get first
refusal. Escape and navigation semantics are unchanged.

The fresh-stage actual View regression injected keys through Viewport.PushInput,
never called the handler directly. It verified overview/detail focus and text,
plain F/repeat rejection, external panel focus preservation, a native GuiInput
consumer preventing the shortcut, and owner retirement. All 36 checks passed;
movement, portal and NPC requests remained zero. The 21 source documents and
PE/PDB identities were checked. This is component input evidence, not full Main,
server movement, every modal variant or rendered-pixel acceptance.

The original csproj, compiler inputs, deps generation and build limits remain.
Only official CreateSymbolicLinksForCopyLocalIfPossible=true links the four
unchanged references. Each output link and original-base hashes were checked
before runtime; preparation/build/run integrity receipts are archived. Copy
fallback fails. Symlinks are not enforced read-only; hashes detect changes,
not provide write isolation. No old stage or target permissions were changed.

Original shared-lock guard: 60 seconds / 2048 MiB group / 1024 MiB process.
Single run exit 0, 11.54 seconds, group peak 462860 KiB, process peak 280136 KiB,
no limit triggered. Original 150 MiB prepare reserve, 2.25 GiB startup precheck,
2 GiB retained reserve, 3 MiB actual and 26 MiB logical limits remain.
final-budget.json includes directories and archived evidence. No deletion or
retry was used. Future runs need a fresh stage and coordinated slot.
