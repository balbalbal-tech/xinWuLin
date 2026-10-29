# Original attack / chase to heading: static bridge evidence

This research-only package retains original call/field evidence, not new gameplay code or a complete AI. No original GS execution/emulation, C# compile/test, Host run, or production behavior claim is made by this package. Byte extraction and independent static review are distinct from runtime validation. It does not change the default NEW reaction/retaliation rules.

Original ELF: 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. `original-evidence.json` supplies VA spans, exact original-byte hashes, raw dispatch table and individual assembly hashes. `original.asm` concatenates the included independently bounded disassemblies. Nearest exported objdump labels do not identify stripped helper names. The already recovered MovementProbe code and its assembly are deliberately NOT copied; only its matching source/byte hash and repository path are referenced.

Summary: queued attack command3 has a conditional skill/target-admitted direction update; queued movement command2 delegates normal direction selection to a separate solver. The solver's near-target branch can preserve old heading, and its movement test delegates to the existing finite-domain movement probe. None imply that every hurt event should immediately face its latest attacker. Required FP/MXCSR, live actor/terrain admission, queue lifecycle, unexamined skill gates, remaining obstacle state machine, coordinate-axis/units and wire equivalence remain unresolved.

The following three retained notes give precise local statements and limitations. References to original artifact filenames are provenance, not required runtime files.

# Original queued attack command to heading: one static bridge

This closes a narrow call-graph gap, NOT the full native command consumer or skill executor. No original GS was executed or emulated. `evidence.json` binds exact PT_LOAD bytes from ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf; nearest exported objdump symbol labels are not recovered function names.

## Supported edges

1. In the observed KActiveAttack2 selection callee E09E1C, the bounded tail E0A100..E0A2DD checks distance against current range, looks up skill and required virtual properties, then can call producer5ACA52 with command3, P1=-1, and P2=an actor UID. Depending on skill virtual-slot18 selector1 bit2, this UID comes from self (E0A22B/E0A268) or target (E0A287/E0A2C4). Thus even this branch does NOT universally mean face the last hitter. Skill ID/level are packed into P3. These are conditional paths, not a proof every tick produces a successful command.

2. 5ACA52 runs its existing gates and obtains a queue append slot at actor+144C through5DAA0C. It writes command/P1/P2/P3/P4/P5 as six DWORDs. Existing producer/queue controls already recover this separately; they are not duplicated here. Gate5ACCE2 and lifetime remain required. No direct heading setter appears in this producer body.

3. 5AF3CC calls5DAA8E on actor+144C, requires nonnull and5AE9EE success, copies the 24-byte record to actor+12F0, then calls5DAACC. It copies that record to+1308 and calls5AE43E. The order matters: record copy and queue pop precede the latter command executor result. This prefix is not proof of all consumer branches, completion semantics, or scheduler cadence.

4. 5AE43E reads command at+12F0 and uses signed-relative jump table1387714. Actual table entries3 and25 both resolve5AE4E0. That arm includes its own condition on+15C and5A1CD6; when admitted it calls5B880C at5AE51B. Table entry4 instead points5AE647, so the earlier talk path is not substituted for attack.

5. The complete5B880C..5B9FB8 function is retained to expose preceding gates, not claimed fully understood. Its initial skill ID and level derive from packed+12FC, and it has many skill/target/attribute checks with early returns. On the local facing path at5B9A0F, it obtains self position via5FFC8A. For P1=-1 it requires the previously resolved target pointer and reads its position (5B9A7A). P1=-2 has a missile lookup/position branch; other values use P1/P2 as target coordinates. Only differing coordinate pairs reach5B9BB2 (516D81),5B9BC4 (516EDB with64), and5B9BDB (6005AE writes actor+94). This path skips the direction helper entirely for coincident coordinates, unlike the separately observed immediate command9 caller.

## What this does and does not establish

The attack-command execution path contains a concrete conditional heading update after queue admission and substantial skill/target checks. This supports a more specific boundary than 'hurt packet always rotates the victim'. It does not demonstrate reachability for every monster/skill/AI mode, chase behavior, an immediate hit-to-face rule, live dispatch identity, all preconditions, or transport equivalence to Unity ObjectFace63. The required original FP distance in516D81 remains unrecovered numerically. The current NEW authenticated-owner reaction uses its own documented server rule and is not silently replaced.

Next high-value gap is the command gate/approach branch that decides whether a queued attack is retained while movement is needed versus admitted to5B880C. Recover that admission only with actual branch/data evidence; do not bypass it by calling this facing tail directly.


---

# Chase movement heading is a separate native boundary

Static original ELF only; no GS execution/emulation, no recovered movement solver or game behavior assertion. This is an addendum to the queued attack heading bridge, not a replacement of it.

The already recovered E0B4D0 approach/escape path can produce command2 to the required641FAA approach point after its own range/timing/flag checks. Original jump-table1387714 entry2 resolves5AE4CC, which calls5B63E0. The whole5B63E0..5B69E0 body is pinned here; it is not ported or claimed equivalent.

Two distinct local heading paths are visible:

* Early special path requires actor action+140==7, a current skill, and specific virtual skill properties (selector4 type20 with negative selector0x42, or type23, or selector9 flag4). It reads actor position, targets command P1/P2, calls516D81 then516EDB64 and6005AE, sets actor+158=1, and returns. It is incorrect to generalize this direct quantization to all ordinary movement.
* After other ordinary movement gates and side effects,5B68DD gets position via5FFD12(0,0), forms DWORD `(coordinate << 10)+actorFraction` using actor+8C/+90, and reads existing signed heading+94 twice. At5B698E it invokes **5E9EA4** with actor+118, position, existing heading, command target X/Y, literal10, and an output-heading pointer initially containing the old heading. At5B699F it calls6005AE with that output. The return value of5E9EA4 is not tested in this local sequence. Current action1 sets+158; other actions call5AAEC6(actor,1).

5E9EA4 and preceding gates are REQUIRED. This investigation does not name literal10 as a speed/turn duration, infer a navigation algorithm, claim a successful move merely because the heading setter is called, or replace its output with 'always face the target'. It establishes a concrete distinction: attack command3 can use the direct quantizer after skill admission, whereas a normal admitted command2 reaches a separate movement-direction solver. Coordinate conventions, full queue/consumer lifecycle, actual live strategy instance, original FP/MXCSR, and transport behavior remain outside this claim.

## Narrow solver-entry follow-up (r2)

5E9EA4 first arithmetic-shifts the fixed-coordinate inputs by10 and calls5EA5F0 with literal16. The latter computes wrapped DWORD differences/squares/sum and compares signed `sum >= wrapped(16*16)`. If false,5E9EA4 clears receiver offsets+10,+14,+1C and returns0 without touching output-heading. Thus the local5B699F caller writes its preinitialized old heading on this particular branch. This is not an unbounded Euclidean-distance theorem: arithmetic wrap and signed comparison must be retained, and16 is not asserted to be metres or a universally exposed arrival tolerance.

If the predicate passes, it calls516D81, obtains table components through5D787E/5D7854, multiplies each by the seventh argument (10 in the observed caller), and calls5EA652. Result0 sets receiver+14=0 and writes computed heading to output before return1; result255 returns-1 without that write. Other results continue beyond this extracted prefix; collision/obstacle semantics of5EA652 and the remaining state machine are explicitly unknown. This supplies a concrete reason not to replace the whole original solver by unconditional face-target.


---

# Original chase solver delegates to the existing movement probe

This static parameter/identity bridge reuses, but does not modify or execute, the already recovered MovementProbe. No original GS execution/emulation or live actor binding is claimed.

At5AE414..5AE42E the original init caller passes `(actor+118, actor)` to5E9E48. That initializer writes the second argument into receiver+0 and zeros six DWORD fields+8..1C. This confirms the intended owner pointer, not lifetime or thread safety; constructor wrapper5E9E28 also calls this initializer with null.

5EA652 reads the pointer at receiver+0, takes owner+70, and captures these fields before invoking6DA1F2:

| Probe argument | Original owner address |
| --- | --- |
| world index selecting SubWorld array stride0xC70 | +74 (signed extension) |
| region index | +7C |
| grid X/Y | +80/+84 |
| fixed X/Y offsets | +8C/+90 |
| delta X/Y | input arguments2/3 to5EA652 |

The owner-view read order is offsetY, offsetX, gridY, gridX, region; then fresh GOT g_SubWorldSet/root and world index; then delta arguments. It returns6DA1F2's result unmodified. No extra stable-snapshot, bounds, or owner lifetime checks are visible in this adapter.

The original6DA1F2..6DA482 bytes independently hash to `fab160c4508e01b873503cd66b24ee20004a10551451685d423a4a6fc644bf5e`, matching the source comment of existing `server/GS/MovementProbe/Recovered_MovementProbe.cs`. That recovery has an explicit NEW finite input domain, stable read-only terrain contract, Unknown/Unsupported propagation, neighbor crossings, and the source same-region/grid code4-to0 rule. Repeated source reads are collapsed only under that stable snapshot contract. It is NOT automatically a live backing-compatible substitute for this adapter.

A future integration must establish the actual owner/region/terrain snapshot and finite-domain admission, preserve original read/side-effect order where observable, and propagate Unsupported instead of turning missing terrain into a clear path. No direct composition, synthetic terrain, new algorithm, compile or runtime test is included. The remainder of5E9EA4's obstacle-direction state machine and original FP remain required.
