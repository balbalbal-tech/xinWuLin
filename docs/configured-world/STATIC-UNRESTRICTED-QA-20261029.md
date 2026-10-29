# 无地图/出生点显示限制：静态模型关键回归（2026-10-29）

最终实际 Client `8cc560f0eac74504c2c201caec250195f057104c5c85390245fc06f92aea5880`，Shared `efac76749a5218320980f9007ca5a548fb97944bf1c21136f8110957331349df`。测试不再将旧 f9 结果套用给新产物。

| 实际组 | 有序检查 | 耗时 | 范围 |
|---|---:|---:|---|
| Static223 | 203 + 20 | 6.770s | map3 原8实例；保留原163+20，新增40比例/朝向节点篡改与恢复 |
| V4 map9 | 49 + 48 | 8.764s | 原型1258/model4052，原源20976–20979四实例 |
| V4 map39 | 37 + 36 | 7.367s | 原型1261/model4052，原源26973–26975三实例 |

三个实际批次均 build0/engine0、无引擎错误、全部私有进程组终止/锁释放、输入与4个Debug产品DLL前后校验通过。Godot实际程序集 Location 为空；验证的是已加载 Name/Version/MVID 对私有磁盘PE，另核磁盘SHA，不声称直接hash内存程序集。

产品以原prototype→ModelId4052/ResourceModel及真实当前registry/source/map/epoch/owner决定显示，不以测试选取的地图或出生点列表决定准入。35个当前registry静态实例的源资格纯组件65检查已通过；本次native实际覆盖其中15实例，另外20实例的原地图回归待独立后续，不把纯策略通过冒称全部native已验。原全配置人口与31完整资源范围也不可混称全地图可玩。

V4采用真实原Parse/RequireMap/ForMapScopedFieldV4和全181/254 roster Mount/Admit，私有fixture配置只将enabled置true，生产false不变。保持实际policy identity、原坐标、Static/noAttack、原wireKind与生命/revision拒绝；隐藏Field不能行动，不能制造攻击动作。

ordinary静态目标只提供真实owner/位置anchor，实际英雄原123绑定track呈现仍工作；HP0目标保持隐藏，可接受对应死亡receipt的英雄动作，但不伪造木桩骨骼/动画，不重复播放同一snapshot。原生SceneTree时间推进观测证明至少一个实际绑定path姿态变化，不声称123track全部变化或还原原GS战斗时序。

**边界**：这是实际Godot原生对象/投影-only MapLoader及受控客户端HP，不是地形导航、Host/TCP服务端伤害、AI、Windows或GPU截图验收。私有fixture未携带其他模型时出现占位不代表生产缺资源。早期V4map9 r1因测试误直接访问internal常量而编译失败、未进入engine，失败保留；r4只修测试内部API读取并增强原资源路径核对，未修改产品或减检查。

`tests/ConfiguredStaticUnrestrictedQa` 提供三组真实C#、原expected、明确ProductBin参数Debug项目、原资产路径/size/SHA清单与脱敏结果摘要。不带构建DLL、原资产、私有存档、token或绝对workspace HintPath；不是独立一键游戏包。参数化项目是包装适配，未另行重编，其C#及断言与实际批次字节相同。必须按README准备私有独立资产、SDK、原预算/双锁监督与失败清理。
