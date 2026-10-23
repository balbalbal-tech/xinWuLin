# Preview public contract export, stage 4

The existing real SourceWorldContractPreparation.PrepareBundle entry now includes preview data when its validated startup input explicitly contains ShopPreview. It reuses actual SourceFixedShopPreviewCatalog compilation, not a Python-derived placeholder hash.

Additional files only when enabled:
- public-contract.json.shop-preview.json: strict SourceFixedShopPreviewPublicContract, encoded by the shared codec.
- shop-preview-preparation-receipt.json: same identity, actual serialized contract SHA256, source capability count, and explicit canTransact=false/liveTargetsResolved=false/hostHandshakeRun=false/gameRun=false.

The unchanged directory staging protocol writes all files with CreateNew, flushes, then moves the directory with no overwrite. Additional files participate in the same output byte budget and aggregated cleanup. The normal preparer remains listener/save/native-root-free. Existing launch expected pins are still computed through the real planner and normal Load will validate them; preview is not a skip flag or unchecked startup export.

Without ShopPreview, no new file is emitted and existing receipt fields/output construction remain unchanged. Source paths remain explicit deployment inputs; this bundle does not copy or invent original Lua/tables. Client uses an explicit absolute path to the generated preview contract and its actual file SHA pin, then strict Decode<SourceFixedShopPreviewPublicContract> and full FixedIdentity match to its already validated fixed configuration. Source capability readiness is not current world target authority; Host rechecks live receipt/known scope/root/contact on every request.

Preview must be disabled by default. Explicit preview requires the paired new server/client version; fixed visual acceptance does not prove old server support for2990. There is no purchase message and no price/currency inference.

No C# SDK is available here. This new output code has been statically reviewed but not executed; no actual GS100 preview contract file or digest has been produced by it. The source-only input compiler's Python parser model is not evidence that this C# preparer ran.
