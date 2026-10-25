# Existing starter reward: original-source consumer binding

The bounded ordinary task262 `SourceItem` consumer now uses one immutable catalog-owned descriptor for name, genre/detail/particular, weight and required level. It is created only from the pinned first-slice contract's weapon physical line988, after existing manifest/contract/ten-original-file/exact-row verification. All four `With*` catalog copies retain that same descriptor reference. Optional item grants and NEW task-content overrides are not descriptor sources.

Original authority: GS `5988037fa7f800370581c30c23d3b12a37655a9c`; task262 main physical217 finishes `243&244`; prize244 physical175 contains `Item 0,0,10015,1,1,-1,-1,-1,-1,-1,-1`. Weapon line988 is 侠少护腕, 0/0/10015, weight35, required-level1 (column15, not item level column25). Weapon length671894; SHA256 `6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e`; Git blob `3b72aac497c8687abc3d743d7547ceb8c5904b3e`; raw row SHA256 `010c2e059d3a66c09d7895da4bfa1c089ddd9e77d4beaebe73e36b5c4f1f5b0a`.

Frozen Reward* constants still guard descriptor parity, item ownership, equipment and combat capabilities. Quantity1, generation1, equipment slot2, old StarterStoryCatalog.SourceSha256 identity, transaction/order/IDs and schemas are unchanged. This is only existing three-task consumer binding, NOT native AddItem restoration or broader item/task admission.

## Narrow verification

`tools/starter-reward-binding-integrity/StarterRewardBindingIntegrity.csproj` deliberately compiles the updated catalog against a stable copied pre-change Host. Set `StarterRewardHostDirectory` to its directory. It verifies original field parity, private construction, immutable properties, identical descriptor references across four copies, and baseline static definitions/admission261/262/263 against that Host. It does not compile the service or claim a completed actual Host integration build. Source audit additionally proves that outside the two consumer edits the service is unchanged.

Completed component build: 0 warnings/errors; static catalog check PASS against Host SHA256 `454e5e7e92e8c429a5ad455cb06c3dd85646031263e955dc251e784d076e209c`. Actual updated Host compile and parent preflight identity update remain integration work. No grants, gameplay, Lua, original GS, transactions or broad tests were executed.
