# Partial original-role native smoke

Renderer-only test, not a combat enablement or a server/Main replay. Three original registry rows exercise 65 ordered checks. Product source remains separate; no assets or DLLs are included here.

Build in **Debug**, passing `-p:ProductBin=<absolute directory containing the four product DLLs>`. The tested assembly identity pins are in assembly-pins.json. New product builds require explicitly verified replacement pins; never substitute old product binaries to satisfy them. ActualProductIdentity compares loaded Name/Version/MVID with the staged disk PE and hashes disk bytes; an empty loaded Location is not a memory-byte hash.

Before execution independently stage the exact original three glTF/bin/texture closures at assets/characters, characters/manifest.json, fonts/simhei.ttf, ui/source/UI_BG_9edae7ec1a.png, and all31-monster-registry.v1.json. Preserve paths, verify source hashes, use private independent files. No editor/import on canonical assets. Run official Godot Mono headless only under externally enforced serial locks, private HOME/XDG/tmp, timeout/resource budgets and complete process-group cleanup. This package is not a self-contained one-command clone replay.

The tested lifecycle uses controlled visual HP and CombatEnabled=false. It does not grant attacks to source-undead or idle-only entities. Missing hurt must not borrow another model's clip. Snake has an original death clip and must finish naturally; bodies without death hide, stay hidden for repeated same-life HP0 and restore original idle on a new life. No private actor state is written. Available role progress waits for real process frames inside the original .5-second Action window, never Seek/Advance.

Original extras.duration values are preserved as metadata; actual input times differ, as recorded separately. The source code, 65 expected labels and inputs match the tested generation; the parameterized project packaging has not itself been rebuilt.
