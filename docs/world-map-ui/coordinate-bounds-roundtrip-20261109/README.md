# 坐标步行范围提示与来源判界一致

实际交互缺口位于 `ConfiguredWorldMapView.CoordinateWalk.cs` 的bounds提示：当前 `ConfiguredWorldMapView.Number` 使用 `0.0`，不是旧初始草稿历史问题里的三位格式。地图2的来源minX=0.025405900552868843、地图14的minZ=0.003158570034429431都显示为0.0。Target依然正确地按完整来源double判界，因此照着提示填写0.0会被拒绝。这是显示指导错误，不应放宽目标准入解决。

新增独立 `WorldMapCoordinateBounds` 采用不受当前文化影响的R格式，保证显示文本可解析回原double。CoordinateWalk仅替换构造bounds的一行；输入tooltip和非法草稿提示共用该结果。没有改Target、数值上限、32字符限制、owner/lifetime、Enter不移动规则、实际导航或518准入。精确ID和来源审计的已验证文件未修改。

原始边界来自 `OriginalWorldMapLocalMap`：worlddb SHA256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`、173项scene_info/auto_map_setting校准，来源说明见 `docs/world-map-ui/RESTORATION.md`。R文本是NEW Godot输入指导适配，不宣称原版UI相同格式。先前InitialCoordinateDraft/CoordinateBoundaryNative修正并验证初值字段；本次解决的是同一界面的范围说明，不覆写或重标旧结果，也不重跑冻结测试。

## 验证准备

新纯net8测试直接链接实际helper和173校准，在三种文化下逐一验证四边界的有限解析、bit-exact往返、32字符预算、100000数字限制及原判界；保留地图2/14当前一位小数误导反例，并静态绑定实际bounds变量、tooltip/非法提示与不变Target表达式。首次在协调者独占窗口运行通过10908项断言，编译0警告/0错误；原60秒/384MiB group/320MiB process，原preflight2415919104B/stop2281701376B、32MiB产物限制、runtime.lock与未修改run_bounded.py。

纯测试不是原生View编译/输入、Main/Host或像素验收。随后已在独立新目标中完成下面的当前View层验证；旧冻结/失败测试没有启动或修改，没有引用旧Client/Host DLL。


## 本轮纯测试结果

实际173来源地图×3文化四边界全部往返原double；旧0.0提示在地图2/14低于真实边界的反例也通过。10908检查包含实际View消费位置静态绑定；不等于10908次原生点击。guard总3.01秒、exit0、无触限，group峰值304560KiB、单进程154936KiB。disk pre10538135552B、minimum10537697280B、after10537693184B；局部测试产物344064B。锁已释放，无失败或重跑。原日志保留，发布副本first-01.log.txt与guard/disk结果、源SHA256见本目录。发布仍暂停。


## 本轮当前View原生验证

独立 `tests/WorldMapCoordinateBoundsNative` 编译当前完整View及helpers与测试Probe，共33源；运行核验每份源的PDB SHA、PE/MVID与PDB配对，View与formatter归属本次实际程序集。自包含源码编译，无旧Client/Host DLL。只读复用先前成功map-current-ui-direct-stage的原字体、原图资产，准备及运行后哈希相同。

首次272项检查通过，编译0警告/0错误，日志无引擎错误。正常View路径在1920与560宽覆盖地图2、14及当前保留原图中bounds文本按实际字体测得最宽的86：GetTooltip返回完整准确边界，非法草稿提示全文不截字；窄窗口真实Label换行并且geometry有足够高度、位于详情视口宽度内；四端点填回原生输入后通过指针按下/释放产生精确同步坐标请求，事件结束所有权退休。源下界外相邻double仍被拒绝；Enter不请求移动，关闭/替换旧控件及owner epoch变化退休旧激活。

全173源校准中文字最宽为163，但当前资源没有该图原图，正常View本来不创建坐标控件。测试先验证这一缺图分支，随后仅以反射调用实际BuildCoordinateWalk建立隔离控件，验证1920/560宽下全文及geometry，且不提交坐标请求。这不证明163正常入口、原图、导航或准入可用。没有伪造图片、放开玩法或改518。

原guard60秒/768MiB group/512MiB process、原磁盘preflight/stop和32MiB输出限制均保留。单次19.31秒、exit0、无触限；group峰值433332KiB、单进程269864KiB。disk pre10531852288B、minimum10529361920B、after10529427456B；当次专项最终2342912B。运行结束释放锁，无失败或重跑。`native/`保存通过记录、geometry、原日志副本、guard/disk结果及源身份。

边界仍是View组件native文本/geometry/输入，不是截图像素、Main真实玩家、服务器寻路、网络或所有地图玩法验收。本地候选保留，发布仍暂停。
