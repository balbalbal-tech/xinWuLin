# Goods loader owner: bounded static follow-up

Original GS commit5988037fa7f800370581c30c23d3b12a37655a9c, same fixed ELF as prior Task336 packages. No GS execution.

The actual relocation at1e896b0 is R_X86_64_GLOB_DAT g_BuySell (symbol2812b40,size40). At4b0bd6 the relocated value is loaded, moved to RDI at4b0bdd, and passed to goods loader6fc4fa at4b0be0. This anchors the loader receiver to an exported object rather than a guessed nearest function name. The previously retained loader stores its item array at receiver+8.

This does not establish the subsequent purchase protocol, row selection, transfer of a goods instance into player inventory, pricing or full equipment eligibility. A separate bounded read of779c3a..779e17 shows its copy at779d31 uses a locally constructed/generated item, not a proven goods-array source; that path cannot close the purchase gap.

All earlier source packages remain unchanged. Evidence is an isolated candidate, not published or runtime-tested.
