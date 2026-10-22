# 原GS任务契约可重复提取

构建期工具 tools/extract_starter_story.py 从旧GS固定提交 5988037fa7f800370581c30c23d3b12a37655a9c 的原文件重建现有 first-slice-source-contract.json。没有读取现有契约作为模板，没有运行旧GS二进制，没有修改运行期C#或任何生产JSON/pin。

## 来源与权威

现有manifest本身按既有SHA256固定，所列10个原文件全部验证长度、SHA256、Git blob ID及固定提交URL，任何一项不符立即失败。五个原表按生产reader相同的严格GBK解码，原Lua仅严格GB18030解码并识别有界已知布局。缺失或新的Lua公式不推测执行语义。

唯一任务范围是已支持261–263。提取主表的接取/完成条件以及接取/奖励动作引用，自动收集对应原行；依据任务ID和对话阶段选择原对话；从Item奖励描述符选取装备0/0/10015，不能按相同名称误用0/0/1。保留原行号、空单元格、尾空格、全部对话列及字段标题。任务槽及完成位布局从原Lua常量、变量数组及ceil/mod及零余数映射公式推导。

scope、creationBoundary、缺失stackLimit说明等属于明确的分析说明，不冒称旧GS原始配置。NEW初始等级/经验/门派/现金边界仍标NEW；现有Mobile仅261/10EXP准入不变。本工具不是任务注册接口，不能凭新增JSON行开放任务。

## 执行

python tools/extract_starter_story.py --check

默认仓库根从工具位置解析，也可 --root 指定隔离checkout。无 --check 时使用原字节重新生成，输出通过临时文件+原子替换写入；--output 可以写隔离fixture。--check只读比较，发现旧提取物漂移拒绝且不改文件。

生成内容必须逐字匹配已发布契约SHA a75fd44be6a86cf01f2ff8c41b9fa851c09b335d0d8d40411f11ae534dc19eec。更换旧GS来源、扩大任务范围或改变契约布局必须另行审查，不会自动更新生产信任pin。

python tests/StarterStoryExtraction/test_extractor.py <repository-root>

20项提取测试涵盖重复生成、删除现有契约后仍可生成、10源文件逐一篡改、manifest篡改、缺失文件/引用、重复任务/条件/动作/引用/对话/装备、Lua位边界/公式变化、尾空格/空对话保留及CLI生成/漂移/修复。原258条件、动作、旧剧情、Mobile与冷读回归另列证据；不将生成工具单测视为游戏运行验证。

## 本轮验收

基线为正式258提交 c6d566e3c75467945078fa9383f5c78bb7a70291，tree 560e19c41560584c854a14a99b5e5f6aab562212。旧GS来源提交与重建工程基线是两个不同身份。固定GS提交的实时script/settings树已逐一比对现有10个源文件blob、大小及本地内容；未执行任何旧GS程序。

本轮隔离checkout重新编译4个测试项目，均0警告0错误。提取20、原条件46、动作44、旧剧情108、原Lua条件11、真实Mobile261与冷Host30全部通过。原Lua只在现有测试宿主中提取5个条件函数并mock原生API，不将此称为原GS整机验证。真实Mobile仍只验证261/10EXP，没有开放262/263或新成长域。一次原Lua辅助命令缺少库和报告参数，保留失败记录；补齐参数后完成11项，不把命令失败当成功。
