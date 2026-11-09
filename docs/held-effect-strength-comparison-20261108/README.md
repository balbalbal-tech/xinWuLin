# Actual held comparison before A98 registration

Restores complete60b252 on the existing owned A98 list. Incoming family6166da is read once. Existing skill matches incoming skill or incoming family directly; otherwise its family is queried once for comparison to incoming skill, and AGAIN for comparison to incoming family if required. These calls are not combined or cached. Zero-family equality is not excluded.

Only the FIRST related record is compared. Twenty signed DWORD values at record40+8*i are compared lexicographically: first larger returns1, first smaller returns0, all equal compares deadline2C as UNSIGNED strict>. It does not compare IDs, Count34, active36, overall sum or every related record. A weaker first related record does not permit searching a stronger later one. AC8 andB58 are not searched.

60b4ae only calls this comparison when its manager+98 rule membership gate succeeds (key=family when nonzero, otherwise skill). A true result then causes virtual8 release; otherwise furtherDC clearing and60b7d0 registration follow. This change implements the comparison, not those missing policy/container/callback steps. A source-driven full695 receiver and actual rule ownership remain unresolved. The composition test uses an EXPLICIT rule-present domain and a converted candidate deadline, not a fabricated default permit/deny.

Tests cover all20 positions, signed int extremes, unsigned deadline extremes, first-match termination, independent lists, repeated family lookup, zero-family behavior and Count34=0 despite trailing comparisons. Actual factory/routing feeds a candidate into this comparison. NEW domain requires all160 payload bytes when a related record is reached; short observations fail instead of manufacturing zero fields. Existing no-reentry/fault safety remains. No frozen entry or realNPC/Host wiring is changed.

Validation: new comparison checks passed in3.01s, routing regression in2.76s; unchanged120s/1024MiB/768MiB guards, no trigger. Counts are in logs.
