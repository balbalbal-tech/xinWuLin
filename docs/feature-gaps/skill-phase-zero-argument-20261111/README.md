# 技能阶段转换中的零参数调用：CD 语义停止边界

## 本次结论

固定对照提交：`xinWuLin@1a1a5d288a5a1f890e02173223e33e868efef794`。仅使用既有静态归档，来源派生 GS SHA-256 为 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

**本次没有闭合原 701 的 CD writer/发送者，也没有闭合立即 command 8 的 selector。缺少相应原始字节，该支停止，不用调用参数或邻近地址猜测。**

唯一新增的具体调用者结论是：`6b421e(...,0,0,0)` 也出现在 state7 handler 的未到结束门分支，经 `5b9fb8` 请求进入 state8 的过程中。因此“第四参数为 0”不能单独作为取消、退款、清 CD 或整个技能结束的识别条件。这里没有将 state8 命名为伤害已经发出。

## 1. 可核的调用路径

证据 [5bea98](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/docs/feature-gaps/blue-boss-cast-state7-20261108/5bea98.asm#L9-L37)、[5b9fb8](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/docs/feature-gaps/blue-boss-cast-state7-20261108/5b9fb8.asm#L1-L72)。完整行文与身份见 [evidence.json](evidence.json)。

1. state7 的原表项指向 `5bea98`，adjustor 为 0。该 handler 先通过 `5d74f8` 查当前技能。空值走清当前技能及 `5b6276` 后退出，不进入下面路径。
2. `5b55b6` 比较有符号 32 位 `18B0 >= 18AC`。只有这个结束门为假时，才跳到 `5beeef` 后段。不是达到结束门以后才调用下面的阶段转换函数。
3. 先调 `69c818`；随后重新读 action，仅 type `0x11` 的特定后处理受“当前仍是 7”约束。还可能调 `5bce04`、`609b7e`。不能把这个 action 检查误认为最终阶段转换前的统一 state7 检查。
4. 从先前持有的技能对象调用 vslot `0x20`、selector `0x10`，但等级与 NPC 字段重新读取。若 `1398 > 0`，阈值为 `signedDiv(wrap32(result * 100), current1398)`；否则为 0。
5. **仅当前 `18B0 == 阈值` 才调用 `5b9fb8`。** 不是“大于等于以后补触发”。handler 没有用这个调用的返回值作为统一完成确认。
6. `5b9fb8` 再次调用 `5d74f8`，不复用步骤 1 的技能对象。`5d74f8` 根据此刻的 action，仅允许 `7/8/0xF/0xE/0x10` 查询当前有符号 skill/level。返回空值时，`5b9fb8` 直接返回 0，不执行后面的 6b421e 调用、state8 请求及事件 2。
7. 重查成功后依次：
   - 用此刻有符号 `1388/138A` 调 `6b421e(NPC+14D8, skill, level, 0, 0, 0)`，不检查返回值。
   - 若属性 C2 bit0 为 1，则重新读取 C2 并清该位。
   - 调 `5aaec6(NPC, 8)` 请求 state8，不检查返回值。
   - 再次读取此刻 skill/level，调用 `6c124a(..., event=2)`。
   - 最后返回 1，不用事件调用结果证明效果或通知已成功。

外部调用可能改变 action、技能、等级和属性。因此步骤 6 的重查与步骤 7 的再次读取都是实际边界。不能把“已进入 state7 handler”推成“后续一直是相同技能、相同 action”。

这个调用路径不经过立即命令 selector8 的证明链。它足以否定“零参数本身就是取消信号”，但不能证明 `6b421e` 内部具体做了什么。

## 2. 对技能移植的直接限制

- **阶段转换与结束/取消分开。** 这里是结束门未通过时的一条精确相等阈值路径，不应与 `18B0 >= 18AC` 的结束路径合并。
- **回调以后重取实际身份。** 保留旧技能对象用于阈值调用，是该 caller 的具体行为；进入 `5b9fb8` 又会查当前技能。不能把整个链简化为一个长期缓存的 skill 引用。
- **零参数不命名成退款。** 参数 0 的含义需要 `6b421e` 本体、真实 timer 结构和被调写入者证明。不能据它重置 NEW 普攻 CD，也不能据它返还 MP/气值。
- **返回 1 不是效果收据。** 此处忽略 `6b421e`、state 安装请求和事件调用的返回值。NEW 可以保留更明确的提交/未知结果政策，但必须标明这是临时规则。
- **未补原始字节前保留 Unsupported。** 当前 [Recovered_Held701Cooldown.cs 8–41 行](https://github.com/balbalbal-tech/xinWuLin/blob/1a1a5d288a5a1f890e02173223e33e868efef794/server/GS/NpcFreshConstruction/Recovered_Held701Cooldown.cs#L8-L41) 只允许真实空 timer 树的有限查询；非空/未知树和未闭合分组继续停止。此次 caller 证据不能替它补造 CD 时间戳生产者。

本次没有证明 701 实际可达上述所有分支，没有证明事件 2 的脚本名称或网络 CD 同步，没有改变 NEW 300ms 零施法资源普通攻击准备规则。

## 3. 原始证据缺口与停止位置

本轮先定位固定提交中的既有归档。所查 `docs/gs-static-recovery`、`docs/reverse`、`docs/feature-gaps` 等目录树均未截断，精确范围记录在 evidence。未找到所需目标的独立函数字节文件；现有合并反汇编索引和面对朝向说明，也没有提供所需 selector8 原始值。目录文件名检查不证明全仓库所有文件内容都没有这些字节；搜索空结果同样不作为不存在证明。

继续该支至少需要：

1. **立即 selector8：** 同版本 VA `0x138762c..0x1387630` 的 4 个原始字节及其来源映射，结合已知 table base `0x138760c` 的有符号相对表项解释。现有 facing 说明只证明 selector9，不得外推 selector8。
2. **CD writer/发送者：** 同版本 `6b421e`、`6b4dd0` 的完整函数字节/FDE，以及实际下游 timer 写入和发送依赖。调用者传 skill/level/0 或在关联对象存在时调用，并不证明其就是清 CD 或同步发送者。

未得到这些材料前，不从函数排列猜 selector，不把 Unity 198/199 消费者当 old GS 的发送者，不把 stage8 请求当原701完整施放完成。

## 4. 复核范围

8 个完整来源文件的 Git blob 已复核。4 个归档函数的显示机器码共 1,960 字节与既有 pin 一致，其中新增细读 `5b9fb8` 为 295 字节、SHA-256 `24ab0d313d77d6d4ba8b82641ba36023dce9e22fadc6f63401f5faf190eeb808`。

只做静态文档增量，未生成新反汇编、未执行原 ELF/Lua、未运行 Host/Client/游戏，也没有新增组件或完整玩家验证。前三专题保持原样。

