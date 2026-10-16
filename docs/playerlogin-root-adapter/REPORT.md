# Fixed playerloginin Lua4 adaptation

Original GS revision 5988037fa7f800370581c30c23d3b12a37655a9c,
`script/global/playerloginin.lua`, blob cc4214d6c746588652b578076abc72bde0f8215d,
53725 bytes, SHA256 332a18129b05a61ce8537882cddefffc6cb1d8341c29a6c99a98ac8ccb967349.

`VerifiedPlayerLoginRootEntry.Adapt(byte[] original)` checks length/SHA256 before
Latin1 byte-preserving substitution. It is intended for the aggregate catalog to
call for this root only. The resource itself stays unmodified.

Two precisely counted source sites need semantic adaptation despite the original
file passing the Lua5 parser:

1. Line311 iterates the literal table tTongCityTitle using Lua4 `for index, value
in tTongCityTitle do`. Lua5 expects an iterator function, so the exact site becomes
`for index, value in pairs(tTongCityTitle) do`. This uses the already recovered
fixed table-loop policy in VerifiedGlobalFunctionsEntry.Read and
VerifiedEquipShopEntries.Read. The table has only normal literal numeric entries;
no iteration metamethod is introduced.
2. Line956 GLB_BW_Return_Tb(...) uses Lua4 implicit arg.n and arg[i]. Add a local
`arg = table.pack(...)` immediately after that exact declaration, preserving the
original loop and return body. This is the same existing implicit-arg adaptation
used in VerifiedGlobalFunctionsEntry and VerifiedEquipShopEntries (totable/class).
The explicit n retains the actual vararg count, including trailing nils; the
original tinsert behavior is not replaced or corrected.

Each source substring must occur exactly once. There is no regex/global percent
or escape transformation. Date format strings, quoted script paths, comments,
Include/Import and all handlers remain intact. No native API is added.

Static validation used the existing Lua5.5.1 library's luaL_loadbufferx only,
without running the chunk or old GS. Derived bytes:53760; SHA256
88eab4c8f0ff8030bb251846f739dcee429880787b49ab9d4c1f07958a806756.
The derived full root parses; Include/Import lines match original. This does not
verify C# compilation or aggregate construction; those belong to the paired
playerlogin target fixture. It does not claim login handler execution.
