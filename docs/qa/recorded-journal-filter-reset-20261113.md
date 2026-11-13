# NEW 任务记录本清除筛选快捷键

只改 NewRecordedQuestJournalView.cs：tooltip 和 Ctrl+Backspace 前置分支。仅当前可见日志、有效 owner、已确认快照、有效可见焦点/筛选控件时消费；保留三态循环、选择回退、翻页、关闭与权限。

## 本次实际
- Reset6：整份 before/candidate View + 真实业务/协议 + managed facade，6 CHECK + PASS。编译/运行 exit 0，1.432s。
- 固定 48bd 已知 Client + 唯一 View：API/generator compile-only exit 0，41.343s，1538+1 源 /167 refs，2480 生成，12 info /0 warning/error。
- 当前发布核查固定 3690137f3046217743f41dee036fbed4881bd692，View before 仍相同；后续地图/容量/SkillSync 不在本次 API 编译图，不声称综合 current-main 验收。
- 无 native 键盘分派、Main/网络、服务器权限或任务结算执行；旧 89156 未知。

## 兼容结果
旧 Combined14 reader 在匹配历史 View 的 snapshot 通过，在 Reset overlay 明确身份失败。旧命令在本候选 checkout **不通过**；README 历史说明不等于新兼容成功，不削弱原门。其他相关旧快照/原生入口未重跑。所审相关目录无统一 aggregate；全仓库与 native aggregate 未执行。

公开 reader 只核保存数据；prepare-only recipe 未启动 SDK。原 compiler banner129 B /运行日志442 B，stderr 均空；API 原stdout3845 B及投影hash分列。完整原工具终态、receipt、全部生成库存保留在独立原实际记录，不复制 SDK、PE/PDB、全 known 图。详见 tests/RecordedJournalFilterReset/README.md。
