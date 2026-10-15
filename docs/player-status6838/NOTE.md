# Owned Player status member

P+6838 is now backed by the same persistent owned Player bytes used by the task, checker and connection views. The explicit NEW admission mapping invokes only the finite member initialization, not full Player initialization or a pre-checker visit.

Fixed GS: Player constructor4d9200 calls aaa044, which writes nothing. Later owner initialization4db273 calls aaa058(P+6838,P). Its aaa082 reset writes member+10 QWORD0, then +0/+4/+8 DWORD0; aaa07c finally writes P at+10. The four bytes+0c remain unknown. Cleanup4db885 calls the reset; managed retirement instead keeps the existing wrapper revocation and slot-release contract, and the next admission repeats initialization. No native cleanup execution is claimed.

This supplies the actual mutable fields read by Status64926e (P6838/683c/6840) and written at4dc620 (P683c). A test-only synchronous notification boundary consumes the same bytes through the existing recovered packet builder. It does not enable a Host sender. P6830, WorldSet/Region qualification and remaining pre-checker providers remain mandatory and unavailable; no ReachedEnd or ReadyForCoordinator change is made.

Validation: driver44133 naturally exited0; Debug0 warnings/errors and14 actual owned-member checks passed, including same-P mutation consumed by the existing Status64926e packet builder, unknown padding, still-unknown6830, retirement rejection and fresh-wrapper initialization on slot reuse. The compiled tree includes the unchanged TeamStorage hook; this patch depends on its publication and retains it. No native compilation or original GS execution.
