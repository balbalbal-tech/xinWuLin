# GS100 five original direct-Sale previews

The portable input spec is `config/source-world/gs100-five-shop-preview.v1.json`.
This extends the existing opt-in authoring flow with five original bindings, not
new runtime dispatch or a map/NPC special case. It changes no default launch.

At GS revision `5988037fa7f800370581c30c23d3b12a37655a9c`, the exact original
scripts select Sale 30 (24 offers), 39 (23), 33 (33), 35 (58), and 42 (38).
The native script path for jewelry is 饰品店老板.lua. Each origin was selected
from a fresh production fixed-origin export by exact original ScriptRawHex,
not by display name or a guessed digest. Female clothing Sale 34 has a trailing
bare return and remains rejected by the existing v1 script grammar.

## Reproduce with authorized local original inputs

Use the existing validated GS100 source-default/shared-fallback preparation
envelope, original maps package and map25 navigation. The spec source root is
the original GS-style directory containing settings/buysell.txt,
settings/goods.txt and the five exact script paths. All bytes must match their
pins. Source files and machine-specific launch paths are not bundled.

1. Run the production preparation CLI on the base envelope with
   `--export-fixed-origins true`. Verify the spec's five origin/path pairs
   against that export; a changed inventory requires regenerating bindings.
2. Run `tools/source-contract-preparation/attach_shop_preview_input.py` with
   `--envelope`, this `--spec`, canonical `--source-root`, a new `--output`, and
   `--paired-version paired-new-server-v1`.
3. Run `tools/source-contract-preparation/SourceContractPreparation.csproj` on
   the attached envelope with `--maps`, `--navigation`, a new `--output`, and
   `--export-fixed-origins true`. Real Compile validates the complete binding.
4. Build this test project with .NET 8 and run its DLL with four absolute paths:
   generated launch.json, original maps_s.pak, map25 navigation.json.gz, and
   generated public-contract.json.shop-preview.json.

The test calls normal Startup.Load/Revalidate and compares the actual exported
public contract byte-for-byte through the strict wire codec. It requires all
38 original fixed rows to be logically ready with unmapped models and shared
fallback, exactly five capabilities, 176 source offers, and 11 bounded local
page slices. Unknown final prices/currencies stay null. CanTransact is false.

The fresh 2026-10-24 run built with zero warnings/errors. Its fixed public
contract and fixed-origin export were byte-identical before and after attaching
shops. Three production CLI negative runs rejected female bare return, a missing
origin, and a wrong script pin without publishing an output directory.

This is source configuration closure, not live protocol/UI acceptance. No Host
page request, live target, distance/epoch handshake, native root, original GS or
Lua execution, game, listener, deployment, transaction or old save was used.
The initialization-policy reason is newly recorded, so its resulting fixed-plan
identity is a fresh value, not a recycled historical test receipt.
