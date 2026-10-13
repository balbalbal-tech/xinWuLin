# 后续独立实作复核计划

## 可复用交付

实施应消费 `CONTRACT.json` 和已冻结 `oracle/expected.json.gz`；它们是静态衍生依据，不替代原源证据。reviewer先核source/oracle哈希，再验证实现源码和可执行测试，不在被测实现内部调用Python oracle来假装正确。

独立模块正常验收需要一起覆盖：

1. 真实实现名称查表→signed index pool→nullable opaque identity；完整 evaluator；signed8 hash；13B little endian encode；caller编排。
2. 原有 checker slot/pending不动；所有 gate正常早退保留原状态。七条changed entry都发13B（不套五pair上限）。
3. 输入源必须包含record原字段与可变override状态，不接受唯一“给我关系值”的stub入口。sender作为明确外部边界可注入，不能注入已编码结果替代encoder。
4. 219场景/401次调用逐一比对packet序、cache、override删除、pending和slot。记录型测试证明gate顺序、左右lookup即便左miss、cache提交→两hash→cache reread→sender/owner/link reread→发送→iterator。
5. 1,280名称hash与121 pair-key向量全部比较；distinct-name hash碰撞fixture必须保持两个record身份。
6. 真C#实现（若采用C#）应使用显式unchecked固定宽度算术，signed8 conversion、uint32阈值、int32比较、int64expiry均不依赖项目checked设置。
7. guard测试明确标为NEW工程保护；不能用无NUL、>63、pool内存缺失、非法state等保护行为冒称原GS完全等价。
8. 0/1/-1/其他正常sender返回都忽略，不重试、不回滚、不提前中断其余entry；异常注入只查没有发明恢复政策，不称原异常完全等价。

## 推荐编译通过的语义负例

每项应由独立测试杀死，而不是只靠编译错误：

- Hash用unsigned byte、把unsigned阈值改为signed、漏一次减阈值、漏uint32环绕、漏末尾XOR、NUL后仍hash、大小写折叠
- pair用unsigned32排序、两端先mask16、改为bitwise OR而非32位加法、按有序左右而不sort
- record名以hash作为identity、pool把负index当unsigned、pool上界改成<=、按字段而非opaque handle判断相同
- evaluator同handle仍查override、同handle返回1、override.key用signed排序/查找、expiry==clock仍有效、expiry用unsigned64、expiry0仍读取clock/到期、遗漏到期erase、先fallback后erase、wrong-side fallback
- caller任意缺record不归一1、override零值不归一1、负关系钳制、负cache仍lookup、缺左record就不查右、cache判同仅低16
- cache在sender成功后才更新、sender返回0回滚/停循环、预批所有packet、五条容量上限、把0x88转pending、交换左右hash、value使用过时cache、payload错误padding/长度/字节序
- 相同value就跳过整个evaluator（遗漏到期删除），第二entry使用旧override快照

## 超出本次正常域

不要求实现原std::map节点、allocator、异常展开或失效指针行为。序列化有效逻辑容器即可。任何Host、NEW32/36、真实sender与名称编码翻译仍需独立证据/授权范围；静态核心通过不等于网络互通完成。
