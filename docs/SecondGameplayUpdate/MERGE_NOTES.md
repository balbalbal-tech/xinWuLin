# 第二轮合并范围

第一轮候选 `candidate-parallel-integration-20261008` 的4,680项冻结源码全部校验后仅复制源码。第一轮报告、程序集和r3归档未修改；本候选不复制历史验证目录。

## 精确祖先合并

- NPC走近：以storage-preview叠加已冻结deadline层为祖先，`BusinessMain.StarterStory.cs`做三方合并；保留第一轮任务日志/F6、冷却和deadline代码。
- 生活技能：以冻结original-skill-state为祖先，仅合并四项生产文件及配套测试/来源。
- 效果：以冻结original-effect-contracts为祖先，仅合并八项源码/说明。清理历史验证副本的记录不是删除指令，未据此删除本候选文件。
- `.gitattributes`取精确路径保护并集。原201项资源和五项新原件共206项，实际Git autocrlf=true往返均逐字节一致；这不代表Windows运行验收。

## 整合附加修正

- 制作窗口的打开状态按已有仓库窗口做法，支持逻辑探针模式并对未初始化modal安全判空；探针重置清除其虚拟section。实际UI仍由modal可见状态决定，不改服务端规则。
- NPC控制器增加十二条跨任务日志、背包、制作查询/变更、已有技能入口的边界检查。
- 任务日志渲染验证退出前关闭并释放UI、清除异步测试方法保留的对象引用并等待资源终结，避免验证程序在纹理仍存活时退出GL。此为测试夹具清理，不在正常玩法中插入GC。

## 增量兼容

需要先应用第一轮 `xinWuLin-post-v7-parallel-gameplay-source-core-20261008-r3.zip`，SHA256 `663ccb185763e1f320a26243cb8f18ff089bb2293947ff1be0a999e1d96f3600`。打包应核对实际生产前像，不要求用户目录里存在云端整合记账文件。

新包不得含原GS二进制、存档、临时账号、导入缓存或历史验证大目录，不宣称Windows Lua原生桥已经补齐或已在用户电脑运行。
