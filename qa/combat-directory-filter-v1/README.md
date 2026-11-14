# Confirmed learned directory: bindable filter (NEW local UI)

Adds All confirmed / Has a bindable learned level, intersected with existing name/GS-ID search. Counts describe the search result, bindable subset, and displayed rows. Membership tests CanBind at each learned executable level and therefore includes SupportsLevel, not Supported alone. This is not current cast permission. No learned rows are invented and Book/Gate/server/default flags remain unchanged.

Selection is retained when it remains in the filtered result; otherwise first match or no selection. Empty result disables binding. Existing owner/epoch/exact-binding fences remain, and a render generation rejects stale queued bind handlers after a list refresh. This does not cancel casts or change bindings itself.

Fresh necessary checks: actual helper and book pure checks passed; all 15 actual skill UI/business sources compiled together against official GodotSharp 4.6.3, with explicit exterior façade for unrelated domain/UI helpers. Only two existing façade-unused warnings. No API artifact, native UI, resource loading or live server executed. This is not native layout acceptance. The separately blocked rangeHUD6 patch is absent.

Use `python3 qa/combat-directory-filter-v1/run.py DOTNET_SDK_ROOT GODOTSHARP_DLL` for bounded pure checks and compile-only API integration. Source paths/pins and actual run timestamps are in VERIFICATION.json. Runner uses already-published shared DTO/global fixtures from qa/combat-skill-record-v1; no production methods are copied. Portable runner was syntax-checked, not independently rerun after packaging.

Review correction: the first pure run reused gate sequence 1, so its final check did not establish a blocked cast gate. The fixture now uses sequence 2 and asserts the update is accepted and Gate actually rejects. A separate fresh pure compile/run passed; its timestamps and corrected input hashes are retained alongside the original evidence. The unchanged 15-source API compilation was not rerun.
