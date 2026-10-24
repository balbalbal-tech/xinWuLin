# Explicit terminal-return shop semantics v2

This batch depends on the five-shop preview configuration and test batch
published in commit `199b11c7f1b6f620a82b12800343a4b79f753060`. It does not replace or silently upgrade that v1 spec.

Only these production leaves change:
- `server-business/Online/SourceFixedShopPreviewCatalog.cs`
- `tools/source-contract-preparation/attach_shop_preview_input.py`

Version 1 remains paired only with `GS-ecc28850-static-sale-index-v1`; its
original parser remains unchanged. Version 2 must explicitly select
`GS-ecc28850-static-sale-terminal-return-v2`. It admits the complete original
direct-Sale main function, optionally followed by one terminal bare return.
Return expressions, early/multiple returns, conditions, extra calls, Include,
extra functions, long strings/comments and trailing injected code are rejected.
The return keyword must have a real whitespace/semicolon boundary before end;
`returnend` is not accepted as two keywords. Only ordinary line comments are
discarded. Neither profile executes Lua.

The original 241-byte female clothing script at GS revision
`5988037fa7f800370581c30c23d3b12a37655a9c` is pinned to SHA256
`48165cb176459cfb59fbc41a8b7e7d862177c8b209209fe7ff348f109f4cbc4d`.
It contains Sale(34), a terminal bare return and end. Its origin comes from the
same freshly generated production fixed-origin export, using exact ScriptRawHex.
The six-shop v2 spec adds its 38 source offers to the original 176, totaling
214 offers / 13 local page slices. All other source/path/hash/identity and
preallocation checks remain unchanged; no model mapping is invented.

Both stock and catalog identity digests include the validated selected semantics.
Consequently opting identical bindings into v2 changes identity even when their
offers are unchanged. Existing v1 contracts remain byte-identical. There is no
wire shape change or implicit capability negotiation upgrade.

## Reproduce

Use the existing authoring helper with
`config/source-world/gs100-six-shop-preview.v2.json`, the validated GS100
source-default/shared-fallback preparation envelope, and the exact original
GS-style source directory. Keep `--paired-version paired-new-server-v1`: this
existing flag declares paired deployment, not the source script grammar.
Run the real preparation CLI into a new bundle directory.

Run `test_attach_shop_preview_v2.py` for the seven inherited authoring boundaries
and three additional v2 tests. Build this .NET 8 test project, then run its DLL
with five paths: the existing v1 five-shop launch, newly prepared v2 six-shop
launch, original maps_s.pak, map25 navigation, and the original five-shop public
shop contract. It verifies grammar negatives, explicit version/profile pairing,
actual female rejection by v1, normal Load/Revalidate, exact v1 contract bytes,
unchanged five-shop offers, semantics-bound stock/catalog digests and v2 codec.

CanTransact remains false. This verifies source configuration and contracts,
not Host page requests, distance/epoch checks, UI, game, original GS/Lua
execution, listeners, native-root allocation, deployment or old saves.
No original tables/scripts/packages or machine-specific launch files are bundled.
