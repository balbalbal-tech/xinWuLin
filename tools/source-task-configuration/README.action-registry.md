# Closed source action compiler registry

Source preimage: xinWuLin `a594960770f8e20b3ec2750d26ce72e9b6a2f5ee`. Original source remains GS `5988037fa7f800370581c30c23d3b12a37655a9c`.

`StarterStoryActionRules.Compile` now resolves exact ordinal GS type names through a closed handler registry. The same five source names are supported: `Exp`, `Money`, `Tv`, `Stat`, `Item`. This registry is consumed by the real task configuration compiler; it is not a new task-ID-specific path or a reflection/script dispatcher.

The previous switch bodies are retained as bounded handlers:

- Exp/Money: positive amount, no additional executable parameters.
- Tv: only persistence-owned keys 3359/3378, nonnegative amount, existing add-versus-assignment flag handling unchanged.
- Stat: only MainTask_New1B with amount 1.
- Item: the existing source item catalog's ResolveGrantArguments remains mandatory; source arguments and name are preserved. Compiling an item action never grants an item.

Unsupported type names still raise starter_action_kind_unsupported. Row shape, duplicate IDs, expression length, conjunction-only references, maximum 32 actions, reference existence, comment columns and source item error wrapping are unchanged. Unknown types, unproved flags or additional parameter cells are not silently discarded. Original source action dispatch reads type plus columns 3–8; this remains a bounded host interpretation, not arbitrary Lua compatibility.

This change does not touch ApplySourceActions, MobileV2Code, ExecuteMobileV2, proposal mutations, replay checks, durable receipts, reward caps, runtime task allowlists, source contacts or default launch. It is independent of the condition-registry chunk and modifies a different production compilation unit. Keeping handlers in the existing StarterStoryActionRules.cs also avoids adding a new explicit project link requirement.

Validation: actual action compiler compilation passed with zero warnings/errors using a compile-only SourceItemCatalog dependency shape whose methods throw if executed. No compiler invocation, reward simulation, functional regression, listener or GS execution ran. Full Host compilation remains unclaimed. Exact preimage Git blob and final SHA256 are supplied in the handoff manifest.
