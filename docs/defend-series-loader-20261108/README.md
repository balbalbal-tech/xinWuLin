# Actual NPC template source to reached defense-series write

## Loader evidence

The callsite4c7815 passes the exact string `\settings\npcs.txt` to5f6eec using the same global manager later queried by ChangeDefendSeries. The complete loader FDE is included. After its preliminary5f7db2 call, it explicitly clears manager+60 for0x16C bytes: this is the previously identified missing-key fallback record's initialization, not an assumption of a null/default object. The same loader clears each temporary0x16C record, reads column3 with virtual slot50 (default argument0), and stores the low byte at template+4C. ChangeDefendSeries later sign-extends this byte.

Rows with empty names or names longer than63 bytes skip insertion. The manager key is the result of4b306a(name), not the source row number; row number is separately stored in the record. This implementation does not invent that name registry, collision handling or manager ownership. Loader setup, all other fields, insertion and parser semantics are not claimed recovered.

## Real source data

The existing original npcs.txt is revalidated against fixed gs revision5988037 and both Git blob5e5d855977571fe3d577b615a24ab88ab1d15c57 and SHA256. The reproducible extraction retains3528 nonempty, exact integer column3 observations from eligible names. Another1417 blank column3 cells are explicitly NOT evaluated: no substitute parser behavior is asserted for them. The fixture contains source row numbers for traceability only, never as template lookup keys.

These real source integers feed the exact low-byte conversion, then the reached9B write on the existing finite attribute owner. Mode0 writes only when current9B equals the observed template default and requested value differs; input7 maps0. Any nonzero mode restores the signed template default. Every result marks refresh required, even when no write happened.

The method stops before609b7e. Tests explicitly invoke the already recovered non-kind5 refresh afterwards as a separately reached stage and verify that it preserves the written9B. They do not implement or silently skip the intervening5ffb94 lookup, and they do not install this as a complete ChangeDefendSeries handler. Real table values are combined with synthetic NPC and lookup observations; live Host integration, name-key registration and effect activation remain absent.

## Validation boundaries

All256 template bytes, int32 requested values,7 normalization, mode categories, no-change paths and actual source-field composition are checked. The original non-player refresh suite is rerun because the owner was made partial; no existing frozen code changed. Original GS is never executed. Source-loader evidence does not imply all rows are active templates or the fallback remains untouched for all future lifecycle operations.

Results: 29028 checks across 3528 original source rows; 223160 refresh regression checks passed. Original120s/1024MiB/768MiB guard unchanged, 2.76s and3.01s, no guard trigger.
