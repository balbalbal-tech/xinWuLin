# NEW quest 1201 actual interaction acceptance

Status: **READY_FROZEN_FOR_ROOT_ONLY_NOT_EXECUTED**. No engine or listener has been started by this QA lane. Only the root may execute the serial runner after the final integration manifest and DLL hashes are frozen.

## Actual run, once frozen

`python -B new-world-quest1201-interaction-qa-20261026/run_root_serial.py` performs preflight only.

`python -B new-world-quest1201-interaction-qa-20261026/run_root_serial.py --execute` starts the root-owned loopback 9007 host and 9008 byte-preserving observer, then the Godot 4.6.3 Mono headless client. It uses a brand-new, isolated quest save, not any ordinary or prior configured-world save.

The fresh phase uses real input events, original map 1 native navigation and source NPC positions to walk from spawn to 玄慈, open the NPC source choice for quest 1201, open the original TaskForm UI, and Accept. It walks to 玄悲 and checks the source condition dialogue group 1201200. Close, M and 31.2-second expiry must never acknowledge the condition; explicit confirmation of a fresh page must yield the server-persisted Ready state. Submit must yield a durable receipt and exactly 70 XP under the explicitly NEW single-quest policy. The completed Submit button must remain disabled.

The host process is then stopped and a new process opens the same isolated save. The client must inspect Completed with 70 XP, unchanged quest revision and checkpoint, and no new quest commit. This is an actual process restart, not a synthetic reconnect flag. It is not a Windows or power-loss durability test.

## Independent verification

- The C# offline auditor checks server and rendered movement against the original native navigation, exact source NPC identities/content, request/response scopes, and durable quest transition receipts.
- `replay_quest_wire.py` independently checks the redacted raw wire, matching issued capability aliases, exact source page text/hash, unconsumed and uncancelled acknowledgment nonce, transition order and 70-XP single reward. It deliberately makes no rendering/navigation claim.
- `test_replay_quest_wire.py <redacted-wire.jsonl>` tests 12 corruptions plus a known-good baseline. The preliminary baseline is historical TCP evidence, not final engine acceptance.
- `test_redaction.py` and `test_observer.py` verify recursive bearer redaction, per-process HMAC aliases, byte-identical forwarding and one-application-frame latency without blocking unrelated traffic. No bearer or HMAC key is persisted.

## Freeze and publication rules

Pin final physical project sources, integration manifest, Client/Shared/Host DLLs, Debug/Release equality, original assets, policy/source/config, QA plan/script and audit binaries. Do not freeze against an intermediate host build. A changed hash invalidates READY and requires rechecking affected tests.

Keep failed runs as failed evidence. Never publish `isolated-quest-save`, access-token files, temporary HOME/cache trees, runtime binaries, or unredacted payloads. Publication will contain source harnesses, compressed redacted wire/pointer evidence, process/host-restart receipts, exact byte/hash inventory and portable replay. A successful readonly preview is not task completion; this acceptance covers quest 1201 only, not all worlddb quests or original GS semantics. Headless CPU node/input acceptance is not GPU screenshot or Windows verification.
