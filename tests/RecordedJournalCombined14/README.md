> 历史源绑定说明：本目录 reader 严格核对原筛选＋概览阶段的生产 View/Presentation 身份，只在匹配 evidence/source-binding.json 的快照上运行，例如 3690137f3046217743f41dee036fbed4881bd692。新增 Ctrl+Backspace 清除筛选后，同一旧命令在候选 checkout 会因 View 身份不同而拒绝；这不是历史 14 组行为失败，也不构成新兼容通过。保留原 reader、预期、源码和日志，不弱化身份门。新快捷操作的 6 组受控证据及独立 API 编译见 tests/RecordedJournalFilterReset/verify_evidence.py，它不冒充重跑历史 14 组。

# NEW recorded-task overview, integrated with the published three-mode filter
Production delta from fixed 3df8c26a: only the RecordOverview presentation helper and one RenderDetail call. The third filter and its native-harness migration were already published and are not updated here. The three files under tests/candidate are frozen test inputs; Filter is a published dependency, while the overview changes View and Presentation.

The overview says “上次确认 N 条，当前列表 M 条。” Total and category counts use the last confirmed snapshot; list count uses the complete filtered list, not the viewport. Unknown categories remain unknown. It grants no task eligibility, navigation, execution or reward authority. Pending/owner retirement clears the snapshot; no speculative server state is shown.

Actual combined behavior: 14 CHECK + PASS in one final nine-source assembly, compile/run0, 1.402s. Repeated All→Unfinished→Awaiting→All counts, selected-item fallback/stale rows, same-owner category updates, pending/new request, receive-owner/MapEpoch change, Close/reopen are controlled. Real View/Filter/Presentation/State/Selection/Protocol, managed UI facade and synthetic local JSON. No native focus/geometry/input dispatch or network/Main/server claim.

Separate API-only actual remains fixed 2c known graph + exact final three files: 1534+1 sources, 167 references, real Godot generator, 37.262s, 2480 generated files, 12 existing CS9258 info/0warning/error. It is not a whole-current-main, full-resource, MSBuild or native acceptance. Current 3df before identities are verified independently and the two production payloads are exactly the tested combined bytes.

Original API consumer failed by requiring a generated Main ScriptPath that donor and actual both lack. It remains unchanged. A separate read-only correction checks all389 ScriptPath-role bytes equal donor, View path and five Main bridges. No recompilation hid the failure. Evidence records original/corrected hashes and full API logs, with separate raw/projected hashes for physical-path projection.

## Portable managed reproduction, prepare only
python3 tests/RecordedJournalCombined14/verify_evidence.py
python3 tests/RecordedJournalCombined14/prepare.py --sdk /path/to/dotnet-8.0.428 --output /fresh/output

The helper verifies fixed source/compiler/ref pins and writes RSP/runtimeconfig/environment/explicit commands, never starts a process. Use a separately authorized supervisor for compile30/run15/whole90 with log cap and process-group cleanup. It does not rebuild the complete API source graph. Historical89156 remains UNKNOWN; native harness was not run.
