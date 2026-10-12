# 复现服务页到原生节点的检查

使用.NET SDK8.0.425、Godot4.6.3 stable mono以及Godot对应官方NuGet包。先构建Debug Host，再构建Debug Client，最后构建tests/CombatTestSourceIdentityHost项目；其SourceRoot显式指向当前完整仓库，默认值也为仓库相对路径。Client项目须包含此包两个QA C#文件和场景。

运行服务测试程序集Jianxia2.BusinessHost.Tests.dll，两个参数依次为仓库绝对路径和尚不存在的绝对输出目录。程序负责创建输出目录，执行真实本地服务/持久化准备、前往105和26页编码。核49项有序PASS与manifest.json。QA owner/contact放行及场景菜单适配明确属于测试接缝，不冒充完整BusinessServer构造或网络登录。

然后设置JIANXIA_SOURCE_IDENTITY_INPUT为刚产生的manifest.json绝对路径，JIANXIA_SOURCE_IDENTITY_OUTPUT为另一个尚不存在的绝对目录。用已构建Client运行Godot：--headless --path <仓库/client> --audio-driver Dummy res://QA/CombatSourceIdentityProbe.tscn。不要提前创建节点输出目录。

原有资源必须齐全，尤其client/SkillVisual/Presentation/luohan-rabbit-impact-placement-v1.json（1233B，SHA256 00d86530951069cabb349e61b1ed44baf6e798975519f32d627591cab829b0d6），以及35/36/39原profile、纹理、声音、1011角色和10025白兔模型。不得借别的技能资源或放松来源映射门。

核result.json passed=true、checks=30、五组均passed=true、failures为空；精确顺序见tests/CombatTestSourceIdentityHost/NATIVE_EXPECTED_ASSERTIONS.json。正例先原字段记录后断言，各组清理隔离；13份诊断检查点须是最终结果前缀。任何单组失败仍为整体失败。记录实际加载DLL SHA/MVID并在运行前后核对所有依赖、Shared副本和PDB对应源码。

此测试只验证实际服务页/客户端能力传递及引擎节点、自然时间与单次消费。完整联机、实屏像素、其它角色/目标模型与未绑定技能的原版动作和FX仍须单独测试。替换实际Host版本后，应重新连接并重新取得完整技能页再做用户侧验证。
