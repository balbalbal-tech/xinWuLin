# 独立只读复核记录

另一只读审核者基于完整原始objdump、CONTRACT与静态核验独立检查。复核时执行的是Python字节核验和只读objdump，没有执行/仿真原ELF、调用SDK或改production。

结果：核心语义未发现错误。6段重新objdump与冻结asm一致；8项顺序、全部DWORD cache、两次getter、owner未消费但读取链保留、双pair count<=2/单pair<=4、写序和无稳定caller bool均正确。八个NPC偏移与`0x1c0+4*index`一致，完整/局部reset的0初始化与上游INIT_CONTRACT一致。

复核提出并已修正：

1. CONTRACT明确第二次flag为0时`0x5ffbb3→0x5ffbd9`短路，不读取owner index/GOT/pool。
2. 将int0/1返回明确限定为append helper0x532334；flag返回0/0x200、getter raw32、resolver可空指针。
3. 补pending物理布局公式与count偏移/宽度。
4. 静态脚本不再允许CONTRACT缺失仍PASS，新增全部source offset、比较点、selector wire列表/容量、helper出口、主要容量和cache写入指令锚断言。
5. 核验结果明确限于源字节及选定控制流/契约锚；完整语义仍为人工静态审阅结论，不宣称已由脚本自动形式证明。

范围限定：本复核没有生产实现测试、Host接线或网络运行验证。修正后的回归结果见VERIFICATION_RESULT.json。

## 独立oracle追加复核

同一只读审核者在不读取production的前提下，另行检查oracle_model.py和输入生成器，独立重算全部223条并另写只读语义核对，确认端口顺序/次数、cache先读与mutation前后状态、两次flag短路、signed pool边界、严格双pair容量、single全32cache、首拒绝停止和最终448字节均吻合。SAMPLE与完整fixture一致。

确认fixture SHA256：`22a29f590d1c19b218f54f019bf75ccdc36dc15cc82c44788d189a8da23cf17c`。审核提醒stage8的helper_rejected_stage8仅为诊断，不能要求production返回或上报该标记；现FORMAT/model均如此限定。

连续16组linked fixtures是在这次独立重算之后增加的；其源输入复用上述已审case，二轮仅将一轮预期状态count外部置0，已由verify_oracle.py逐组自检。不要将223条独立审阅扩大成新增16组也已由第二审核者逐条复算。
