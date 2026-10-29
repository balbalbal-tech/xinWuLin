# Timing negative-row branch: bounded integer scope only

Actual internal 229-byte interval 6AAEDA..6AAFBF of containing 2247-byte FDE 6AA83C..6AB103. NO new full-function recovery, no execution, implementation or runtime PASS.

Entry selector (only after earlier skill+18 nonzero branch and prior prologue) reaches here for mode0 negative level-row+D0, mode1 negative row+D4, or other mode values. This is not a normal successful full-Timing entry; caller-local actor/skill/level/mode and earlier effects remain explicit required context.

Fragment: actual signed WORD getter6B15C8 gives actor+1394; if positive, fresh manager GOT1E8D920 and ALREADY PUBLISHED SkillTypeQuery5D7250; otherwise fresh skill DWORD18. Reads actor attribute98 through actual4D483A; only negative value is negated wrap32, nonnegative becomes0 (INT_MIN remains negative after NEG). Accumulator starts0. Type==8: mode0 adds that value then fresh attribute93; other modes add only value. Finally freshly reads skill + signextended(level)*352 + D0, computes wrap32 accumulator minus row, exits with integer EAX at6AAFBF.

Next instruction CVTSI2SS followed DIVSS by static float at13C01E4 is excluded. No inferred18Hz, float rounding/MXCSR, final clamp or timing units.

Useful composition candidate: reuse new signed-word getter and exact published SkillTypeQuery + signedmap + attribute accessor on same memory backing, expose only integer-before-FP result. This closes an actual unresolved branch without reimplementing existing5D7250 or opaque initialization. Manager root/lifecycle, native actor identity and preceding branch eligibility remain required. No NEW AI production enablement.
