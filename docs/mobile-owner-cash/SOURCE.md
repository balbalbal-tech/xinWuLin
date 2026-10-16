# Currency denomination follow-through

2026-10-16. This supersedes the earlier report's unresolved unit boundary. Read-only, no production/SDK. Every original below matches its fixed Git blob, recorded in DENOMINATION_PINS.json.

## Closed two-sided copper unit evidence

1. GS script/lib/globalfunctions.lua blob ad7881bad03bc7b8a2d4af627899b694ca70f7f6: gf_Modify, lines333–400, Money branch invokes Earn(nCount) and gf_GetMoneyString(nCount) on the same integer. Lines491–506 decompose it as floor(n/10000) gold, floor(mod(n,10000)/100) silver, mod(n,100) copper. The executable arithmetic, rather than the nearby comment's inconsistent numeric example, establishes units.
2. GS script/global/储物箱.lua blob36fd1c84d95f35c2a367ce9f998ef184b4eea2cb independently couples GetCash>=200 and Pay(200) to a displayed two silver fee;2000 similarly means20silver. Thus the ordinary carried cash balance and payment use the same copper base unit.
3. Mobile MoneyTradingForm.cs blobde0e43bfd575b57470daa4022ea15c1a99cbe3f2, OnOpen, reads Hero.GetCheque(ChequeType.Gold) through MoneyFormat. OnClick_sureBtn constructs actual ChequeInfo type11 with value=gold*10000+silver*100+copper, then submits SendTransactionSync. ChequeInfo is U8 type/U64 amount. This executable reverse conversion proves the mobile ordinary Gold balance is also denominated in copper, despite its enum name.
4. Player/ObjectDef resolve cheque11 to currency1 to signedI64 slot27. MainBagForm reads that exact balance for its retained gold/silver/copper labels. Therefore the safe cross-version numerical projection is one existing Cash unit to one slot27 unit, not division by100 or10000.

## Actual reconstruction owner link

Current combined Host35032 source uses actual Gameplay.Actors[id].Economy.Cash. WantedTurnInService case Earn (176–180) receives the actual original Lua Earn(20000), checks the existing nonnegative nullable owner and overflow, then adds20000 unchanged. WantedLifecycleService450–452 uses the same owner. CityTour applies source Money reward.Amount unchanged to that same field. NpcLearningService Pay subtracts the original callback amount unchanged and Earn/refund adds unchanged. These are explicitly NEW shared-wallet adapters already present, not claims that the mobile server binary shares a GS struct offset.

The owner is part of persisted OnlineState: fresh creation builds and writes the proposal before exposing its actor; existing transactions use the actual shared state/save workflow. Nullable imports remain unknown. This task does not assert each historical save workflow is rollback-atomic or enable any original payment method.

## Smallest implementable proposal

A bounded NEW cross-version ordinary-cash display can now be justified: read the current actual same-lease actor Economy.Cash, require known nonnegative and a chosen documented admitted upper bound, and populate own82 I64 slot27 without scaling. Preserve raw signedI64 schema. Client presentation must use an explicit supported owner/profile domain, not infer knowledge from zero or arbitrary slots; hold the known amount and render quotient/remainder10000/100/1 in existing bag labels. Initial/re-entry-only support is acceptable only if documented and no admitted live writer can change the value without subsequent synchronization; otherwise an actual committed-write→original attribute packet consumer must be paired before claiming a live balance.

Do not populate BindGold28/Diamond29/BindDiamond30/BankGold43 or seven RoleMoneyPage currencies from Cash. No bank ownership, premium balance, exchange rate, new query, spending command, or transaction UI is authorized by this mapping. Original CodeShare/GameTools.cs53–58 is also present and Git-blob verified: copper=money%100, silver=(money-copper)/100%100, gold=money/10000. Its float[] display introduces large-value precision limits; a NEW exact integer formatter should retain quotient/remainder without that precision loss. The current finite zero domain is exact in both.

The present finite mobile runtime admission requires Cash==0, so a first minimal display domain can expose the actual persisted zero as known only after verified supported-owner82. It must not broaden admission to arbitrary economy saves or create sample money. Later nonzero coverage needs an actual authorized producer/admitted owner path, rather than reflection-mutating gameplay for a fixture.
