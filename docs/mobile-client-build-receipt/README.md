# 第二客户端成功构建记录（NEW）

现双击客户端的「2 第二客户端复用」只核 DLL/导入目录存在。这不能证明它们是更新后成功生成的；失败构建留下的旧产物也可能通过。新记录仅保护当前 Windows 启动流程的构建代，不改变网络、游戏存档、资源按文件名加载或任何 profile 能力。

## 最小规则

- 「1」拿到既有独占构建锁后，先撤销旧成功记录，再执行原 `dotnet build` 与原 Godot import。两步都自然成功且代码元信息未变化，才在同一独占锁内临时写入并原子改名 `runtime/mobile-client-build-success.json`。
- 记录保存随机 generation、仓库绝对目录、可用的 Git HEAD、client/shared 代码与项目配置的相对路径/长度/UTC mtime、当前依赖清单中的项目 DLL SHA256，以及生成导入目录的文件元信息。当前实际项目是 Client/Shared/WorldProtocol/AttributeProtocol 四个 DLL；从真实 deps.json 项目项枚举，未来新增项目 DLL 不会只因固定旧四项而遗漏。
- 「1」转为运行期共享锁后再核自身 generation；「2」在同一共享锁内核成功记录、源元信息、输出及导入代，保持该锁至客户端退出。失败只提示关闭客户端、选1重新构建；不自动构建、写存档或关闭用户进程。
- 代码新增、删除、大小或时间改变会失效。Git HEAD 改变时额外只查代码/构建配置差异；资源单独提交不因 Git HEAD 不同被当身份不符拒绝。没有 Git 的普通目录仍按文件元信息及输出记录工作。
- 现有可复用档沿原构建锁；补齐旧 `TwoPlayer` 的遗漏：它本来允许 `SkipClientBuild`，现在同样进入共享/独占锁。其它非复用档的启动方式与所有能力/profile分支保持原样。
- 原源代码与纹理/模型不做全仓内容哈希。SHA256 仅核本次成功构建产生的项目 DLL 与 deps/runtimeconfig；原资源内容不进入此门。

## 范围与限制

这是有限的构建复用校验，不是安全或防篡改系统。只覆盖当前已核 client/shared 项目闭包及常规本地文件；显式项目/代码引用跳出这两个目录会拒绝，需另行扩展。目录 junction/symlink 目标、外部或 SDK 隐含导入、任意 MSBuild 动态引用不声称全量求值。非 Git 树（以及同 HEAD 的未提交修改）若人为同时恢复文件长度和 mtime，可逃过纯元信息变化检测；不为此引入全仓内容哈希。Git 历史不可读时无法证实代码无改则拒绝复用。记录存在并不声称当前资源完整或视觉正确；构建/import 的自然退出仍是原流程判据。

安装此更新前的旧产物没有成功记录，因此首次选2会得到明确选1提示。不会静默生成“成功”记录来认证这些历史输出。

## 有限检查（2026-10-18）

仅实际 PowerShell helper + 临时合成项目/输出：缺记录、构建失败、四程序集、增删改源、构建中变化、导入变化、generation、共享/独占锁、非Git与可用时临时Git代码/资源差异。不启动 .NET SDK/Godot，不把合成 DLL 当编译成功。独立 helper 的实际 PowerShell 首轮24、补充 Git 版本不可读拒绝后25检查均自然退出0；含临时 Git 三项，未跳过。又只读当前 live 树985项保守源码/配置元信息与真实四项目引用闭包，未写该树记录。日志为 `integration/validation/mobile-client-build-receipt-{first,second}.log`。随后对从实际launcher提取且字节不改的 `Start-RepeatedClient` 函数，用显式编译器/import/game命令替身运行，首轮34检查自然0；补充损坏记录的GitHead必须为null/40–64位hex拒绝例后，完整35检查自然0。真实调用次序涵盖先撤旧marker、build/import后发布、共享锁内复用、源变化拒绝、build/import失败无marker及finally解锁。此检查没有启动SDK、Godot或游戏。刚成功的联合Godot实际deps另只读证明项目DLL确为上述四项；没有给真实树签成功marker。


### 完整整合树轻量复核

在本地菜单22已封的 `integration/mobile-tumo-live` 精确应用本批4叶 revision2 后，实际运行同一 `tests/MobileClientBuildReceipt/Check.ps1 -Root <该完整树>`，35项检查自然退出0。日志 `integration/validation/mobile-client-build-receipt-merged-first.log` 与同名 `.exit` 保留。编译器/import/game仍为测试中显式命令替身，未启动SDK、Godot、游戏或完整构建。

本批4叶、已封菜单22的4叶和原两个BAT共10项在该次检查前后SHA256完全相同。当前启动器相对屠魔live前像的差异逐字等于已审窄补丁，仅成功记录与构建锁锚点；菜单、能力参数、profile分支和两个BAT没有变更。真实项目输出读核证明与此前四程序集记录仍单独保留，不将它当作本次Windows完整构建验收。
