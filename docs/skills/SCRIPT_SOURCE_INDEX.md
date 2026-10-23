# Exact level-script index

This is an offline source index, not a runtime deployment or execution grant. It joins every GS skill row to the pinned recursive script/skill Git tree using exact Unicode paths after only replacing GS backslashes. There are 2,895 skills, 2,854 nonempty script references, 2,835 exact matches, 2,420 unique matching scripts, 19 missing exact paths and 41 empty script references. No aliases, case folding, missing-resource substitutions or script downloads are performed. Git blob IDs and byte sizes are source metadata; this batch does not claim file-content SHA256 or execution verification for 2,420 scripts.

Regenerate from repository root:

    python3 tools/SkillConfiguration/index_gs_skill_scripts.py --catalog server-business/Online/ActiveSkills/Resources/source-skill-catalog-v1.json --tree tools/SkillConfiguration/skill-script-tree.json --pin tools/SkillConfiguration/skill-script-tree-pin.json --output config/skills/source-script-index-v1.new.json

The committed tree snapshot is metadata only. The independent pin records repository, commit, tree identity and exact snapshot SHA256; changing source versions updates this configuration rather than Python conditionals. A future on-demand script acquisition step must verify downloaded bytes against the indexed Git blob and byte size, derive SHA256, and update a deployed-byte manifest before any existing bounded reader executes them. Missing exact paths remain blockers.

Twelve Python fixture tests passed (exact match, no case alias, duplicate skill/tree path, truncated tree, empty reference, pin mismatch, traversal rejection); full regeneration was byte-identical. No C# build, Lua execution or game acceptance is represented.

Output publication is no-overwrite by default. The generator flushes a uniquely named temporary file in the destination directory, then atomically creates the final name using a hard link. An existing destination causes failure without modifying it. Filesystems without hard-link support fail closed; there is no replacing fallback. Temporary files created by this invocation are cleaned on failure. The four additional tests cover successful publication, unchanged existing content, failed publication without a partial destination, and failed flush without damaging an existing destination. Compare a newly generated file before explicitly managing any existing repository file.
