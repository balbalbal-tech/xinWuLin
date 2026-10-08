# Storage reward and headgear source contract
Prepared 2026-10-08. Read-only source investigation; no candidate changes, original GS execution, NPC16 parsing, stopped Lua4 work, worlddb authority substitution, private save reads, GitHub writes or Library writes.

## Result
Task279 reward7003 is still unresolved. The actual task281 headgear-bag use script and all four output equipment rows are recovered and verified. The bag should remain unopened in the current validation package until body admission and equipment/AddItem semantics are deliberately completed.

All source references use balbalbal-tech/gs commit5988037fa7f800370581c30c23d3b12a37655a9c. See manifest.json for Git blobs, SHA256 and direct URLs, contract.json for exact rows and source line numbers, raw/ for original bytes and text/ for GB18030-decoded inspection copies.

## 279 and storage: verified evidence
- gtask_main.txt task279 retains completion condition295 and prize expression250&7003. Existing route contract establishes five rabbit tails consumed and prize250 adds300EXP.
- gtask_prize.txt Git blob23bd21384101d72f3188f962513c6c18adbe61be has no Prize_ID7003 row. This was checked against the complete verified table, not only an extracted range.
- gtask_data.lua:49–53 and gtask_head.lua:706–709 compile prize expressions with tGtPrize:get_sub into data[5].
- gtask_head.lua:415–427 DoPrize calls data[5] and only contains an unrelated task74 special treatment.
- gtask_head.lua:1923–1938 resolves every prize ID through TABLE_GT_PRIZE.selectRowNum, gets its type and arguments and dispatches tPrizeType. There is no special7003 case. The mapper at1942–1946 rewrites all numeric IDs to this same dispatch.
- ktabfile.lua:72–84 returns0 for a missing row; getCell at46–48 delegates to native TabFile_GetData. Unknown native row0 behavior is not proof of a successful reward. Do not claim runtime failure or nil semantics beyond what the source directly establishes.
- All15 paths under script/task/global_task were fetched. Fourteen are original-byte hash verified; gtask_event.lua was returned with lossy non-ASCII text and could not be reconstituted to its Git blob. It is explicitly unverified in manifest.json and excluded from the verified negative finding. Verified gtask_head/data/spcl_task and remaining directory members show no literal7003, OpenBox, or805 special resolution. globalfunctions/define and selected item helper files were also inspected.
- This is a bounded absence audit of the table and named dispatch path, NOT an all-repository/all-native-runtime absence proof. No exhaustive imported-library or native-engine audit was performed.

## Legacy storage cannot close7003
The previously recovered global/路人_物品保管人.lua has now been independently hash-checked and copied here.
- Lines16–34: task805==0 requires level10 and starts separate collection dialog;805==1 checks its tails; other values call OpenBox(), EnableBoxLock(1), then set revival position to current map.
- yes_box sets805=1; check_box requires10 rabbit tails, deletes10, sets805=2.
- This contradicts task279's five-tail reward chain. It is no evidence that prize7003 sets805=2.
- Intro dialogue mentions20两 to set a box password,2两 for taking items out, and automatic locking on departure. The script does not implement these prices or item transfers. Currency unit conversion, when/what is charged, capacity, stack rules, native slot layout, lock authentication, deposit/withdraw restrictions and transfer failures are NOT established.
- OpenBox and EnableBoxLock remain native boundaries. No storage slots or native transfers are reconstructed by this research.

## 281 bag: verified source chain
settings/item/other.txt line5598: (2,96,79)新手头饰包; weight0, max stack9999, level1; trading flag0, dropping flag1; right-click opens one corresponding-body headgear; exact script path script/item/xinshoutuoshibao.lua.
Script blob bd7d08e8a46b743ea71a28bbb36fd863564f893e:
- OnUse(index) obtains GetBody().
- Body1→2, Body2→20, Body3→38, Body4→56; nID3 starts0 and there is no explicit invalid-body guard.
- Only when DelItemByIndex(index,1)==1 does it call GetItemName(0,103,nID3), then AddItem(0,103,nID3,1,1,2,12,-1,-1,-1,-1), then announce the item.
- The AddItem call contains ELEVEN arguments.12 is argument7, not a twelfth argument or proven duration/upgrade level.
- Arguments1–4 identify item and quantity. globalfunctions.lua:1948–1956 names argument5 nStatus, default1 with comment已鉴定. It can encode expiration in nStatus for the helper, but this script simply passes1.
- Meanings of equipment arguments6–11 (2,12,-1,-1,-1,-1) are not established. gf_AddEffectScroll's similarly positioned arguments describe a DIFFERENT item category; do not transfer those semantics to caps.
- Script does not explicitly check available bag space/weight, AddItem return status, level/sex/sect before deletion, or roll back on addition failure. Literal execution could therefore have destructive failure behavior; a reconstruction should deliberately reject unsupported bodies/insufficient capacity and use an atomic replacement. Such protection is NEW behavior, not a claim of original atomicity.
- No auto-equip operation exists in this script.

## Exact equipment rows
cap.txt original blob1921fb4c1e72ff2c5547baa30a69057840f4518c:
- Line3 Body1: (0,103,2)风雨巾; sex1/body1; display标准男头部002; icons man1_cap_002a1.spr/a0.spr.
- Line21 Body2: (0,103,20)黑锦头带; sex1/body2; display魁梧男头部001; icons man2_cap_006a1.spr/a0.spr.
- Line39 Body3: (0,103,38)彩木发簪; sex2/body3; display性感女头部019; icons fm1_cap_002a1.spr/a0.spr.
- Line57 Body4: (0,103,56)彩纹木簪; sex2/body4; display娇小女头部005; icons fm2_cap_002a1.spr/a0.spr.
All require level8; weight5, durability25, defense外12/内4; no sect restriction; repair flag0, trade flag0, drop flag0. Exact complete metadata including icon paths is in contract.json. These are base table values, not proof that the extra AddItem arguments add nothing.
No asset binaries were fetched. Next rendering dependencies are the four named display-type mappings to original character parts and the eight icons. The present creation policy's maleAppearance1011 and femaleAppearance10212 do not establish native GetBody. Female policy explicitly says no GS Body inference. Do not choose Body solely by gender; two bodies exist per sex.

## Finite NEW storage policy proposal (not implemented)
Purpose: make task279's promised storage usable without pretending reward7003 was recovered.
1. Separate policyId/newStorageVersion and an explicit provenance record: NEW reconstruction storage entitlement based on authenticated committed task279 completion. Do not synthesize prize7003 or native task805.
2. New completions add the entitlement atomically with existing five-tail consumption,300EXP and quest receipt. Existing completed279 characters obtain it through one versioned migration checked against their real committed completion history. Never replay279, consume more tails, addEXP again or reset tasks.
3. One character-owned box of24 stack slots; existing per-item max-stack limits remain.24 is a NEW choice, not source capacity. No account-wide sharing, money storage, paid expansions, passwords, lock fees or revival-point mutation in this slice.
4. Opening/using requires authenticated ownership, alive/non-combat actor, same-town nearby validated keeper contact and current revisions. Contact range uses the project's existing server authority. Leaving range/map, disconnect or actor replacement invalidates the ephemeral access session.
5. Deposit/withdraw exact positive integer quantities of admitted unequipped ordinary inventory items only. Preserve identity, item attributes, quantity and provenance; reject unknown types, equipped items and unsupported special binding/expiration categories. Stable item/slot references and expected revisions stop races.
6. Transfer is a single durable staged state change with idempotent request receipt. Deposit must fit destination stack/slot; withdrawal must satisfy current inventory slot and weight policy. No ground overflow or partial deletion. Failures leave both containers unchanged; retry returns the same receipt.
7. Stored items are excluded from inventory quest counts/crafting inputs until withdrawn. A bag cannot be opened from storage. No direct quest consumption from box. Thus tails in storage do not silently finish279 or later checks.
8. Container schema explicitly distinguishes inventory versus box and verifies conservation through operation receipts. Versioned migration preserves all earlier ordinary growth, hunting, crafting and quest history and any pending timers.
9. Required tests: locked before279; unlock once with correct quest; migrate genuine previously completed279; forged entitlement/history reject; deposit/withdraw conservation; full box/bag and overweight withdrawal; stack boundaries; negative/zero/overflow quantities; wrong owner/contact/revision; concurrent requests/replay/conflicting IDs; injected checkpoint failure; disconnect/reconnect/cold load; stored items excluded from quest/craft; unknown/equipped items rejected.
10. Stop at server-authoritative24-slot safe transfers and minimal keeper UI. Mark policy visibly as reconstruction. Original box capacity/fees/password/security and native7003 remain pending evidence, not silently declared recovered.

## Finite next-stage headgear policy
Keep task281 reward as the actual unopened bag now. Later admit explicit original-body state through independently verified mapping or a documented NEW player choice/migration; implement atomic one-bag-to-one-cap replacement and real equipment inventory. Do not apply unproven AddItem bonus stats. Either recover equipment argument semantics first or clearly label a limited NEW base-cap policy while retaining the exact original source call for comparison. Opening, equipping, stat application and appearance rendering are separate deliverables and require their own failure/reconnect tests.

## Verification
verify_extract.py rechecks pinned original local tables/legacy script by Git blob and extracts contract rows. manifest.json records28 verified original files and one unverified fetched event file. No original Lua was executed. Recovered UTF8/base64 tool output was reversibly re-encoded only when the resulting bytes exactly matched the pinned Git blob. gtask_event.lua is intentionally not treated that way because verification failed.

