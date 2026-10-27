# 累计源码包应用预检报告

- 日期：2026-10-08
- 包目录：`D:\temp`（安装器 `apply_overlay.py`，清单 `CUMULATIVE_MANIFEST.json`，payload 1133 文件）
- 目标工程：`D:\xinWuLin`
- 预检方式：**只读预检**（`apply_overlay.py` 不带 `--apply`）
- **结果：CONFLICT —— 安装器整包拒绝；未写入任何文件；工程未做任何改动**

---

## 一、结论摘要

1. 预检共报 **670 项冲突**，安装器按设计"未知本地修改整包拒绝"，即使追加 `--apply` 也会被内部复检拒绝并保证零写入，因此流程在预检阶段停止。
2. 670 项冲突中：
   - **669 项为纯行尾（CRLF/LF）表示差异**，不是内容修改：对每个文件做行尾归一（CRLF→LF）后逐字节比对，**669/669 精确匹配包内某个已知基线状态**。
   - **1 项为真实内容差异**：`client/SkillVisual/QA/LuohanUnityVisualAcceptance.tscn`（详见第四节）。
3. 未做任何换行/BOM/编码归一、未强制覆盖、未修改包或工程任何文件；未创建锁或备份（只读预检不写盘）。
4. 除该 tscn 外，工程内容层面完全处于包支持的基线状态（"已知混合树"，见第三节）。

## 二、应用前置检查（已完成）

| 项目 | 状态 |
|---|---|
| Git 分支 / HEAD | `main` @ `1961fd433e99ada95a0215d9f5e63dc72e88d398`，与包声明的"原始主基线"完全一致 |
| 工作树 | 干净（唯一未跟踪项为项目数据目录 `.workbuddy/`，不属源码） |
| 未提交修改 | 无（无未推送提交、无 stash）→ 无需保留任何未提交改动 |
| 相关进程 | 无 Godot、无游戏、无 dotnet 服务端在运行；Unity 编辑器打开的是无关项目 `E:\FangZhi`，未干预 |
| 锁 / 备份残留 | 无 `.cumulative-source-*` 残留 |

## 三、预检数字

| 类别 | 数量 | 说明 |
|---|---:|---|
| payload 文件 | 1133 | 包拟写入的源码/文档全集 |
| — 已终态（无需写） | 19 | 二进制类/无换行类文件，字节已一致 |
| — 将新建 | 1046 | 本地不存在，将新增（docs、tests、QA、源码等交付链累计新增） |
| — 冲突 | 68 | 67 CRLF 行尾 + 1 内容差异 |
| required 依赖（须保持原样） | 1680 | |
| — 通过 | 1078 | |
| — 冲突 | 602 | 全部为 CRLF 行尾差异 |
| **冲突合计** | **670** | 669 行尾 + 1 内容 |

## 四、冲突分类

### A. 669 项：纯 CRLF/LF 行尾差异（非内容修改）

- 证据：602/602 的 required 冲突、67/68 的 payload 冲突在"CRLF→LF 归一"后与包内期望 blob **精确一致**。
- 根因：
  - 工程 `core.autocrlf=true`（无 `.gitattributes`），文本文件在 Windows 检出为 CRLF；
  - 包在 Linux 环境构建与验证（其 README 明确"未声称 Windows 通过"），期望字节为 LF；
  - 安装器按**原始字节**比对（无换行归一），因此这 669 个文件被判定为 `unknown local value` / `required baseline mismatch`。
- 这类冲突**不代表工程内容有本地改动**；其中 67 个 payload 文件的内容分别精确处于 main1961（50）/ stable785（9）/ delivered973（4）/ delivered1063（1）/ delivered1104（3）状态。

### B. 1 项：真实内容差异（需要你确认）

`client/SkillVisual/QA/LuohanUnityVisualAcceptance.tscn`

**工程当前版本**（= git HEAD 版本，由提交 `7a2758aa` 引入）：

```ini
[gd_scene load_steps=2 format=3]
[ext_resource type="Script" path="res://SkillVisual/QA/LuohanUnityVisualAcceptance.cs" id="1_test"]
[node name="LuohanUnityVisualAcceptance" type="Node3D"]
script = ExtResource("1_test")
```

**包期望版本**（delivered973 / delivered1063 / delivered1104 / final，212 字节）：

```ini
[gd_scene load_steps=2 format=3]

[ext_resource type="Script" path="res://SkillVisual/QA/LuohanUnityVisualAcceptance.cs" id="1"]

[node name="LuohanUnityVisualAcceptance" type="Node3D"]
script = ExtResource("1")
```

差异：资源 id `"1_test"` → `"1"`（连同空行格式）。包记录该文件在 main1961/stable785 中"不存在"，即按包语义它应以 `"1"` 版本存在于交付链之后的状态；工程里的 `"1_test"` 版本不被任何已知基线承认 → 这是本次唯一的"未知文件差异"。

## 五、未执行事项（按指令停止）

- 未执行 `--apply`（预检冲突即停止，未触碰任何工程文件）。
- 未做换行/BOM/编码归一，未强制覆盖，未绕过检查（工程侧、包侧、安装器侧均未改动）。
- 应用后的 git diff、构建、测试、提交清单汇总均未执行（因未应用）。

## 六、后续（待你决策）

1. **tscn 文件的取舍**：工程版（`1_test`）与包版（`1`）需你确认以哪个为准，以及该文件是否为已知/无害差异。
2. **行尾策略**：本工程以 CRLF 工作树 + 该包（LF 字节期望）组合下，安装器无法在"不改行尾"的前提下通过。可选路径（均需你明确决策，本次均未执行）：
   - 换到 LF 语义环境（如 WSL/Linux 或独立 LF 工作副本）操作；
   - 与包作者沟通生成 Windows/CRLF 感知的安装器版本；
   - 或由你另行决定行尾处理策略（超出本次授权范围，需显式指令）。
3. 在上述问题解决前，工程保持原样，无任何遗留风险。

## 七、附件（分析产物，均位于 `D:\xinWuLin\.workbuddy\_probe\`）

| 文件 | 内容 |
|---|---|
| `planned_update_or_conflict.txt` | 68 个待更新/冲突文件清单（67 + tscn） |
| `planned_new_files.txt` | 1046 个待新建文件清单 |
| `conflict_analysis.txt` | 670 项冲突逐条哈希明细（实际值 vs 各基线 vs HEAD） |
| `conflict_scan.txt` | 行尾扫描统计与配置证据 |
| `conflict_classify.txt` | 68 项冲突的基线归属与 tscn 全文对比 |
| `preflight.txt` | 安装器预检原始输出（JSON，含 670 项冲突明细） |
