# Subject reference lookup candidate

One production file changed, based on b8b4349b3185818f80bbfdb989290fdacb6bbb1a. No Git writes, no modification to the frozen movement delivery.

The real VisitMobileRegion callback calls MobileOrdinaryMapEntries.Find(subject), previously a full entries.Values.FirstOrDefault identity scan for each visited subject. This candidate builds a reference-identity dictionary at construction. Repeated subject references are explicitly tracked and retain the original linear First semantics rather than adding a new rejection. Unknown/null subjects still produce null; disposed lookups still throw before checking arguments.

ReplaceRetiredCombatEntry retains all original validation. It prepares a replacement index before changing the primary entry, preserving enumeration order and duplicate fallback. New index publication follows the primary assignment. Invalid replacement does not mutate either index. Dispose is unchanged. No caches of health, positions, root revisions or collision results are introduced.

No change to tick scheduling, native heartbeat invocation, navigation, collision, persistence or wire protocol. This removes a provable repeated search, not a proven cause of historical 6Hz behavior. No performance number has been measured.

Validation: python tests/compare_model.py passed 35,732 assertions comparing the old scan and new index algorithm, covering constructor/unknown/reference duplicates/all replacement locations/invalid replacement/disposed access. This is a pure Python differential MODEL, not C# execution and not proof of production integration. No available C# compiler; compilation and real runtime tests remain unperformed.

SOURCE_HEARTBEAT_REVIEW.md in the sibling movement recovery directory records the source call-path investigation. The index candidate itself is fully described by this README, CHANGE_MANIFEST.json and SUBJECT_INDEX.patch.
