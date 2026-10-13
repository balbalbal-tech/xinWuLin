# slot5完整caller独立审阅

## 结论

PASS，可纳入隔离原GS同步内核。原caller0x530a04全部18项和已闭合helper532b2e匹配；不是Host接线或GS↔Unity翻译完成声明。

独立源码oracle在18:13:18 UTC冻结309个基础用例，18:16:07 UTC冻结最终9个linked/reset场景24次调用；冻结前没有读取slot5候选/production源码。随后只读review候选代码、测试adapter、真实运行证据与变体日志。reviewer没有取得SDK、没有执行原GS或编译运行候选。

## 源码核对

- 17个attribute来源先读source32、保存局部、再读cache，判异复用单读值。逐项index/cache offset/selector与原始bytes一致，无预聚合snapshot或dummy getter。
- 第4项cache32先读，然后owner+92a90读取，判异条件二读且不重比较。两个读映射到NEW托管读取端口，明确不是原native callback。
- 入口没有“owner必须非空”的提前保护。NEW owner==0异常只在第4项已读cache、即将原首次owner字段load时触发，保留前3项成功写入；前3项提前容量失败则不触达该保护。
- resolver外层flag与内层flag分开读取；index负值判断前global/pool读取照样发生；index0合法，pool count signed32比较，读取正确array与owner身份。
- 16个signed16 cache与完整raw32比较；两处DWORD cache完整比较。selector44缓存完整32位且仅一对low16；selector47发46/high16再47/low16，并保留count3拒绝的严格余量。
- 最后一项无虚构bool返回或追加后继续调用。原caller残留寄存器没有被包装成稳定返回码。
- helper旧模块原样复用；无新的清count/pending、外层flush、slot推进或网络发送。
- cache/pairs/count形状与alias检查明确属于NEW适配层有效域约束，不冒称原异常域行为。

候选core SHA256：b88141d0ad9dc9265e72c277ce44efa9ec884497da0d26bcd07e260f3fe2fd45。

## 真实测试证据

已复算全部333次实际调用报告的ID、完整448B最终statehash、真实source port事件JSON hash及调用数，与冻结oracle逐条相同。测试adapter直接调用候选core，由真实IRecovered ports记录事件；每个port事件包括输入实参、读取ordinal/value和读取时checker全镜像hash。

最终完整448B bytes在测试内直接比较。source先后读通过17个attribute cache变动hook与owner相反次序hook观测；prefix state、poison第二读、owner动态第二值、strict双pair容量、窄cache稳定重发和仅清count的linked行为均有覆盖。

oracle的helper attempts、内部写序与stop stage只是参考诊断，测试没有将它们伪造为actual动态事件。helper内部写序以静态审阅及旧helper核回归支持，不能把port trace夸大成逐CPU指令trace。

结果：

- 309基础用例
- 9 linked/reset场景，共24次调用；6个多调用链与3个单次reset边界场景
- 16个NEW防护用例
- 3008次slot5验证断言
- 25个行为突变均编译成功、测试失败；4个missing/empty fixture完整性负例失败
- 变体还原后333调用与16 guards再次PASS
- scalar helper旧核：14,079,507 helper调用，50,094,729断言PASS
- attribute packet旧核：1,179,894断言PASS
- cache reset旧核：17,588,317断言PASS
- 8个资产文件核验、空NuGet源、0包依赖、仅已安装net8 BCL

核验了每个负例/还原日志的bytes与SHA256，并核对15个旧依赖源/暂存副本全部恢复原hash；core overlay与staged也相同。没有把“变体未能编译”计作杀死测试。

## 审阅中修正

发现并由实施者修复两个测试adapter差异，冻结oracle未改：

1. source_hooks.ordinal省略时必须默认1；原adapter会取null导致NRE。
2. 独立reset边界场景允许单次调用；原adapter一律要求>=2。其余6个真正链式场景仍保持多次调用，整体24次调用逐项复核。

修复后真实证据与全部冻结期望一致，没有发现阻塞core源码问题。

## 仍然禁止宣称的完成项

Host NPC/owner身份与生命周期、真实17属性/owner+92a90生产点、GS↔Unity翻译、scheduler/pending flush/发送链仍未证。冻结NEW32/36没有接线。本评审支持完整隔离契约，不支持production-ready或原GS已运行声明。

独立oracle canonical原来位于gs-slot5-readiness-20261013/oracle。可原样rename进正式overlay并由旧路径relative symlink指回，但必须逐hash确认冻结manifest不变，不能复制第二套fixture或修改expectations消除失败。

新增可移植reproduce.py/negative_tests.py入口据实施者说明仅语法检查；实际运行证据来自本轮run-tests-local.sh/run-negative-tests.py及其日志。此review不把新入口标作已端到端执行。

## 复算

python3 gs-slot5-caller-independent-review-20261013/verify_review.py

VERIFICATION_RESULT.json是该只读复算输出。STATIC_REVIEW.json记录首次源码核查，ACTUAL_EVIDENCE_CHECK.json记录333次真实证据的独立hash复算。原始source静态可另重放gs-slot5-readiness-20261013/verify_static.py。所有检查都是读证据；reviewer未占SDK、未上传Git/Library。
