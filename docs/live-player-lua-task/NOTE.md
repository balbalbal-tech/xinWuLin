# Current Player read-only GetTask

This NEW, server-only scoped bridge connects a living Host selection to the already constructed fixed Lua module owner. It calls that module's installed GetTask function under an exact temporary PlayerIndex, then restores the module value, stack, budget, callback and active state. It does not execute an arbitrary handler. The pre-existing no-Player construction branch remains intact outside this scope.

The Host retains its gate throughout the synchronous call. Before and after the call, and around every task read, it checks the actual current sender lease, selection object, registry, runtime and Player lifetime. Values come from the existing same-P sparse task bridge, whose callback freshly resolves the authoritative Store actor and character generation. No authorization boolean or cached task dictionary is accepted. The positive index is the actual per-map owned PlayerPoolIndex, explicitly a NEW bounded Host mapping, not proof of the original global 1800-slot pool.

Only signed32 values and keys 0..65535 are supported. An absent fresh-v1 task follows the already persisted initialization policy; unknown legacy initialization is not manufactured into zero. Explicit cross-Player lookup and live SetTask are unsupported. This is not full Player script execution, native task loading, mission/event completion, or a mobile task packet implementation. Original native0x50 has no proven mobile generic task consumer.

The installed GetTask closure must still be the loader's actual finite task API; a replacement Lua binding rejects the query. The provider is borrowed only for this call and is never retained by the VM. A retired selection cannot use a reused physical Player slot to read a successor actor.

Original basis: E3B51D GetTask current/explicit Player selection and signed task read; existing construction adapter preserves the no-Player return. NEW authority and finite key validation are stricter than a complete original pool and are not represented as native-equivalent authentication.

Validation is the small actual TCP fresh-character test in tests/LivePlayerLuaTask, using the full verified equip_shop construction and actual Store override/reopen path. No weekly-clear or other game handler is called. GS equipment detail remains separate from Unity item class and preview slots.

Validation result: driver23021 exited normally with0; native compile emitted no diagnostics, Host Debug had0 warnings/errors,34 actual checks passed. Full current main regression and Windows execution were not performed. The test input tree reuses the previous actual equipment-crossmap Host closure plus published task-authority and current fixed-loader dependencies.
