# Root launch routing and NEW patrol v2 preflight

Fixed baseline: a72663ba900f4f0e300f33469cdf844ae1f874cc. Three production scripts only; no default profile/configuration/save changes.

The root BATs previously forced CharacterDirectory even for explicit FieldAiV4, which the existing PowerShell guard rejects. They now pass RootEntry. Only ordinary root startup with no alternate profile and no explicit CharacterDirectory argument selects the directory. Explicit CharacterDirectory:$false is retained; explicit CharacterDirectory plus field/generic still reaches the existing rejection. Direct PowerShell callers without RootEntry are unchanged. Existing execution-policy flags, path quoting, argument forwarding and BAT CRLF are unchanged.

The PowerShell preflight previously admitted only proactive v1, despite the new typed C# patrol v2 consumer. The new exact NEW-map93-owner-proactive-patrol-fresh-v1 identity alone selects version2 and nine fields, radius1 / interval250ms. The three old profiles retain version1/seven fields and existing timing requirements. Client marker validation now uses that selected version and checks patrol fixed parameters. Typed Host remains authoritative for duplicate JSON names and exact JSON numeric types. This change does not rewrite a marker or migrate a save.

## Explicit selection (not executed)

Both root BATs can receive the following arguments after this source change. Start Server first, then Client with identical arguments and the SAME newly chosen separate SaveDirectory. Replace POLICY.json and HEALTH.json with enabled V4 policy and enabled health configuration already supported by the existing CLI. The health damageTiming must be NEW-source-policy-windup-current-contact-impact. No such files are generated or enabled by this patch.

```
-FieldAiV4 -FieldAiPolicy "POLICY.json" -PlayerHealth -PlayerHealthConfiguration "HEALTH.json" -FieldProactive -FieldProactiveConfiguration "config/field-ai/NEW-map93-patrol-example.json" -SaveDirectory "runtime/PERSONALLY-CHOSEN-NEW-PATROL-ROOT" -StartMap 93
```

Do not append CharacterDirectory. Do not reuse an old ordinary/proactive root. This is NEW opt-in source functionality, not proof of Windows startup, root persistence, native gameplay or original patrol behavior.

## Verification boundary

2026-11-14: `python3 qa/patrol-launch-v1/check_static.py <repository-root>` exited0. It reads scripts as text, checks BAT forwarding/CRLF, evaluates the extracted RootEntry exclusion list as a Python truth table, and checks retained rejection and v1/v2 key/version/marker clauses. It is NOT a PowerShell interpreter or parser. No pwsh or powershell executable is available; no installation was attempted. No BAT/PS launcher, Main/Auth/Store method, native engine or service was run. The server-side patrol controller checks belong to the separately published patrol package, not this script check. Further Windows parser and actual paired startup acceptance remain unperformed.
