# Read-order precision addendum

Read-only source verification for task-setter implementation. Original player-task-setter-study/REPORT.md and PINS.json remain unchanged. This addendum refines two summaries; source ASM already preserved there is authoritative.

1. Sender eligibility loads precede needSync check. At7e6475 load owner A+40808 and test null; if non-null, reload owner at7e6488 and read signed link+2fc at7e648f; reject negative at7e6497. Only then7e6499 tests needSync. needSync=0 cannot skip these reached loads. After successful gates, sender pointer is loaded7e64bf, owner reloaded7e64cd and final recipient link read7e64d4. These are three distinct owner observations. No extra null guard is inserted between second owner load and its source link dereference; unsupported invalid identities may fail at a documented managed boundary.

2.76997c record lookup does not return its tested value. A positive mapped index selects address child+2a8+20*index. First DWORD read7699d0 is tested signed>0. On success, the function recomputes address and performs a SECOND fresh DWORD read7699f9, then returns it unchanged. Second read can be zero/negative; do not cache first read or clamp second. If first read<=0, return0 without second read. Caller7e638a then independently tests the returned value>0 before pool lookup.

Regression suggestions: assert read trace with needSync0 still owner/null/link gates; first record read positive followed by negative returns negative; first<=0 causes no second record read; record owner and sender mutation traces preserve every load. Synthetic read providers demonstrate source sequencing, not original-GS runtime observations.

Verification: inspected pinned ASM at ../player-task-setter-study/source/7e6212.asm and76997c.asm. No GS execution, SDK, or candidate code changes.
