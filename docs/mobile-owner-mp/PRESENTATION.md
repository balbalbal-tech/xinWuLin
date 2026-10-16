# Initial Hero MP presentation

Source: fixed jian2Code Unit.cs53/55 reads MP/MaxMP from signed64 properties5/6; ObjectProperty.GetS64Value reads the signed union value directly. Hero951..952 compares MP with absolute spell cost plus a MaxMP-relative cost. These slots are absolute resource units, not percent or GS logic frames. MainWindow1244..1252 renders their ratio for positive MaxMP and1 for nonpositive MaxMP; it prints the actual values.

Existing82 decoding already preserves all80 signed64 Hero properties. This change copies slots5/6 into the immutable admitted Hero presentation and exposes nullable CurrentMp/CurrentMaxMp/CurrentMpRatio. It does not add wire fields or attribute-update consumers.

Explicit NEW supported domain: caller must opt into the existing metric profile projection, and actual82 values must satisfy MaxMp1..1000000 and Mp0..MaxMp. Only that domain is marked known. Legacy restricted bootstrap0/0 remains outside this domain; this is not a claim that original mobile0/0 means unknown. Outside-domain values are retained in raw82 but not presented as supported MP. No default resource is invented.

The actual Host producer must supply the loaded authoritative resource values. The integration passes allowMetricMp only for the existing metric profile (movement or ordinary-creature); unrelated direct projection callers default false. Aggregate owns the one-line main-client integration on top of the already published NPC Auth/Leave fence.

Values belong to the held82 creation.44 map retirement, role retirement and disconnect replace the presentation with Empty, making MP unknown.43 retains original Hero state until44 just as the original leaves resource storage intact; UI may separately hide when not InMap. No MP drain/regen,84/85 live update, percentage conversion or resource replay is claimed.

Validation: driver35032 natural exit0, FINALPASS36 actual Host MP initial/reentry82 checks. Presentation production bytes match mobile-mp-snapshot-consumer-next/source and BUILD_INPUTS_FIRST.json exactly. Includes real first admission, role retirement/reselection and reconnect held-resource checks. Godot runtime verification belongs to its separate integration evidence; this result does not claim a HUD runtime pass.
