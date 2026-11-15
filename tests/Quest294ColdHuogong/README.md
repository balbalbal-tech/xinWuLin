# Explicit cold Huogong read entry

Only `BusinessMain.Quest294NpcFacing.cs` changes production behavior. After local quest state has retired (for example reconnect), an explicit interaction with the exact server-advertised, interactive Huogong instance can continue through the existing guards and issue Read294. Cold Xuanming still follows the earlier293 path. Quest295 still requires the explicit entry from a confirmed294 page. No automatic query, acceptance, submission, retry, new authority or NPC identity is introduced.

All existing owner/authentication, contact, exact source identity, map/native readiness, movement, session, epoch, connection, navigation and callback checks remain byte-identical after the changed initial selector. State replies retain their actual version/request/owner/identity validation; retirement and UI-navigation invalidation are unchanged. This is source inspection, not an executed lifecycle test.

The two check files are the exact executed source bytes. They evaluate real before/after selector prefixes with Shared DTOs and explicit outer selected-owner, key constants and cleanup facades. Their return means eligibility for the remaining guards, NOT a sent request or an accepted World. No BusinessMain, UI lifecycle, Host, Store or network was executed.

A complete Client C# type graph also compiled this exact production source alongside the separate Growth13 work and its Shared output. That is combination type-compatibility evidence, not proof of either feature at runtime. Growth changes and DLLs are not included in this package. Embedded resource packaging, native rendering, real reconnect/close/switch-character interactions and end-to-end gameplay remain untested.

**The independent four-NPC Shaolin envelope budget blocker remains: do not enable294/295 until it is separately repaired. This change does not bypass or include that held repair.**
