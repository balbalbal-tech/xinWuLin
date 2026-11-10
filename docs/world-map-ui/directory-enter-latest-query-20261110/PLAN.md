# 原生Enter最新查询复现目标，未运行

当前生产TextSubmitted只核_search.Text==text，再调用缓存_submitUniqueMapSearch；真实Godot诊断已见Text更新先于TextChanged，缓存更新时机可能滞后。下一候选仅复现，不修改生产。新小工程WorldMapDirectoryEnterNative复用32个149同字节源码快照+新Probe/原图symlink，33源PE/PDB核验。无完整工作树/新分支。

560/1920宽：真实键盘输入map:14并等待目录唯一14；同一原生输入序列全选替换map:25后立即原生Enter（不emit TextChanged/Pressed/TextSubmitted），记录真实选择，断言最新25且当前图2/NPC及portal请求0。可能失败时保留trace/native-text，不能因失败改输入方式求通过。先证实事件顺序，再决定是否需针对Submit刷新目录或拒绝过时缓存；不新增搜索语法或改变传送权限。

固定源是已验149而非全HEAD；当前HEAD相较其View仅hidden-locate门，与目录Submit不重叠。项目沿原预算60s768/512、disk/runtime.lock、32MiB，首次运行须单独窗口。Bridge84及其白名单完全不动。

矩阵补充：每个宽度分别先跑等待真实TextChanged的正常map:25→Enter正例，再跑替换文本与Enter同帧路径，共4组；监测NPC/portal/point-walk三类请求均0。阴性结果将如实说明没有复现，不制造缺陷。

## 首测真实复现（失败保留）

560宽正常等待TextChanged后Enter正确选25；快速原生键盘替换map14→map25并立即原生Enter却选旧14，current仍2、NPC/portal/point请求全0。48检查完成，第49选择断言失败，1920两组未执行，无全矩阵通过声明。6.28秒、exit1/bounded_failure=null，group431100KiB/process270848KiB，输出2408448B，无资源触限，锁实际重获/释放；33源/资产前后pins一致。

trace显示按Enter前Text已map:25但旧唯一缓存尚未被延迟TextChanged更新；随后选14并重建窗口，原TextChanged才到。与Bridge不同，此次完全原生键盘Enter，无人为emit旧按钮，确认目录选择一致性缺口。不是传送权限漏洞，也不证明同帧输入在所有设备发生频率。

最小修复建议：TextSubmitted在已确认当前generation和提交text的分支内，先用现有FillMapList重新派生当前唯一结果，再调用；沿用现有Search/routesOnly/scope/rowsGeneration，不创造新权限或语法。当前未修改生产或复跑，149旧源与hidden64边界保持明确。
