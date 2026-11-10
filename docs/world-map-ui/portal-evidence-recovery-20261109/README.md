# 当前源候选：区分未知入口资料与已核验拒绝

回收来源是历史提交 `1c83f7ec7`，以及文档审计确认尚未恢复的本地接续提交 `a226bf1d6`。两者feedback文件相同；后者View上下文已有portalFilterRows，不能拿其整文件覆盖当前View。其40项纯检查与4项静态绑定是历史结果，不是本次当前源验收。本次准备独立override与integration.patch，**未覆盖生产View/feedback或已验证exactID、bounds、source-path文件**。恢复发布/整合前须重新确认patch基线哈希。

当前 `New_ConfiguredWorldMain.BuildWorldMapCatalog` 确实给允许范围内但未被所在地图roster核验的保留来源连接设置AvailabilityKnown=false；路线提示和入口详情应表达同一种证据。候选让未知行/tooltip显示“待核验、是否可通行仍未知”，不再把来源说明伪装成诊断码；已知拒绝仍保留原Blocked解释和诊断。Available、Disabled、RequestPortal及所有回调门保持不变。只读资料不能升级成传送权限，不猜开518。

与旧提交不同，本候选保留原5参数WorldMapActionHint的CLR方法签名并转发至显式6参数重载，不是只靠optional参数保持源码调用形式。新增反射签名/参数非optional和已知状态转发一致性检查。未知current/remote/scope的文字只解释现状，不触发导航或任何副作用。

## 验证范围

新纯目标为当前Catalog与override feedback重编译，保留历史行为断言并增加兼容/门检查；静态绑定核对生产基线未变、override动作/Disabled原段逐字相同及两处证据位传递。原生目标编译完整当前View/helpers与两个override，验证真实label/tooltip、当前图/远图、scope/owner更替、已知拒绝/可用入口及旧控件回调，记录PE/PDB/源码/原资产身份。两者已在本次独占窗口按顺序首次执行通过，详见下列证据。

没有全Client/Host、真实服务端转图或像素验收计划。原成功fixture仅供应已核验原资产，不借旧DLL宣称新源码生效。旧测试/旧失败成果不覆盖、不重跑，所有候选都留在现有共享clean-clone下的小目录，不创建worktree或分支。


## 集成基线

在exactID本地提交5b8f5ed605a3cb62c6dfce166d529f539c5ed774后，只读复核两个生产文件仍与base-input-sha256.json逐字节相同；该本地提交尚未在远端验证发布。候选仍仅3个窄hunk：feedback方法段、View状态label、View动作tooltip参数。原filter/resize及坐标bounds文件不改。

## 本次首次验证结果

- 纯目标：52项C#行为断言及5类静态快照/接线检查通过，0 warning / 0 error，3.26秒，峰值group311980 KiB / process161040 KiB。见[pure日志](pure/first-01.log.txt)及独立result/disk记录。
- 原生目标：97项通过，33个当前源文件，0 warning / 0 error，12.54秒，峰值group452788 KiB / process270044 KiB。见[native日志](native/first-01.log.txt)、[PASS](native/PASS.json)、[源码/资产凭据](native/receipt.json)、[真实控件文字](native/native-text.json)。
- 原生覆盖受控Catalog内未知当前入口、未知远图入口、已知拒绝、scope变更、抵达仍不能把未知升级为可用、权威目录刷新后合法点击、owner epoch及关闭窗口旧控件回调。真实指针触发两次合法请求，未知/失效控件不发送请求。只验证View层，不证明Main/服务端实时目录或屏幕像素渲染。
- 源码/原资产身份在native前后均核验不变，原5参数CLR签名保留，新增6参数显式重载；原生产文件仍未应用patch。候选源哈希见verified-candidate-sha256.json。
- 原guard SHA256为30bdf1313d7f0460100a000e0bde6880e315e80e3573aa6a571aa0684f614139，保持纯60秒/384MiB/320MiB、原生60秒/768MiB/512MiB、preflight2415919104B/stop2281701376B/32MiB预算及同一runtime.lock。两目标均exit0、bounded_failure=null，无资源触限；输出分别532480B、2330624B，结束后非阻塞核锁成功释放。

候选尚未整合/发布；此次通过不代表生产整套或远端main已包含该功能。旧40/4结果、旧完整Client失败证据均不覆盖。

## 原生源依赖闭包

与核对时HEAD `5b8f5ed605a3cb62c6dfce166d529f539c5ed774` 比较，30个直接生产源中28个与HEAD同字节；另两项为尚未提交的坐标bounds候选：`client/UI/ConfiguredWorldMapView.CoordinateWalk.cs`（调用helper）与`client/UI/WorldMapCoordinateBounds.cs`（新增helper）。两者必须一起先整合，才能复现本次执行闭包。其余3源是Probe与两个隔离override。完整逐文件比较见native-head-dependencies.json。exactID已经在该本地HEAD；source-path工具不在native编译闭包中。其他战斗/装备未提交源不在本次33源中。
