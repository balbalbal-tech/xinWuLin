# Linux 生产入口验证命令合同

以下启动真实 `Jianxia2.BusinessHost.dll` 的 Program/BusinessEntry/Entry.RunAsync，不使用HostOnly。所有路径传绝对路径；SAVE父目录须已存在，SAVE自身fresh空或先前该生产Bootstrap完整生成的合法目录。

```bash
stage="$PWD/recovery-2350/server/wild-proximity-entry/stage"
config="$stage/config/new-configured-world"
assets="$PWD/recovery-2350/assets-restore/client"
# SAVE/PORT由运行器为独立测试分配；不要打印token内容。
dotnet "$stage/server-business/Online/bin/Debug/net8.0/Jianxia2.BusinessHost.dll" \
 --configured-world-profile new-configured-world-v1 \
 --configured-world-config "$stage/config/configured-world/maps.NEW168-170.v1.json" \
 --configured-world-navigation NEW-map168-map170-point-agent-isolated-test-v1 \
 --configured-world-assets "$assets" \
 --configured-world-population "$config/population.packed.v1.json" \
 --configured-world-npc-source "$config/npc-readonly-source.v1.json.gz" \
 --configured-world-quest-execution NEW-worlddb-quest1201-execution-v1 \
 --configured-world-quest-policy "$config/quest1201-new-policy.v1.json" \
 --configured-world-all31-combat NEW-all31-source-gated-combat-quest1201-1203-v1 \
 --configured-world-all31-registry "$config/all31-monster-registry.v1.json" \
 --configured-world-manual-level NEW-all31-manual-level-durable-v1 \
 --configured-world-character-directory NEW-ordinary-character-lobby-v1 \
 --configured-world-inventory-read NEW-configured-root-inventory-readonly-v1 \
 --configured-world-ordinary-proximity NEW-ordinary-map3-prototype1183-proximity-pilot-v1 \
 --data-dir "$SAVE" --port "$PORT"
```

关闭对照只去掉 `--configured-world-ordinary-proximity` 及其固定值，其他参数不变，等价于现有PS的 `-DisableOrdinaryProximity` 选择结果；不声称Linux执行了Windows BAT/PS。

生产Bootstrap输出：`character-directory-launch.json`、`character-directory-ready.json`、私有 `ordinary-character-directory.access-token`、`directory/` 与运行lease。ready文件只说明bootstrap完整，不等于端口listen；以正常客户端握手/受限等待确认listener。不要写入QA host-ready.json/host.stop等文件到SAVE，否则下次Bootstrap会按foreign_root拒绝。

生产停止：子进程SIGTERM（Entry已有PosixSignalRegistration，正常取消并dispose），或Windows Ctrl+C；没有QA stop-file约定。运行器所需ready/stop元信息放在SAVE外。token只从生产文件私下读取传给原客户端，不复制旧QA授权文件、不公开其内容。

完整资源root用于真实Entry全31可用性检查；客户端仍使用对应UI小资源包。测试前保持baseline根与存档未改，不得用伪造资源/marker绕过检查。
