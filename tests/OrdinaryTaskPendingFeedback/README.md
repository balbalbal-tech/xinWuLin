# Ordinary task waiting feedback

The retained TaskForm prepends two short lines to its condition area only when its admitted snapshot explicitly reports Waiting: “等待服务器确认本次操作。” and “不会自动重试。”. This is NEW client feedback, not recovered original quest text. Existing conditions and source preview text remain below it.

Only one expression in `client/UI/NewSourceTaskFormView.cs` changes. Removing it reproduces HEAD byte-for-byte. Captions, tooltips, visibility, Allowed, Issue, uncertainty retention, callbacks and all network/authority rules remain unchanged.

## Actual owner path

A physical original Accept click executes the real NewTalkFamilyClientState. Execute consumes Capability; the real coordinator publishes Waiting=true with Action=null. The actual ordinary client View renders that snapshot. Original action buttons stay hidden, while the condition area shows the waiting prefix. A matching fixture persistence reply removes it. Closing an uncertain operation retains the real coordinator lock, closes TaskForm and reports the existing status notice. No unknown-result button is invented.

First run: 74 checks passed, comprising 25 type/PE/PDB/source identity checks and 49 business checks (prior 40 plus nine actual-owner/geometry/no-extra-send checks). Twelve explicit compilation inputs include state, coordinator, client View, TaskForm, Dialogue View and source prefab code. The remaining 87 DLL/85 PDB references are fixed retained dependencies, not a newly built full client. Intentional CS0436 source overlays are explicit; actual fixture types and all twelve PDB document hashes are verified.

At 1280x720 and 960x540, the actual font's first-line rectangle is fully enclosed by the viewport and original scroll clip at offset zero. This is headless native geometry, not rendered-pixel acceptance. Initial owner/context and server replies are synthetic admitted fixtures. No Main/Host/TLS, server persistence or whole-client run is claimed.

The earlier 112-check interface-caption experiment is separate. Its two expressions were preserved and removed before this change. It is not ordinary-owner reachability evidence and is not part of this patch.

## Resources and guard

Both JSONs used by deliberate deletion/restoration tests are independent regular copies. Repository and restored fixture SHA values matched before/after execution. Nine other resources use the established Godot UI virtual-read chain. Eleven resources include all code-direct font paths, including UTM CAFETA 115, with configuration inputs pinned.

Original limits: 48 MiB cumulative output, 120 s, 1024 MiB group/768 MiB process and unchanged disk thresholds. Run: 13.29 s; aggregate/process RSS 588500/586568 KiB; 39092224 allocated bytes; no guard stop; zero build warnings/errors. Runtime lock was reacquired and released after completion.

This package contains only text, not binaries/assets/player saves. Actual PE/PDB remain preserved in the cloud target. Original source and dependency identities are in manifest.json; comparison with the publication base is in source-head-comparison.json.
