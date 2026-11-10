# Two audited weapons occur in retained buysell table

Original GS static evidence only, no execution or transactions. Retained settings/buysell.txt matches source-manifest at original commit5988037fa7f800370581c30c23d3b12a37655a9c; raw blob85b2506460c292c902d32d165505a51929683ff5.

The previously frozen full loader reads buysell row(shopIndex+2),column(slotIndex+1),default-1 at6fce3c..6fce53. Positive cells are decremented at6fcf03..6fcf08; they become the zero-based goods-array index consumed by6fd142. Goods physical line30 is data ordinal29 (index28),0/5/29 水火棍. Physical line87 is ordinal86 (index85),0/8/86 锡杖. Thus search exact raw cells29 and86, not prototype IDs29/86 by assumption.

The table contains ordinal29 at shop indices0,11,32,43,46, and ordinal86 at11,26,32,43. Exact physical line/column and zero-based shop/slot are in evidence.json. Under the retained loader/consumer mapping these two goods entries are represented in configured shop lists.

This narrows the earlier unknown membership, but does not prove any current NPC opens those lists, that a player satisfies shop/context checks, pricing/currency sufficiency, actual inventory transfer, or online availability. Neither original transaction nor NEW parity has been tested. Task336 threshold0 remains limited to the successful standard goods-loading instances, not every weapon instance or all admission conditions.
