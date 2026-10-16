# Two fixed nested Lua4 adapters

Source: GS 5988037fa7f800370581c30c23d3b12a37655a9c. PINS.json records full
original identities, independently matched against the uploaded original folder.
The aggregate owns original resources and must call
VerifiedPlayerLoginNestedSyntax.Adapt(exactPath, original) directly for these two
paths, without applying another table-loop or upvalue transformation.

newbattles/functions.lua: the comparator closure at original line683 captures
nTaskID (two uses) and bAscend (one). Immediately before closure creation the
adapter copies those values into two fresh locals and the closure references only
those copies. Original outer arguments, player-index changes, comparisons and sort
call are unchanged.

gongcheng/gongcheng_function.lua: GCZ_PlaySound and GCZ_PlayMusic each create a
callback that captures one filename. Each callback gets a separate fresh local
snapshot immediately before construction. Copies are local to each invocation,
not shared global state. The two literal-table tCityInfo loops use pairs.

Lua4 percent upvalues capture the value at closure creation; merely deleting the
percent operator would instead capture a mutable outer variable in Lua5. These
fixed snapshots preserve the creation-time value, including reference identity
for reference-valued operands. Captured locals are never reassigned. New names
are collision-checked against the whole original file. Existing original lexical
scope and callback lifetime are preserved. There are no implicit-vararg sites in
these two files and none are added.

All transformations are exact counted substrings behind full length/SHA256
validation, not regex substitutions of source text. No Include, Import or function
is removed; strings/comments/format placeholders are unchanged. No native stub
or behavior implementation is introduced.

Static check extracted the eight actual C# literal Change rules and applied them
with the same expected counts to exact original bytes. Both complete derived
files pass the existing Lua5.5.1 luaL_loadbufferx parser; Include/Import lines
match byte-for-byte. PARSE.json records resulting hashes. No Lua chunk, old GS,
business callback or SDK build was run here. C# compile and actual root preparation
remain the aggregate fixture's responsibility.
