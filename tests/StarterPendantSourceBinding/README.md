# Original starter-pendant source binding and slot4 preconditions

Parents:9023825a636c3b7d340c720b40438c19c8fb3151 and NPC source audit
56c77cb8df9d788286ae89a1df5572548533b814. The latter's full reward-chain evidence
is in docs/qa/task-pendant266-source/source-contract.json. No Store, profile,
protocol, UI registration, item issuance or existing save is changed here.

StarterPendantSourceBinding verifies exact pinned bytes for ring.txt,
gtask_prize.txt and original equip_shop.lua. It joins prize254 at physical185
(Item tuple0,102,45,1,1,-1,-1,-1,-1,-1,-1) to ring physical61, genre0/detail102/
particular45, name新手玉佩 and original slot query102→4. The same-named physical22
row is particular101 and is not the rewarded item. File and raw-row hashes are
both bound. All30 original cells remain immutable; empty qualification fields,
minimum level1, trade/discard raw0 and absent base statistics are preserved.
No suffix parameters5–11, trade behavior, extra combat effects or engine instance
layout are guessed. Quantity1 is established by the separate NPC prize audit.

ProposeCandidateEquip is explicitly a candidate-model precondition, not an
ownership attestation. It needs an existing slot4 instance in an immutable
candidate state and checks actor level, owner/revision/generation/source/expected
target before invoking the existing location planner. Full-bag slot4 exchange
preserves the complete instance set and leaves weapon slot2 untouched. A future
trusted Store adapter must first prove the instance's complete reward origin;
this class cannot create one or establish task completion.

In particular,266/267 require preceding264/265, the complete254 item+246 Exp20
reward, and action241 interpreted as AddTaskVariable3359(+1). Original NPC/script
routing is not yet fully admitted. Never use this evidence to issue a pendant
freely, skip a task, substitute it for1269, or claim equipped live gameplay.

Verification:23 actual-source and candidate-plan checks pass in3.26seconds,
exit0, unchanged120/1024/768 guard, peak group314212KiB/process164912KiB.
Checks include same-name/wrong-identity distinction, exact source/slot join,
corrupt/truncated pinned inputs, full-bag atomic exchange, unchanged weapon,
wrong owner/revision/generation/target/level and occupied-bag unequip rejection.
No Host, Godot, Store, arbitrary grant or live instance fixture is used. Run:

dotnet run --project tests/StarterPendantSourceBinding/Test.csproj -- <repository>
