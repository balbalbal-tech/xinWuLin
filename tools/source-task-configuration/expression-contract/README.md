# GS condition expression contract — static-only recovery

## Result

The native interpreter's AND and OR operators have **equal precedence and left associativity**. Do not import modern Lua, C#, SQL or conventional AND-before-OR precedence. Parentheses group explicitly. Source `1|2&3` binds `(1|2)&3`, not `1|(2&3)`.

## Evidence chain

- Pinned original `gtask_head.lua:1529–1533` replaces `&`/`|` with Lua logical operators, then replaces digit runs with condition-check calls. Parentheses survive unchanged. Source lines1537–1540 evaluate the substituted expression.
- [Official Lua4.0.1 parser source](https://www.lua.org/source/4.0/lparser.c.html) has a precedence table whose final two logical entries are both left/right1. The recursive parser accepts only operators with left priority strictly above its current limit. [Lexer declaration](https://www.lua.org/source/4.0/llex.h.html) identifies token257 as AND and269 as OR. These are reference-source observations, not an assumption that the entire embedded interpreter is unmodified.
- Actual verified GS ELF has the same unique28-byte table at file offset0x117f700, VA0x157f700. Native function0xf8d083 maps token257→operator12 and269→operator13. Native function0xf8d179 uses this table, recurses with the right-priority byte and compares left priority using signed strict-greater branch at0xf8d293. Both logical pairs are1/1, directly establishing left association in this interpreter. Function0xf8d2a3 starts with limit−1.
- Native token-to-string function0xf9d77d subtracts257 and indexes the28-pointer table atVA0x1c1e480. That table contains AND atindex0 and OR atindex12, independently closing the lexical mapping.
- Native simple-expression function0xf8ce69 recognizes `(`, recursively calls expression0xf8d2a3, then requires `)`. Code-generation functions0xf9cc61/0xf9ccdd handle operators12/13 separately using conditional-jump lists, matching the upstream logical code generator's short-circuit structure. Full native-VM equivalence is not claimed.
- `NATIVE_PINS.json` supplies ELF hash, exact bounded function FDE ranges and code hashes; the attached disassembly removes misleading nearest-symbol labels. Only lua_dostring is named from an export; all other names are analytical labels. No ELF or downloaded code was executed.

## Leaf truth boundary

[Lua4.0 logical semantics](https://www.lua.org/manual/4.0/manual.html#4.5.4) treat only nil as false; numeric0 is true. Existing admitted source leaves are a narrower domain: TaskID(mode1), Lv, ExTask, Sex, CheckPlayerRoute(mode1), Equip return1/nil; Tv(mode1/2) returns original comparisons/logical combinations, also true/nil in Lua4.0. Source lines1163–1268,1283–1299,1477–1488 provide these contracts. A pure reconstruction boolean callback may represent those leaves only after successful existing compilation. It must not coerce arbitrary Lua numeric/string values or adopt unknown native callbacks.

Generic Item/Exp destructive finish checks, Killer, Script and arbitrary Lua remain excluded. Both branches of OR must resolve to supported, unique source rows before execution; short-circuit cannot hide an unsupported leaf.

## Coverage and next integration boundary

Static pinned-main inventory has38 expressions containing OR/grouping. Four have individually compilable leaves: task10 `7|8`, task268 `300|301`, task477 `985|986|987`, task915 `909|910|911`. Only task268 falls in the currently initialized bitmap word. This is not task admission: source rows, storage, NPC/profile/action gates and closure remain authoritative.

Keep the original lossless syntax inventory separate. A bounded pure semantic module can use explicit immutable leaf/AND/OR nodes, left fold at each parenthesis depth, exact lexical/reference budgets and ordered short-circuit. Do not activate it in task flows until ordinary/mobile evaluation, historical receipt replay, equipment-proof visitation, source admission and catalog identity all consume the same tree consistently. Missing source cells are not empty true expressions. No production admission changed in this evidence batch.
