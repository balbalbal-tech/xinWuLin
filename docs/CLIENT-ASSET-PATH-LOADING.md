# 本地客户端资源按路径加载

客户端展示资源不再要求与历史文件的SHA256、单文件原始字节数或原场景总字节数完全相等。JSON的LF/CRLF、缩进变化和可读的本地展示资源修改可被加载，无需转换回历史字节。

影响范围：泉州Station配置与场景资源；男/女角色、NPC、训练目标与兔子；模型实际加载/缓存闭包；字体；GS35/36展示资源和纯展示商店表。代码中的历史hash表可保留作来源记录，已不参与这些资源的本地准入。技能视觉随机种子哈希、协议模式声明、服务端Lua原件校验、账号/存档/玩法/网络回执均不改。

仍然要求文件存在、路径在允许范围内、没有链接重定向、文件大小和加载总量有上限；JSON格式/重复字段、glTF版本/本地buffer和纹理URI/实际buffer长度、必要字段、PNG/字体格式与引擎解码等依然检查。固定支持的模型名、模型骨架/socket/动画布局和有限资源闭包仍需兼容，不能靠改文件名把不兼容模型当成已有角色。解析或缺文件错误包含相关路径。字体保持Godot虚拟文件读取，以兼容PCK资源。

更新源码后使用现有 Run-BusinessClient.ps1 重新编译并启动客户端。无需因此重新生成Lua桥、删除存档或改变服务端参数。客户端读资源期间不要同时编辑这些文件；改资源后重启客户端以清除旧缓存。

## 回归入口

- `dotnet run --project tests/ClientAssetPaths -- <仓库根目录>`：真实原始Station闭包，独立临时资源变体、缺项/错格式/路径/容量拒绝。
- `dotnet run --project tests/ClientSkillAssetPaths -- <仓库根目录>`：技能JSON换行、可读资源修改与结构/容量拒绝。
- `dotnet build tests/ClientAssetModelProbe/ClientAssetModelProbe.csproj`，再用Godot4.6.3.NET运行 `--headless --path tests/ClientAssetModelProbe -- <仓库根目录>`：独立临时模型闭包实际导入、修改后加载、缓存、缺文件/错误URI拒绝。

这些测试不操作玩家存档、不启动服务；测试夹具与生产资源分开。Linux测试结果不是Windows实机或完整游戏画面验收。历史资源来源/校验报告仍描述当时原件，不能用来声称修改后的本地资源仍与原作完全一致。
