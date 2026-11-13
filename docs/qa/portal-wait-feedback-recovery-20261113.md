# Portal waiting wording: source-only recovery, 2026-11-13

> **Historical source-only checkpoint.** The sections below preserve the earlier 2026-11-13 recovery snapshot. They are not the latest validation status: a later complete-file .NET baseline/candidate run passed, documented in [the managed follow-up](portal-wait-feedback-managed-20261113.md). The two-literal production change is published in `6ae76befa3d4807ceff794771c4fd93108691db0`. This later evidence does not establish Godot/Main/visual acceptance or recover the older lost raw logs.

## Change and reason

Fixed publication base: `eb348e1f6f01f8fd6da81e22ab2ed1efc28cba20`.
Only `client/Business/ConfiguredWorld/NewConfiguredPortalFeedback.cs` changes in production:
- Selected entrance: `[已请求] 等待服务器切图` becomes `[处理中] 等待服务器切图，请勿重复操作`.
- Another entrance while travel is pending: `[等待] 已有传送请求处理中` becomes `[处理中] 已有传送请求；等待服务器切图，请勿重复操作`.

The fixed Main source sets `travelSent=true` before invoking the asynchronous travel sender. This local flag does not establish socket delivery or server acknowledgment. “处理中” describes that local pending state without claiming the server already received the request.

## What this recovery verified

The official fixed-ref Feedback source is 7,397 UTF-8 bytes, SHA-256 `5d6a98a2002b43ddc170f81d9ddf825d65fcec2f5bfb48d7360ce1f7c36f251f`, Git blob `7d4e2773927ffe985b15fac45773963ae890e36a`.
The candidate is 7,457 bytes, SHA-256 `b8ac1c1f6f5eaadee871f5f7221cd9920f835a91cea18c71a26ed4826b5a250c`, Git blob `4b9d9717658934dd16559e74daf01fbd09f6158b`.
Its entire file is exactly the fixed source with those two unique literals replaced, on one physical line. All other bytes remain equal. No signature, identifier, branch, priority, color, CanConfirm, send, retry, timer, cancellation or permission code is changed.

The narrow Python source contract checks complete bytes, the retired-before-sent-before-unavailable source order, selected/nonselected sent text, unchanged white color and false confirmation gate. Twelve mutation models reject other bytes or a wrong baseline. These are source-contract models, not execution of C# branches.

Fixed-ref source inspection follows Main.RefreshPortalFeedback -> Presentation.ReadGroup -> Carrier.SetFeedback -> Label3D.Text. The carrier retains `CanConfirm = current && feedback.CanConfirm`. The optional consumer check binds the three exact source files to the base; it is not a Main, UI or network test.

## Evidence boundary

This recovered cloud has not compiled C#, run Godot, run Main, observed loaded MVID, received a server ACK or repeated a full map scenario. No new runtime pass is claimed.

Earlier work recorded compile/native checks for this same candidate SHA, but those original local PE/PDB, complete logs, receipts and the unpublished 30-file package are no longer available in the restored workspace. Their raw evidence has not been recovered or reverified. This small successor does not recreate those files, reuse their results as a new pass, or claim to restore the previous publication tree.

The already-published `tests/PortalCancelChecks` files remain recoverable at the fixed ref. Their unchanged Python validator was checked against its historical 52233f Main binding and original Feedback, with the published complete six-label log. That is a historical source/log consistency check, not a new cancellation runtime test, and it does not validate these new wording literals. The historical whole-Main validator and its bindings are not rewritten for current Main.

## Visual limitation

The longer text may change label width, wrapping and the click region derived from the label's generated text mesh in Carrier.TryScreenHit. Picking code is unchanged, but unchanged visual or picking geometry is **not** asserted. Font rendering, glyphs, clipping and real-screen interaction were not observed in this recovery.

## Recheck

Run `python3 -B tests/PortalWaitRecoveryChecks/validate.py --self-test` in the proposed repository tree. An optional `--base-feedback` supplies the exact fixed-base Feedback bytes; `--consumers` supplies the fixed-base repository source root. The script is read-only and starts no compiler or engine.

This is a new source-only publication candidate. Git publication and CI are separate decisions; neither is reported as completed here.
