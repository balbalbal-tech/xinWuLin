# NEW return from product inventory to crafting

The explicit “view last product” action freezes the currently selected supported recipe (1 or 2) before leaving crafting. That return selection is independent of LastReceipt.RecipeId and of whether the historical product is still owned.

Only the matching accepted Saved inventory read can create a return action. It is scoped to the exact inventory state/context, character/generation, connection object, connection/auth generations and story epoch. Closing, a new inventory context or a different owner retires it. The bag button names the captured recipe and only consumes that one return action.

Explicit return opens the existing crafting view and sends a new StateRequest. Quantity resets to 1. It does not start crafting/rest, cancel a running operation, restore a queue, or reuse the old inventory context to authorize a mutation. Existing F5 remains recipe 1 by default. Existing product Find checks and the historical ownership notice remain unchanged.

NPC and Recovery independently reviewed the five-source change. Joint Client type compilation passed on 2026-11-15 at 18:55:42.912325Z (64.649492 seconds): original tool exit 0, csc exit 0, 1,887 explicit-input/selected-tool pins unchanged, no remaining compiler process, empty stderr, 12 existing CS9258 informational diagnostics and no warnings or errors. This joint graph also included an independently packaged scene-NPC keyboard change; that source is not included here. The compiled Client DLL was not executed. No Host, Store, network or native UI execution. Layout, keyboard focus and complete interactive return flow are not claimed verified.
