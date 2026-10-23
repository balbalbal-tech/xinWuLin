# Offline Type1 parameter authoring

This bounded Python3.9+ tool derives the existing35/36/38/39/41/46 L1 parameter JSON from pinned original bytes. It never executes Lua, Include, native code, C# or a game; it never registers a skill, deploys output or writes Git. The current original source and helper pins are locked, not inferred from whatever files happen to be present. Output is a candidate plus a static provenance report, not runtime verification.

## Reproduction

Supply the actual runtime configuration and its source directory. Expected layout under that root follows the pinned input localPath values: native/skills.txt, native/skillfunctions.lua, gas/35.lua, gas/36.lua, gas/38.lua, gas/39.lua, gas/41.lua and fuhu/46.lua. No original files are distributed with this tool.

    python3 author.py --runtime-config /input/config/runtime-skill-costs.json --source-root /input/config/runtime-skill-sources --check /input/type1-primary-parameters.v1.json
    python3 check.py --runtime-config /input/config/runtime-skill-costs.json --source-root /input/config/runtime-skill-sources --expected /input/type1-primary-parameters.v1.json

Default mode only reports to stdout. --check requires both parsed JSON and exact deterministic bytes to match. To write a new candidate, add --output /candidate/new-profile.json. That file must not already exist, even with identical bytes. Parent directory must exist and contain no symlink components. A flushed temporary file is published with atomic hard-link no-replace, then its temporary name is removed. Platforms/filesystems without same-directory hard links fail explicitly; no unsafe overwrite fallback is used. The report stays on stdout so there is no two-output transaction to mistake for atomic publication.

## Evidence and supported grammar

pinned-inputs.json locks runtime configuration bytes, GS revision, entire table/helper and six scripts with raw byte count, Git blob and SHA256, plus selected table line SHA and tuple. author.py itself pins this small lock file. Changing lock/config/original sources needs explicit evidence review and is not an automatic discovery path. No per-skill damage numbers are hand-copied into the tool.

Input bytes are hashed before strict GBK decoding. A single local snapshot per source supplies both pin validation and parsing. Physical table rows use LF splitting with optional trailing CR removed, exactly as the actual Host source reader does; ID, MaxLevel and LvlSetScript are checked too. Input paths reject rooted/drive/traversal/empty components and symlinks (including parent components); actual resolved paths must remain under the supplied root. Budget:1MiB per file,2MiB combined original sources,20000 lexical tokens,10000 literal nodes,16 nested levels,64 records per category,32 knots per curve and checkedInt32 numeric literals. These limits cover current sources, not arbitrary Lua programs.

A complete restricted literal parser accepts only one fixed-helper Include statement and one SKILL table assignment, optional semicolons, double-quoted strings with slash/quote escapes, named fields, literal array tables, signed integers and single-line comments. It consumes all tokens. Duplicate fields/categories, unknown categories, expression evaluation, dynamic statements/indexing, functions, long strings/comments and explicit curve functions are rejected. Every category is structurally checked, but only DAMAGE is derived; this does not authorize any other category.

The exact pinned helper has15 factors in order A,B,C,D,E,F,M,X,Y,Z,PA,PB,PC,PD,PX. Actual MAGIC_FACTORS defaults are extracted and checked, including M at index6, rather than trusting its older comment that omits M. Each explicit factor has at least two numeric point pairs, first level1, strictly increasing levels and no explicit curve. At level1, known helper Link129–160 selects the first segment; Line95–101 returns its first integral value, and floor changes nothing. No general interpolation, higher-level or arbitrary Lua evaluation is implemented.

DAMAGE must contain exactly one supported X/Z-only damage_life for five sources, or that primary followed by the exact current damage_attack_enemy_def_add proof for41. Full ordering/index and all15 factor values are generated. GS41's second item remains evidence only; the actual existing specialized executor still controls its separate RNG/defense behavior. The production loader independently verifies the real Lua output against the configured whole DAMAGE when required. Static generation cannot replace that check.

## Results and limits

The development run used all8 original files and reproduced the existing JSON byte-for-byte, SHA256 e015b912ba42a1a760f44470f6c52f553f5a25943bccbcfba890f8643f022d77. check.py ran71 assertions/rejections covering actual reproduction, full-token parsing, forbidden expressions/unknown shapes/duplicates, factor M, GS41 companion, source pin failures, budgets, path/symlink rejection, and atomic no-overwrite. Fixtures are generated in a new temporary directory; no source inputs are edited. This is Python execution only. No C#, Lua or gameplay run occurred.

This tool does not remove the old source self-checks, change CanonicalRules or owner gates, create Next/VFX/child handlers, extend levels, enable more skills, or change any deployed resource. It makes the six already-supported parameter entries reproducible instead of hand-transcribed.
