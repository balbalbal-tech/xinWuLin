# Reached completed-cast deadline consumer

BlueCastDeadline restores only 5beb8d..5bec72 inside the previously byte-verified 5bea98. Entry requires the native completion test, stop/type10 processing and preceding association callbacks to have returned. It does not provide an alternative admission to those operations. The optional callback represents the association already captured by that caller; the virtual18 callback remains bound to the previously captured skill. This is a NEW explicit dependency boundary, not a complete cooldown manager or Host capability.

The slice writes the current unsigned skill WORD to13A2, then (if associated) rereads the skill as signed16 for4e6812 and retains the second return word's low byte. It captures global frame BEFORE reading current signed-byte level and invoking skill virtual18 selector19. It next reads attribute110, sign-extends the captured association byte, rereads current global rate and writes13A4. Every addition/multiplication wraps32:

    deadline = frame + (duration + attribute110 + signedAssociationByte) * currentRate

No18 constant, milliseconds conversion, positivity clamp or overflow saturation is introduced. Zero/negative rates and negative wrapped results remain source values. Callback mutation and earlier writes survive exceptions. The next associated/fallback owner resolution,4e03b2/4e0456 calls, event3 script and successor remain separate prerequisites/continuations; none is silently run or treated as a no-op. The component is not integrated into Host/VM and does not implement a cooldown readiness gate.

## Evidence and duplicate review

The fixed original ELF SHA and complete1469-byte5bea98 hash are independently verified by verify.py; source-pins.json records the exact229-byte reached range. Existing assembly is docs/reverse/gs-ai/phase2/payload/evidence/5bea98.asm. Original code was never executed. No isolated branch or denied source was used.

314 nonquarantined published snapshot heads and2095 unique C# blobs in components/server/Online/GS-audit were searched for5beb8d,5bec6c,13a4. The only matches were fresh-constructor zero initialization and an unrelated instruction addressc713a4. This is a bounded path/name scan, not proof against arbitrary renamed or unpublished equivalents.

## Why movement was not changed

Current recovered GS frame/walk rules already cover dynamic frame rate and integer movement steps. Original mobile Unit reads F32 slot9;84 updates raw bits, while Hero reads56-synchronized MoveProver speed. Retained TemplateRunSpeed is a declaration, not proof of a GS producer or coordinate conversion. Existing cross-build identity audit establishes no GS-to-Unity identity join. This work does not guess a source runSpeed→GS attribute or18/100 conversion and does not change NEW Host pursuit.

## Verification

38424 checks passed under the unchanged shared runtime lock and120-second/1024MiB group/768MiB process guard. A BigInteger oracle checks wrapping across signed extrema, modifiers, rates and association bytes. Other cases check signed WORD/byte handling, null association, dynamic zero rate, captured frame versus callback changes, exact observable read/write order and retained writes after exception. Source hash verification also passed under that guard. Disk remained2.4GiB free. This is a tiny single-source fixture, not Client/Host, runtime gameplay or full skill acceptance.

## Consumer clarification

The subsequent fixed-ELF consumer investigation (../blue-cast-window-execution-20261108) identifies13A4 as an upper deadline in one reached validation window: signed frame>deadline returns0; equality continues to later checks. Do not interpret this field as a conventional cooldown that becomes ready after expiry. The arithmetic above is unchanged and remains byte-backed. The exact wider gameplay meaning and remaining caller gates are not recovered by this component.
