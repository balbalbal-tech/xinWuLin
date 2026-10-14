# 手游属性同步：可核验的隔离契约

入口：`CONTRACT.md`（完整说明）和 `CONTRACT.json`（机器可读字段契约）。

- 明确84–87包体、8字节GUID、所有具体对象类型的32/64位数组与掩码、索引和回调差别。
- 用源码分别证明HP/maxHP/MP/AP与速度字段。位置不属于这些属性数组；主角速度另走56包。
- 保留GS原检查槽、缓存写序、容量限制与self/AOI路由，只在已接纳值之后提出新的语义适配层。
- 提供`mobile_attribute_codec.py`可执行规格。最小HP/maxHP映射仅支持明确的非负int32共同域；其余未知pair原样返回，未当成完整迁移。
- 12组测试通过，包含6090个逐类型/索引/边界值变体和4000个随机包。12个成功加载的Python语义突变均被测试识别。

复跑：

```sh
PYTHONDONTWRITEBYTECODE=1 python3 tests/test_codec.py
PYTHONDONTWRITEBYTECODE=1 python3 tests/run_mutants.py
```

来源在`source/`与`evidence/gs/`，分别由清单固定原始字节哈希。源码可追溯到固定提交及GS既有恢复证据。当前结果不包含SDK调用、C#编译、GS执行、共享运行时接线、Git/Library上传或真实客户端互通测试。

体力是关键未闭合点：GS缓存32位但PC包只带低16位；仅凭PC包不能还原完整体力。GS32位高位的业务符号、观察者HP比率与绝对HP的转换、移动速度单位、未命名属性及GUID登记策略均保持显式空缺。
