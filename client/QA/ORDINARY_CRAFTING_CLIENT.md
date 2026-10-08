# Ordinary crafting client

## Implemented surface

The normal adventure HUD's original skill button and F5 open the recovered `LegacySkillForm` life tab. Original atlas sprites, family panel, recipe list, production area, and make-button geometry are retained. The bounded implementation shows family1 家传技艺 (the quest calls it 江湖技艺), recipe1 窝头, two stamina, no materials, and the explicit NEW three-second rule. Original batch-make button is adapted to Cancel; disabled original button surfaces are darkened. No other family, recipe, batch manufacture, or output-use effect is invented.

The controller sends only state/start/cancel intentions (2410/2411/2412). Server reply/changed (2413/2414) own pending state, stamina, receipt, and item identity. Closing F5 does not complete or cancel manufacturing. Reconnect/character/connection retirement clears local request ownership. Retries reuse the identical request ID. Same-revision durable contradictions are rejected while admission/code and save-confirmation changes remain possible.

Normal inventory accepts only the exact server-owned recipe1 output tuple (1,1,1, 窝头, weight0, level1, quantity1), with pinned recipe SHA `fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812`. The client never adds items or grants skills.

## Verification

- Client build: .NET8/Godot4.6.3, zero warnings/errors.
- `QA/OrdinaryCraftingBoundaryProbe.tscn`: 16 production-controller/envelope cases including repeated clicks, stale reply, duplicate, wrong identity/generation/opcode, connection/authentication retirement, equal-revision contradiction, and malformed stamina/Changed.
- `QA/OrdinaryCraftingLiveAcceptance.tscn`, launched by `QA/run_ordinary_crafting_live.py`: fresh normal registration and character creation; original F5 and engine mouse targets; Start reserves two stamina; Cancel refunds; second Start completes through the production scheduler while F5 closed; ordinary bag receives exactly one item; logout/relogin retains exact receipt and item. Male/female independent private saves; no pregranted profile, imported save or synthetic network replies.
- Final evidence directories: `validation/ordinary-crafting-live-male-r2` and `validation/ordinary-crafting-live-female-r2`. `harness-report.json` checks sanitized durable state. `crafting-live-report.json` records client checks. `client.log` is checked for errors.
- Earlier layout-only r1/r2 captures are diagnostic iterations, not final pixels or end-to-end evidence. Final screenshots use the real original world backdrop.

## Reproduction

Source the workspace-scoped toolchain's env.sh, build client/Jianxia2.Client.csproj with -m:1 /nodeReuse:false. Run the boundary scene with the mono Godot executable and --headless --path client.

For rendered acceptance, reserve the existing graphical desktop; do not create a competing display. Run `python3 client/QA/run_ordinary_crafting_live.py --tools VERIFIED_TOOLS_JSON --output NEW_OUTPUT_DIRECTORY --lease-granted`, adding `--female` for the female route. The launcher requires an existing compatible production BusinessHost build with ordinary crafting enabled. Credentials and raw saves remain in an ephemeral private directory and are not exported.

This is scripted reconstructed-client verification, not an original GS runtime test or complete source parity.
