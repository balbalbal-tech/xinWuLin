# Training claim label: current-source candidate

Status: focused native component PASS, 12 assertions on 2026-11-09. The product change removes only the
unverified parenthetical “尚未领取” from the Claim button. Snapshot-owned facts
remain in the body, including unknown/unclaimed/already-claimed state. Button
names, permissions, delegates and confirmation flow are unchanged. This restores
the one-line intent of historical ba3b6b4daf5e796ab9c1d869573bdb3371070a9a without
replacing any other current view code.

The native Godot headless component test compiled the actual view and
UI/font helpers. Synthetic snapshots cover unknown, claimed and unclaimed body /
button text, disabled signals, current authorized signals, retired buttons,
retired views and hidden views. It does not grant items, call a Host, inject a
protocol reply, click native mouse input, or inspect rendered pixels.

The scene requires the actual source simhei.ttf at res://assets/fonts/simhei.ttf.
Stage that single input with a recorded SHA; no full asset import or copying.
A focused run may supply SharedAssemblyPath for a pinned existing Shared DLL;
record that reuse rather than claiming a fresh Shared or full Client build.
## Current execution

Godot 4.6.3 headless ran the actual current view plus four UI/font helper sources.
All 12 assertions passed. The local component compiled with zero warnings/errors.
Native controls and explicit Pressed signals were exercised, not mouse hit tests.
The single source font was linked read-only, hashed and loaded through SourceFonts;
no full asset import or asset-tree copy was performed. Shared was a pinned existing
DLL, and the relevant training protocol source matches its source tree exactly.
All prepared input hashes remained unchanged after the run.

The original guard, runtime lock and disk thresholds were retained. Limits were
90 seconds, group 1024MiB, process 768MiB, total artifacts 20MiB. Actual: 4.26s,
peak group 363156 KiB, peak process 207048 KiB, final artifacts 5513216 bytes,
minimum free 10532057088 bytes; exit 0 and no bounded failure.

The exact focused wrapper, input/assembly hashes, safe console transcript and
resource reports are in `evidence/current-20261109/`. The wrapper records its
explicit local paths, not a portable clean-checkout launcher. The normal-layout
project is supplied but was not independently rebuilt. No full Shared/Client,
actual Host, grant, persistence or rendered-pixel validation is claimed.
