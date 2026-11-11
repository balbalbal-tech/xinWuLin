# 默认14背包→装备→返回背包：可移植组件测试

发布内容为[测试目录](../../tests/qa/equipment-inventory-navigation-20261111/README.md)中的原样已编测试源码、已实际执行的Python配方入口与Bootstrap、完整Golden语料及相对路径来源核验。生产源仅从仓库引用并验hash，不复制生产源或Shared二进制。本批没有生产行为修改。

## 实际验证

- 20场景、113导航断言和397条Golden14-v2 wire断言通过。编译、fixture、外层监督进程均exit0。
- 新配方入口实际生成编译/运行参数，新Bootstrap实际加载已验Shared。16个PDB文档及嵌入源、Shared271源/11资源、684保护项和SDK4704文件独核一致。
- 保留9条fixture警告：8条CS0649、1条CS0414；无error/info诊断。
- 本批新PE：ba4dc899be76a10b40fc12f4bf3ce72cdcf32d1b924d081deff823780d42d228；PDB：b55d95e83b5de39db787cc8fe2e2065eabc5ef76cb2aabc44f8769327e55e738。
- 实际结果收据SHA256：d8178552ded18f2598b65339efc591cfac7d34bd832ff37e3efc3a955ad401b5。实际证据索引SHA256：32fb272647bd6e5dc1814f414799b2a31adb7ad0f0cfb9f8384c6f643bd3be93。监督清退、锁释放、最终稳定计账均完成；runtime及外层证据合计753664B。

## 精确版本与边界

编译输入基线为031072598611092e3f40d5339e8a6569fe071e36。执行前核过5c5b14b3；发布准备另核54f09c3d06f0c92beca417f124b027f48f084e13：六个直接生产文件和五个摘录来源未改。后者修改了其它Main/All31/Lobby/Launch及技能入口，不能把本组件结果提升为新技能整合或完整Main通过。

新check_sources.py仅做Python只读核验，79项静态自测通过。实际来源字节由显式本地映射读取，真实文件路径/逃逸拒绝也已测试，未物化完整仓库。它验证五个Main/UI来源的完整hash和十三个摘录，以免未来摘录漂移仍被当当前Main。它没有改动已编C#或已执行prepare.py；它的自测不增加C#覆盖。

真实reducers、codec和返回回调与明确的transport/UI/owner替身共同运行。仅默认14，不证明22导航、Godot调度/渲染、完整客户端、真实Host/Store、存档提交或玩家流程。原fullMain未完成编译及45Content缺项不因本测试消失。跨请求背包/装备根仍非原子，真实Unknown不解锁或自动重试。

Shared及其源/资源证明仍是外部前置条件；入口明确检查这些输入。此包不是一键整仓构建或通用资源守卫。
