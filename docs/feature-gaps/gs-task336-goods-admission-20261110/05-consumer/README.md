# Goods-array Task336 requirement consumer

Independent static follow-up; original GS was not executed. Full FDE-bounded caller668140..6681d8 and consumer6fd142..6fd8eb retain raw-range hashes. This package does not alter earlier Task336 or goods-loader packages.

Caller6681c2 loads the same relocation1e896b0 (g_BuySell), and6681cc passes it to6fd142. That consumer saves its receiver at rbp-68. It checks two indices against receiver+1c/+18 at6fd23f..6fd2ae, reads an integer index from the receiver's two-dimensional pointer table, rejects negative or >=receiver+20 at6fd2d2..6fd313, then stores the selected goods index at rbp-34.

At6fd477..6fd498 it resolves receiver+8 + goodsIndex*6e8 and passes that item directly as the first argument to74f234; second argument is the object already resolved into rbp-48. The earlier independently closed helper compares item+4dc against that object's Task336 value. A false result returns0 at6fd4a6..6fd4ab. Thus the goods-array threshold is consumed by an actual server-side gate, not merely loaded from a table. Prior source records establish the two audited goods rows' threshold0 under successful standard loading.

Limits: not all preceding/following checks are identified; this is not a complete purchase transaction, price/quantity/accounting model, availability proof for either row, proof of nonnegative Task336, or proof of transfer to player inventory. The actual index-table contents selecting those two rows remain untraced here. It also does not establish ordinary carried-item equip parity with NEW. No names are inferred from nearest exported symbols.
