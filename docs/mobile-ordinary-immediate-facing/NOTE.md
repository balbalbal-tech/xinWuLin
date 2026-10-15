# NPC facing: bounded source contract

The original GS independent-facing path recovered here is immediate command 9,
not queued command 9 (death continuation), and not a gradual turning action.

- `5ab1b0`: reject flag `1448 & 04000000`, action20, and action5/6 except its
  unrelated command13 exception. Then fresh frame reads write `18e4` and `18d8`.
  An ordinary owner-index0 skips the Player lookup. Result starts at zero.
- Table `138760c[9] = 5abc5e`: resolve target GUID from source world/region,
  resolve its actual NPC, read both source cell-centre positions with
  `5ffd12(4000,4000)`, calculate direction `516d81 -> 516edb(...,64)`.
- `5abd76`: compare current signed byte94. Equal direction, missing target, or
  failed NPC resolve returns zero without a notification. Changed direction
  writes byte94 at `5abd9e` and sets result1.
- `5ac9ee -> 5aca39 -> 6494b0`: only nonzero result emits PC27. The packet has
  source UID, command byte9, original three operands and a final byte; ordinary
  broadcast is `64844a`, budget100, through the existing recipient gates.
- No action installer, saved target direction, or turn callback occurs here.
  No source basis currently maps this to mobile219/220/221 gradual turning.

The separately registered Lua `SetNpcDir` points to `e3ae5b` (string154d245).
It requires at least two arguments, resolves the actual NPC index, accepts only
1..63, writes byte94 directly, and returns zero Lua values. It sends nothing.

Current metric mode intentionally leaves native Location, including byte94,
unknown. A future metric-facing adapter must read the actual MetricState facing,
not historical constructor bytes. Source cell centres are not Unity positions.

The existing mobile64 consumer cancels an active path and its smooth correction.
It is usable as a declared payload adaptation only in an already-idle bounded
scenario. It cannot silently replace a facing command during active movement.

Source: pinned GS ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf,
static instruction windows above. No executable GS was run.

## Implemented controlled scenario

Use the existing walk-demo profile on map25 with both server options:
`--mobile-npc-stop-after-steps 2 --mobile-npc-face-owner-after-stop true`.
The face flag without the stop scenario is rejected. Existing launches retain
westward complete-route/stop-only behavior.

After the actual successful queued command1 notification and the rest of that
heartbeat finish, one NEW gameplay attempt faces the currently selected real
Hero. Its current map/selection/Ready/lease and actual runtime are checked under
the Host gate. The actor then follows the bounded immediate-command common
prefix, including the two frame reads/stores before resolving the Hero again.
Only an idle ordinary kind0/no-owner root is admitted. No path or queue is
cancelled by this facing operation.

NEW spatial policy: actual Unity-plane target displacement is normalized,
rounded to 1/1024 component resolution and passed through the existing literal
source64-direction table quantizer. Current direction comes from the same actual
MetricState; byte94 and native Location remain explicitly unknown. Same quantized
direction emits nothing. Coincident target is outside this bounded direction
domain and emits nothing. A changed direction commits one immutable metric state;
position, source action, FIFO, path cursor and accepted callback count remain.

The resulting original PC27 notification opportunity is adapted to mobile64,
using actual committed position/direction, with ordinary budget100 node accounting
and current Ready/known/creation/lease gates. Only the current managed region is
present; original neighbor/auxiliary chains are outside this topology. Original
modifier-table initialization clears opcode27's entry, while registering25/6d;
this is not a claim that the native table could never change later.

Mobile64 is intentionally used only after the actor is idle, since its existing
client consumer cancels paths/correction. It preserves the Entry/creation. Later
normal82 snapshots contain the updated metric direction. There are no added
periodic sends, synthetic219/220/221 phases, or claims of original gradual turning.

## Focused verification

Final Debug build: 0 warnings, 0 errors. Actual TCP with controlled production
Breathe: 51 checks passed (optional face scenario and unchanged stop-only
scenario). It checks217 before64, the same Entry/creation, the real Hero direction
within64-way quantization, no position change, no periodic repeats, and normal
reselection82 with the updated direction. No Godot execution is claimed.

Initial failures were a missing namespace import, a test nullability annotation,
and a test-only assumption that the real Hero was due east. The last was replaced
with a comparison against the actual Hero82 position. No production behavior was
changed for that assertion. Those logs remain local, outside this small payload.
