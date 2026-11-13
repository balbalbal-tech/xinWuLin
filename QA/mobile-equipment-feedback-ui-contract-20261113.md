# Equipment feedback UI contract

Test/QA only. Four actual UI wrapper groups (19 assertions) now cover dispatch owner/panel admission, pending-feedback survival through actual revision Render, one-shot notice before rebuild, and reset/reopen/late old-panel close behavior.

Whole UI and feedback source bytes are fixed to 0a72 production. The Godot, equipment-state, empty-layout SourcePrefab, notice and related collaborators are explicit doubles. This is distinct from the pre-existing 19 protocol-state tests; those were not rerun. Wrong-owner Observe retains its existing fail-closed Reset contract.

Preserved failure: first compilation emitted three missing-field CS0103 errors and ran zero UI checks. The successor adds one bool declaration to the double, matching its real partial-class declaration. Production and assertions were unchanged. Successor csc and managed stages exited 0, with four groups passing.

Public raw managed logs/result are exact. Receipts, terminals and prior diagnostics use explicit public-token projections and original hashes. prepare.py writes reproduction inputs and command data only.

No native/resource/item-rendering/request/packet/server/Auth/Store behavior or full Client build is claimed. No production file changes.
