# GS100 unmapped merchant, source-only shop preview

The native spec is `config/source-world/gs100-drugstore-shop-preview.v1.json`. This batch changes no production C# and does not enable any default launch. It composes existing consumers rather than adding a second capability owner. Base commit: 3de612ab5254c9eea473bed7b277a01a164080ee.

## Source and authority

The exact GS100 region `\maps\江南区\泉州\v_091\090_Region_S.dat`, record0 at byte2112, has record SHA256 c98a03f0441b39fa765667f91c7254b8194abe2ac9412ee7c59e8330047eba75 and origin b0f0fb23c322c4b51a51ee2180e205f7040cf74e27fb728b9d0fe1e4b45a8c92. Template key is 中原药店掌柜; its original script path is `\script\江南区\泉州\npc\药店老板.lua`. The pinned original script's main body is only Sale(30). Full original scripts/tables are not bundled.

Existing same-binary evidence under `docs/OriginalShopPresentation/sale-native-proof` proves Sale argument30 becomes internal29, selecting physical buysell line31. Its24 nonempty references select the original goods rows; blank quantity uses proven default1. Source column11 is annotation, not a verified runtime item alias. The spec pins the exact source revision and original table/script byte hashes consumed by SourceFixedShopPreviewCatalog. It does not invent Lua execution, menu branches, prices, currency or transactions.

Model mapping remains null. SourceFixedAdmission requires the bounded FixedIdleOnly presentation descriptor, which may be the shared client placeholder. That descriptor grants no shop permission. Separate origin/script/stock capability validation and negotiation are required. The other37 real roots have no capability. `CanTransact=false`: no purchase, currency debit, item grant or persistence is added. Task, teleport, gathering and combat remain unsupported.

## User configuration flow

Supply your existing validated GS100 source-default/shared preparation envelope, original local source files, maps and navigation. The source root must contain the spec-relative names buysell.txt, goods.txt and drugstore-original.lua, with exact pinned bytes. All output directories must be new. Run from repository root:

```sh
python tools/source-contract-preparation/attach_shop_preview_input.py \
  --envelope "$GS100_SOURCE_DEFAULT_SHARED_ENVELOPE" \
  --spec "$PWD/config/source-world/gs100-drugstore-shop-preview.v1.json" \
  --source-root "$ORIGINAL_SHOP_SOURCE_DIRECTORY" \
  --output "$FRESH_ATTACHED_INPUT" --paired-version paired-new-server-v1

dotnet run --project tools/source-contract-preparation/SourceContractPreparation.csproj -c Release -- \
  --input "$FRESH_ATTACHED_INPUT/prepare-envelope.json" --maps "$MAPS_PAK" \
  --navigation "$GS100_NAVIGATION" --output "$FRESH_PREPARED_BUNDLE" --export-fixed-origins true
```

Use the generated `launch.json` with the existing source-world launch path. Client preview remains separately opt-in and must use the generated `public-contract.json.shop-preview.json` and its actual SHA256, paired to the same fixed identity. Merely enabling a placeholder or supplying a model never enables interaction. These commands prepare configuration only, not a game or deployment.

## Integration coverage and explicit boundary

The integration executable takes seven absolute inputs: attached envelope, maps, GS100 navigation, fresh output, Host map8 navigation, projection, verified npc-learning business-data. It executes the production PrepareBundle and Startup.Load/Revalidate, creates actual shared Population roots, commits real roster identities, checks native/Canonical/create82 source defaults, and feeds the actual exported capability into the production client configuration/state. Client negotiation checks are protocol-state tests against the real Catalog; they are not claimed as Host network replies. No fake menu or offer page is generated to claim an end-to-end exchange.

It also initializes actual BusinessEntry/Host with Port0 without calling StartAsync, verifies its actual38 roots and catalog, and disposes its owner normally. No Peer is fabricated. The current private Peer constructor requires a connected TcpClient/GetStream; no offline transport seam exists. Consequently HandleFixedShopPreview, server distance rejection, real peer epoch/lease negotiation and UI page display are NOT executed in this zero-listener batch. Existing distance, ownership, epoch and navigation guards are unchanged. Client wrong-epoch/generation and origin/script/no-binding source rejections are separately labeled and do not imply those Host guards ran.

All roots are recovered managed roots, not an executed original GS. No original binary/Lua, game, listener, deployment or old save is used. Test Host storage is a new isolated output path only. Builds use an isolated previously verified closure with source-default leaves and exact pinned shop consumers, not a whole current-repository build.
