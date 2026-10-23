# Source-only Sale30 item-table join

This is an offline evidence generator, not a Host loader or a shop/item capability. It retains all 24 source stock slots. Do not deduplicate the two 露水 goods references, infer a Unity itemTypeId/uiType, turn a missing price into zero, or enable purchase/use.

## Result

16 slots have one exact candidate tuple in the pinned six GS item tables, all in usable.txt. Eight have no match within those six tables; this is not a claim that the original game lacks those items. There are no ambiguous matches. The missing slots are two 露水 references (1374 and 2605), 无痕水, 女娲精石, 小块金犀, 金犀, 杨门高级战马 and 元帅战马. Two matched goods rows have nonempty annotations: 九转回魂丹 and 窝头; both agree with the item-table names. Other matched names come from the item table, not the blank goods annotation.

The tuple is an explicitly source-only join: goods headers 道具种类/具体类别/详细类别 (columns1–3) against item-table 大类型/副类型/详细类别 (columns2–4). Every result includes row and full-file hashes, physical lines and exact tuple, with a separately named candidateSourceName. Neither a match nor name agreement establishes an original runtime item constructor mapping.

## Native boundary

The previously audited same-binary Sale proof pins unpacked SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Its goods getter calls load columns1,2,3 into stack locals rbp-0x64,-0x68,-0x6c. Retained static disassembly at 0x6fc8e3..0x6fc905 passes those locals in ecx/edx/esi to call target0x77aea6; r8d is literal1 and r9 is the goods-record destination. The callee's full implementation and meaning of its parameters have NOT been established here. No nearest exported objdump symbol is used as a function identity. Column5 is retained source data, not asserted runtime level. This task executes no native binary or Lua.

## Mechanism scope

None of the24 source tuples are members of the current isolated CombatTest legacy22, appearance2 or configured3 capability sets. That is a bounded comparison, not a statement about every possible item subsystem. Most matched rows have timed life/mana/stamina effects or wound effects unlike the current selected immediate-percent potion policy. 九转回魂丹 contains immediate life/mana percent effect names also used by that policy, but its100 values and item identity are not admitted by the existing selection. No effect-name similarity grants use capability; the exported rawEffects remain uninterpreted evidence.

## Reproduce

Run join.py with --item-root pointing to the original six item files, --shop-root containing goods.txt and buysell.txt, --manifest pointing to the already pinned full-source-tables.json, and --output naming a NEW output file. All full-file pins, six-table set, header hashes/columns, row widths and source bounds are checked. The output is atomically linked without overwrite. Failure does not replace existing files. Output remains source-only even if imported into a future display adapter.

Python generation and finite checks were run. No C#, game, transaction, native constructor or actual display consumer was run. Runtime presentation integration must be a separately reviewed increment retaining nullable currency/final price and false CanTransact.

## Row digest convention

Fields named ContentSha256 hash bytes without the row terminator. Fields named WithTerminatorSha256 hash the actual original row including CRLF. The existing SourceFixedShopPreviewCatalog and wire GoodsRowSha256 use the latter convention: future display lookup must compare goodsRowWithTerminatorSha256 together with goodsReference, sourceSlot and the three source columns. A same-tuple different stock row is not interchangeable. Item-table row content hashes remain suitable for the existing GS item origin convention; both forms are retained explicitly. No ambiguous goodsRowSha256 field is exported.

check.py accepts the same three input root/manifest arguments (no output argument) and checks reproduced output equality, 24/16/8 coverage, missing-name nulls, duplicate stock retention, no capability/price invention, both raw row digest conventions, changed-manifest rejection and existing-output byte preservation.
