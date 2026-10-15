# Original tong-feast dependency construction

Fixed GS revision: 5988037fa7f800370581c30c23d3b12a37655a9c.

The user-supplied bitlib.lua and tf_define.lua match original Git blobs
`d689cebbd73bf04e2500c36498016023dc991245` and
`60344914e87becc1eba95d21c243140143dd8736`. Their mixed legacy text bytes must
not be normalized through Unicode. date.lua and tf_head.lua also match their
original blobs; PINS.json gives all byte lengths, SHA256 and Git identities.

Production API: `VerifiedTongFeastDependencyEntries.Read(directory, exactPath)`;
directory is `ModernLua/data/player-events/tong-feast-leaves`. Compose this finite
reader before the existing equip-shop and common construction readers. Unknown
paths reject and original byte length/SHA256 are checked before use.

The actual tf_head root performs Include(date), Include(sdb), Include(tf_define),
Import(globalfunctions), Import(task_access_code_def). date includes tag then
bitlib, creates its Date/metatable tables, and installs its original metatable.
Existing class/tag/sdb compatibility is reused. bitlib declares arithmetic/task
helpers and its fallback gf_Warning; tf_define declares original constants/tables.
No additional native API registration or placeholder is needed for construction.

The Lua 5.5.1 harness uses exactly one finite Lua4 adaptation after hash validation:
`for k, v in tTong do` becomes `for k, v in pairs(tTong) do`, one occurrence in
tf_head. Original resource bytes are unchanged; the other three files are returned
byte-for-byte. No dependency, function or business body is removed.

Driver 98933 naturally exited 0; Debug build 0 warnings/0 errors; native build
-Wall -Wextra -Werror. All 12 focused checks passed: actual tf_head closure and
Include/Import sequence, captured original tf_PlayerLogout/three other handlers,
bitlib arithmetic function references, Date metatable construction, cached root
identity, unknown-root rejection, and retired VM rejection.

This verifies construction and retained function references only. No logout,
feast, task mutation, relay, native GS execution or PC50 dispatch was invoked.
The complete logout target and execution are separate integration work.

The existing `.gitattributes` rule
`/server-business/ModernLua/data/player-events/** -text` covers all four resources.
No attribute changes are necessary. This additive reader leaves the published
6cc37f7a globaldatasync dependency reader untouched.
