# Exact prototype lookup in the actual map directory

The original mobile server's prison qualification and spawn-o producer remain unavailable. This independent increment improves the existing executable map-directory search instead of guessing those rules.

Use `实体:原型:4379` or `entity:prototype:4379` in the existing map search. The same inner query (`原型:4379`) is supported by the local entity search helper. Matching is exact against existing catalog PrototypeId, not a substring of a spawn ID or display name. Zero, signs, decimals, exponent notation, non-ASCII digits, overflow and incomplete typed queries produce no matches. Plain names and numeric spawn substring searches retain their existing behavior. Prototype searches include only maps/rows already supplied by the caller's catalog and preserve exact object identities and the existing role filters.

The query is NEW presentation syntax, not an original mobile protocol. No live NPC identity is synthesized. Existing NPC-walk gates still reject monsters, other roles, remote-map rows and copied rows. No travel route, catalog availability or action permission changes, and 518 remains disabled.

Changes are limited to WorldMapCatalog, WorldMapEntitySearch and one existing tooltip. The shared matcher is kept in WorldMapCatalog.cs so existing lightweight source-linked tests need no extra dependency. This linear branch follows 2f85779f4; integration may conflict with independent changes to those three map UI files. No unrelated branches were merged.

Run `tests/WorldMapPrototypeSearch/run.sh` under the existing exclusive lock/guard. It compiles the actual catalog/search files, tests exact/malformed queries and action separation, then executes the existing first-entry route regression. This is not a whole Client or Godot UI test. Older precompiled presentation modules no longer match these edited UI files and must not be claimed as current full-client evidence.

Validation: 52 new query/action-separation checks and 27 existing route checks passed. Both actual-source components build with zero warnings/errors. Original 60s / 2048 MiB aggregate / 1024 MiB process guard under runtime.lock completed in 5.52 seconds, no protection trigger; peak aggregate RSS 315,852 KiB. No engine or Host was started.
