# Actual equip_shop construction and shared TabFile binding

The complete original `\script\equip_shop\equip_shop.lua` now loads through the
existing fixed-source dynamic Include/Import loader. It creates root 1 and a
24-module graph, then captures and revalidates its actual `on_weekly_clear` Lua
function. No handler is invoked, and oldSys registration order is not advanced.
The original callback includes gtask_head, whose five real KTabFile objects load
main/condition/prize/dialog/tsdl through the same shared cache owner.

## Source and compatibility boundary

The nine new original Lua inputs are pinned by byte length/SHA-256 in
VerifiedEquipShopEntries; every input was also matched to its original Git blob
at GS 5988037fa7f800370581c30c23d3b12a37655a9c. All bodies and Include/Import calls
are retained. Fixed transformations adapt table iteration, captured upvalues and
implicit arg tables to Lua 5.5.1. Class insertion explicitly preserves arg.n.
The four original gtask_head string escapes at lines 1026/1027/1062/1063 use the
recovered Lua4 default escape branch (remove slash, retain the following byte).
A full scan of these nine files found only these three distinct literal windows.
Legal escapes are unchanged; original resource bytes are never rewritten.

The fixed tag/class construction adapter uses real Lua5 metatables and retained
function references. It handles the observed index/function/arithmetic methods;
unsupported general getglobal/setglobal/gettable/settable/gc methods fail.
SDB's fixed gettable/settable pair maps to index/newindex only in its current
construction domain: existing nonnil fields are its explicit raw-access whitelist.
This is not a claim of general Lua4 tag equivalence or a business execution API.
The original tag test-table assignment and SDB/DataMgr class construction execute.

## TabFile native boundary

E56A21/E56AA0 Load/Unload with no arguments return zero Lua results.
E56B11/E56BC0 Rows/Columns with no argument or no cache entry return numeric zero.
E56C6F GetData with fewer than three arguments or a missing entry returns one empty
string; missing-entry detection precedes row/default/encoding conversion. Numeric
strings in column argument 3 follow the numeric-column branch. Values use the
original 1024-byte output bound (at most 1023 data bytes); raw bytes are preserved.
Argument 5 equal to 1 requires the unbound original encoding conversion and fails;
other values follow the original raw branch. Non-string pointer-invalid domains
are explicitly rejected. Lua5 numeric-string parsing remains the compatibility
layer's responsibility. The callback borrows the real shared cache; VM disposal
does not invent extra script Unload calls or dispose other VMs' cache.

The optional install_tabfile export resides in the existing fixed_module_lua C
unit via a new adjacent include. Existing NoPlayer/ref/Ini/MkTime exports remain.
The current Windows builder compiles that original directory and the automatic
scanner discovers the parameterized export without invoking it. This was a
Python/static compatibility check, not a Windows compilation or runtime test.
Existing Host startup does not require this optional loader or new export.

## Minimal checks

Native gcc -Wall/-Wextra/-Werror passed. Debug build: zero warnings/errors.
The first actual construction stopped at the original unknown escape; that log
is retained locally. After the fixed source conversion, actual full construction
and reference checks passed. Final standalone repository test packaging passed
11 checks, including all five actual cache entries and retired-VM rejection.

Build tests/EquipShopVm/EquipShopVm.csproj and run its DLL with the repository's
server-business/ModernLua/data/player-events directory as the sole argument;
provide the freshly built fixed_module_lua and compatible business_lua libraries.
No full regression matrix, general Fire, task setter or equip-shop business path
was executed. Full oldSys/module initialization remains incomplete.
