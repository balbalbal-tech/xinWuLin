# Separate original prison rules, not mobile map 518 authority

The pinned source witness retains exact original bytes, SHA-256 and Git blob identities for 13 files. Run `python3 tools/map518-gs-prison-audit/audit.py --output docs/map518-gs-prison-rule-boundaries-20261108/source-report.json` to verify them and the selected claims. This tool does not execute Lua or change runtime map availability.

## Proven source distinctions

- GS `script/task/prison/jail_head.lua` identifies entry **701, 1381, 3137**, exit **200, 1397, 2658**. The map list names 701 大牢 and separately 702 天牢. Neither number establishes equivalence with mobile map 518 or teleport 759.
- Ordinary surrender menus calculate `floor(level^3*PK/6)` and inspect PK/cash. The entry callback actually pays current cash, with a refund if NewWorld fails. Visitor entry pays 10000; bail pays 100000 and restores that payment on failed travel. Bail uses PK*36000 and resets PK restoration. Menu predicates must not be assumed to be repeated by every callback. These are source observations, not safe new server authorization rules or approved charges.
- City-war prisons use maps **730–734**, entry 1381,3137. Rectangle bindings 1801–1805 call Leave_Map and 1806–1810 call Enter_Map on those maps. Trigger IDs are 261/263/264. The exit comparison is strictly `step > 120`; the timer updates the counter and has a different progress comparison. Raw timer row 1109 has fields 0 and 14, whose time units have not been recovered. Some payment/PK helper functions are not necessarily reached by the active menu branch.
- A separate localized `task/prison/牢头.lua` uses prison-time/count functions and exits at **200,1373,2700**, with NewWorld's fourth argument 1. Its entry-map/NPC binding is not established. It must not be assigned to map 702 merely because that map is named 天牢.
- Mobile GAME_OPCODE confirms CMSG_PANEL_PREPARE=241 and CMSG_SIMULATE_REPLY=240, with button messages 228/237 and clear 242. This enum does **not** prove those numbers dispatch to any GS Lua handler. The previous mobile jailer audit remains the evidence for dynamic panel behavior.

## Remaining admission blockers

No matching mobile 241/240 server dispatch, mobile jailer qualification implementation, GS-to-mobile coordinate/map mapping, map 702 NPC binding, or `god_power.ini` travel permission implementation has been established by these files. Source names and similar prison concepts cannot fill those gaps. Original source clauses need their actual call chain and binding before being treated as executable policy.

Map 518 remains disabled. Its existing conservative explicit-contract travel gate is unchanged. No client/server gameplay files, permissions, money, accounts or player saves are modified. No visual acceptance or full-map opening is claimed.

## Validation scope

Exact-byte pin verification, literal coordinates/constants, rectangle/timer bindings, mobile enum ordinal decoding, and negative namespace/authority/hash tests. C# identifiers are case-sensitive and may contain lowercase letters: original enum members include `CMSG_YinQuanQuery`. The first validation incorrectly assumed uppercase-only identifiers; the parser was corrected to accept ordinary identifier syntax, without allowing expressions or explicit assignments. Original guard limits were unchanged.
