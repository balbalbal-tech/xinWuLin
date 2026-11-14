# NEW session-local nine-slot management

Legacy CombatTest skill form now exposes a nine-slot selector, current skill/level labels, and an explicit local detach button. Replacements continue through the existing retained skill → learned level → slot picker; this is not unlearning, a persistent original skill-equipment protocol, nor item shortcut opcode 433. No network request or new casting permission.

`Unbind(slot, expectedEpoch, expectedBinding)` only sets the exact current slot to null. It checks existing owner/book epoch and binding object identity; Bind creates a new object even for an identical skill/level, preventing ABA stale callbacks. It never increments Book.Epoch or touches the learned snapshot, selection, gate samples, cooldowns, pending request, approach, or action record. Detaching during pending does not cancel that request and does not allow another slot to bypass pending. Explicit rebinding remains possible.

UI callbacks require current panel, epoch, picker/button identity, selection and exact displayed binding, and disconnect on refresh/exit. Controls disable during suspended skill sync. The text explicitly says local-only and does not cancel sent operations. Manager refresh hooks into existing HUD refresh. Old GameUi panel/level callback epoch consumers and new keyboard epoch guard are retained.

Base 7027d290. Separate blocked range-HUD insertion/wording is absent. OriginalSkillForm adds only one manager-mount call after existing range controls; existing range controls themselves are already published and unmodified. Source original 30 skill-equipment/33 item-shortcut arrays do not establish equivalence to these NEW nine session slots.

Verification: actual changed SkillBook controlled checks cover exact detach, pending preservation, same-value replacement ABA, old epoch/owner, untouched gate and explicit rebind. Complete changed HUD+new manager compiled against official GodotSharp with explicit outer GameUi/source prefab fixtures. The OriginalSkillForm one-line mount is statically reviewed, not full-form/client compiled. Native layout/input and live server untested; API artifact not executed.

`python qa/combat-local-slot-manager-v1/run.py SDK_ROOT GODOTSHARP_DLL` reuses published combat-skill-record-v1 Global/SharedDtos. Portable runner syntax-checked only; recorded local frozen-input execution summarized in VERIFICATION.json.
