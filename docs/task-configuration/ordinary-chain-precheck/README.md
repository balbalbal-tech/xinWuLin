# Ordinary task chain precheck

## Production change and ownership
One replacement in `StarterStoryService.AcceptCode`: ordinary tasks after 261 must have their predecessor complete even when compiled Conditions is non-null. The check remains after existing source-condition evaluation and inside the existing non-CityTour branch; MobileV2's early return is unchanged. This aligns ordinary CanAccept/Accept preflight with existing `ValidatePlayer` contiguous-sequence storage checks (`starter_task_progress_order`), before transaction staging or reward mutations. It does not change original source, source-item admission, persisted schema, or MobileV2's configurable task order.

Depends on the ordinary Item gate packet. Required whole-file preimage SHA256: `eb447382e4027ff3ac365d9520c81b5ed9d754131f2af290a05e6557a98220ba`. The prior Item rejection is retained byte-for-byte.

## Reproduction and bounded evidence
The fixed baseline is the actual Host SHA256 `410d06d1ded0b08598e095d35ae439920095206868411795fef0b0d2d57a9d9b`, not a hand-written model. The checker invokes its private read-only AcceptCode and the source-linked candidate equivalent. It never invokes Accept, Execute, grants, service constructors, or save. Fixture players and a private copy of the explicit pinned config files are used.

Three contrasts:
- Original task 262 references condition ID 1. Pinned physical condition row 3 is **ExTask**, compiled as **PreviousTaskComplete**. Its later comment cell mentions Lv but is not the executable type. Without 261 completion both old/new return starter_prerequisite.
- Original legal 261, 262-after-261, 263-after-262 prechecks all remain allowed using their correct NPCs.
- A NEW override clearing task 262's accept condition creates a non-null empty Conditions list. Old ordinary precheck allows it with 261 incomplete, despite the unchanged ordinary persistence validator rejecting the resulting noncontiguous sequence. Candidate rejects early with starter_prerequisite; after 261 completion both allow it. This is a reconstructed ordinary-storage restriction, not a claim that the original engine disallows every custom order.

Wrong-NPC priority remains unchanged. Male 264 and female 265 CityTour first-task cases still reject without 263 and allow after 263. MobileV2 retains its independent NEW ordering: the same empty-condition task 262 precheck remains allowed. Player serialization is unchanged by checking.

## Build and rerun
The small checker source-links the service partials (no catalog shadow), uses explicit HintPath-first baseline assembly resolution, and compiled with 0 warnings/0 errors. `component-result.json` is this component proof; integrated production build remains the parent's responsibility. Baseline predates the independent Item gate, but these accept phases contain no Item grants; the one-replacement inverse proof establishes that this packet preserves the complete Item-gated preimage.

```sh
dotnet build tools/ordinary-task-chain-gate/OrdinaryTaskChainGate.csproj -c Release \
  -p:BaselineHostDirectory=/absolute/frozen-host-dependencies \
  -p:HostResourceDirectory=/absolute/host-resource-directory \
  -p:TaskServiceSourceDirectory=/absolute/source/server-business/Online/StarterStory \
  -p:EditedServiceFile=/absolute/candidate/StarterStoryService.cs
dotnet tools/ordinary-task-chain-gate/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll /absolute/source /absolute/private-fixtures
```

Manifest explicitly lists six deliverables and excludes all bin/obj, fixture copies and dependencies. No user data or deployment was touched.
