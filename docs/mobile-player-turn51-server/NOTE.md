# Standing Player C2S51 endpoint

## Source and scope

Original mobile: `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`; paired request evidence is in `../mobile-player-turn-request/`. GameSession.SendPlayerTurn writes U32 SpeedSyncInst and F32 AngleY (8 bytes). The already implemented remote receiver reads S2C51 as GUID + ignored U32 + F32 yaw (16 bytes); these layouts are deliberately separate.

GS static source: `SO2GameSvrD.unpacked.elf`, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Only static disassembly was used. Native network dispatch `663D08..663DC2` invokes `5AB1B0` immediately. Its command 9 resolves a target UID and computes direction64; mobile yaw is NOT that original operand. `5AB1F0` checks 1448&04000000; `5AB210..5AB26B` rejects the excluded actions. `5AB27A/288` and `5AB298 -> 5CDF62` perform two fresh frame reads for 18E4/18D8 before the command switch. `5ABD76..5ABD9E` changes facing only when different, `5ABDA3` sets result 1, and `5AC9EE..5ACA39` invokes `6494B0` only for that result. It does not install a movement action here. Notification receiver traversal retains the existing real Player pool/link checks and source flags138&200 identity.

## Controlled cross-version adapter

C2S51 is accepted only for the actual ready Player connection lease, matching speed epoch and an idle canonical metric state with empty FIFO. Identity is actual Player pool/root13C plus flags138&200; kind15C is not changed. The existing held-root immediate-command stamp writer performs both fresh provider reads. The NEW input conversion normalizes finite Unity yaw modulo360 to the existing continuous metric facing `(sin(yaw), cos(yaw))`; a 1e-12 component tolerance defines unchanged input. This is not native direction64 equivalence. Position, FIFO, movement action, route and accepted-frame cursor are preserved.

Changed facing selects recipients at the receive-stage source point using the existing sampler budget and receiver qualification. Wire output is only for a ready same-instance remote Player that already knows the exact source selection. It uses the existing S2C51 codec/receiver. No new periodic send or owner echo is installed.

NEW durability policy saves the combined canonical metric before publishing the selected notifications. A failure after mutation enters the existing global unpublished-state recovery latch and closes all peers. This order is an explicit persistence boundary, not a claim that the original GS had this store.

## Delivery boundary

The shared encoder, server network endpoint and actual two-peer fixture are included together. There is no newly invented Godot key/UI callback. Original mouse-up needs a rotate-only gesture state that the current input does not possess; the combat caller is outside this task. Therefore this batch does not claim a player-operable UI turn gesture.

Validation results are recorded separately after the focused Host build and actual TCP run.

Final validation: driver7448 natural exit0, Debug 0 warnings/errors, BODY COMPLETE 35 assertions. Actual SaveMobileMetric replacement IOException preserves old save bytes, publishes no51, and closes both remaining peers by EOF. Exact expected cold-recovery shutdown refusal is caught only with the verified latch. Prior driver80377 passed the original27 checks; failed fixture/dependency attempts are retained locally and enumerated in VALIDATION.json.
