# Exact GS100 candidate scripts for tasks 266/267

Depends on 56c77cb8df9d788286ae89a1df5572548533b814. This slice authenticates the scripts named by three exact GS100 region records. It does not select them as live task contacts or change any admission/Store rule. Other cities still have separate source candidates.

The candidate origin, record/template identity, native coordinates and original null-terminated script-path bytes are preserved in contact-evidence.json. All three paths resolve at original GS commit 5988037fa7f800370581c30c23d3b12a37655a9c:

- 266 accept: 泉州/男服装店老板.lua, body Sale(42).
- 267 accept: 泉州/服装店老板.lua, body Sale(34), then return.
- Both finish: 泉州/饰品店老板.lua, body Sale(39).

These small scripts have no direct task call. That is not evidence that these NPCs have no tasks: original global_task/npc_talk.lua separately checks IsNewTaskSystemOpen, actual target name, current-map allowlist and name membership before calling tGtNpcMain:npc_main. GS100 is in that literal allowlist.

Original gtask_head.lua lines 737–786 build task-menu entries from actual active/completion/prerequisite/recipient/trigger/route checks. Lines 800–818 return nil for a nonempty task menu and1 when there are no entries. The explicit “other business” menu choice captures GetTargetNpc and invokes LevelGtask; lines789–797 resolve GetNpcScript, set the player script and call its main. This exact Lua branch is source-proved. No automatic engine fallback is inferred from the return values.

Still unresolved: the native engine hook that invokes the global script, its interpretation of1/nil, an explicitly selected live source origin and current-runtime reachability/distance proof. Existing fixed-contact runtime remains restricted to261–263. None of these files creates a contact capability, supplies prerequisite credentials, executes Lua or grants the pendant.

## Byte provenance and validation

GitHub Contents responses supplied UTF8 text in the base64 content field, which did not directly match the advertised original Git blob. Re-encoding the decoded text as GB18030 restored the original bytes; every reconstructed file matches its exact advertised Git blob SHA1, and SHA256/byte count are recorded. These verified original byte files are preserved without semantic edits. The repository/commit/path and verified URLs are in pendant266-contact-pins.json.

The unchanged 120-second / 1024-MiB-group / 768-MiB-process guard ran the source review in0.50 seconds, exit0 with no bounded failure. Seven checks passed: original closure, four artifact-corruption rejections, wrong region-script path rejection and no-authority assertion. Existing eight-source task-chain validation also runs inside every review. No server build or gameplay execution occurred.

Reproduce: python3 tools/task_sources/review_pendant266_contacts.py <repo> <output.json> --self-test.

The three original Lua files intentionally retain original CRLF and blank lines so their Git blob identities remain exact. Whitespace validation applies to the new tool/document/evidence files; original-byte whitespace is not normalized.
