# NEW feedback for two existing mobile portal capability refusals

## Status

Locally validated only: first Host/production Networking build exited naturally0 with zero warnings/errors; first finite two-case TCP consumer passed32 checks and exited naturally0. No rendered UI acceptance is claimed. Publication remains paused.

## Confirmed usability gap

The current mobile map25↔8 portal is an explicit user walk into its marked area. Its label is NEW text, not a server permission guarantee. The portal's existing Wander capability refusal already sends original75 SystemAnnouncement feedback. The neighboring single-Chase and DensityChase refusal branches previously only threw exact internal diagnostic codes; their catch retained the old map but sent no user explanation. A user could therefore approach the marker and remain in place without knowing the missing negotiated capability.

The patch adds one fixed Chinese SystemAnnouncement to each of those two exact authoritative branches, before the same original throw. It preserves the condition, diagnostic code, branch order and early position before `PrepareMobilePortal` or any transfer proposal. No gate, profile, data schema, movement, automatic retry or equipment grant changes. It exposes no exception text, stack, file path or account data.

The existing production client receives original75, validates/decodes its plain UTF-8 server channel, stores the scoped announcement, and displays it through `GameUi.MobileSystemChat`. No new client presentation or protocol field is introduced.

- Missing single Chase: `此练习地图需要受击追近能力，当前客户端尚未协商。请使用与服务器匹配的测试入口重新连接。`
- Missing DensityChase: `此练习地图需要三目标受击追近能力，当前客户端尚未协商。请使用与服务器匹配的测试入口重新连接。`

These are actual refusal messages, not client guesses about what the user owns or has learned. Other rejection/fault paths continue their existing behavior. Server diagnostics remain internal.

## Completed finite consumer (2026-10-17 UTC)

`tests/MobilePortalCapabilityFeedback` uses six absolute inputs and a fresh output. One process sequentially runs only two real old-peer admission cases: missing single Chase, and negotiated single Chase but missing DensityChase. Each fresh L1 role walks by original47/49 toward the real map25 portal. No learning, combat, supply or successful map transfer is added.

It confirmed the actual original75 text once in each finite attempt, original diagnostic code, no43/44 publication, same client scope and live server root, no chase owner, and retained map25 on saved state. Normal approach movement can persist its ordinary position; no claim is made that all movement/idle saves cease. The source check confirmed both original refusals before portal transaction preparation. No rendered UI acceptance is claimed.


### Actual results and immutable inputs

The first build completed in1:55.28 with zero warnings/errors. The first consumer completed single-Chase16 plus DensityChase16 checks,32 total, in one process with two separate fresh accounts/saves. Both real L1 roles walked by47/49; the production client decoded one fixed75 announcement for each observed refused attempt. The actual server diagnostic remained the original capability code; no43 leave-map or44 load-map was published. Actual root, client scope and saved source map25 remained, no chase owner appeared, and there was no implicit growth/learning. Normal original movement persistence was left active; this is not a whole-world read-only/save-equality claim.

No production or fixture repair was needed after the input lock.2703 conservative source/resource leaves including runtime plus5 external inputs were captured before compilation and reconciled byte-for-byte after the run. These are broader than the compiler's minimal dependency closure. Two prior batches' doc-only updates were propagated outside that captured set and changed no tested code/resource input. No Godot build was repeated because this batch changes no client production leaf; the actual Networking receiver was compiled and exercised by TCP. No rendered UI or successful-transfer regression matrix was run.

This adds feedback per existing refused attempt. It does not change how the original movement logic creates later portal intents or promise a new notification throttle.

Preserved logs:
- `integration/validation/mobile-portal-feedback-build-first.log`: natural exit0, SHA256 `94d167b4c1f4769fdee1d662cfc4bb4111662ec099671a8972eae84db244a3e9`.
- `integration/validation/mobile-portal-feedback-tcp-first.log`: natural exit0, SHA256 `a33b09848d0686c832eb8c55bdfe6e9ca1a34164705f1756ed846aea886eee05`.
