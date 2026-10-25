# Server-owned accept-only Item availability opt-in

This closes the guarded integration requirements recorded in source-task-item-history-boundary. `acceptItemAvailabilityEnabled` is a trusted source binding, default false. **Shipping bindings are unchanged; no current task activation.** Only the mobile task-only inventory domain is supported. Ordinary/legacy or mixed inventories and all finish Item references remain rejected. A client or save cannot enable the feature. Opted-in catalogs require fresh matching world/source identities; there is no migration or zero filling.

## Source and admitted vocabulary

The existing native default-filter availability helper remains authoritative: room2 bag only, equipped room1 excluded, exact unsigned8/8/16 stored tuple, genre0 instance counts and other genres signed16 stack quantities. Unknown projection/history is an error, never zero. Compiler requires an admitted exact source grant key and quantity1..32767; source display-name cell is ignored, extra executable fields rejected. This is READ-ONLY check_item behavior, not check_del_item or del_item_confirm. Finish Item is rejected across the entire referenced vocabulary, including unevaluated OR branches. No bitmap, NPC, action or task eligibility gates are dropped.

There are893 source Item rows, but none use either currently admitted tuple0/0/10015 or2/96/1. Default and copied opted-in catalogs both admit only tasks261/262/263. Thus generic plumbing does not claim support for all893 rows or any additional task.

## Authority, proof and replay

`MobileTaskItemAvailabilityPolicy.Current` verifies the exact player reference in the supplied state and invokes full MobileTaskFlowPolicy validation at the live callsite. It then compares the historical count with the complete current task-only inventory adapter. No caller-trust boolean, saved authority token or partial inventory list authorizes availability.

The actual cold replay loop invokes `FromValidatedPrefix` only with its incrementally source/action-validated grant prefix and strictly earlier location events, at receipt.PlayerRevision-1, before applying this receipt's grants. This does not call Current or recursively invoke world validation. The helper rejects future events and uses the same native count projection. Final actual inventory equality remains required.

Version1 immutable availability records bind task/condition, owner/generation/revision, catalog/item/task/definition identities, exact tuple, required/available counts and a digest of ordered complete grant/location records. Shared AST evaluation captures only visited successful Item leaves, before slot/bitmap/reward mutation, and replay requires exact ordered proof equality. Availability visitation never performs deletion. New-state projection uses the validated new state, not a stale old-state authority reference.

The optional receipt field is null and omitted under the disabled catalog; enabled catalogs require an explicit proof list, including empty lists. Only true catalogs append the new capability identity policy. Existing disabled canonical identities and old serialized receipt bytes remain identical. Full world validation per visited Item leaf is intentionally conservative (at most32 references); no broad-opt-in performance claim is made.

## Verification and limits

Actual Host Release compilation:0 warnings/errors.35 focused pure/config/serialization checks passed. These include off/finish denial, expression short-circuiting, versioned proof source/revision binding, future grant/location rejection, historical bag versus later equipped count, and optional JSON round trips. Synthetic private catalog/grant fixtures test pure contracts only; they do not claim original task/action eligibility. An independent static review found no concrete safety blocker and identified the repeated-validation cost noted above.

Default catalog and old receipt output is byte-identical to the independently compiled parent source HEAD22547a4723507d2fad80d38154709bccb9d640e0 baseline: SHA256597ae347ae240f7675e9bbbc5f3f6589643a66be585e3d5a22edb0132bed28e7. No game/server/original-binary execution or full task replay/regression was performed. Positive live/replay behavior is compile/static-reviewed, not gameplay-tested.

To run focused checks, build tools/source-task-configuration/item-accept-optin-check in Release. Supply four arguments: original StarterStory/Resources directory; a temporary copy of that directory whose trusted runtime binding alone has acceptItemAvailabilityEnabled=true; this check's legacy-baseline.txt; and a temporary output filename. Keep shipping resources unchanged. The Host SourceItems resources must be available beside the check executable. See verification.json for exact identities/results.
