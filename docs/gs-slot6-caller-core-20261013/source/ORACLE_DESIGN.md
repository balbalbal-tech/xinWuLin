# slot6 独立 oracle

完整源oracle已在未阅读slot6 production前构建。见 `oracle/FORMAT.md`、压缩fixture及 `oracle/ORACLE_MANIFEST.json`。它由源契约人工模型生成，再经第二套事件回放核验；不执行/仿真GS，不导入production或使用SDK。

- 260独立调用：9项×count0..5、全部相等/全部变化、判异第二值回旧cache、全部来源位型、1/2 cache先与后7项source先的突变探针、owner各种null/有效/无效边界、packed两半独立移动值、41除60golden、70 fullcache/lowwire。
- 67双调用：稳定raw32收敛/重复、失败后仅drain count再试、负除60越过signed16界限及上限。
- 1组四调用：全9项变化后的同源跨轮推进，count5→5→1→0，每次从第一项重新读起。
- 8组reset双调用：真实full/partial reset在full448字节视图上的写入边界，含+146=2、partial保留九cache、owner gate。

共414次caller。所有source load通过NEW原始read-port暴露；这不意味着原load是native callback。模型记录每次read的前态/可选注入后态、最终checker全448字节、消耗次数、同源helper诊断写序。candidate不可用expected重建任何可变状态，也不可把helper诊断或stop_reason冒充其实际观察。

fixture只有一份canonical压缩副本；gzip mtime0，manifest同时固定compressed与uncompressed JSON字节hash/size。缺失、截断、空文件、空场景必须测试失败。体积通过压缩下降，不删覆盖率。

这些fixture验证原caller/已闭合helper/同源reset语义。它们不证明NEW对象身份、真实producer/Host/scheduler/transport已经接线。无权限、坏handle/坏count的NEW安全保护需独立测试并记录偏离。
