# Mobile K 技能列表原 slider

## 范围与原证据

只补 mobile K 面板基本技能列表的原 slider 绑定。普通旧技能页、背包水平分页、技能行点击和快捷槽 epoch 不改；没有新增学习、施放或网络请求。

固定原代码 `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`：

- `JiBenPage.cs`（Git blob `9a64de6f2c0fa3455d0cb25cecb00c9d43c23fa8`）声明 `UISlider m_slider`，OnOpen 置 value=0。
- `UISlider.cs`（`590aaea2f7876b9974dd5dceee5fd487dbfe9dbb`）OnPressForeground 保存抓取偏移，OnDragForeground 通过 ScreenToValue 改 value。
- `UIProgressBar.cs`（`92d1256acec5d90744e156a9961e663926fac187`）按 mFG localCorners 与 mFill 更新原 thumb，SetThumbPosition 对本地 x/y 取整。
- `UIScrollView.cs`（`d302ffc68bf2156cb93d0700fa367d8f3a2d6807`）verticalScrollBar.onChange→SetDragAmount；滚动反向更新同一 value。其 UIScrollBar.barSize 分支不适用于本页 UISlider。
- `NormalSpellSlot.cs` 原模板没有 UIDragScrollView；本批不把行拖动称为缺失的原脚本。

原 `LegacySkillForm.json`（已发表既有资源 Git blob `6f9efec34f4e9a14c369bb561ca370e4aaa02934`）来自 Unity `10997606fbcb870f23762487239e6a5fa9f7db72` / `Assets/Resources/SkillForm.prefab`：

- ItemsView 的 verticalScrollBar 精确引用 `$slider` 组件 `114845697741451673`。
- thumb transform `4898250303378380` 对应 `fg (1)`，原 Button_0044 图片及实际 collider 均32×32。
- mFG 组件 `114670038798919665` 高390。该 widget 虽不绘制，几何仍是原 slider 行程依据。旁边高500的 Sprite (1) 是装饰，不拿它替代行程。
- mFill=2（BottomToTop），原 value=0 对应 thumb 下端、列表顶部；value=1 对应 thumb 上端、列表底部。保留此原方向和整数本地位置，不自行翻转。
- slider 根没有 collider，mBG=0，因此只接原 thumb 抓取区域，不增添宽轨道点击行为。

## 最小适配

`GameUi.MobileCombatSkills` 仅加一次明确绑定；新局部 partial/helper 读取实际原节点引用、mFG 矩形与 thumb collider。只给这32×32原区域补不可见输入 Control，并参与现 SourceDepthButton 的深度仲裁，继续显示原图。

拖动按实际 canvas 仿射变换换算到原 slider 局部坐标，保 foreground 按下偏移。原 scroll.Changed 双向更新 thumb；现 wheel/滚动与边界裁剪保持。无溢出时不允许拖动。面板关闭、owner/epoch 更换、手势中比例变化取消旧抓取；不让旧手势触发技能选择或快捷绑定。

## 实际验证（2026-10-18 UTC）

- 原生产 baseline：Godot 编译0警告/0错误，自然退出0；实际原节点/Viewport pointer **20项通过**。两个分辨率1440×900、960×600均复现 thumb 拖动无绑定、wheel 已滚列表却未更新 thumb。
- 固定生产：第三次必要 Godot 编译0警告/0错误，自然退出0（1:22.16）；同一原节点 **50项通过**，自然退出0。实际覆盖双向滚动、真实缩放下12屏幕像素拖动、原抓取偏移、上下端点、短点击原技能选择/快捷换槽，以及行重建、变换中途改变、关闭和 owner 更换清退。
- 两个生产叶自原候选起未改。第三轮1344个广义 Client/Shared 输入及44个外部输入在执行后逐SHA相同；该广义清单不冒充编译器最小闭包。实际项目求值875个 Compile 项，三项K生产/QA均核入。新增明确前序 Map96 及独立 Hurt baseline QA 已纳本次输入锁。
- 本次共编的另一 Hurt baseline 节点13项自然0，属于独立批次原生产复现，不计入本页50项。此前同编女野叟拖动18项也单独归其批次；本轮没有重复运行。

### 保留的失败及精准修订

首 fixed 与第二 fixed 都编译0/0，但节点自然退出1，停在 wheel 后的下一次 thumb 上端拖动。原生产两个叶没有为通过检查而修改。

第一轮之后 QA 将任意500屏幕像素端点改为实际原 mFG canvas 变换的上下端点，并保留精确端点断言；同时按照原 RenderMobileCombatSkillRows 已关闭选择窗的实际行为检查关闭状态。第二轮日志证明1440×900旧500像素目标仍在 viewport 内，因而“首次失败由出窗口导致”的假设已撤回，不能当作已证根因。960×600该旧目标会出窗口，但它不是前两轮已发生失败的原因。

已证 QA 根因是合成 wheel 只发 Pressed=true，未发配对 release。官方 Godot `4.6.3-stable` 的 `scene/main/viewport.cpp`（Git blob `996d44455b3a9d1257939d6b0da061dc29d5ab05`，SHA256 `8499322e9bba800abbd4e930a5dd578c549a950c7f993ce5c2dd207f58b93cf2`）1908–1914行在已有 mouse_focus_mask 时保留原控件；1992行依 matching release 清位；3726–3734行 GuiReleaseFocus 仅清键盘焦点。遗留 wheel mask 因而把下一 left press 保留给原行。唯一最终 QA 修订补正常 press/release 成对后，原50项全部通过，端点断言未放宽。

检查输入是合成的已确认六技能书，运行原 SkillForm/MainWindow 节点与 Viewport pointer；不属于网络实测，不是渲染像素或历史截图验收。复用已有24原资源缓存，没有新增资源 payload。保留全部四次 build、baseline、两次 fixed 失败、最终 fixed 的原日志及自然退出码；逐SHA在随批验证收据中。
