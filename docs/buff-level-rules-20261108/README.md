# Original timed-registration rule source

The actual manager+98 producer is the THIRD loop of6c3228 loading `settings/skill/skill_mutex.ini`, sectionBuffLevelRules, startingSkillSet0 with native capacity16. Original bytes (blob8177452fc02c62eae236d09651d10861a7eb377c) contain one group:80,81,83,85,86,87. StateMutex andCDShare sections are different owners and are not loaded into this rule set.

Each group is fully validated by5d740e before insertion. The first invalid ID abandons the WHOLE current group AND stops subsequent groups; prior inserted groups remain. Empty/missing group terminates. No map-clear operation was inferred. The component implements key-presence semantics, not the native allocator/tree. GenericINI array parsing is not claimed: the raw entry accepts only the exact verified resource hash, projects its known ASCII section and invokes the recovered grouping algorithm.

5d740e was freshly checked: it tests manager+108 skill-key EXISTENCE, not skill family/type. The earlier EffectPostLoop interface name QuerySkillFamily5d740e was therefore corrected toContainsSkill5d740e; its prior nonzero control-flow gate remains unchanged. Actual family lookup is6166da from manager+168. The original six keys exclude695 as a direct key, but without proving its actual family mapping we do NOT claim695 skips the rule. Tests demonstrate both explicitly observed family0 (no comparison) and family80 (comparison).

The fixed resource is passed through actual rule grouping and then the existing owned60b252 comparison. Skill existence callbacks and family mapping are explicit observations, not a fabricated live manager. Unresolved continuation includes full60b4ae rejection/release/DC behavior and60b7d0. No realNPC pool orHost entry modified; originalGS is never executed. Prior callback-name consumers are rebuilt as regression coverage.

The managed stop enum describes where this loop stopped, not native6c3228's return code: both normal end and invalid-skill stop reach its return1 tail. Follow-up raw-source audit found695 maps to itself in the reached-row/no-earlier-map domain; that would also miss the six keys. This does not prove the current live manager contents.

Validation:33 rule/source checks,1773 post-loop,1068 notification and643 held-activation checks passed in11.54s total under unchanged120s/1024MiB/768MiB guards; no trigger. RawINI CRLF bytes retained exactly.
