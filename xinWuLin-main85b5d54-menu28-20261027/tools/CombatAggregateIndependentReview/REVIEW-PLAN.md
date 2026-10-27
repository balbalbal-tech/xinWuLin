# Independent combined aggregate verification

Own directory only; no mutation of frozen33-file prior review, implementation sources, normal saves, main, or engine port.

## Real filesystem claims required

1. Fresh store has1201 NotAccepted / XP0,1202 NotAccepted/count0, no combat snapshot. No completed-state fixture import.
2. Complete1201 via existing QuestAuthority using the aggregate's leased Quest1201View: Accept, source1201200 page issuance, valid final nonce acknowledgement, Submit. Do not shortcut this setup with a raw Talk proposal. No nonce or capability secrets in outputs.
3. Source13420 activation requires completed1201, current map/epoch/contact and exact source identity. Store's TrustedQuest1202Activation is an internal contract; actual Host capability issuance remains separately required.
4. Use actual disk-backed journal and server-produced target HP transitions, preserving body/quest/XP in one aggregate. XP remains70 while kills advance1202; reaching3 is Ready, not automatic200XP.
5. Store rejection leaves bytes and progress unchanged; post-publication fault exposes Unknown/no success then reopen chooses authoritative paired HP/progress checkpoint.
6. Reopen and restore must retain HP, generation, unique instance/death IDs, cooldown and logical observed time. Do not CreateFresh over persisted combat or silently reset monsters.
7. Portal201/prototype1087 collision, swapped binary/canonical hash domains, forged nonzero-to-zero transitions, duplicate receipt/mutation and foreign/retired leases must be refused.
8. Actual Windows/engine/GPU remain NOT_RUN. Fake geometry must not be mistaken for original native hit validation. Host bridge's real catalog geometry is a separate bounded check.
