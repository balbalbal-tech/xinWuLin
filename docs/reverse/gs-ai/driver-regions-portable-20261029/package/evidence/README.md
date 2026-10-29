# Actor-driver scheduling reachability scope

Not a recovered complete driver. Original FDE5AA094..5AAEC5 is3633B. Exact .text rel32-byte scan finds candidate5AAA5E to58B392, independently confirmed actual CALL instruction. This does not prove unique runtime reachability or exclude indirect calls.

Entry region5AA0A4..5AA0FA86B: read actor18E8 before fresh GlobalVariable GOT/1C; equal jumps return tail without stamp/kind read. Otherwise fresh GOT/1C AGAIN is stored actor18E8; fresh kind15C==11 exits. A second fresh kind read routes kind4 path or remaining path. Native driver return has no defined result synthesized here; use only explicit control-flow-region outcomes in any future projection.

Scheduler/consumer region5AAA37..5AAA6F56B: actual5D6EBE(actor,2) result zero invokes Schedule58B392(actor+EF8); nonzero skips it. Both normal paths then call Consumer5AF3CC(actor). The28B full leaf5D6EBE reads DWORD138 then ANDs supplied mask; result is raw masked int, not bool. This is directly relevant eligibility, not an arbitrary helper.

CRITICAL: entry region does NOT prove that scheduler site is reached. There is a large unrecovered middle path, with actor-kind branches, returns and effects. Any next implementation must expose the regions separately and retain a mandatory middle-path boundary; must not combine prefix-success directly with scheduler as if complete driver. Consumer dispatch remains explicit actual recovered adapter or required, not success. No inferred frame cadence, no calling all live monsters by native identity assumption, no production integration.
