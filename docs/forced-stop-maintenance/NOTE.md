# Forced-stop A8=2 maintenance short circuit

The previous actual forced-stop test reached action0/NEW route retirement, then the maintenance planner conservatively rejected every nonzero A8. This change allows exactly known integer0 or2. It neither masks away other bits nor clears A8.

Static evidence: SO2GameSvrD.unpacked.elf SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf; disassembled, never executed. Complete5AFB1A..5B4482 disassembly is included. Its three direct A8 reads are:

-5B0BFA, inside the nine-frame section and only when frame%18==0: signed arithmetic shift6, compare2 at5B0C02. For A8=2 result0, branch skips5FFC8A coordinates,6412B4 query,5ACA52 command18.
-5B0CCB: mask20 at5B0CD0. For A8=2 result0, branch skips the E98 target-list/skill work5D80BE and later callees.
-5B2153, inside the eighteen-frame section: mask20 at5B2158. For A8=2 result0, branch skips the additional A158-dependent HP calculation.

60ABE0's HP setter separately reads A8 for a negative HP operand at60ADEF, testing signed shift6==3. A8=2 yields0, same existing bounded path as A8=0. Existing maintenance profile bounds all regeneration/decay auxiliaries and living HP; no new setter business is introduced.

FiniteMaintenance now removes A8 from its strictly-zero list, requires a separate known exact{0,2} value in the existing NEW whole-plan preflight, and records the three actual source comparison/mask outcomes at their instruction PCs. Only the original existing effects are planned. All unsupported A8 values, including combined bits, negative values and Unknown, are refused; other collection/Player/resource restrictions are unchanged.

Actual authority capture and existing validated maintenance commits still consume the sole current held WalkState under its gate. No new mirror, default value, synthetic A8 setter, callback or rollback is introduced. Thus ordinary forced-stop A8=2 can complete the full current heartbeat and later periodic maintenance while retaining the bit. This does not recover active-target/skill/high-mode A8 branches or implement Host portal policy.

Regression tests inject A8 into the actual held owner only as a test-controlled setup, then execute real accepted-frame Registry heartbeats and read current backing. This does not claim recovery of the gameplay effect producer that first sets A8. Tests cover full forced-stop heartbeat, subsequent actual frames divisible by9/18/180, trace-confirmed branch short circuits, exact bit retention, and rejection/freeze for other values or absent known attribute.
