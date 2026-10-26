# Ordinary task Item consumer: reject a different admitted reward before effects

## Production mismatch

BusinessServer's non-MobileV2/non-pinned-Mobile branch loads the full StarterStoryCatalog, including server-owned NEW task-content overrides. Shipping SourceItems already admits both the original weapon0/0/10015 and the raw4 item2/96/1 (`新手上衣包`). Overriding task262 prize244 with `Item 2,96,1,1` and that name is therefore a valid source compilation; no new Item admission is needed.

However, the ordinary ApplySourceActions SourceItem branch calls GrantWeapon. That existing bounded consumer always constructs the original descriptor weapon (`侠少护腕`, weight35), ignoring a different action item identity. Its old phase-capacity check likewise used only the fixed original weight. Thus a supported NEW reward could pass the ordinary precheck but route to the wrong bounded reward consumer. This was established from the actual compiled catalog, old precheck and source call chain; no real grant was executed.

## Minimal fail-closed correction

Only StarterStoryService.cs changes. OrdinarySourceGrantCapacityCode now requires the exact original singleton reward argument tuple `0,0,10015,1,1,-1,-1,-1,-1,-1,-1` and frozen RewardName before its existing inventory checks. A different Item returns `starter_item_capability_unsupported`. This is a NEW adapter capability error, not a claim that the other original source item is invalid.

Both AcceptCode and FinishCode already invoke this whole-phase check. Execute calls canApply before cloning, task-slot/bitmap changes, prior rewards, stage, revision changes or commit. GrantWeapon also already calls the same check as defense in depth before mutation. No late partial grant rejection was introduced. Non-Item ordering, source reads, original descriptor, ID/generation/quantity/slot, ownership gates, defaults, transactions and persistence schemas are unchanged.

MobileV2 remains the separate generalized source-item adapter. Its task262 capability and actual ItemBindings continue to admit the same alternative clothing-bag configuration. Unknown Item admission is not expanded. Extending ordinary inventory/equipment semantics is deliberately outside this fix.

## Focused verification

The changed service plus12 companion partials compile via source links against stable pre-change Host `410d06d1ded0b08598e095d35ae439920095206868411795fef0b0d2d57a9d9b`:0 warnings/errors. The check invokes only the read-only ordinary phase gate using constructor-free private test objects whose sole required field is a trusted loaded catalog; it does not instantiate a running service, call Execute/GrantWeapon, validate/write a user save or execute gameplay.

A real pinned-resource closure plus one private NEW prize override establishes old precheck acceptance/new precheck rejection. The complete phase includes a preceding Experience action; player serialization is unchanged by both pure checks. Existing original weapon capacity outcomes at0/8cells and34/35/100weight match the old Host. MobileV2.Load retains an allowed262 capability and correct alternative item definition binding. Source scope checks establish precheck-before-stage order and both-phase/GrantWeapon reuse. See component-result.json and scope-proof.json.

The correction is compiled but actual integrated Host build remains parent work. No original Lua/ELF or native AddItem restoration is claimed or executed.

```sh
dotnet build tools/ordinary-task-item-gate/OrdinaryTaskItemGate.csproj -c Release -p:BaselineHostDirectory=/absolute/stable/pre-change/dlls -p:HostResourceDirectory=/absolute/host/output
dotnet tools/ordinary-task-item-gate/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll /absolute/source/root /absolute/private/fixture/parent
```

For a thin overlay, pass TaskServiceSourceDirectory pointing to the unchanged source tree and EditedServiceFile pointing to the overlay's StarterStoryService.cs. Only the ten explicitly manifested originals and four configuration inputs are copied into each private2MB fixture, not a repository or build tree. Generated bin/obj/fixtures are not publication inputs.
