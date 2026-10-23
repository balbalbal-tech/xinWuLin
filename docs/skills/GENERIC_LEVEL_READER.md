# Generic source level-data reader

The existing Host-linked OriginalManaBatch now shares one bounded reader for all six original GS GetSkillLevelData categories. ReadCategory accepts a category, requested level and the source maximum level, with no skill-ID switch. Callers must supply already pinned helper/script bytes and the maximum from the master catalogue; this API returns data and never grants cast admission.

The existing Query(helper, script) is a real consumer of the generic iterator. It retains L1, the original 16-query termination bound, exactly one positive cost_mana_point record and the old error conditions. Streaming validation retains early rejection before querying another record. New callers may request at most 64 queries including the terminal record; levels must be within the supplied source maximum and the hard resource budget of 1000.

The original helper is still responsible for Line/Conic/Link evaluation and floor conversion. No cooldown unit conversion, inferred damage, duplicate effect application or original-script rewrite is introduced. The existing Lua VM retains its 2 MiB memory and 100,000 instruction budget per protected run. Only sequential reads of category/index/level and one bounded result message are accepted; no world, actor, file, inventory or gameplay API is added. Includes still resolve only the already pinned skillfunctions.lua.

The accompanying tree-only reference report resolves 2,835 references to 2,420 unique scripts and preserves 19 exact-path misses. None of those 19 has a case-insensitive exact candidate; no alias is guessed. Tree presence does not establish that a script uses the supported helper, has no extra Includes, is executable in this sandbox or that its mechanics are implemented.

This small batch changes one Host-linked source file. It has been statically reviewed, not compiled or executed in this restored environment. No cloud gameplay acceptance was performed. Broader script imports remain on demand rather than copying all assets.
