# NEW explicit rest → one selected craft

The new button explicitly requests both steps: “休息完成后制作所选配方1件”.
It does not reuse the standalone rest button, read the quantity selector as a
batch, reserve inventory/stamina, grant any permission or use another root.
Only the existing ordinary-root two-recipe and opt-in Rest services are used.

The controller first captures the existing strict CraftingQueueOwner and sends
one existing Rest request. A client timer never completes that rest. The exact
Saved server final receipt must match this RestId and the original revisions+2;
current selected recipe must still have fresh real CanStart. Only then does the
client consume its local intent BEFORE issuing at most one existing craft Start.

Closing, changing selection/role/world, movement/input retirement, rejection,
unknown result, cancellation or a bounded wait retires the unissued follow-up.
The local-stop button does not cancel a rest the server already accepted. Explicit
unknown-request Retry, manual craft, standalone rest and rest cancel all retire
this follow-up instead of resurrecting it. Existing craft requests already sent
retain their ordinary same-request-ID recovery; this feature never creates or
requeues another craft intent or loops rest/crafting automatically.

## Necessary verification
- The actual pure Intent+published Queue and DTO checks compiled/ran successfully:
  no local-clock completion, fresh exact receipt, one-shot consume, wrong ID/rev,
  actual recipe refusal, retired-intent non-resurrection and bounded wait.
- Full client type graph:1607 C# inputs, published C-final with final strict
  creation Attempt plus only this four-source change; official Godot API/generator,
  exact published Shared; compile0.1786 input pins unchanged and process group empty.
  No held Map/NPC/NEW25 sources or their outputs were mixed into this graph.
- No code diagnostics from these four production files; existing CS9258 infos
  remain. This is not a full dependency rebuild or native gameplay acceptance.
- Independent source review checked real owner/view/input gates, exact receipt,
  one-shot consumption, manual overrides and unknown handling; no specific blocker.

No application, Store/Main/Auth/GS, networking, Godot/native input or save-fault
runtime ran. Sidebar layout is native-unverified. Pure tests do not execute the
controller, persistence or real request arrival. Verification scope is kept
explicit in verification.json; no SDK, application binaries or copied graph are
part of this package.
