# Source task database/create producer boundary

Read-only static continuation of source-task-snapshot-contract. No task gate, save, initializer or runtime code changes; no original GS execution. Exact ELF function hashes are pinned in native-load-callers.json, disassembly in native-load-callers.txt. Labels in message-record-boundary.json come from exact referenced string bytes, not guessed function names.

## One upstream step completed

All three observed direct callers of0x673f24 supply an already-populated incoming record:

- Gateway handler0x47f5b0 (diagnostic `GatewayLargePackProcess`) accepts leading message byte0x0b. Dispatcher0x47f55a routes byte values<=0x1e to it. It checks received length against record size at packet+0x69 plus header0x6d; legacy alternative reads packet+0x4d and uses header0x55. It then requires candidate record's first signed32 field to equal that size. The chosen pointer is passed as argument4 at0x47f9eb. Argument3=0 is an observed constant, NOT proven fresh-character status.
- TransferLargePackProcess0x46d802 and ChangeGroupLargePackProcess0x46e1d0 supply unwrapped transfer payload+0x5a. Length at+0x52 is checked against record's first signed32 length. Calls0x46dba3/0x46e92f pass argument3=1. This flag is not interpreted as old/new character.
- The gateway path additionally checks the record's base-section offset at+0x0a plus0x1aa against its recorded size. These are observed native conditions, not a complete safe wire format. Do not construct a production parser from these partial checks.

Previously proven downstream chain remains external record→memcpy to player+0x47120→pointer+0x87120→LoadDBPlayerInfo stage3→task reset/restore. These callers move supplied values; none establishes initial completion words3008–3047 or active-slot values2968–3007 for a fresh character.

## Explicit stop boundary

The exact missing input is the matching gateway/database service's role-create/save-record builder and its authoritative default task record/template, followed by complete post-load/login setter coverage. The pinned GS root listing contains SO2GameSvrD, not a gateway/database service executable. This establishes absence from that inspected root inventory, not from every possible repository or nested archive. No complete original snapshot is available. This branch stops rather than converting omitted record words or sparse host saves to zero.

The complete script subtree metadata scan (9864 entries, not truncated) supplies filename candidates only. Previously inspected global/newplayerhelp.lua is rescue/reward code, not a create initializer. New-player event/card names and birthday events are not initialization evidence; no broad negative claim about all Lua contents is made.

## Next bounded task capability

Highest coverage candidate is source Item condition:893 condition rows. Pinned gtask_head.lua lines1459–1469 converts three source item-key arguments and quantity, then returns1 iff `GetItemCount(genre,detail,particular) >= quantity`, otherwise nil. The name parameter does not participate in the count. This is a non-mutating prerequisite check, not item consumption. Before production integration, trace registered native GetItemCount to establish counted locations, stack quantity, invalid-key behavior and equipped/storage inclusion. Then bind only canonical admitted source-item keys and authoritative inventory receipts, with the same evaluator/proof semantics across AST, ordinary/mobile and cold replay. Do not implement guessed bag-only count or admit new items merely because893 rows exist. Other gates remain intact.

Static validation: exact ELF SHA verified; direct call alignment inspected; all recorded functions bounded by FDE ranges. No build needed because this package changes evidence only. Runtime admission delta:zero.
