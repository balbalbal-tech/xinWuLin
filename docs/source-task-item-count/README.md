# Source Item condition: availability is not consumption

## Delivered

Pure, disabled `GsTaskItemAvailability.CountDefault` evaluates explicit native-record projections. It is NOT wired into task admission, ordinary/mobile evaluators, AST proof capture, saves or replay. Original893 Item condition rows stay unsupported. No game or original executable ran. Actual Host Release build0 warnings/errors;58 focused pure checks passed.

## Count contract

GetItemCount registration375→0xe3e554 is byte-verified. It requires three arguments and valid player lookup, otherwise pushes nil. It converts query keys to signed32 and passes fixed location2 plus optional filter(default0) to0x766042. Source check_item uses only three arguments; the pure helper intentionally implements that default-filter form only.

Pinned original item_define.lua ITEM_POSITION names0=hand,1=equipped,2=item room/道具栏,3=repository,4=quick item. Core count matches record location exactly; therefore equipped, hand, repository, quick slots and other locations are excluded. This closes the earlier unnamed-discriminator evidence; it does not prove how the NEW host bag/equipment representation projects into native records.

Core0x766042 iterates the container chain, resolves each item index, skips null lookup, compares exact keys from getters0x74cf50/0x74cf86/0x74cfbe. These read unsigned8 item+0x62c, unsigned8+0x62d, unsigned16+0x62e. Raw query values are compared against those zero-extended values, not truncated into them; no genre alias normalization and no wildcard -1. Genre0 adds one per matching instance, regardless of stack field. Other genres add signed16 item+0x96. Negative signed fields are retained in the pure projection rather than silently clamped. Nonzero optional native filter tests signed16 field+0x74; no optional-filter adapter is exposed.

The helper requires traversalComplete=true from a trusted future provider, but that boolean is not proof of authority. It reports unknown for incomplete traversal, invalid/duplicate record IDs, or NEW defensive4096-record budget. There are no callbacks or mutations. Complete explicit empty traversal counts zero. Count/status and Meets(required) remain unknown when no count is available. Required quantity comparison is exact; admission rules must separately constrain supported requirements. The helper's validity checks are NEW fail-closed restrictions, not recovered native validation.

## Read-only phase versus destructive finish

check_item at gtask_head1459–1469 only compares GetItemCount>=quantity. FinishGTask in gtask_data343–385 first calls IsTaskCanOver (ordinary conditions, trigger completion, reward-room check), THEN separately calls del_item_confirm on source finish expression data[10], THEN removes active task and gives rewards.

**Consumption does not reuse the read-only expression's visited branches.** del_item_confirm replaces condition IDs with check_del_item and evaluates another original-Lua boolean expression. check_del_item invokes DelItem for Item, deducts experience for Exp, and otherwise returns1. Thus `nonItem | Item` may pass availability via Item after a false nonItem check, yet its deletion expression immediately succeeds at nonItem and never deletes Item. Conversely sequential Item deletions can precede a later failure. Equal-precedence left-associated AND/OR follows already-pinned native Lua4 semantics, not conventional precedence.

Force removal is different again: del_item_force replaces both & and | by semicolons and invokes force_del_item; it calls check then BigDelItem for Item, returns1/2, and is used by cancellation/skip routes. It is not ordinary Boolean short-circuit availability and is not implemented here.

## DelItem boundary

Registration378→0xe3e96b uses the same fixed location2; negative quantity returns nil; four source arguments default optional filter0. Core0x76a31e scans availability before mutation and branches out at0x76a4bc if insufficient. Do not claim default insufficient quantity necessarily partially deletes. However downstream mutation/notification helpers, ordering, callback failures, zero quantity behavior, persistence/rollback and cross-condition transaction atomicity remain unclosed.

Delete core allows -1 wildcard key components unlike exact count. Its nonzero-filter availability rejects field+0x74 below filter, while mutation rejects above filter (0x76a46f vs0x76a5e9). Neither wildcard nor nonzero-filter deletion is admitted. The pure helper never invokes deletion, even during repeated availability/proof visits.

## Before integration

Prove complete source-identity-bound native location/stack projection from host inventory and ownership/receipt state; preserve unknowns for legacy or unsupported item families. Keep canonical source key admission independent of countability. Define a separate immutable consumption plan with source deletion-expression semantics, quantity/instance proofs, transactional mutation and cold replay receipts. Do not run source destructive callbacks in AST evaluations or proof capture, and do not consume twice. Until then both read-only condition admission and destructive finish remain disabled; zero task activation and no shipping binding changes.

Run focused checks: `dotnet run --project tools/source-task-configuration/item-count-check -c Release`.
