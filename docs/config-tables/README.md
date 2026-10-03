# 可编辑 CSV 配置：第一小阶段

`server/config/` 是本阶段开放字段的唯一人工编辑入口。`server/data/unity_*.json` 继续保存原始导出基准，不手改，不作为 CSV 编译输出。CSV 使用原始 ID；不会创建替代 NPC、假技能或新的任务条件。

本阶段提供 61 个 NPC 原型、278 个出生点、3 个任务、23 个初始物品、473 个技能显示记录，以及 482 个只读技能等级参考记录。六张 CSV 加来源锁约 104 KiB；没有再次提交整套 JSON 数据。生成目录是可丢弃的运行产物。

## 来源边界

- **Unity**：`balbalbal-tech/jianxia2`，提交 `10997606fbcb870f23762487239e6a5fa9f7db72`。CSV 原始值来自已验证的导出文件；每个文件完整 SHA-256 保存在 `sources.lock.json`。原始数据库/字段来源见 [运行数据说明](../runtime-data/NATIVE_EXPORTS.md)
- **GS**：当前只有独立的[静态研究证据](../gs-static-recovery/README.md)。没有证明 GS 数值与这组 Unity ID/字段的一一对应，因此本阶段没有任何 GS 来源配置行，编译器拒绝把编辑标为 `GS`
- **NEW**：用户主动改变的字段。修改行必须写 `origin=NEW` 和非空 `reason`；编译记录原始值、新值、表名、原 ID、字段和实际 JSON 路径。NEW 值不冒充原 Unity 或已恢复 GS 值

原样行保持 `origin=Unity` 且 `reason` 留空。若撤销全部字段修改，也要恢复这两项。一个 NEW 行里未改变的字段仍保持原始值；来源清单按**字段差异**记录，不能把整行都误读为 NEW。

## 编辑和运行

在工程根目录运行，Python 3.10+，只用标准库：

```sh
# 当前仓库已初始化，不要再运行 init 覆盖它。
python tools/compile_config_tables.py check

# 修改 server/config/*.csv 后先检查，再编译到一个尚不存在的独立目录。
python tools/compile_config_tables.py compile --output runtime/config-build-001

# 仅显式使用该目录的服务端会读到编辑；默认原始基准不受影响。
# 使用新的测试存档，不能把它当成现有存档的自动迁移工具。
./scripts/run-server.sh --unity-runtime \
  --unity-data "$PWD/runtime/config-build-001" \
  --data-dir "$PWD/runtime/config-test-saves-001"
```

例如，把 `quests.csv` 中任务 `1201` 的 `rewardExp` 从 `70` 改成 `77`，同时设 `origin=NEW`、`reason=本地测试经验奖励`。这个数值是本地新配置，不是原任务奖励。重新编译、重启后，新测试角色完成原对话及提交会实际获得 77 点经验账本值；仍不杜撰升级曲线。已领取任务不会因为编辑配置而重新领取。

CSV 必须保留固定表头和全部原 ID。可以调整行序；支持 UTF-8、可选 BOM、LF/CRLF、标准 CSV 引号、逗号和多行技能说明。可空说明用 `\N` 表示原始 null，不能用空单元格代替。整数不接受小数、负数、科学计数法或前导零；浮点可用有限十进制/科学计数法。避免让表格软件自动转换 ID。

`check` 不写文件。`compile` 在全部检查成功后一次发布新目录；不会覆盖已有输出、源目录、CSV 目录或它们的父/子目录。不提供 `--force`。首次为**另一个新目录**制作原样配置可用：

```sh
python tools/compile_config_tables.py init --config /tmp/new-original-config
```

不要把 `init` 当作更新命令：目标存在就拒绝，人工编辑不会被覆盖。

## 输出和运行消费约定

编译目录包含九个兼容现有 `--unity-data` 加载器的 `unity_*.json` 和 `config-manifest.json`。不需要修改现有导出器或原 Unity 源代码。

- 没有改动：九个运行 JSON 与原始导出**逐字节相同**，清单标 `Unity-unmodified`
- 有改动：清单标 `NEW-over-Unity`；每个运行 JSON 增加 `configurationProvenance`，包括基准 SHA-256、配置摘要、来源说明和清单文件名。原 `provenance` 表示**底层原始提取来源**，不能用来声称修改后的值仍是原值
- 清单列出所有字段原值/新值、理由、目标 JSON 路径，以及每个生成 JSON 的 SHA-256。相同来源和相同逻辑 CSV 值得到相同文件字节；没有时间戳、机器路径或随机数
- 当前 Stage B 原生加载器支持独立目录，但还没有在协议/UI 消费这些新来源标记。它仍显示 `unity-source`；**该模式名不能证明运行的是未修改原值**。当前判断以编译清单及文件摘要为准，来源标签消费是后续独立阶段
- 服务端不会调用编译器，也不会热重载。生成目录不是第二个编辑入口。当前加载器也不验证 `config-manifest.json`；不要手改生成文件，部署前重新编译并核对清单

NPC 名字/交互半径、出生点 X/Z/朝向、任务名字/发放与提交 NPC/等级门槛/经验奖励、物品名字/需求等级/堆叠上限由相应现有原生加载路径读取。技能显示编辑和怪物出生点的运行消费取决于对应宿主；本阶段 TCP 验证冻结在 **Stage B**，不把这些数据编辑说成已实现技能/怪物系统。

## 验证和明确限制

编译拒绝重复、缺失、新增 ID，未知表头或额外单元格，修改只读列，伪造来源，非法类型/范围，非有限浮点，出生点越过原场景 X/Z 边界，不存在或非 NPC 的任务发放/提交引用，倒置等级上下限，以及低于原初始库存数量的新堆叠上限。

本阶段不增加/删除行，不更换模型、地图、原型，不修改任务条件/计数、脚本、AI、技能等级数值、学习费用或战斗公式。未知字段原样透传。任务 1203 的 type-8 条件仍保持阻断；编译不能把它变成可完成任务。技能表数值与 Lua 冷却可能不一致，因此只读参考表不能被当成已决定优先级的平衡表。

两个源数据异常被有意保留：泉州 65 个 NPC 的 Unity Y=0 不在场景垂直包围范围；物品 34901/34925 的原 `itemStack=0` 与其他角色初始库存并存。没有擅自修正/投影它们；Y 只读，原 stack=0 原样往返。实际只启用角色 1011，不能由此声称其他原始角色已可运行。

出生点仅检查原场景 X/Z 范围，不证明新的位置在可行走导航网格内；编译器不做吸附或自动移动。物品已进入存档后不会自动套用新的显示/等级字段，已有任务/奖励也不会被迁移；使用独立测试存档并评估迁移风险。完整参数范围和映射见 [FIELDS.md](FIELDS.md)。

## 原始数据更新不能覆盖编辑

原始导出器只写它指定的 JSON 目录，完全不接触 `server/config/`。只要任一锁定 JSON 的字节改变，当前 CSV 编译就失败，**不会**重写来源锁、重置 CSV 或生成一半输出。

需要换来源版本时：先把新的原始导出放到另一个候选目录，独立验证其来源；再在另一个全新配置目录初始化，比较 ID、字段、源值和已有 NEW 差异，人工审查后移植需要保留的编辑。不要用更新 SHA 的方式跳过审查。本阶段不提供自动 rebase/合并，因为同一个 ID 的含义可能已经改变。

## 本次可复现检查

```sh
python -B -m unittest discover -s tests/EditableConfig -p 'test_*.py' -v

# 已安装 .NET 8 SDK；可用 DOTNET 环境变量指定，不会安装软件。
# Python 3.12+ 用于 tar 安全解包过滤。
python -B tests/EditableConfig/run_tcp.py \
  --server-revision 7e2c1690e09476d501c7a54bc15f8082ba59d6be \
  --report docs/config-tables/tcp-proof.json
```

TCP 检查从指定 Git 提交归档 `server/shared`，在临时目录单独构建，避免并行恢复工作影响结论。先验证原样运行，再编译临时 CSV 改动，用全新存档验证真实 TCP 中的名字/坐标/半径、装备等级限制、原对话任务的 NEW 77 经验奖励、重复领取阻断和重启持久化。仓库 CSV 与源 JSON 的前后摘要必须相同。它不运行 Godot、不运行原 GS、不冒充完整客户端或未来战斗阶段验收。
