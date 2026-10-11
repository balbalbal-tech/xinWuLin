# 文殊出云腿：独立原动作与四层粒子兼容模块

本批发布 GS39 / Unity11073 的独立表现模块及测试。新的真实 producer 已通过纯测试2787项、原生 headless218项，并同次回归旧35/36表现59项。客户端编译0警告、0错误；所有阶段自然退出。身份和完整断言见 VALIDATION.json。

## 已实现与已验范围

- 使用固定原客户端资料对应的 skill_sl_3007_m1 动作，123条原位置/旋转/缩放曲线，绑定实际1011男性骨骼的41条路径。没有把普通攻击重命名为技能动作。
- 使用 sfx_sl_skr3007_hit 的双原mesh、双原PNG、原UV/材质变换及四个启用粒子层。原顶点/索引数分别24/36、66/66；原根粒子容量为0，不产生额外第五层。
- 保留各层0.05秒延迟、原持续时间/粒子寿命、容量1、burst1/rate30、速度0、原缩放曲线、UV动画关闭和原主材质槽。禁用的trail槽不被画成第二遍粒子。
- 原 shader 的 SrcAlpha/OneMinusSrcAlpha 混合、双面、关闭深度写入，对应本Godot材质声明。实际shader参数、mesh数组、PNG尺寸和mipmap存在性通过原生读取测试；未做屏幕像素或Unity渲染对照。
- 对象范围：真实1011男性角色和10025白兔的原$hit/1挂点。未借35/36对白兔的位置补偿；10001和其他四种目标的39受击效果未验证。
- 实际测试覆盖旧owner退休、新owner抢占、死亡、39→35/36及35/36→39、合成视图的原生节点退出、同entity ID的新原生实例，以及动画播放器先于Actor被释放的边界。

## 明确的NEW兼容策略

1. 原动作最大key时间为0.43333337秒，序列设置StopTime为1秒。本模块保留尾帧到1秒，之后回idle；死亡、抢占、显式退休、视图退出立即打断。原Unity使用运行时clip.length/speed和服务器SpellStop，尚无原Unity实机时长对照，因此1秒是保留序列设置的兼容策略。
2. 发射使用固定连续时钟、容量满时保留存活粒子、空位时补发。这里按已声明的NEW调度测试，并非声称Unity原生发射浮点/种子消费完全相同。
3. 圆盘形状使用原半径0.06、原seed输入和自定义xorshift32；粒子旋转使用声明的ZXY兼容顺序。随机空间分布、逐粒子朝向可能与Unity实机不同。
4. mip生成/选择为Godot兼容实现，原Unity导入后的mip字节和最终混色画面没有验证。原材质UV scale/offset仍保留。
5. 根效果原寿命1.5秒。测试中手动推进表现delta，不代表真实地图中的自然wall-clock上界。

## 当前尚未接入的内容

- CombatTestVisualReceipts和实际地图adapter仍只接35/36；本批没有39真实Saved接线、快捷栏触发或地图105原控件运行。
- 原GS39怒气/前置连招、派生184、多击、范围、羁绊等玩法机制未恢复。服务器能执行NEW单次代理不代表原玩法已实现。
- 没有新增音效，也不借35/36音效或烟雾代替39资源。没有完整Unity粒子/像素等价或原地图画面声明。
- 当前独立控制器的调用方须给同一Actor持续递增的owner，包括替换控制器时。真正地图接线所需actor分配lease和chant-only退休属于另一个后继候选，不在本批测试或发布文件中。

新增ActorView.Wenshu partial通过已测试的一项 SourceSkillHoldsAnimation hold条件与现动画系统相连；除此以外没有改既有动画流程。原35/36同producer59项回归通过。

## 复现

在仓库根目录、已有.NET8和Godot4.6.3 .NET环境中：

    dotnet build tests/CombatTestWenshuSource/CombatTestWenshuSource.csproj --configfile tests/CombatTestFeedbackNuGet.Config
    dotnet run --project tests/CombatTestWenshuSource/CombatTestWenshuSource.csproj --no-build

配置为已发布的112B文件，SHA256：7d59a339f0f6022f0710d690fe52e2a0f868519847651f6c10f6c9ff1bd7213a，与受测producer的NuGet配置原字节相同。

随后按仓库客户端配置构建 client/Jianxia2.Client.csproj，并使用.NET版Godot：

    godot --headless --path client res://QA/WenshuSourceProbe.tscn

可用 JIANXIA_WENSHU_SOURCE_QA_OUTPUT 指定QA JSON输出目录。成功结果必须含实际加载程序集证据、218项完整有序assertions、无cleanupErrors及明确的未覆盖标记。不能只以退出码0替代日志/资源/producer检查。

原资源来源、Git blob、SHA256和动作终点原代码链见 SOURCE_PROVENANCE.json。wenshu-source.json按原始bytes校验SHA，Git工作区须保留该文件字节，不得做CRLF转换。
