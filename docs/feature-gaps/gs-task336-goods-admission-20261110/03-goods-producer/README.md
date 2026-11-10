# Goods-row producer for the Task336 threshold

Independent static-source follow-up. The three earlier Task336 packages are unchanged. No original GS code was executed.

Fixed GS commit 5988037fa7f800370581c30c23d3b12a37655a9c, ELF SHA ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Full bounded loader 6fc4fa..6fcfaf and getter bodies are retained with raw byte hashes, not nearest-symbol name inference.

The file literal at13d6260 is \settings\goods.txt. Its table holder is rbp-50. At6fc886 virtual slot+50 receives row(index+2), column8, default0 and output address rbp-80. At6fcc89 the output is assigned to item-array[index*6e8]+4dc. This is a non-copy, configuration-fed writer after item generation.

The retained goods.txt is original blob52225e042720641e14dd40de241a2caab50650fd / SHA b368949e7c9bbfacaea258cc0ee4f74e9c11e5fe7130548892f29516d4535a56. Column8 (zero-based7) is 师门声望. Physical lines30 and87 are exactly0/5/29 水火棍 and0/8/86 锡杖; both threshold cells have zero bytes. This is goods.txt, not the weapon-template required-level column.

Existing tab-integer-getter evidence identifies KTabFile address-point slot+50 at1c26a00 as f5afd8; the pointer and full bytes were independently reread here. Its one-based indices become zero-based; the raw reader returns -1 for an empty cell, and the getter assigns the supplied default at f5b046 without atoi. Thus, under this successful standard KTabFile goods-loading path, these two goods-row instances receive threshold0. This is a static consequence, not a GS test.

Prior evidence connects comparison74f234 to player Task336, whose original scripts call it 师门威望/师门贡献度. This does not prove shop availability, pricing, a purchase transaction, whether task balances can be negative, all later item mutations, or a universal threshold0 for all instances of either prototype. NEW equipment acquisition must not claim full original admission parity from these two goods rows. Next useful boundary: how the actual buy path selects/copies this goods instance and consumes the requirement, separately from a normal carried-item equip path.
