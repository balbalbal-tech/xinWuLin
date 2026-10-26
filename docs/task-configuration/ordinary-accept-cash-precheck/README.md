# Ordinary Accept cash overflow precheck

One production file: `StarterStoryService.cs`, AcceptCode only. Depends on the frozen chain-precheck packet (whole-file preimage `bfc5e6b35eef1ca444e01f1b09adcad036c6a20260bf9ca166e493162fd43f7e`), which itself depends on the original Item gate. Apply in that order; this is not a replacement for either prior packet.

## Concrete mismatch
Actual frozen Host `410d06d1ded0b08598e095d35ae439920095206868411795fef0b0d2d57a9d9b` accepts a NEW task261 main-cell7 override `241&245` with actor cash long.MaxValue-49. Original prize245 is Money50. ApplySourceActions would execute checked(long+int), so the proposed transaction cannot succeed. Old FinishCode already prechecks finish cash, but AcceptCode did not precheck accept cash. The reproduction calls only private read-only AcceptCode, never the grant.

## Fix and scope
After existing ordinary accept prerequisite/counter guards and before item capacity admission, project only Cash actions into a local Int64 in original action-list order. Use the same `checked(projectedCash + action.Amount)` arithmetic as execution; overflow returns existing `starter_cash_overflow`. No player/actor mutation occurs. Money is currently restricted by CompileAmount/Positive to integer 1..int.MaxValue; zero and negatives are not silently ignored or newly admitted. Ordered looping also avoids relying on an aggregate assumption. No original cells, item capability, Finish code, persistence, reward execution, or MobileV2 code changes.

## Focused results
Build: 0 warnings, 0 errors. Actual old Host private precheck is compared against the candidate source-linked service, not a manual old model. Money50 cases: cash0 and max-50 remain allowed; max-49 and max now fail early. A legal NEW override gives two distinct Money actions243 and245: max-50 fails on the second addition, max-100 succeeds. Repeating the same reference is not used because the existing parser rejects duplicate references. Original accept with only Tv remains allowed even at max cash. MobileV2 remains independent: cash0 allowed; max returns its unchanged mobile_task_v2_reward_domain. Actor/player snapshots stay unchanged; no Accept/Execute/grant/save invoked.

## Rerun
```sh
dotnet build tools/ordinary-task-accept-cash/OrdinaryTaskAcceptCash.csproj -c Release \
  -p:BaselineHostDirectory=/absolute/frozen-host-dependencies \
  -p:HostResourceDirectory=/absolute/host-resources \
  -p:TaskServiceSourceDirectory=/absolute/source/server-business/Online/StarterStory \
  -p:EditedServiceFile=/absolute/candidate/StarterStoryService.cs
dotnet tools/ordinary-task-accept-cash/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll /absolute/source /absolute/private-fixtures
```
The checker compiles service partials against fixed dependencies with HintPath precedence, no shadow catalog. Baseline predates the two independent gates; tested task261 has no Item/chain dependence. Whole-file inverse proof preserves both prior changes. Parent integrated Host validation is still required. The explicit six-file manifest excludes bin/obj, private fixtures and dependencies.
